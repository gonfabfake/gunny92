using System;
using System.Collections.Generic;
using System.Linq;
using Game.Base.Packets;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;
using log4net;
using System.Reflection;

namespace Game.Logic.Cmd
{
    /// <summary>
    /// Processa pacotes BOT_COMMAND (opcode 143) durante a batalha.
    /// Este handler é chamado quando um bot precisa executar sua ação no turno.
    /// </summary>
    [GameCommand((int)eTankCmdType.BOT_COMMAND, "Processa ações de bots durante batalha PVE")]
    public class BotCommand : ICommandHandler
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
        {
            try
            {
                // Verificar se é um bot
                if (player == null || player.PlayerDetail == null)
                    return;

                // O bot deve ser processado apenas em PVE
                if (!(game is PVEGame))
                {
                    log.Warn($"[BOT COMMAND] Comando de bot ignorado - não é PVE (game type: {game?.GetType().Name})");
                    return;
                }

                int botId = packet.Parameter1;
                int actionType = packet.ReadByte();
                int targetId = packet.ReadInt();
                int angle = packet.ReadInt();
                int force = packet.ReadInt();

                if (log.IsDebugEnabled)
                {
                    log.Debug($"[BOT COMMAND] Bot {botId} action={actionType} target={targetId} angle={angle} force={force}");
                }

                // Validar que o player é o dono do bot (ou é um bot)
                // Nota: Em batalha, o bot já é processado pelo servidor, não pelo cliente.
                // Este handler pode ser usado para sincronização ou comandos especiais.
                switch (actionType)
                {
                    case 0: // Ação normal de turno - IA decide
                        HandleBotTurnAction(game, player);
                        break;

                    case 1: // Comando de reset/sair
                        HandleBotExit(game, player);
                        break;

                    default:
                        log.Warn($"[BOT COMMAND] Tipo de ação desconhecido: {actionType}");
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error($"[BOT COMMAND] Erro ao processar comando de bot: {ex.Message}");
            }
        }

        /// <summary>Processa a ação de turno do bot - delega para o BotBrain</summary>
        private void HandleBotTurnAction(BaseGame game, Player player)
        {
            if (game == null || player == null) return;

            // Procurar o PvEBotPlayer associado
            var botPlayer = FindBotPlayerInGame(game, player);
            if (botPlayer != null)
            {
                botPlayer.OnBotTurn();
            }
            else
            {
                log.Warn($"[BOT COMMAND] Bot player não encontrado para player ID {player.Id}");
                // Fallback: finalizar turno para não travar
                if (player.IsAttacking)
                    player.StopAttacking();
            }
        }

        /// <summary>Gerencia saída do bot da batalha</summary>
        private void HandleBotExit(BaseGame game, Player player)
        {
            try
            {
                if (player != null && player.IsLiving)
                {
                    player.Die();
                }

                if (player.IsAttacking)
                {
                    player.StopAttacking();
                }

                log.Info($"[BOT COMMAND] Bot {player.Id} finalizado e removido da batalha.");
            }
            catch (Exception ex)
            {
                log.Error($"[BOT COMMAND] Erro ao remover bot da batalha: {ex.Message}");
            }
        }

        /// <summary>
        /// Tenta encontrar o IBotPlayer associado ao Player (Game.Logic) na batalha.
        /// Usa o PlayerDetail que implementa IGamePlayer.
        /// </summary>
        private IBotPlayer FindBotPlayerInGame(BaseGame game, Player player)
        {
            if (player?.PlayerDetail == null) return null;

            // O PlayerDetail pode ser um IBotPlayer se o bot foi criado corretamente
            return player.PlayerDetail as IBotPlayer;
        }
    }
}
