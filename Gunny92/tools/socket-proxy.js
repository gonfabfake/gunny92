/*
 * socket-proxy.js -- Ponte WebSocket <-> TCP para o Ruffle (web)
 *
 * POR QUE EXISTE:
 *   O cliente DDTank/Gunny (ByteSocket.as) usa flash.net.Socket, ou seja TCP cru.
 *   O Ruffle rodando no navegador NAO abre TCP: ele exige um "socket proxy".
 *   Sem configuracao, o Ruffle responde "Missing WebSocket proxy for host 127.0.0.1,
 *   port 8400" e o jogo mostra "Xin loi, ket noi that bai, hay thu lai sau!".
 *
 * COMO FUNCIONA (protocolo do Ruffle - web/src/navigator.rs):
 *   - O Ruffle abre um WebSocket para a URL informada em config.socketProxy
 *     e NAO manda nenhuma informacao do destino: a ponte precisa saber para onde
 *     conectar. Aqui o destino e FIXO (127.0.0.1:8400 por padrao, configuravel
 *     via env/args do OPERADOR). Query ?host=&port= NAO escolhe destino:
 *     apenas e aceita se for igual ao destino fixo (allowlist), o que mantem
 *     compatibilidade com INICIAR-PONTE.ps1 que testa com
 *     ws://127.0.0.1:PORT/?host=127.0.0.1&port=8400.
 *   - Somente mensagens BINARIAS sao encaminhadas nos dois sentidos, byte a
 *     byte, sem compressao e sem conversao (compatibilidade binaria 100%).
 *     Mensagens de TEXTO nunca vao para o TCP (exceto o fallback legado
 *     "policy-file-request" respondido em WS texto, nunca injetado no binario).
 *
 * ZERO DEPENDENCIAS (sem pacotes npm):
 *   Este arquivo usa APENAS modulos Builtin do Node (http, net, crypto).
 *   Nao usa "ws" porque nao ha package.json no projeto e a ponte precisa
 *   rodar com `node socket-proxy.js` sem `npm install`. O framing RFC 6455
 *   abaixo e manual e robusto: valida RSV, mascara, controle, fragmentacao,
 *   comprimentos 16/64 bits, limites de tamanho, ping/pong/close e backpressure.
 *   Se um dia for migrado para "ws", basta substituir a camada de framing
 *   pela API do ws mantendo o restante (limites, heartbeat, /health, allowlist).
 *
 * SEGURANCA / ROBUSTEZ (v3):
 *   - Destino TCP FIXO (operador). ?host=/&port= arbitrarios sao bloqueados (403).
 *   - Limites de conexoes globais e por IP, limite de tamanho de mensagem/buffer.
 *   - Heartbeat (ping/pong) + timeout de inatividade + timeout de connect TCP.
 *   - Backpressure nativa (pause/resume nas duas direcoes).
 *   - Validacao Origin opcional (PROXY_ALLOWED_ORIGINS).
 *   - Logs estruturados JSON sem vazamento (nunca payload, headers, keys, query).
 *   - Shutdown gracioso (SIGINT/SIGTERM), limpeza idempotente de sockets/timers.
 *   - /health e /stats locais APENAS (loopback); outros acessos recebem 404.
 *
 * USO:
 *   node socket-proxy.js [--port 8401] [--host 127.0.0.1]
 *                        [--target 127.0.0.1:8400]
 *                        [--target-host 127.0.0.1] [--target-port 8400]
 *                        [--max-connections 200] [--max-connections-per-ip 20]
 *                        [--max-message-bytes 16777216]
 *                        [--heartbeat-ms 30000] [--idle-timeout-ms 120000]
 *                        [--allowed-origins http://localhost:8000]
 *   Equivalentes via variaveis de ambiente: PROXY_PORT, PROXY_HOST,
 *   PROXY_TARGET_HOST, PROXY_TARGET_PORT, PROXY_TARGET, PROXY_MAX_CONNECTIONS,
 *   PROXY_MAX_CONNECTIONS_PER_IP, PROXY_MAX_MESSAGE_BYTES, PROXY_HEARTBEAT_MS,
 *   PROXY_IDLE_TIMEOUT_MS, PROXY_TCP_CONNECT_TIMEOUT_MS,
 *   PROXY_SHUTDOWN_TIMEOUT_MS, PROXY_ALLOWED_ORIGINS, PROXY_ALLOW_MISSING_ORIGIN,
 *   PROXY_HIGH_WATER_MARK, PROXY_LOG_LEVEL.
 *   Args da linha de comando tem precedencia sobre env. Env tem precedencia
 *   sobre o padrao.
 *
 * ROTAS HTTP (sem Upgrade):
 *   GET /        -> 200 texto plano "socket-proxy WebSocket->TCP ativo..."
 *                    (frase historica preservada para o INICIAR-PONTE.ps1).
 *   GET /health  -> 200 JSON {status, uptime, listen, target, stats} APENAS loopback.
 *   GET /stats   -> alias de /health, APENAS loopback. Outros IPs: 404.
 *   GET /health  de IP nao-loopback: 404 (nao revela que o endpoint existe).
 *
 * MUDANCA DE PADRAO:
 *   LISTEN_HOST padrao mudou de 0.0.0.0 para 127.0.0.1 (mais seguro).
 *   A ponte local so precisa ficar em loopback. Para acesso LAN/WAN explicito
 *   use --host 0.0.0.0 (ficara registrado em log como warn). O INICIAR-PONTE.ps1
 *   nao passa --host, entao passa a escutar apenas em loopback, o que e o uso
 *   correto para o Ruffle local.
 */

'use strict';

const http = require('http');
const net = require('net');
const crypto = require('crypto');

const GUID = '258EAFA5-E914-47DA-95CA-C5AB0DC85B11';

// Cross-domain policy XML (apenas fallback legado). Ruffle nao usa
// handshake policy: abre WebSocket binario direto. Este XML nunca e
// enviado no canal binario de jogo -- so em resposta a uma mensagem
// COMPLETA de TEXTO (opcode 0x1) que contenha "policy-file-request".
// Mensagem binaria que contenha essa substring e DADO DE JOGO e nao deve
// ser interceptada (bug do codigo antigo, corrigido na v3).
const POLICY_XML =
  '<?xml version="1.0"?><cross-domain-policy>' +
  '<allow-access-from domain="*" to-ports="8400,8401,9302,9308"/>' +
  '</cross-domain-policy>\x00';

// ------------------------------------------------------------------ config
function envInt(name, def) {
  const v = process.env[name];
  if (v === undefined || v === '') return def;
  const n = Number(v);
  return Number.isFinite(n) ? Math.trunc(n) : def;
}
function envStr(name, def) {
  const v = process.env[name];
  return v === undefined || v === '' ? def : String(v);
}
function parseArgs(argv) {
  const out = { _raw: {} };
  for (let i = 2; i < argv.length; i++) {
    const a = argv[i];
    if (a === '--help' || a === '-h') out.help = true;
    else if (a === '--port') out.port = parseInt(argv[++i], 10);
    else if (a === '--host') out.host = argv[++i];
    else if (a === '--target') {
      const t = String(argv[++i] || '');
      const idx = t.lastIndexOf(':');
      if (idx > 0) {
        out.targetHost = t.slice(0, idx);
        out.targetPort = parseInt(t.slice(idx + 1), 10);
      }
    } else if (a === '--target-host') out.targetHost = argv[++i];
    else if (a === '--target-port') out.targetPort = parseInt(argv[++i], 10);
    else if (a === '--max-connections') out.maxConnections = parseInt(argv[++i], 10);
    else if (a === '--max-connections-per-ip') out.maxPerIp = parseInt(argv[++i], 10);
    else if (a === '--max-message-bytes') out.maxMessageBytes = parseInt(argv[++i], 10);
    else if (a === '--heartbeat-ms') out.heartbeatMs = parseInt(argv[++i], 10);
    else if (a === '--idle-timeout-ms') out.idleTimeoutMs = parseInt(argv[++i], 10);
    else if (a === '--allowed-origins') out.allowedOrigins = argv[++i];
  }
  return out;
}

const args = parseArgs(process.argv);

if (args.help) {
  console.log([
    'socket-proxy.js -- Ponte WebSocket <-> TCP (zero-dep, Node >= 16)',
    '',
    'Uso: node socket-proxy.js [opcoes]',
    '  --port N                     porta WS (padrao 8401, env PROXY_PORT)',
    '  --host H                     endereco WS (padrao 127.0.0.1, env PROXY_HOST)',
    '  --target H:P                 destino TCP fixo (padrao 127.0.0.1:8400)',
    '  --target-host H              idem (env PROXY_TARGET_HOST)',
    '  --target-port P              idem (env PROXY_TARGET_PORT)',
    '  --max-connections N          limite global (padrao 200)',
    '  --max-connections-per-ip N   limite por IP (padrao 20)',
    '  --max-message-bytes N        limite msg (padrao 16777216)',
    '  --heartbeat-ms N             ping periodico (padrao 30000, 0=off)',
    '  --idle-timeout-ms N          timeout inatividade (padrao 120000, 0=off)',
    '  --allowed-origins lista      Origins permitidas separadas por virgula',
    '',
    'Query ?host=&port= so e aceita se igual ao destino fixo; qualquer outro valor e bloqueado.',
    'GET /health (loopback) expoe status/stats JSON. / e /health de IP nao-loopback: 404.'
  ].join('\n'));
  process.exit(0);
}

function pick(argsVal, envName, def) {
  if (Number.isFinite(argsVal)) return argsVal;
  if (argsVal !== undefined && argsVal !== null && argsVal !== '') return argsVal;
  if (envName) {
    const ev = process.env[envName];
    if (ev !== undefined && ev !== '') return ev;
  }
  return def;
}

const LISTEN_HOST = String(pick(args.host, 'PROXY_HOST', '127.0.0.1'));
const LISTEN_PORT = (() => {
  const p = Number.isFinite(args.port) ? args.port : envInt('PROXY_PORT', 8401);
  return p >= 1 && p <= 65535 ? p : 8401;
})();
// Destino TCP FIXO: so o operador muda (args/env). Query nunca escolhe destino.
let TARGET_HOST = String(pick(args.targetHost, 'PROXY_TARGET_HOST', pick(process.env.PROXY_TARGET_HOST, null, '127.0.0.1')));
let TARGET_PORT = (() => {
  const p = Number.isFinite(args.targetPort) ? args.targetPort : envInt('PROXY_TARGET_PORT', 8400);
  return p >= 1 && p <= 65535 ? p : 8400;
})();
if (process.env.PROXY_TARGET && !args.targetHost && !args.targetPort) {
  const t = String(process.env.PROXY_TARGET);
  const idx = t.lastIndexOf(':');
  if (idx > 0) {
    TARGET_HOST = t.slice(0, idx);
    const pp = parseInt(t.slice(idx + 1), 10);
    if (Number.isFinite(pp) && pp >= 1 && pp <= 65535) TARGET_PORT = pp;
  }
}
const TARGET_HOST_NORM = TARGET_HOST.toLowerCase();

const MAX_CONNECTIONS = Math.max(1, Number.isFinite(args.maxConnections) ? args.maxConnections : envInt('PROXY_MAX_CONNECTIONS', 200));
const MAX_PER_IP = Math.max(1, Number.isFinite(args.maxPerIp) ? args.maxPerIp : envInt('PROXY_MAX_CONNECTIONS_PER_IP', 20));
const MAX_MESSAGE_BYTES = Math.max(1024, Number.isFinite(args.maxMessageBytes) ? args.maxMessageBytes : envInt('PROXY_MAX_MESSAGE_BYTES', 16 * 1024 * 1024));
const MAX_BUFFER_BYTES = MAX_MESSAGE_BYTES * 2 + 65536;
const HEARTBEAT_MS = Math.max(0, Number.isFinite(args.heartbeatMs) ? args.heartbeatMs : envInt('PROXY_HEARTBEAT_MS', 30000));
const IDLE_TIMEOUT_MS = Math.max(0, Number.isFinite(args.idleTimeoutMs) ? args.idleTimeoutMs : envInt('PROXY_IDLE_TIMEOUT_MS', 120000));
const TCP_CONNECT_TIMEOUT_MS = envInt('PROXY_TCP_CONNECT_TIMEOUT_MS', 10000);
const SHUTDOWN_TIMEOUT_MS = Math.max(500, envInt('PROXY_SHUTDOWN_TIMEOUT_MS', 5000));
const HIGH_WATER_MARK = Math.max(65536, envInt('PROXY_HIGH_WATER_MARK', 1024 * 1024));
const LOG_LEVEL = (envStr('PROXY_LOG_LEVEL', 'info') || 'info').toLowerCase();
const LOG_PRIORITIES = { debug: 0, info: 1, warn: 2, error: 3 };
const LOG_PRIO = Object.prototype.hasOwnProperty.call(LOG_PRIORITIES, LOG_LEVEL) ? LOG_PRIORITIES[LOG_LEVEL] : 1;

function parseOrigins(raw) {
  const s = (raw === undefined ? '' : String(raw)).trim();
  if (!s) return { list: [], allowAll: false };
  if (s === '*') return { list: [], allowAll: true };
  const list = s.split(',').map((x) => x.trim().toLowerCase().replace(/\/+$/, '')).filter(Boolean);
  return { list, allowAll: list.indexOf('*') !== -1 };
}
const ALLOWED_ORIGINS_RAW = (args.allowedOrigins !== undefined ? String(args.allowedOrigins) : envStr('PROXY_ALLOWED_ORIGINS', ''));
const ALLOWED_ORIGINS = parseOrigins(ALLOWED_ORIGINS_RAW);
const ALLOW_MISSING_ORIGIN = (envStr('PROXY_ALLOW_MISSING_ORIGIN', '0') === '1');

// ------------------------------------------------------------------ stats
const stats = {
  startedAt: Date.now(),
  activeConnections: 0,
  totalAccepted: 0,
  totalRejected: 0,
  rejectedGlobal: 0,
  rejectedPerIp: 0,
  rejectedTarget: 0,
  rejectedOrigin: 0,
  rejectedBadRequest: 0,
  wsFramesReceived: 0,
  wsBinaryMessagesToTcp: 0,
  wsTextIgnored: 0,
  wsCloseReceived: 0,
  pingReceived: 0,
  pongSent: 0,
  pingSent: 0,
  pongReceived: 0,
  policyRequests: 0,
  tcpFramesSent: 0,
  bytesWsToTcp: 0,
  bytesTcpToWs: 0,
  protocolErrors: 0,
  tcpErrors: 0,
  heartbeatsTimeout: 0,
  idleTimeouts: 0
};

const activeConns = new Set();
const perIpCounts = new Map();

// ---------------------------------------------------------------- logging
// Logs estruturados em JSON (uma linha por evento). NUNCA inclui: payload,
// conteudo de mensagem, headers, Sec-WebSocket-Key, query completa ou segredos.
// Inclui apenas: ts, level, event, conn, ip, tamanhos, contadores e motivo.
function log(level, event, fields) {
  const prio = LOG_PRIORITIES[level] !== undefined ? LOG_PRIORITIES[level] : 1;
  if (prio < LOG_PRIO) return;
  const rec = { ts: new Date().toISOString(), level: level, event: event };
  if (fields) {
    for (const k of Object.keys(fields)) {
      if (k === 'ts' || k === 'level' || k === 'event') continue;
      rec[k] = fields[k];
    }
  }
  try { console.log(JSON.stringify(rec)); } catch (_) {
    // Fallback nunca deve quebrar a ponte.
    try { console.log('[' + rec.ts + '] ' + level + ' ' + event); } catch (_) {}
  }
}
function logInfo(event, f) { log('info', event, f); }
function logWarn(event, f) { log('warn', event, f); }
function logError(event, f) { log('error', event, f); }
function logDebug(event, f) { log('debug', event, f); }

// ------------------------------------------------------------------ helpers
function normalizeIp(ip) {
  let s = String(ip || '').trim().toLowerCase();
  if (s.indexOf('::ffff:') === 0) s = s.slice(7);
  return s;
}
function isLoopbackIp(ip) {
  const s = normalizeIp(ip);
  if (s === '::1') return true;
  if (s === '127.0.0.1') return true;
  if (s.indexOf('127.') === 0 && s.split('.').length === 4) return true;
  return false;
}
function isLoopbackHost(host) {
  const h = String(host || '').toLowerCase();
  if (h === 'localhost' || h === '::1' || h === '[::1]') return true;
  if (h === '127.0.0.1') return true;
  if (h.indexOf('127.') === 0) return true;
  return false;
}
function getClientIp(req) {
  // Nao usa X-Forwarded-For (ponte local por padrao; confiar no header
  // permitiria falsificar IP e burlar o limite por IP).
  try {
    return normalizeIp((req.socket && req.socket.remoteAddress) || 'desconhecido');
  } catch (_) { return 'desconhecido'; }
}
function rejectUpgrade(socket, statusLine, body) {
  // Socket de upgrade rejeitado nao tem handler de erro proprio: sem este
  // noop, um ECONNRESET do cliente vira "unhandled error" e derruba o processo.
  try { socket.on('error', () => {}); } catch (_) {}
  try {
    if (!socket.destroyed && socket.writable) {
      socket.end(statusLine + '\r\nConnection: close\r\nContent-Length: 0\r\n\r\n');
    } else if (!socket.destroyed) {
      socket.destroy();
    }
  } catch (_) { try { socket.destroy(); } catch (_) {} }
  // Garante liberacao mesmo se o cliente nao fechar o FIN.
  const t = setTimeout(() => { try { socket.destroy(); } catch (_) {} }, 1000);
  if (t.unref) t.unref();
}

/** Monta um frame WebSocket (servidor -> cliente nunca mascara, sem compressao). */
function buildFrame(opcode, payload) {
  const len = payload.length;
  let header;
  if (len < 126) {
    header = Buffer.alloc(2);
    header[1] = len;
  } else if (len < 65536) {
    header = Buffer.alloc(4);
    header[1] = 126;
    header.writeUInt16BE(len, 2);
  } else {
    header = Buffer.alloc(10);
    header[1] = 127;
    header.writeUInt32BE(0, 2);
    header.writeUInt32BE(len, 6);
  }
  header[0] = 0x80 | opcode; // FIN + opcode
  return Buffer.concat([header, payload]);
}
function buildClosePayload(code, reason) {
  let r = '';
  if (typeof reason === 'string' && reason.length) {
    try { r = reason.slice(0, 123); } catch (_) { r = ''; }
  }
  const rb = Buffer.from(r, 'utf8');
  const payload = Buffer.alloc(2 + rb.length);
  payload.writeUInt16BE(code, 0);
  rb.copy(payload, 2);
  return payload;
}
function parseClosePayload(payload) {
  if (!payload || payload.length === 0) return { code: 1005, reason: '' };
  if (payload.length === 1) {
    // Close com 1 byte de carga viola o RFC 6455 (codigo exige 2 bytes).
    throw protocolError(1002, 'close payload invalido');
  }
  const code = payload.readUInt16BE(0);
  let reason = '';
  try { reason = payload.slice(2).toString('utf8'); } catch (_) { reason = ''; }
  return { code: code, reason: reason };
}
function protocolError(code, msg) {
  const e = new Error(msg || 'protocol error');
  e.closeCode = code || 1002;
  e.isProtocol = true;
  return e;
}

// ------------------------------------------------------- parser WS -> TCP
// Parser estrito RFC 6455 (cliente -> servidor). Lanca protocolError com
// closeCode para o chamador fechar com o codigo correto (1002/1009).
// Assume bytes ja acumulados em conn.buf; consome frames completos.
function parseWsBuffer(conn) {
  for (;;) {
    if (conn.buf.length < 2) return;
    if (conn.buf.length > MAX_BUFFER_BYTES) throw protocolError(1009, 'buffer exceedido');

    const b0 = conn.buf[0];
    const b1 = conn.buf[1];
    const fin = (b0 & 0x80) !== 0;
    const rsv1 = (b0 & 0x40) !== 0;
    const rsv2 = (b0 & 0x20) !== 0;
    const rsv3 = (b0 & 0x10) !== 0;
    const opcode = b0 & 0x0f;
    const masked = (b1 & 0x80) !== 0;
    let len = b1 & 0x7f;
    let offset = 2;

    // RSV sem negociacao de extensao (nao negociamos compression) => erro.
    if (rsv1 || rsv2 || rsv3) throw protocolError(1002, 'rsv setado');
    // Opcodes conhecidos: 0,1,2,8,9,10. Outros sao reservados => erro.
    if (!((opcode >= 0 && opcode <= 2) || opcode === 8 || opcode === 9 || opcode === 10)) {
      throw protocolError(1002, 'opcode invalido');
    }
    const isControl = opcode >= 8;
    // Frames de controle: FIN sempre, carga <= 125 (RFC 6455 5.5).
    if (isControl && !fin) throw protocolError(1002, 'controle fragmentado');
    // Cliente -> servidor DEVE mascarar (RFC 6455 5.3). Ruffle e navegadores mascaram.
    if (!masked) throw protocolError(1002, 'frame cliente sem mascara');

    if (len === 126) {
      if (conn.buf.length < offset + 2) return;
      len = conn.buf.readUInt16BE(offset);
      offset += 2;
      if (isControl && len > 125) throw protocolError(1002, 'controle >125');
    } else if (len === 127) {
      if (conn.buf.length < offset + 8) return;
      const high = conn.buf.readUInt32BE(offset);
      const low = conn.buf.readUInt32BE(offset + 4);
      if (high !== 0) throw protocolError(1009, 'payload 64-bit muito grande');
      len = low;
      offset += 8;
      if (isControl) throw protocolError(1002, 'controle 64-bit');
    }

    let mask = null;
    if (masked) {
      if (conn.buf.length < offset + 4) return;
      mask = conn.buf.slice(offset, offset + 4);
      offset += 4;
    }

    if (len > MAX_MESSAGE_BYTES) throw protocolError(1009, 'mensagem muito grande');
    if (conn.buf.length < offset + len) return; // payload incompleto, espera mais bytes

    const payload = Buffer.from(conn.buf.slice(offset, offset + len));
    if (mask) for (let i = 0; i < payload.length; i++) payload[i] ^= mask[i & 3];
    conn.buf = conn.buf.slice(offset + len);
    stats.wsFramesReceived++;

    handleWsFrame(conn, fin, opcode, payload);
    // handleWsFrame pode ter marcado closing; continua drenando com cuidado
    // (frames restantes apos close sao ignorados pelo handler).
    if (conn.closeReceived) return;
  }
}

function handleWsFrame(conn, fin, opcode, payload) {
  if (conn.closed) return;
  // Mensagens de dados (0,1,2): maquina de fragmentacao estrita.
  if (opcode === 0 || opcode === 1 || opcode === 2) {
    if (opcode !== 0) {
      if (conn.fragmentOpcode !== 0) throw protocolError(1002, 'nova mensagem durante fragmentacao');
      conn.fragmentOpcode = opcode;
      conn.fragments = [];
      conn.fragmentSize = 0;
    } else {
      if (conn.fragmentOpcode === 0) throw protocolError(1002, 'continuacao sem inicio');
    }
    conn.fragmentSize += payload.length;
    if (conn.fragmentSize > MAX_MESSAGE_BYTES) throw protocolError(1009, 'mensagem fragmentada muito grande');
    conn.fragments.push(payload);
    if (!fin) return;

    const full = conn.fragments.length === 1 ? conn.fragments[0] : Buffer.concat(conn.fragments);
    const origOpcode = conn.fragmentOpcode;
    conn.fragments = [];
    conn.fragmentOpcode = 0;
    conn.fragmentSize = 0;
    conn.lastActivity = Date.now();

    if (origOpcode === 1) {
      // TEXTO: nunca encaminha para TCP. Apenas detecta o fallback legado
      // e responde em WS texto com POLICY_XML.
      let txt = '';
      try { txt = full.toString('utf8'); } catch (_) { txt = ''; }
      if (txt.indexOf('policy-file-request') !== -1) {
        stats.policyRequests++;
        logInfo('ws_policy_request', { conn: conn.id, ip: conn.ip });
        wsWrite(conn, buildFrame(0x1, Buffer.from(POLICY_XML, 'utf8')));
        return;
      }
      stats.wsTextIgnored++;
      logDebug('ws_text_ignored', { conn: conn.id, ip: conn.ip, bytes: full.length });
      return;
    }
    // BINARIO: byte a byte, sem conversao. Vazio e contado mas nao escreve.
    stats.wsBinaryMessagesToTcp++;
    stats.bytesWsToTcp += full.length;
    if (full.length === 0) return;
    tcpWrite(conn, full);
    return;
  }

  // Controles.
  if (opcode === 8) {
    // Close: valida, ecoa e fecha as duas pontas.
    let parsed;
    try { parsed = parseClosePayload(payload); } catch (e) {
      // Payload de close invalido => 1002.
      sendClose(conn, 1002, 'close payload invalido');
      stats.protocolErrors++;
      return;
    }
    stats.wsCloseReceived++;
    conn.closeReceived = true;
    conn.lastActivity = Date.now();
    logInfo('ws_close_received', { conn: conn.id, ip: conn.ip, code: parsed.code });
    // Eco: devolve o mesmo codigo (ou 1000 se veio sem codigo). Motivo nao ecoa
    // se for grande; o payload original ja e curto.
    let echoCode = parsed.code;
    if (echoCode === 1005 || echoCode === 1006) echoCode = 1000;
    if (!conn.closeSent) {
      try { wsWrite(conn, buildFrame(0x8, buildClosePayload(echoCode, parsed.reason))); } catch (_) {}
      conn.closeSent = true;
    }
    // FIN no lado WS e destruicao do TCP com pequeno delay para o FIN sair.
    try { conn.wsSocket.end(); } catch (_) {}
    longTimeout(() => cleanup(conn, 'ws_close'), 300);
    return;
  }
  if (opcode === 9) {
    // Ping -> Pong com a MESMA carga (RFC 6455 5.7). Controles podem vir
    // intercalados no meio de uma mensagem fragmentada: nao tocam fragments.
    stats.pingReceived++;
    conn.lastActivity = Date.now();
    wsWrite(conn, buildFrame(0xa, payload));
    stats.pongSent++;
    return;
  }
  if (opcode === 10) {
    // Pong: confirma heartbeat, atualiza atividade.
    stats.pongReceived++;
    conn.awaitingPong = false;
    conn.lastActivity = Date.now();
    logDebug('ws_pong', { conn: conn.id, ip: conn.ip });
    return;
  }
}

// ------------------------------------------------------------------ writes
function wsWrite(conn, frame) {
  const s = conn.wsSocket;
  if (!s || s.destroyed || !s.writable || conn.closed) return false;
  try {
    // Backpressure proativa: se ja ha muito na fila, pausa o TCP ate drenar.
    if (s.writableLength > HIGH_WATER_MARK) {
      try { if (conn.tcpSocket && !conn.tcpSocket.destroyed) conn.tcpSocket.pause(); } catch (_) {}
    }
    const ok = s.write(frame);
    if (!ok) {
      try { if (conn.tcpSocket && !conn.tcpSocket.destroyed) conn.tcpSocket.pause(); } catch (_) {}
    }
    return ok;
  } catch (_) { return false; }
}
function tcpWrite(conn, data) {
  const t = conn.tcpSocket;
  if (!t || t.destroyed || !t.writable || conn.closed) return false;
  try {
    if (t.writableLength > HIGH_WATER_MARK) {
      try { conn.wsSocket.pause(); } catch (_) {}
    }
    const ok = t.write(data);
    if (!ok) {
      try { conn.wsSocket.pause(); } catch (_) {}
    }
    return ok;
  } catch (_) { return false; }
}
function longTimeout(fn, ms) {
  const t = setTimeout(fn, ms);
  if (t.unref) t.unref();
  return t;
}

// ------------------------------------------------------------------ close
function sendClose(conn, code, reason) {
  if (conn.closed || conn.closeSent) return;
  const s = conn.wsSocket;
  if (!s || s.destroyed || !s.writable) return;
  try {
    wsWrite(conn, buildFrame(0x8, buildClosePayload(code, reason || '')));
  } catch (_) {}
  conn.closeSent = true;
  try { if (!s.destroyed) s.end(); } catch (_) {}
  longTimeout(() => cleanup(conn, 'close_sent'), 1000);
}

function cleanup(conn, reason) {
  if (conn.closed) return;
  conn.closed = true;
  // Contadores e indice por IP (somente uma vez, idempotente).
  stats.activeConnections = Math.max(0, stats.activeConnections - 1);
  activeConns.delete(conn);
  const cur = perIpCounts.get(conn.ip) || 0;
  if (cur <= 1) perIpCounts.delete(conn.ip);
  else perIpCounts.set(conn.ip, cur - 1);

  if (conn.hbTimer) { clearInterval(conn.hbTimer); conn.hbTimer = null; }

  // Remove listeners para nao vazar closures/sockets. CRITICO: apos
  // removeAllListeners() o socket precisa de um handler `error` noop;
  // sem ele, o ECONNRESET posterior ao destroy() vira unhandled e derruba
  // o processo (bug observado em teste local).
  try {
    if (conn.wsSocket) {
      try { conn.wsSocket.removeAllListeners(); } catch (_) {}
      try { conn.wsSocket.on('error', () => {}); } catch (_) {}
    }
  } catch (_) {}
  try {
    if (conn.tcpSocket) {
      try { conn.tcpSocket.removeAllListeners(); } catch (_) {}
      try { conn.tcpSocket.on('error', () => {}); } catch (_) {}
    }
  } catch (_) {}

  try { if (conn.tcpSocket && !conn.tcpSocket.destroyed) conn.tcpSocket.destroy(); } catch (_) {}
  try { if (conn.wsSocket && !conn.wsSocket.destroyed) conn.wsSocket.destroy(); } catch (_) {}

  logInfo('conn_closed', { conn: conn.id, ip: conn.ip, reason: reason || 'unknown' });
}

function heartbeatCheck(conn) {
  if (conn.closed) return;
  const now = Date.now();
  // Idle primeiro: nada em nenhuma direcao ha muito tempo.
  if (IDLE_TIMEOUT_MS > 0 && now - conn.lastActivity > IDLE_TIMEOUT_MS) {
    stats.idleTimeouts++;
    logWarn('idle_timeout', { conn: conn.id, ip: conn.ip });
    sendClose(conn, 1001, 'idle timeout');
    // Sem ping pendente, garante cleanup rapido.
    longTimeout(() => cleanup(conn, 'idle_timeout'), 500);
    return;
  }
  if (HEARTBEAT_MS <= 0) return;
  if (conn.awaitingPong) {
    stats.heartbeatsTimeout++;
    logWarn('heartbeat_timeout', { conn: conn.id, ip: conn.ip });
    sendClose(conn, 1001, 'heartbeat timeout');
    longTimeout(() => cleanup(conn, 'heartbeat_timeout'), 500);
    return;
  }
  // Envia ping (carga vazia). O pong do cliente deve chegar antes do proximo ciclo.
  conn.awaitingPong = true;
  const ok = wsWrite(conn, buildFrame(0x9, Buffer.alloc(0)));
  if (!ok) {
    logDebug('heartbeat_write_fail', { conn: conn.id, ip: conn.ip });
  } else {
    stats.pingSent++;
  }
}

// ---------------------------------------------------------------- upgrade
let connSeq = 0;
let shuttingDown = false;

function handleUpgrade(req, socket, head) {
  const ip = getClientIp(req);
  let pathname = '/';
  let urlObj = null;
  try {
    urlObj = new URL(req.url, 'http://localhost');
    pathname = urlObj.pathname || '/';
  } catch (_) { urlObj = null; pathname = '/'; }

  function deny(statusLine, counterKey, event, fields) {
    if (counterKey) stats[counterKey]++;
    stats.totalRejected++;
    logWarn(event, Object.assign({ ip: ip, path: pathname }, fields || {}));
    rejectUpgrade(socket, statusLine, null);
  }

  if (shuttingDown) return deny('HTTP/1.1 503 Service Unavailable', 'rejectedGlobal', 'upgrade_rejected_shutdown', {});
  if (req.method !== 'GET') return deny('HTTP/1.1 405 Method Not Allowed', 'rejectedBadRequest', 'upgrade_rejected_method', { method: String(req.method || '') });
  const upgrade = String(req.headers['upgrade'] || '').toLowerCase();
  const connection = String(req.headers['connection'] || '').toLowerCase();
  if (upgrade.indexOf('websocket') === -1 || connection.indexOf('upgrade') === -1) {
    return deny('HTTP/1.1 400 Bad Request', 'rejectedBadRequest', 'upgrade_rejected_headers', {});
  }
  const version = String(req.headers['sec-websocket-version'] || '13').trim();
  if (version !== '13') {
    stats.totalRejected++;
    logWarn('upgrade_rejected_version', { ip: ip, path: pathname, version: version });
    rejectUpgrade(socket, 'HTTP/1.1 426 Upgrade Required', null);
    return;
  }
  const key = req.headers['sec-websocket-key'];
  if (!key || typeof key !== 'string' || key.trim().length < 8) {
    return deny('HTTP/1.1 400 Bad Request', 'rejectedBadRequest', 'upgrade_rejected_key', {});
  }

  // Validacao Origin opcional. Sem lista configurada => permite tudo.
  if (ALLOWED_ORIGINS.allowAll === false && ALLOWED_ORIGINS.list.length > 0) {
    const origin = req.headers['origin'];
    if (!origin) {
      if (!ALLOW_MISSING_ORIGIN) {
        return deny('HTTP/1.1 403 Forbidden', 'rejectedOrigin', 'upgrade_rejected_origin_missing', {});
      }
    } else {
      const norm = String(origin).trim().toLowerCase().replace(/\/+$/, '');
      if (ALLOWED_ORIGINS.list.indexOf(norm) === -1) {
        return deny('HTTP/1.1 403 Forbidden', 'rejectedOrigin', 'upgrade_rejected_origin', {});
      }
    }
  }

  // Destino FIXO: query ?host=&port= so e tolerada se igual ao allowlist
  // (o destino configurado pelo operador). Qualquer outro valor => 403.
  let targetHost = TARGET_HOST;
  let targetPort = TARGET_PORT;
  if (urlObj) {
    const qHost = urlObj.searchParams.get('host');
    const qPort = urlObj.searchParams.get('port');
    if (qHost !== null || qPort !== null) {
      const hostOk = qHost === null || String(qHost).toLowerCase() === TARGET_HOST_NORM;
      let portOk = true;
      if (qPort !== null) {
        const pp = parseInt(qPort, 10);
        portOk = Number.isFinite(pp) && pp === TARGET_PORT;
      }
      if (!hostOk || !portOk) {
        // Nao loga a query completa; loga apenas o fato da divergencia.
        return deny('HTTP/1.1 403 Forbidden', 'rejectedTarget', 'upgrade_rejected_target', { wantHost: TARGET_HOST_NORM, wantPort: TARGET_PORT });
      }
      // Igual ao fixo: aceita, mas continua usando o fixo (nunca o valor da query).
    }
  }

  // Limites de conexao (global e por IP) ANTES do handshake.
  if (activeConns.size >= MAX_CONNECTIONS) {
    return deny('HTTP/1.1 503 Service Unavailable', 'rejectedGlobal', 'upgrade_rejected_global_limit', { active: activeConns.size, max: MAX_CONNECTIONS });
  }
  const perIp = perIpCounts.get(ip) || 0;
  if (perIp >= MAX_PER_IP) {
    return deny('HTTP/1.1 503 Service Unavailable', 'rejectedPerIp', 'upgrade_rejected_perip_limit', { perIp: perIp, maxPerIp: MAX_PER_IP });
  }

  // Handshake RFC 6455 (sem extensao: nunca dizemos Sec-WebSocket-Extensions).
  const accept = crypto.createHash('sha1').update(key.trim() + GUID).digest('base64');
  socket.write(
    'HTTP/1.1 101 Switching Protocols\r\n' +
      'Upgrade: websocket\r\n' +
      'Connection: Upgrade\r\n' +
      'Sec-WebSocket-Accept: ' + accept + '\r\n\r\n'
  );
  try { socket.setNoDelay(true); } catch (_) {}

  const id = ++connSeq;
  stats.totalAccepted++;
  stats.activeConnections++;
  perIpCounts.set(ip, perIp + 1);

  const conn = {
    id: id,
    ip: ip,
    wsSocket: socket,
    tcpSocket: null,
    buf: Buffer.alloc(0),
    fragments: [],
    fragmentOpcode: 0,
    fragmentSize: 0,
    closeSent: false,
    closeReceived: false,
    closed: false,
    awaitingPong: false,
    lastActivity: Date.now(),
    hbTimer: null
  };
  activeConns.add(conn);

  logInfo('ws_upgrade', { conn: id, ip: ip, path: pathname, target: TARGET_HOST_NORM + ':' + TARGET_PORT });
  if (!isLoopbackHost(TARGET_HOST)) {
    logWarn('target_non_loopback', { conn: id, target: TARGET_HOST_NORM + ':' + TARGET_PORT });
  }
  if (LISTEN_HOST === '0.0.0.0') {
    logWarn('listen_open', { host: LISTEN_HOST, port: LISTEN_PORT });
  }

  // TCP para o destino FIXO.
  const tcp = net.createConnection({ host: targetHost, port: targetPort, timeout: TCP_CONNECT_TIMEOUT_MS, highWaterMark: HIGH_WATER_MARK });
  conn.tcpSocket = tcp;
  try { tcp.setNoDelay(true); } catch (_) {}
  try { tcp.setTimeout(TCP_CONNECT_TIMEOUT_MS); } catch (_) {}

  tcp.on('connect', () => {
    try { tcp.setTimeout(0); } catch (_) {}
    logInfo('tcp_connect', { conn: id, target: TARGET_HOST_NORM + ':' + TARGET_PORT });
  });
  tcp.on('timeout', () => {
    logWarn('tcp_timeout', { conn: id, ip: ip, target: TARGET_HOST_NORM + ':' + TARGET_PORT });
    try { sendClose(conn, 1011, 'tcp timeout'); } catch (_) {}
    cleanup(conn, 'tcp_timeout');
  });
  tcp.on('error', (e) => {
    stats.tcpErrors++;
    logError('tcp_error', { conn: id, ip: ip, msg: String(e && e.message ? e.message : 'tcp error').slice(0, 200) });
    try { sendClose(conn, 1011, 'tcp error'); } catch (_) {}
    cleanup(conn, 'tcp_error');
  });
  tcp.on('close', () => {
    if (!conn.closed) cleanup(conn, 'tcp_close');
  });
  tcp.on('drain', () => {
    if (conn.closed) return;
    try { if (!socket.destroyed) socket.resume(); } catch (_) {}
  });
  tcp.on('data', (data) => {
    if (conn.closed || conn.closeSent) return;
    conn.lastActivity = Date.now();
    stats.bytesTcpToWs += data.length;
    // Um chunk TCP => um frame binario (mesmo comportamento historico).
    // Se um chunk (raro, >= 64 KiB) exceder o maximo, quebra em frames <= max.
    if (data.length <= MAX_MESSAGE_BYTES) {
      stats.tcpFramesSent++;
      wsWrite(conn, buildFrame(0x2, data));
    } else {
      for (let off = 0; off < data.length; off += MAX_MESSAGE_BYTES) {
        const piece = data.slice(off, off + MAX_MESSAGE_BYTES);
        stats.tcpFramesSent++;
        wsWrite(conn, buildFrame(0x2, piece));
      }
    }
  });

  socket.on('error', (e) => {
    logError('ws_error', { conn: id, ip: ip, msg: String(e && e.message ? e.message : 'ws error').slice(0, 200) });
    cleanup(conn, 'ws_error');
  });
  socket.on('close', () => {
    cleanup(conn, 'ws_close');
  });
  socket.on('drain', () => {
    if (conn.closed) return;
    try { if (tcp && !tcp.destroyed) tcp.resume(); } catch (_) {}
  });
  socket.on('data', (chunk) => {
    if (conn.closed) return;
    conn.lastActivity = Date.now();
    try {
      conn.buf = conn.buf.length ? Buffer.concat([conn.buf, chunk]) : chunk;
      if (conn.buf.length > MAX_BUFFER_BYTES) throw protocolError(1009, 'buffer exceedido');
      parseWsBuffer(conn);
    } catch (e) {
      stats.protocolErrors++;
      const code = e && e.isProtocol ? e.closeCode : 1002;
      const msg = 'frame';
      logWarn('protocol_error', { conn: id, ip: ip, code: code, bytesInBuf: conn.buf ? conn.buf.length : 0 });
      try { sendClose(conn, code, msg); } catch (_) {}
      // Garante o teardown mesmo se o peer ignorar o close.
      longTimeout(() => cleanup(conn, 'protocol_error'), 500);
    }
  });

  // Heartbeat por conexao (unref para nao segurar o processo no shutdown).
  // O timer precisa existir se QUALQUER um estiver ativo: antes o timer so
  // era criado com HEARTBEAT>0, entao IDLE sozinho nunca fechava. Com
  // HEARTBEAT==0, usa 1000ms apenas para checar idle.
  if (HEARTBEAT_MS > 0 || IDLE_TIMEOUT_MS > 0) {
    const hbPeriod = HEARTBEAT_MS > 0 ? HEARTBEAT_MS : 1000;
    conn.hbTimer = setInterval(() => heartbeatCheck(conn), hbPeriod);
    if (conn.hbTimer.unref) conn.hbTimer.unref();
  }

  if (head && head.length) {
    try {
      conn.buf = conn.buf.length ? Buffer.concat([conn.buf, head]) : head;
      parseWsBuffer(conn);
    } catch (e) {
      stats.protocolErrors++;
      try { sendClose(conn, e && e.isProtocol ? e.closeCode : 1002, 'frame'); } catch (_) {}
      longTimeout(() => cleanup(conn, 'protocol_error'), 500);
    }
  }
}

// ---------------------------------------------------------------- http
function statsSnapshot() {
  const uptimeSec = Math.floor((Date.now() - stats.startedAt) / 1000);
  return {
    status: 'ok',
    ts: new Date().toISOString(),
    uptimeSec: uptimeSec,
    pid: process.pid,
    listen: LISTEN_HOST + ':' + LISTEN_PORT,
    target: TARGET_HOST_NORM + ':' + TARGET_PORT,
    limits: {
      maxConnections: MAX_CONNECTIONS,
      maxPerIp: MAX_PER_IP,
      maxMessageBytes: MAX_MESSAGE_BYTES,
      heartbeatMs: HEARTBEAT_MS,
      idleTimeoutMs: IDLE_TIMEOUT_MS
    },
    stats: {
      activeConnections: activeConns.size,
      totalAccepted: stats.totalAccepted,
      totalRejected: stats.totalRejected,
      rejectedGlobal: stats.rejectedGlobal,
      rejectedPerIp: stats.rejectedPerIp,
      rejectedTarget: stats.rejectedTarget,
      rejectedOrigin: stats.rejectedOrigin,
      rejectedBadRequest: stats.rejectedBadRequest,
      wsFramesReceived: stats.wsFramesReceived,
      wsBinaryMessagesToTcp: stats.wsBinaryMessagesToTcp,
      wsTextIgnored: stats.wsTextIgnored,
      wsCloseReceived: stats.wsCloseReceived,
      pingReceived: stats.pingReceived,
      pongSent: stats.pongSent,
      pingSent: stats.pingSent,
      pongReceived: stats.pongReceived,
      policyRequests: stats.policyRequests,
      tcpFramesSent: stats.tcpFramesSent,
      bytesWsToTcp: stats.bytesWsToTcp,
      bytesTcpToWs: stats.bytesTcpToWs,
      protocolErrors: stats.protocolErrors,
      tcpErrors: stats.tcpErrors,
      heartbeatsTimeout: stats.heartbeatsTimeout,
      idleTimeouts: stats.idleTimeouts
    }
  };
}

const server = http.createServer({ maxHeaderSize: 16 * 1024, keepAliveTimeout: 5000 }, (req, res) => {
  let pathname = '/';
  try { pathname = new URL(req.url, 'http://localhost').pathname || '/'; } catch (_) { pathname = '/'; }
  const ip = getClientIp(req);
  const method = String(req.method || 'GET');

  if (pathname === '/health' || pathname === '/stats') {
    // Endpoint local apenas: IP nao-loopback recebe 404 (nao vaza existencia).
    if (!isLoopbackIp(ip)) {
      res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' });
      res.end('not found\n');
      return;
    }
    if (method !== 'GET') {
      res.writeHead(405, { 'Content-Type': 'text/plain; charset=utf-8', 'Allow': 'GET' });
      res.end('method not allowed\n');
      return;
    }
    const body = JSON.stringify(statsSnapshot()) + '\n';
    res.writeHead(200, { 'Content-Type': 'application/json; charset=utf-8', 'Cache-Control': 'no-store' });
    res.end(body);
    return;
  }

  if (pathname === '/') {
    // Frase historica preservada: INICIAR-PONTE.ps1 validava com
    // "*socket-proxy WebSocket->TCP ativo*".
    res.writeHead(200, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' });
    res.end('socket-proxy WebSocket->TCP ativo. Conecte via WebSocket.\n');
    return;
  }

  res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' });
  res.end('not found\n');
});
try { server.timeout = 30000; } catch (_) {}
try { server.headersTimeout = 15000; } catch (_) {}
try { server.requestTimeout = 30000; } catch (_) {}
try { if (server.keepAliveTimeout !== undefined) server.keepAliveTimeout = 5000; } catch (_) {}

// Defesa em profundidade: todo socket TCP aceito (HTTP keep-alive e upgrade)
// ganha um noop `error` para que um ECONNRESET do cliente nunca derrube o
// processo como unhandled. O handler `error` especifico do WS (em
// handleUpgrade) continua existindo e roda junto com este noop.
server.on('connection', (sock) => { try { sock.on('error', () => {}); } catch (_) {} });

server.on('upgrade', handleUpgrade);
server.on('clientError', (err, socket) => {
  // clientError inclui header malformado etc. Responde 400 sem detalhes.
  try { socket.on('error', () => {}); } catch (_) {}
  try { socket.end('HTTP/1.1 400 Bad Request\r\nConnection: close\r\nContent-Length: 0\r\n\r\n'); } catch (_) { try { socket.destroy(); } catch (_) {} }
});
server.listen(LISTEN_PORT, LISTEN_HOST, () => {
  logInfo('proxy_start', {
    pid: process.pid,
    listen: LISTEN_HOST + ':' + LISTEN_PORT,
    target: TARGET_HOST_NORM + ':' + TARGET_PORT,
    maxConnections: MAX_CONNECTIONS,
    maxPerIp: MAX_PER_IP,
    maxMsg: MAX_MESSAGE_BYTES,
    heartbeatMs: HEARTBEAT_MS,
    idleMs: IDLE_TIMEOUT_MS,
    origins: ALLOWED_ORIGINS.allowAll ? '*' : String(ALLOWED_ORIGINS.list.length),
    node: process.version
  });
});
server.on('error', (e) => {
  if (e && e.code === 'EADDRINUSE') {
    logError('listen_error', { code: 'EADDRINUSE', port: LISTEN_PORT, msg: 'porta ocupada; encerre o processo anterior da ponte' });
  } else {
    logError('listen_error', { port: LISTEN_PORT, msg: String(e && e.message ? e.message : e).slice(0, 200) });
  }
  process.exit(1);
});

// ------------------------------------------------------------- shutdown
let shutdownStarted = false;
function gracefulShutdown(sig) {
  if (shutdownStarted) return;
  shutdownStarted = true;
  shuttingDown = true;
  logInfo('shutdown_start', { signal: sig, active: activeConns.size });

  // Para de aceitar novas conexoes HTTP/WS.
  try { server.close(() => {}); } catch (_) {}

  const conns = Array.from(activeConns);
  if (conns.length === 0) {
    logInfo('shutdown_done', { signal: sig });
    process.exit(0);
    return;
  }
  // Avisa os clientes e encerra as pontas TCP.
  for (const c of conns) {
    try { sendClose(c, 1001, 'server shutdown'); } catch (_) {}
    try { if (c.tcpSocket && !c.tcpSocket.destroyed) c.tcpSocket.end(); } catch (_) {}
  }
  const force = setTimeout(() => {
    for (const c of Array.from(activeConns)) {
      try { cleanup(c, 'shutdown_force'); } catch (_) {}
    }
    logWarn('shutdown_force', { signal: sig });
    process.exit(0);
  }, SHUTDOWN_TIMEOUT_MS);
  if (force.unref) force.unref();

  // Se todas fecharem antes do timeout, sai normalmente.
  const watcher = setInterval(() => {
    if (activeConns.size === 0) {
      clearInterval(watcher);
      clearTimeout(force);
      logInfo('shutdown_done', { signal: sig });
      process.exit(0);
    }
  }, 100);
  if (watcher.unref) watcher.unref();
}
for (const sig of ['SIGINT', 'SIGTERM']) {
  process.on(sig, () => gracefulShutdown(sig));
}
