using Game.Base.Packets;
using Game.Server.GameObjects;
using Game.Server.Packets;
using Game.Server.Managers;
using SqlDataProvider.Data;
using System;

namespace Game.Server.Consortia.Handle
{
    public sealed class GuildTimedBuffHandler : IConsortiaCommandHadler
    {
        // Contrato mínimo documentado: action byte (0=consulta, 1=ativação), tier byte (1..9 na ativação).
        // Falhas usam GM_NOTICE; a resposta binária de estado deve seguir o protocolo do cliente.
        public static void LoadForLogin(GamePlayer player)
        {
            if (player == null || player.PlayerCharacter == null || player.PlayerCharacter.ConsortiaID <= 0)
                return;
            try
            {
                GuildTimedBuffState state = new GuildTimedBuffRepository().Read(
                    player.PlayerCharacter.ID, player.PlayerCharacter.ConsortiaID);
                player.SetGuildTimedBuff(state != null && state.IsActive ? state.Tier : 0,
                    state != null && state.IsActive ? state.ExpiresAt : DateTime.MinValue);
            }
            catch (Exception ex)
            {
                // Sem leitura confiável, nenhum bônus é concedido e o login continua.
                Console.WriteLine("Guild timed buff login load failed: " + ex.Message);
                player.SetGuildTimedBuff(0, DateTime.MinValue);
            }
        }

        [global::Consortia(32)]
        public int CommandHandler(GamePlayer player, GSPacketIn packet)
        {
            if (player == null || packet == null || packet.DataLeft < 2 || player.PlayerCharacter == null)
            {
                if (player != null)
                    player.Out.SendMessage(eMessageType.GM_NOTICE, "Pacote de buff da guild incompleto.");
                return 1;
            }

            int action = packet.ReadByte();
            int tier = packet.ReadByte();

            if (action == 0)
            {
                if (player.PlayerCharacter.ConsortiaID <= 0)
                {
                    player.Out.SendMessage(eMessageType.GM_NOTICE,
                        "Jogador nǜo pertence a uma guild.");
                    return 1;
                }
                GuildTimedBuffState current;
                try
                {
                    current = new GuildTimedBuffRepository().Read(
                        player.PlayerCharacter.ID, player.PlayerCharacter.ConsortiaID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Guild timed buff state query failed: " + ex.Message);
                    player.Out.SendMessage(eMessageType.GM_NOTICE,
                        "Não foi possível consultar o buff da guild.");
                    return 1;
                }
                ApplyStateToOnlineMembers(player.PlayerCharacter.ConsortiaID, current, 0, false, 0, player);
                return 1;
            }

            if (action != 1 || tier < 1 || tier > 9 || player.PlayerCharacter == null ||
                player.PlayerCharacter.ConsortiaID <= 0)
            {
                player.Out.SendMessage(eMessageType.GM_NOTICE,
                    "Comando de buff da guild inválido ou não autorizado.");
                return 1;
            }

            GuildTimedBuffState state;
            string error;
            bool activated = new GuildTimedBuffRepository().TryActivate(
                player.PlayerCharacter.ID, player.PlayerCharacter.ConsortiaID, tier,
                DateTime.UtcNow, out state, out error);
            if (!activated)
            {
                player.Out.SendMessage(eMessageType.GM_NOTICE,
                    String.IsNullOrEmpty(error) ? "Ativação do buff da guild recusada." : error);
                return 1;
            }

            // O repositório só retorna sucesso depois do commit transacional.
            ApplyStateToOnlineMembers(player.PlayerCharacter.ConsortiaID, state, 1, true, player.PlayerCharacter.ID, player);
            player.Out.SendMessage(eMessageType.GM_NOTICE,
                "Buff da guild ativado até " + state.ExpiresAt.ToString("u") + ".");
            return 1;
        }
        private static void ApplyStateToOnlineMembers(int guildId, GuildTimedBuffState state, byte action, bool relay, int payerId = 0, GamePlayer payer = null)
        {
            if (relay && state != null)
            {
                ConsortiaInfo consortia = ConsortiaMgr.FindConsortiaInfo(guildId);
                if (consortia != null)
                    consortia.Riches = state.GuildRiches;
                if (payer != null)
                    payer.ReconcileGoldAfterAtomicDebit(state.Gold);
            }

            int tier = state != null && state.IsActive ? state.Tier : 0;
            DateTime expiresAt = state != null && state.IsActive ? state.ExpiresAt : DateTime.MinValue;
            GSPacketIn clientPacket = new GSPacketIn(129);
            clientPacket.WriteByte(32);
            clientPacket.WriteByte(action);
            clientPacket.WriteByte((byte)tier);
            clientPacket.WriteDateTime(expiresAt);
            clientPacket.WriteBoolean(state != null && state.IsActive);
            clientPacket.WriteInt(state == null ? 0 : state.GuildLevel);
            clientPacket.WriteInt(state == null ? 0 : state.RichesOffer);
            bool requesterSent = false;
            foreach (GamePlayer member in WorldMgr.GetAllPlayers())
            {
                if (member == null || member.PlayerCharacter == null || member.PlayerCharacter.ConsortiaID != guildId) continue;
                member.SetGuildTimedBuff(tier, expiresAt);
                member.Out.SendTCP(clientPacket);
                if (Object.ReferenceEquals(member, payer)) requesterSent = true;
            }
            // Consultas s?o sempre respondidas ao solicitante, inclusive se o snapshot
            // de jogadores online mudar enquanto o WorldMgr enumera as sess?es.
            if (payer != null && !requesterSent)
            {
                payer.SetGuildTimedBuff(tier, expiresAt);
                payer.Out.SendTCP(clientPacket);
            }

            if (relay)
            {
                GSPacketIn relayPacket = new GSPacketIn(129);
                relayPacket.WriteByte(32);
                relayPacket.WriteInt(guildId);
                relayPacket.WriteByte(action);
                relayPacket.WriteByte((byte)tier);
                relayPacket.WriteDateTime(expiresAt);
                relayPacket.WriteBoolean(state != null && state.IsActive);
                relayPacket.WriteInt(state == null ? 0 : state.GuildLevel);
                relayPacket.WriteInt(state == null ? 0 : state.RichesOffer);
                relayPacket.WriteInt(payerId);
                relayPacket.WriteInt(state == null ? -1 : state.Gold);
                relayPacket.WriteInt(state == null ? -1 : state.GuildRiches);
                GameServer.Instance.LoginServer.SendPacket(relayPacket);
            }
        }
    }
}
