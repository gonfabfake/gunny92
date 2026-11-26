'use strict';
/*
 * voice-signaling.js - Sinalizacao de voz (HTTP HMAC + WebSocket puro).
 *
 * IIS ARR / WSS:
 *   - Node escuta em 127.0.0.1:8787 (VOICE_SIGNAL_PORT). Sem cert local, o Node
 *     expoe apenas ws://127.0.0.1:8787 (loopback). O IIS ARR deve expor
 *     wss://<host>/voice-signaling (TLS terminado no IIS) e encaminhar para
 *     http://127.0.0.1:8787/ (com rewrite para preservar o Upgrade).
 *   - Navegador externo (HTTPS) PRECISA de WSS via ARR; ws:// direto e
 *     bloqueado pelo navegador em pagina HTTPS.
 *   - WSS direto no Node: defina VOICE_SIGNAL_CERT/VOICE_SIGNAL_KEY (caminhos
 *     dos .pem) ou coloque voice-cert.pem/voice-key.pem (ou cert.pem/key.pem)
 *     nesta pasta tools\. Com cert+key validos, o Node sobe https/wss.
 *
 * HTTP (inalterado): POST HMAC com VOICE_SIGNAL_SECRET, timestamp/nonce/
 *   signature, anti-replay e rate-limit por account (via dispatch).
 *   GET/POST /health SEM auth -> 200 {ok:true, service, protocol}.
 * WS (novo, mesmo servidor): upgrade manual RFC 6455 sem deps (estilo
 *   socket-proxy.js). Mensagens JSON texto {type, ...} ou {type, payload}
 *   mapeadas para dispatch(): join/leave/peers/send/poll/private/*.
 *   Sessao (60s, SESSION_TTL) e o bearer temporario; nunca expoe o secret.
 *   Resposta WS: {ok:true,...} ou {ok:false, error}. Nunca loga secret,
 *   signature, nonce completo, message ou SDP/ICE.
 */
const http = require('http');
const https = require('https');
const crypto = require('crypto');
const fs = require('fs');
const path = require('path');

const secret = process.env.VOICE_SIGNAL_SECRET;
if (!secret || Buffer.byteLength(secret, 'utf8') < 32) {
  throw new Error('VOICE_SIGNAL_SECRET must contain at least 32 UTF-8 bytes');
}
const port = process.env.VOICE_SIGNAL_PORT === undefined ? 8787 : Number(process.env.VOICE_SIGNAL_PORT);
if (!Number.isInteger(port) || port < 1 || port > 65535) throw new Error('Invalid VOICE_SIGNAL_PORT');

// Direct WebRTC mesh has quadratic bandwidth/cpu cost; keep the initial room small.
const MAX_BODY = 16384, MAX_MESSAGE = 8192, MAX_PARTICIPANTS = 6;
const MAX_CHANNELS = 256, MAX_QUEUE = 64, MAX_NONCES = 100000;
const CLOCK_SKEW = 30000, AUTH_TTL = 120000, SESSION_TTL = 60000;
const INVITE_TTL = 120000, MAX_INVITES = 1024, MAX_ACCOUNT_INVITES = 10, MAX_RATES = 10000;
// WS: limite de mensagem completa e frames (contrato da tarefa: 16 KB).
const WS_MAX_MESSAGE = 16384, WS_MAX_BUFFER = WS_MAX_MESSAGE * 2 + 65536;
const WS_MAX_CONNECTIONS = 200, WS_MAX_PER_IP = 50;
const WS_HEARTBEAT_MS = 25000, WS_IDLE_TIMEOUT_MS = 120000;
const WS_RATE_LIMIT = 300, WS_RATE_WINDOW_MS = 60000;
const PRIVATE_PREFIX = 'private:';
const channels = new Map();
const invites = new Map();
const nonces = new Map();
const rates = new Map();
const idPattern = /^[A-Za-z0-9_.:@-]{1,128}$/;
const sessionPattern = /^[a-f0-9]{64}$/;

function cleanup(now) {
  for (const [token, invite] of invites) if (invite.expires <= now) invites.delete(token);
  for (const [nonce, expires] of nonces) if (expires <= now) nonces.delete(nonce);
  for (const [account, rate] of rates) if (rate.until <= now) rates.delete(account);
  for (const [id, channel] of channels) {
    if (channel.expires <= now) { channels.delete(id); continue; }
    for (const [account, expiry] of channel.allowed) if (expiry <= now) channel.allowed.delete(account);
    for (const [token, peer] of channel.peers) {
      if (peer.expires <= now || !channel.allowed.has(peer.account)) {
        channel.peers.delete(token);
        channel.allowed.delete(peer.account);
      }
    }
  }
}

function fail(status, error) { throw { status, error }; }
function validId(value) { return typeof value === 'string' && idPattern.test(value); }
function requireChannel(body, now) {
  if (!validId(body.channel)) fail(400, 'invalid_channel');
  const channel = channels.get(body.channel);
  if (!channel || channel.expires <= now) fail(403, 'channel_not_authorized');
  return channel;
}
function requirePeer(channel, body, now) {
  if (!validId(body.account) || typeof body.session !== 'string' || !sessionPattern.test(body.session)) fail(400, 'invalid_peer');
  const peer = channel.peers.get(body.session);
  if (!peer || peer.account !== body.account || !channel.allowed.has(body.account)) fail(403, 'peer_not_authorized');
  peer.expires = now + SESSION_TTL;
  if (channel.private) {
    channel.allowed.set(peer.account, now + AUTH_TTL);
    channel.expires = now + AUTH_TTL;
  }
  return peer;
}

function dispatch(path, body, now) {
  if (!body || typeof body !== 'object' || Array.isArray(body)) fail(400, 'invalid_body');
  if (path === '/health') return { ok: true };
  if (path !== '/authorize' && validId(body.account)) {
    let rate = rates.get(body.account);
    if (!rate || rate.until <= now) {
      if (!rate && rates.size >= MAX_RATES) fail(503, 'rate_capacity');
      rate = { count: 0, until: now + 60000 }; rates.set(body.account, rate);
    }
    if (++rate.count > 300) fail(429, 'rate_limit');
  }
  if (path.startsWith('/private/')) {
    // account must always be supplied by the authenticated PHP bridge, never the browser.
    if (!validId(body.account)) fail(400, 'invalid_account');
    if (path === '/private/invite') {
      const official = requireChannel(body, now);
      if (official.private || body.channel.startsWith(PRIVATE_PREFIX)) fail(403, 'official_channel_required');
      requirePeer(official, body, now);
      if (!validId(body.to) || body.to === body.account) fail(400, 'invalid_recipient');
      if (!Array.from(official.peers.values()).some(peer => peer.account === body.to)) fail(404, 'peer_not_found');
      if (invites.size >= MAX_INVITES) fail(503, 'invite_limit');
      let outgoing = 0, incoming = 0;
      for (const invite of invites.values()) {
        if (invite.from === body.account) outgoing++;
        if (invite.to === body.to) incoming++;
        if (invite.from === body.account && invite.to === body.to) fail(409, 'invite_exists');
      }
      if (outgoing >= MAX_ACCOUNT_INVITES || incoming >= MAX_ACCOUNT_INVITES) fail(429, 'invite_limit');
      const token = crypto.randomBytes(32).toString('hex');
      invites.set(token, { from: body.account, to: body.to, official: body.channel, expires: now + INVITE_TTL });
      return { ok: true, token, expiresInMs: INVITE_TTL };
    }
    if (path === '/private/invites') {
      const official = requireChannel(body, now);
      if (official.private || body.channel.startsWith(PRIVATE_PREFIX)) fail(403, 'official_channel_required');
      requirePeer(official, body, now);
      return { ok: true, invites: Array.from(invites, ([token, invite]) => ({ token, ...invite }))
        .filter(invite => invite.official === body.channel && (invite.to === body.account || invite.from === body.account))
        .map(invite => ({ token: invite.token, from: invite.from, to: invite.to, status: invite.accepted ? 'accepted' : 'pending', ...(invite.accepted ? { channel: invite.channel } : {}), expiresInMs: invite.expires - now })) };
    }
    if (path === '/private/accept' || path === '/private/decline') {
      if (typeof body.token !== 'string' || !sessionPattern.test(body.token)) fail(400, 'invalid_invite');
      const invite = invites.get(body.token);
      if (!invite || invite.to !== body.account) fail(403, 'invite_not_authorized');
      if (invite.accepted) fail(409, 'invite_already_accepted');
      const official = requireChannel(body, now);
      if (official.private || body.channel !== invite.official) fail(403, 'official_channel_required');
      requirePeer(official, body, now);
      if (!Array.from(official.peers.values()).some(peer => peer.account === invite.from)) fail(409, 'inviter_not_present');
      if (path === '/private/decline') { invites.delete(body.token); return { ok: true }; }
      if (channels.size >= MAX_CHANNELS) fail(503, 'channel_limit');
      let id;
      do { id = PRIVATE_PREFIX + crypto.randomBytes(32).toString('hex'); } while (channels.has(id));
      channels.set(id, { private: true, allowed: new Map([[invite.from, now + AUTH_TTL], [invite.to, now + AUTH_TTL]]), peers: new Map(), expires: now + AUTH_TTL });
      // Keep the accepted result briefly so the inviter can discover the channel.
      invite.channel = id;
      invite.expires = now + INVITE_TTL;
      invite.accepted = true;
      return { ok: true, channel: id, expiresInMs: AUTH_TTL };
    }
    if (path === '/private/status') {
      if (typeof body.token !== 'string' || !sessionPattern.test(body.token)) fail(400, 'invalid_invite');
      const invite = invites.get(body.token);
      if (!invite || (invite.from !== body.account && invite.to !== body.account)) fail(403, 'invite_not_authorized');
      return { ok: true, status: invite.accepted ? 'accepted' : 'pending', ...(invite.accepted ? { channel: invite.channel } : {}), expiresInMs: invite.expires - now };
    }
    fail(404, 'not_found');
  }
  if (path === '/authorize') {
    if (!validId(body.channel) || !Array.isArray(body.accounts) || body.accounts.length > MAX_PARTICIPANTS ||
        body.channel.startsWith(PRIVATE_PREFIX) || body.accounts.some(account => !validId(account)) || new Set(body.accounts).size !== body.accounts.length) fail(400, 'invalid_authorization');
    let channel = channels.get(body.channel);
    if (!channel) {
      if (channels.size >= MAX_CHANNELS) fail(503, 'channel_limit');
      channel = { allowed: new Map(), peers: new Map(), expires: 0 };
      channels.set(body.channel, channel);
    }
    channel.allowed = new Map(body.accounts.map(account => [account, now + AUTH_TTL]));
    channel.expires = now + AUTH_TTL;
    for (const [token, peer] of channel.peers) if (!channel.allowed.has(peer.account)) channel.peers.delete(token);
    return { ok: true, expiresInMs: AUTH_TTL };
  }
  // Only the authenticated PHP bridge can grant its currently authenticated user.
  if (path === '/grant') {
    if (!validId(body.channel) || body.channel.startsWith(PRIVATE_PREFIX) || !validId(body.account)) fail(400, 'invalid_authorization');
    let channel = channels.get(body.channel);
    if (!channel) {
      if (channels.size >= MAX_CHANNELS) fail(503, 'channel_limit');
      channel = { allowed: new Map(), peers: new Map(), expires: 0 };
      channels.set(body.channel, channel);
    }
    if (!channel.allowed.has(body.account) && channel.allowed.size >= MAX_PARTICIPANTS) fail(409, 'participant_limit');
    channel.allowed.set(body.account, now + AUTH_TTL);
    channel.expires = now + AUTH_TTL;
    return { ok: true };
  }
  const channel = requireChannel(body, now);
  if (path === '/join') {
    if (!validId(body.account)) fail(400, 'invalid_account');
    if (!channel.allowed.has(body.account)) fail(403, 'account_not_authorized');
    if (channel.private) { channel.allowed.set(body.account, now + AUTH_TTL); channel.expires = now + AUTH_TTL; }
    // A rejoin invalidates the previous session and its pending messages.
    for (const [token, peer] of channel.peers) if (peer.account === body.account) channel.peers.delete(token);
    if (channel.peers.size >= MAX_PARTICIPANTS) fail(409, 'participant_limit');
    const session = crypto.randomBytes(32).toString('hex');
    channel.peers.set(session, { account: body.account, expires: now + SESSION_TTL, queue: [] });
    return { ok: true, session, expiresInMs: SESSION_TTL };
  }
  if (!['/leave', '/peers', '/send', '/poll'].includes(path)) fail(404, 'not_found');
  const peer = requirePeer(channel, body, now);
  if (path === '/leave') { channel.peers.delete(body.session); channel.allowed.delete(peer.account); return { ok: true }; }
  if (path === '/peers') return { ok: true, peers: Array.from(channel.peers.values(), p => p.account).filter(account => account !== peer.account) };
  if (path === '/poll') return { ok: true, messages: peer.queue.splice(0) };
  if (!validId(body.to) || body.to === peer.account || !Object.hasOwn(body, 'message')) fail(400, 'invalid_message');
  const message = JSON.stringify(body.message);
  if (message === undefined || Buffer.byteLength(message, 'utf8') > MAX_MESSAGE) fail(413, 'message_too_large');
  const target = Array.from(channel.peers.values()).find(p => p.account === body.to);
  if (!target || !channel.allowed.has(body.to)) fail(404, 'peer_not_found');
  if (target.queue.length >= MAX_QUEUE) fail(429, 'queue_full');
  target.queue.push({ from: peer.account, message: body.message });
  return { ok: true };
}

function respond(res, status, data) {
  const output = JSON.stringify(data);
  res.writeHead(status, { 'Content-Type': 'application/json; charset=utf-8', 'Cache-Control': 'no-store', 'X-Content-Type-Options': 'nosniff' });
  res.end(output);
}
function healthData() {
  return { ok: true, service: 'voice-signaling', protocol: 'http+ws' };
}
function logEvent(event, fields) {
  // Nunca loga secret, signature detalhada, nonce completo, message ou SDP/ICE.
  const rec = { ts: new Date().toISOString(), event };
  if (fields) {
    for (const k of Object.keys(fields)) {
      if (!['ts', 'event', 'secret', 'signature', 'nonce', 'message', 'payload', 'description', 'candidate'].includes(k)) rec[k] = fields[k];
    }
  }
  try { console.log(JSON.stringify(rec)); } catch { try { console.log(rec.ts + ' ' + event); } catch {} }
}
function httpHandler(req, res) {
  let pathname;
  try { pathname = new URL(req.url || '/', 'http://localhost').pathname || '/'; } catch { pathname = '/'; }
  // Health sem auth (GET e POST) para INICIAR-VOZ.ps1 e voice-api.php.
  if (pathname === '/health' && (req.method === 'GET' || req.method === 'POST')) {
    if (req.method === 'POST') { req.resume(); }
    respond(res, 200, healthData());
    return;
  }
  if (req.method !== 'POST') { respond(res, 405, { error: 'method_not_allowed' }); req.resume(); return; }
  if (!['/authorize', '/grant', '/join', '/leave', '/peers', '/send', '/poll', '/private/invite', '/private/invites', '/private/accept', '/private/decline', '/private/status'].includes(pathname)) { respond(res, 404, { error: 'not_found' }); req.resume(); return; }
  let size = 0, tooLarge = false;
  const chunks = [];
  req.on('data', chunk => {
    size += chunk.length;
    if (size > MAX_BODY) { tooLarge = true; chunks.length = 0; }
    else if (!tooLarge) chunks.push(chunk);
  });
  req.on('end', () => {
    if (tooLarge) { respond(res, 413, { error: 'body_too_large' }); return; }
    const now = Date.now();
    cleanup(now);
    const timestamp = req.headers['x-voice-timestamp'];
    const nonce = req.headers['x-voice-nonce'];
    const signature = req.headers['x-voice-signature'];
    if (typeof timestamp !== 'string' || !/^\d{13}$/.test(timestamp) || Math.abs(now - Number(timestamp)) > CLOCK_SKEW ||
        typeof nonce !== 'string' || !/^[a-f0-9]{32}$/.test(nonce) ||
        typeof signature !== 'string' || !/^[a-f0-9]{64}$/.test(signature)) {
      respond(res, 401, { error: 'invalid_auth' }); return;
    }
    const raw = Buffer.concat(chunks);
    const hash = crypto.createHash('sha256').update(raw).digest('hex');
    const canonical = `${timestamp}\n${nonce}\n${req.method}\n${req.url}\n${hash}`;
    const expected = crypto.createHmac('sha256', secret).update(canonical, 'utf8').digest();
    if (!crypto.timingSafeEqual(expected, Buffer.from(signature, 'hex'))) { respond(res, 401, { error: 'invalid_auth' }); return; }
    if (nonces.has(nonce)) { respond(res, 409, { error: 'replay' }); return; }
    if (nonces.size >= MAX_NONCES) { respond(res, 503, { error: 'nonce_limit' }); return; }
    // A future-dated request remains replayable until timestamp + CLOCK_SKEW.
    nonces.set(nonce, Number(timestamp) + CLOCK_SKEW + 1);
    let body;
    try { body = JSON.parse(raw.toString('utf8')); } catch { respond(res, 400, { error: 'invalid_json' }); return; }
    try { respond(res, 200, dispatch(pathname, body, now)); }
    catch (err) { respond(res, err && err.status || 500, { error: err && err.error || 'internal_error' }); }
  });
  req.on('error', () => { if (!res.headersSent) respond(res, 400, { error: 'request_error' }); });
}

// ---------------- WebSocket puro (RFC 6455, zero deps, estilo socket-proxy) ----------------
const WS_GUID = '258EAFA5-E914-47DA-95CA-C5AB0DC85B11';
const wsConns = new Set();
const wsPerIp = new Map();
let wsSeq = 0;
let shuttingDown = false;

function buildFrame(opcode, payload) {
  const len = payload.length;
  let header;
  if (len < 126) { header = Buffer.alloc(2); header[1] = len; }
  else if (len < 65536) { header = Buffer.alloc(4); header[1] = 126; header.writeUInt16BE(len, 2); }
  else { header = Buffer.alloc(10); header[1] = 127; header.writeUInt32BE(0, 2); header.writeUInt32BE(len, 6); }
  header[0] = 0x80 | opcode;
  return Buffer.concat([header, payload]);
}
function buildClosePayload(code, reason) {
  const rb = Buffer.from(String(reason || '').slice(0, 123), 'utf8');
  const payload = Buffer.alloc(2 + rb.length);
  payload.writeUInt16BE(code, 0);
  rb.copy(payload, 2);
  return payload;
}
function parseClosePayload(payload) {
  if (!payload || payload.length === 0) return { code: 1005, reason: '' };
  if (payload.length === 1) throw protocolError(1002, 'close invalido');
  const code = payload.readUInt16BE(0);
  let reason = '';
  try { reason = payload.slice(2).toString('utf8'); } catch { reason = ''; }
  return { code, reason };
}
function protocolError(code, msg) {
  const e = new Error(msg || 'protocol error');
  e.closeCode = code || 1002;
  e.isProtocol = true;
  return e;
}
function wsWrite(conn, frame) {
  const s = conn.socket;
  if (!s || s.destroyed || !s.writable || conn.closed) return false;
  try { return s.write(frame); } catch { return false; }
}
function wsSendJson(conn, obj) {
  let buf;
  try { buf = Buffer.from(JSON.stringify(obj), 'utf8'); } catch { return false; }
  if (buf.length > WS_MAX_MESSAGE) return false;
  return wsWrite(conn, buildFrame(0x1, buf));
}
function sendClose(conn, code, reason) {
  if (conn.closed || conn.closeSent) return;
  const s = conn.socket;
  if (!s || s.destroyed || !s.writable) return;
  try { wsWrite(conn, buildFrame(0x8, buildClosePayload(code, reason || ''))); } catch {}
  conn.closeSent = true;
  try { if (!s.destroyed) s.end(); } catch {}
  const t = setTimeout(() => cleanupWs(conn, 'close_sent'), 1000);
  if (t.unref) t.unref();
}
function cleanupWs(conn, reason) {
  if (conn.closed) return;
  conn.closed = true;
  wsConns.delete(conn);
  const cur = wsPerIp.get(conn.ip) || 0;
  if (cur <= 1) wsPerIp.delete(conn.ip); else wsPerIp.set(conn.ip, cur - 1);
  if (conn.hbTimer) { clearInterval(conn.hbTimer); conn.hbTimer = null; }
  try { if (conn.socket) conn.socket.removeAllListeners(); } catch {}
  try { if (conn.socket && !conn.socket.destroyed) conn.socket.destroy(); } catch {}
  logEvent('ws_close', { conn: conn.id, ip: conn.ip, reason: reason || 'unknown' });
}
function heartbeatWs(conn) {
  if (conn.closed) return;
  const now = Date.now();
  if (now - conn.lastActivity > WS_IDLE_TIMEOUT_MS) { sendClose(conn, 1001, 'idle timeout'); return; }
  if (conn.awaitingPong) { sendClose(conn, 1001, 'heartbeat timeout'); return; }
  conn.awaitingPong = true;
  if (!wsWrite(conn, buildFrame(0x9, Buffer.alloc(0)))) { /* escrita falhou; fecha no proximo ciclo */ }
}

// Mapeia type (flat {type,...} ou {type,payload}) para dispatch(path).
const WS_TYPE_MAP = {
  join: '/join',
  'room.join': '/join',
  leave: '/leave',
  'room.leave': '/leave',
  peers: '/peers',
  'room.peers': '/peers',
  send: '/send',
  'signal.send': '/send',
  poll: '/poll',
  'signal.poll': '/poll',
  'signal.recv': '/poll',
  health: '/health',
  'private/invite': '/private/invite',
  'invite.send': '/private/invite',
  'private/invites': '/private/invites',
  'private/accept': '/private/accept',
  'invite.accept': '/private/accept',
  'private/decline': '/private/decline',
  'invite.decline': '/private/decline',
  'private/status': '/private/status'
};
function handleWsText(conn, text) {
  const now = Date.now();
  cleanup(now);
  let msg;
  try { msg = JSON.parse(text); } catch { wsSendJson(conn, { ok: false, error: 'invalid_json' }); return; }
  if (!msg || typeof msg !== 'object' || Array.isArray(msg)) { wsSendJson(conn, { ok: false, error: 'invalid_body' }); return; }
  const type = typeof msg.type === 'string' ? msg.type.slice(0, 64) : '';
  if (!type) { wsSendJson(conn, { ok: false, error: 'invalid_type' }); return; }
  // Rate-limit por socket: 300 msg/min (dispatch tambem limita por account).
  if (conn.rateUntil <= now) { conn.rateCount = 0; conn.rateUntil = now + WS_RATE_WINDOW_MS; }
  if (++conn.rateCount > WS_RATE_LIMIT) {
    logEvent('ws_rate_limit', { conn: conn.id, ip: conn.ip });
    wsSendJson(conn, { ok: false, error: 'rate_limit' });
    return;
  }
  if (type === 'ping') {
    const t = msg.payload && typeof msg.payload === 'object' ? msg.payload.t : (msg.t !== undefined ? msg.t : now);
    wsSendJson(conn, { ok: true, type: 'pong', payload: { t } });
    return;
  }
  if (type === 'pong') { wsSendJson(conn, { ok: true, type: 'pong', payload: {} }); return; }
  if (type === 'auth.ticket') {
    // Sem emissor de ticket no PHP atual; nao autentica aqui. Cliente deve
    // obter session via HTTP (join) e enviar account/session por mensagem.
    wsSendJson(conn, { ok: false, type: 'error', payload: { error: 'ticket_not_supported' }, error: 'ticket_not_supported' });
    logEvent('ws_auth_unsupported', { conn: conn.id, ip: conn.ip });
    return;
  }
  if (type === 'call.start' || type === 'call.end') { wsSendJson(conn, { ok: true, type, payload: {} }); return; }
  const path = WS_TYPE_MAP[type];
  if (!path) { wsSendJson(conn, { ok: false, error: 'unknown_type' }); return; }
  // Normaliza entrada: flat e payload; room->channel (default oficial).
  const payload = msg.payload && typeof msg.payload === 'object' && !Array.isArray(msg.payload) ? msg.payload : {};
  const body = Object.assign({}, payload);
  for (const k of ['channel', 'account', 'session', 'to', 'message', 'token', 'room']) {
    if (msg[k] !== undefined && body[k] === undefined) body[k] = msg[k];
  }
  if (body.channel === undefined && body.room !== undefined) body.channel = body.room;
  if (body.channel === undefined && conn.channel) body.channel = conn.channel;
  if (body.channel === undefined) body.channel = 'oficial';
  if (body.account === undefined && conn.account) body.account = conn.account;
  if (body.session === undefined && conn.session) body.session = conn.session;
  // invite.send pode trazer toNick/nick em vez de to (PHP resolve nick->account).
  if ((type === 'invite.send' || type === 'private/invite') && body.to === undefined && (body.toNick !== undefined || body.nick !== undefined)) {
    wsSendJson(conn, { ok: false, error: 'invalid_recipient' });
    return;
  }
  try {
    const result = dispatch(path, body, now);
    // Lembrar binding para proximas mensagens sem account/session.
    if (path === '/join' && result && result.session) {
      conn.channel = body.channel; conn.account = body.account; conn.session = result.session;
    }
    if (path === '/leave') { conn.session = null; }
    // Compat: espelha peers para room.peers esperado pelo voice-chat.js.
    const extra = {};
    if (path === '/peers' && result && result.peers) {
      extra.type = 'room.peers';
      extra.payload = { peers: result.peers.map(account => ({ account, nick: 'Jogador' })) };
    }
    logEvent('ws_' + type.replace(/[^A-Za-z0-9_/]/g, '_').slice(0, 32), { conn: conn.id, ip: conn.ip, channel: String(body.channel || '').slice(0, 128) });
    wsSendJson(conn, Object.assign({}, result, extra));
  } catch (err) {
    const error = (err && err.error) || 'internal_error';
    logEvent('ws_error', { conn: conn.id, ip: conn.ip, error: String(error).slice(0, 64) });
    wsSendJson(conn, { ok: false, error: String(error).slice(0, 128) });
  }
}
function handleWsFrame(conn, fin, opcode, payload) {
  if (conn.closed) return;
  if (opcode === 0 || opcode === 1 || opcode === 2) {
    if (opcode !== 0) {
      if (conn.fragmentOpcode !== 0) throw protocolError(1002, 'nova mensagem durante fragmentacao');
      conn.fragmentOpcode = opcode;
      conn.fragments = [];
      conn.fragmentSize = 0;
    } else if (conn.fragmentOpcode === 0) throw protocolError(1002, 'continuacao sem inicio');
    conn.fragmentSize += payload.length;
    if (conn.fragmentSize > WS_MAX_MESSAGE) throw protocolError(1009, 'mensagem muito grande');
    conn.fragments.push(payload);
    if (!fin) return;
    const full = conn.fragments.length === 1 ? conn.fragments[0] : Buffer.concat(conn.fragments);
    const origOpcode = conn.fragmentOpcode;
    conn.fragments = [];
    conn.fragmentOpcode = 0;
    conn.fragmentSize = 0;
    conn.lastActivity = Date.now();
    if (origOpcode === 2) { wsSendJson(conn, { ok: false, error: 'binary_not_supported' }); return; }
    if (full.length > WS_MAX_MESSAGE) throw protocolError(1009, 'mensagem muito grande');
    handleWsText(conn, full.toString('utf8'));
    return;
  }
  if (opcode === 8) {
    let parsed;
    try { parsed = parseClosePayload(payload); } catch { sendClose(conn, 1002, 'close invalido'); return; }
    conn.closeReceived = true;
    conn.lastActivity = Date.now();
    let echoCode = parsed.code;
    if (echoCode === 1005 || echoCode === 1006) echoCode = 1000;
    if (!conn.closeSent) { try { wsWrite(conn, buildFrame(0x8, buildClosePayload(echoCode, parsed.reason))); } catch {} conn.closeSent = true; }
    try { conn.socket.end(); } catch {}
    const t = setTimeout(() => cleanupWs(conn, 'ws_close'), 300);
    if (t.unref) t.unref();
    return;
  }
  if (opcode === 9) { conn.lastActivity = Date.now(); wsWrite(conn, buildFrame(0xa, payload)); return; }
  if (opcode === 10) { conn.awaitingPong = false; conn.lastActivity = Date.now(); return; }
}
function parseWsBuffer(conn) {
  for (;;) {
    if (conn.buf.length < 2) return;
    if (conn.buf.length > WS_MAX_BUFFER) throw protocolError(1009, 'buffer exceedido');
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
    if (rsv1 || rsv2 || rsv3) throw protocolError(1002, 'rsv setado');
    if (!((opcode >= 0 && opcode <= 2) || opcode === 8 || opcode === 9 || opcode === 10)) throw protocolError(1002, 'opcode invalido');
    const isControl = opcode >= 8;
    if (isControl && !fin) throw protocolError(1002, 'controle fragmentado');
    if (!masked) throw protocolError(1002, 'frame sem mascara');
    if (len === 126) {
      if (conn.buf.length < offset + 2) return;
      len = conn.buf.readUInt16BE(offset);
      offset += 2;
      if (isControl && len > 125) throw protocolError(1002, 'controle >125');
    } else if (len === 127) {
      if (conn.buf.length < offset + 8) return;
      const high = conn.buf.readUInt32BE(offset);
      const low = conn.buf.readUInt32BE(offset + 4);
      if (high !== 0) throw protocolError(1009, 'payload muito grande');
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
    if (len > WS_MAX_MESSAGE) throw protocolError(1009, 'mensagem muito grande');
    if (conn.buf.length < offset + len) return;
    const payload = Buffer.from(conn.buf.slice(offset, offset + len));
    if (mask) for (let i = 0; i < payload.length; i++) payload[i] ^= mask[i & 3];
    conn.buf = conn.buf.slice(offset + len);
    handleWsFrame(conn, fin, opcode, payload);
    if (conn.closeReceived) return;
  }
}
function normalizeIp(ip) {
  let s = String(ip || '').trim().toLowerCase();
  if (s.startsWith('::ffff:')) s = s.slice(7);
  return s;
}
function handleUpgrade(req, socket, head) {
  const ip = normalizeIp((req.socket && req.socket.remoteAddress) || 'desconhecido');
  let urlObj = null;
  let pathname = '/';
  try { urlObj = new URL(req.url, 'http://localhost'); pathname = urlObj.pathname || '/'; } catch { urlObj = null; pathname = '/'; }
  function deny(statusLine, event) {
    logEvent(event || 'ws_upgrade_rejected', { ip, path: pathname.slice(0, 64) });
    try { if (!socket.destroyed && socket.writable) socket.end(statusLine + '\r\nConnection: close\r\nContent-Length: 0\r\n\r\n'); else if (!socket.destroyed) socket.destroy(); } catch { try { socket.destroy(); } catch {} }
    const t = setTimeout(() => { try { socket.destroy(); } catch {} }, 1000);
    if (t.unref) t.unref();
  }
  if (shuttingDown) return deny('HTTP/1.1 503 Service Unavailable', 'ws_upgrade_rejected_shutdown');
  if (req.method !== 'GET') return deny('HTTP/1.1 405 Method Not Allowed', 'ws_upgrade_rejected_method');
  const upgrade = String(req.headers['upgrade'] || '').toLowerCase();
  const connection = String(req.headers['connection'] || '').toLowerCase();
  if (upgrade.indexOf('websocket') === -1 || connection.indexOf('upgrade') === -1) return deny('HTTP/1.1 400 Bad Request', 'ws_upgrade_rejected_headers');
  if (String(req.headers['sec-websocket-version'] || '13').trim() !== '13') return deny('HTTP/1.1 426 Upgrade Required', 'ws_upgrade_rejected_version');
  const key = req.headers['sec-websocket-key'];
  if (!key || typeof key !== 'string' || key.trim().length < 8) return deny('HTTP/1.1 400 Bad Request', 'ws_upgrade_rejected_key');
  if (wsConns.size >= WS_MAX_CONNECTIONS) return deny('HTTP/1.1 503 Service Unavailable', 'ws_upgrade_rejected_global_limit');
  const perIp = wsPerIp.get(ip) || 0;
  if (perIp >= WS_MAX_PER_IP) return deny('HTTP/1.1 503 Service Unavailable', 'ws_upgrade_rejected_perip_limit');
  // Defaults opcionais via query (?session=&account=&channel=), nunca logados.
  let hsSession = null, hsAccount = null, hsChannel = null;
  if (urlObj) {
    const qSession = urlObj.searchParams.get('session');
    const qAccount = urlObj.searchParams.get('account');
    const qChannel = urlObj.searchParams.get('channel');
    if (qSession && sessionPattern.test(qSession)) hsSession = qSession;
    if (qAccount && validId(qAccount)) hsAccount = qAccount;
    if (qChannel && validId(qChannel)) hsChannel = qChannel;
  }
  const accept = crypto.createHash('sha1').update(key.trim() + WS_GUID).digest('base64');
  const subProto = String(req.headers['sec-websocket-protocol'] || '').split(',').map(s => s.trim()).filter(Boolean)[0];
  let head101 = 'HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: ' + accept + '\r\n';
  if (subProto && /^[A-Za-z0-9_.:-]{1,64}$/.test(subProto)) head101 += 'Sec-WebSocket-Protocol: ' + subProto + '\r\n';
  head101 += '\r\n';
  try { socket.write(head101); } catch { try { socket.destroy(); } catch {} return; }
  try { socket.setNoDelay(true); } catch {}
  const id = ++wsSeq;
  wsPerIp.set(ip, perIp + 1);
  const conn = {
    id, ip, socket, buf: Buffer.alloc(0), fragments: [], fragmentOpcode: 0, fragmentSize: 0,
    closeSent: false, closeReceived: false, closed: false, awaitingPong: false,
    lastActivity: Date.now(), rateCount: 0, rateUntil: Date.now() + WS_RATE_WINDOW_MS,
    channel: hsChannel, account: hsAccount, session: hsSession, hbTimer: null
  };
  wsConns.add(conn);
  logEvent('ws_upgrade', { conn: id, ip, path: pathname.slice(0, 64), hasSession: !!hsSession });
  conn.hbTimer = setInterval(() => heartbeatWs(conn), WS_HEARTBEAT_MS);
  if (conn.hbTimer.unref) conn.hbTimer.unref();
  socket.on('error', () => cleanupWs(conn, 'ws_error'));
  socket.on('close', () => cleanupWs(conn, 'ws_close'));
  socket.on('data', chunk => {
    if (conn.closed) return;
    conn.lastActivity = Date.now();
    try {
      conn.buf = conn.buf.length ? Buffer.concat([conn.buf, chunk]) : chunk;
      if (conn.buf.length > WS_MAX_BUFFER) throw protocolError(1009, 'buffer exceedido');
      parseWsBuffer(conn);
    } catch (e) {
      const code = e && e.isProtocol ? e.closeCode : 1002;
      logEvent('ws_protocol_error', { conn: id, ip, code });
      sendClose(conn, code, 'frame');
      const t = setTimeout(() => cleanupWs(conn, 'protocol_error'), 500);
      if (t.unref) t.unref();
    }
  });
  if (head && head.length) {
    try {
      conn.buf = conn.buf.length ? Buffer.concat([conn.buf, head]) : head;
      parseWsBuffer(conn);
    } catch (e) {
      sendClose(conn, e && e.isProtocol ? e.closeCode : 1002, 'frame');
      const t = setTimeout(() => cleanupWs(conn, 'protocol_error'), 500);
      if (t.unref) t.unref();
    }
  }
}

// ---------------- Servidor (http ou https/wss se cert presente) ----------------
function loadTlsOptions() {
  const candidates = [
    process.env.VOICE_SIGNAL_CERT && process.env.VOICE_SIGNAL_KEY ? [process.env.VOICE_SIGNAL_CERT, process.env.VOICE_SIGNAL_KEY] : null,
    [path.join(__dirname, 'voice-cert.pem'), path.join(__dirname, 'voice-key.pem')],
    [path.join(__dirname, 'cert.pem'), path.join(__dirname, 'key.pem')]
  ].filter(Boolean);
  for (const [certPath, keyPath] of candidates) {
    try {
      if (fs.existsSync(certPath) && fs.existsSync(keyPath)) {
        return { cert: fs.readFileSync(certPath), key: fs.readFileSync(keyPath) };
      }
    } catch { /* proxima tentativa / fallback http */ }
  }
  return null;
}
const tlsOptions = loadTlsOptions();
const server = tlsOptions
  ? https.createServer({ maxHeaderSize: 16 * 1024, ...tlsOptions }, httpHandler)
  : http.createServer({ maxHeaderSize: 16 * 1024 }, httpHandler);
server.requestTimeout = 10000;
server.headersTimeout = 10000;
server.maxHeadersCount = 32;
server.on('upgrade', handleUpgrade);
server.on('clientError', (err, socket) => {
  try { socket.end('HTTP/1.1 400 Bad Request\r\nConnection: close\r\nContent-Length: 0\r\n\r\n'); } catch { try { socket.destroy(); } catch {} }
});
const timer = setInterval(() => cleanup(Date.now()), 15000);
timer.unref();
server.listen(port, '127.0.0.1', () => {
  const scheme = tlsOptions ? 'https' : 'http';
  logEvent('voice_signaling_listening', { listen: '127.0.0.1:' + port, scheme, protocol: 'http+ws', node: process.version });
  if (!tlsOptions) {
    console.log('sem cert, usando ws local; IIS ARR deve expor wss (wss://<host>/voice-signaling -> http://127.0.0.1:' + port + '/)');
  }
});
server.on('error', (e) => {
  logEvent('listen_error', { code: (e && e.code) || 'unknown', port });
  process.exit(1);
});
function gracefulShutdown(sig) {
  if (shuttingDown) return;
  shuttingDown = true;
  logEvent('shutdown_start', { signal: sig, active: wsConns.size });
  try { server.close(() => {}); } catch {}
  for (const c of Array.from(wsConns)) { try { sendClose(c, 1001, 'server shutdown'); } catch {} }
  const t = setTimeout(() => { for (const c of Array.from(wsConns)) cleanupWs(c, 'shutdown_force'); process.exit(0); }, 5000);
  if (t.unref) t.unref();
}
for (const sig of ['SIGINT', 'SIGTERM']) process.on(sig, () => gracefulShutdown(sig));
