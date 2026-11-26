using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Game.Logic;
using Game.Logic.PvEBot;
using Game.Server.GameObjects;
using Game.Server.Rooms;
using log4net;
using SqlDataProvider.Data;

namespace Game.Server.Managers
{
    /// <summary>
    /// Gerenciador central dos bots PVE.
    /// Responsável por criar, adicionar, remover e gerenciar bots nas salas.
    /// </summary>
    public class PvEBotManager
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static readonly object _lock = new object();
        private static PvEBotManager _instance;
        private static int _nextBotId = -1000;

        // Dicionário: RoomId -> Lista de bots na sala
        private readonly Dictionary<int, List<PvEBotPlayer>> _roomBots = new Dictionary<int, List<PvEBotPlayer>>();

        // Dicionário: BotId -> BotPlayer
        private readonly Dictionary<int, PvEBotPlayer> _allBots = new Dictionary<int, PvEBotPlayer>();

        // Dicionário: PlayerId (dono) -> Lista de bots que ele chamou
        private readonly Dictionary<int, List<PvEBotPlayer>> _ownerBots = new Dictionary<int, List<PvEBotPlayer>>();

        // ---- Autoplay (usando BotConfig como tracker compartilhado) ----

        private PvEBotManager() { }

        public static PvEBotManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new PvEBotManager();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>Gera um ID único para bot (sempre negativo para não conflitar)</summary>
        private static int GenerateBotId()
        {
            int id;
            lock (_lock)
            {
                id = _nextBotId;
                _nextBotId--;
                if (_nextBotId < -9999)
                    _nextBotId = -1000;
            }
            return id;
        }

        /// <summary>
        /// Cria bots para uma sala baseado no jogador dono.
        /// Retorna a quantidade de bots criados.
        /// </summary>
        public int CreateBotsForRoom(GamePlayer owner, int count)
        {
            if (!BotConfig.Instance.Enabled)
            {
                owner.SendMessage("[BOTS] Sistema de bots está desabilitado.");
                return 0;
            }

            BaseRoom room = owner.CurrentRoom;
            if (room == null)
            {
                owner.SendMessage("[BOTS] Você precisa estar em uma sala.");
                return 0;
            }

            // Verificar se é PVE
            if (room.RoomType != eRoomType.Dungeon &&
                room.RoomType != eRoomType.Boss &&
                room.RoomType != eRoomType.FightLab &&
                room.RoomType != eRoomType.Labyrinth &&
                room.RoomType != eRoomType.Academy)
            {
                owner.SendMessage("[BOTS] Este comando só pode ser utilizado em instâncias PVE.");
                return 0;
            }

            // Verificar se é líder
            if (BotConfig.Instance.AllowOnlyRoomLeader && room.Host != owner)
            {
                owner.SendMessage("[BOTS] Apenas o líder da sala pode adicionar ou remover bots.");
                return 0;
            }

            // Verificar se já está jogando
            if (!BotConfig.Instance.AllowDuringBattle && room.IsPlaying)
            {
                owner.SendMessage("[BOTS] Não é possível adicionar bots durante a batalha.");
                return 0;
            }

            // Calcular vagas disponíveis (usa 10 slots máximos em vez de PlacesCount que é 2 para PVE)
            int maxSlots = Math.Max(room.PlacesCount, 10);
            int availableSlots = maxSlots - room.PlayerCount;
            int actualCount = Math.Min(count, availableSlots);
            actualCount = Math.Min(actualCount, BotConfig.Instance.MaximumBotsPerRoom);

            if (actualCount <= 0)
            {
                owner.SendMessage("[BOTS] A sala não possui vagas disponíveis.");
                return 0;
            }

            // Verificar se já tem bots do mesmo dono
            List<PvEBotPlayer> existingBots;
            lock (_lock)
            {
                _ownerBots.TryGetValue(owner.PlayerCharacter.ID, out existingBots);
            }

            if (existingBots != null && existingBots.Count > 0)
            {
                int totalExisting = existingBots.Count;
                int maxTotal = BotConfig.Instance.MaximumBotsPerRoom;
                int canAdd = maxTotal - totalExisting;
                if (canAdd <= 0)
                {
                    owner.SendMessage($"[BOTS] Limite máximo de {maxTotal} bots por sala já foi atingido.");
                    return 0;
                }
                actualCount = Math.Min(actualCount, canAdd);
            }

            if (actualCount < count && actualCount > 0 && count < 50)
            {
                owner.SendMessage($"[BOTS] Não foi possível adicionar {count} bots. Apenas {actualCount} vagas estão disponíveis.");
            }

            // Criar os bots
            string[] botNames = { "[BOT] Guardião", "[BOT] Curandeiro", "[BOT] Atirador", "[BOT] Protetor" };
            Game.Logic.PvEBot.eBotRole[] roles = {
                Game.Logic.PvEBot.eBotRole.Defender,
                Game.Logic.PvEBot.eBotRole.Supporter,
                Game.Logic.PvEBot.eBotRole.Attacker,
                Game.Logic.PvEBot.eBotRole.Defender
            };

            List<PvEBotPlayer> createdBots = new List<PvEBotPlayer>();

            for (int i = 0; i < actualCount; i++)
            {
                int botId = GenerateBotId();
                string botName = (i < botNames.Length) ? botNames[i] : $"[BOT] Auxiliar {i + 1}";
                var role = (i < roles.Length) ? roles[i] : Game.Logic.PvEBot.eBotRole.Attacker;

                // Criar PlayerInfo para o bot baseado no dono
                PlayerInfo ownerInfo = owner.PlayerCharacter;
                PlayerInfo botInfo = CreateBotPlayerInfo(botId, botName, ownerInfo);

                PvEBotPlayer botPlayer = new PvEBotPlayer(botId, botInfo, owner, role);
                botPlayer.SetBotAttributes(ownerInfo);

                // Nunca deixar um bot sem arma entrar na sala: Player.Reset() acessa
                // MainWeapon.TemplateID sem checagem de nulo assim que a batalha começa,
                // e isso derruba o loop de atualização da sala inteira (NullReferenceException).
                if (botPlayer.MainWeapon == null)
                {
                    log.Error($"[BOT SYSTEM] Bot {botName} (ID={botId}) ficou sem arma equipada e foi descartado para não travar a sala {room.RoomId}. Verifique os templates de item do servidor (ex: 11001).");
                    Console.WriteLine($"[BOT] DESCARTADO! {botName} sem arma equipada (evitando travamento da sala).");
                    continue;
                }

                // Registrar o bot no WorldMgr para que o sistema o reconheça como jogador online
                try { WorldMgr.AddPlayer(botId, botPlayer); }
                catch (Exception ex) { log.Warn($"[BOT SYSTEM] Falha ao registrar bot {botName} no WorldMgr: {ex.Message}"); }

                Console.WriteLine($"[BOT] Tentando adicionar {botName} (ID={botId}) à sala {room.RoomId}...");
                Console.WriteLine($"[BOT] Host da sala: {room.Host?.PlayerCharacter?.NickName} | IsPlaying: {room.IsPlaying} | PlayerCount: {room.PlayerCount} | PlacesCount: {room.PlacesCount}");

                if (room.AddBotToRoom(botPlayer))
                {
                    createdBots.Add(botPlayer);
                    Console.WriteLine($"[BOT] SUCESSO! {botName} adicionado à sala.");
                    log.Info($"[BOT SYSTEM] Bot {botName} (ID={botId}) criado e adicionado à sala {room.RoomId}.");

                    // Notificar WaitingRoom sobre mudança na sala
                    try { RoomMgr.WaitingRoom.SendUpdateCurrentRoom(room); } catch { }
                }
                else
                {
                    Console.WriteLine($"[BOT] FALHA! {botName} NÃO foi adicionado à sala.");
                    log.Warn($"[BOT SYSTEM] Falha ao adicionar bot {botName} à sala {room.RoomId}.");
                }
            }

            // Registrar bots
            if (createdBots.Count > 0)
            {
                lock (_lock)
                {
                    int roomId = room.RoomId;
                    if (!_roomBots.ContainsKey(roomId))
                        _roomBots[roomId] = new List<PvEBotPlayer>();
                    _roomBots[roomId].AddRange(createdBots);

                    int ownerId = owner.PlayerCharacter.ID;
                    if (!_ownerBots.ContainsKey(ownerId))
                        _ownerBots[ownerId] = new List<PvEBotPlayer>();
                    _ownerBots[ownerId].AddRange(createdBots);

                    foreach (var bot in createdBots)
                    {
                        _allBots[bot.PlayerCharacter.ID] = bot;
                    }
                }

                // Marcar bots como prontos automaticamente.
                // O byte de estado da sala usa 1=pronto e 2=anfitrião (client:
                // room/view/roomView/BaseRoomView.as chama sendPlayerState(1) no botão "pronto";
                // RoomInfo.as faz isHost = state==2). Estava usando 2 aqui, então cada bot aparecia
                // com a etiqueta de "chủ phòng"/anfitrião na sala em vez do ícone de pronto.
                try
                {
                    foreach (var bot in createdBots)
                    {
                        if (bot.CurrentRoom != null)
                        {
                            RoomMgr.UpdatePlayerState(bot, 1);
                        }
                    }
                    log.Info($"[BOTS] {createdBots.Count} bots marcados como prontos automaticamente.");
                }
                catch (Exception ex)
                {
                    log.Error($"[BOTS] Erro ao marcar bots como prontos: {ex.Message}");
                }

                owner.SendMessage($"[BOTS] {createdBots.Count} bots foram adicionados à sala e marcados como prontos.");
            }

            return createdBots.Count;
        }

        /// <summary>Cria PlayerInfo para o bot baseado nas informações do dono</summary>
        private PlayerInfo CreateBotPlayerInfo(int botId, string botName, PlayerInfo ownerInfo)
        {
            double attrMult = BotConfig.Instance.BotAttributeMultiplier;
            double healthMult = BotConfig.Instance.BotHealthMultiplier;

            PlayerInfo info = new PlayerInfo
            {
                ID = botId,
                NickName = botName,
                Sex = ownerInfo.Sex,
                Grade = ownerInfo.Grade,
                Attack = (int)(ownerInfo.Attack * attrMult),
                Defence = (int)(ownerInfo.Defence * attrMult),
                Agility = (int)(ownerInfo.Agility * attrMult),
                Luck = (int)(ownerInfo.Luck * attrMult),
                hp = (int)(ownerInfo.hp * healthMult),
                Style = ownerInfo.Style,
                Colors = ownerInfo.Colors,
                Skin = ownerInfo.Skin,
                Hide = ownerInfo.Hide,
                FightPower = ownerInfo.FightPower,
                UserName = $"bot_{botId}",
                IsFirst = 0,
                IsBanChat = true
            };

            return info;
        }

        /// <summary>Remove todos os bots de um jogador dono na sala atual</summary>
        public int RemoveBotsFromOwner(GamePlayer owner)
        {
            BaseRoom room = owner.CurrentRoom;
            if (room == null) return 0;

            List<PvEBotPlayer> botsToRemove = new List<PvEBotPlayer>();
            int ownerId = owner.PlayerCharacter.ID;

            lock (_lock)
            {
                if (_ownerBots.ContainsKey(ownerId))
                {
                    botsToRemove.AddRange(_ownerBots[ownerId]);
                }
            }

            foreach (var bot in botsToRemove)
            {
                Rooms.ExitRoomAction exitAction = new Rooms.ExitRoomAction(room, bot);
                exitAction.Execute();
                RemoveBotFromLists(bot);
            }

            if (botsToRemove.Count > 0)
            {
                owner.SendMessage($"[BOTS] Todos os bots foram removidos da sala.");
                log.Info($"[BOT SYSTEM] {botsToRemove.Count} bots removidos da sala {room.RoomId} pelo jogador {owner.PlayerCharacter.NickName}.");
            }

            return botsToRemove.Count;
        }

        /// <summary>Remove todos os bots de uma sala</summary>
        public void RemoveAllBotsFromRoom(int roomId)
        {
            List<PvEBotPlayer> botsInRoom;
            lock (_lock)
            {
                if (!_roomBots.TryGetValue(roomId, out botsInRoom))
                    return;
            }

            foreach (var bot in botsInRoom.ToList())
            {
                RemoveBotFromLists(bot);
            }
        }

        /// <summary>Remove um bot de todas as listas internas</summary>
        private void RemoveBotFromLists(PvEBotPlayer bot)
        {
            if (bot == null) return;

            lock (_lock)
            {
                int roomId = bot.CurrentRoom?.RoomId ?? 0;
                if (_roomBots.ContainsKey(roomId))
                    _roomBots[roomId].Remove(bot);

                if (_allBots.ContainsKey(bot.PlayerCharacter.ID))
                    _allBots.Remove(bot.PlayerCharacter.ID);

                // Remover de ownerBots
                foreach (var kvp in _ownerBots)
                {
                    kvp.Value.Remove(bot);
                }
            }
        }

        /// <summary>Quando uma sala é fechada, limpar bots e autoplay</summary>
        public void OnRoomClosed(int roomId)
        {
            RemoveAllBotsFromRoom(roomId);
            lock (_lock)
            {
                if (_roomBots.ContainsKey(roomId))
                    _roomBots.Remove(roomId);
            }
            BotConfig.RemoveAutoplayRoom(roomId);
            log.Info($"[BOT SYSTEM] Sala {roomId} fechada. Bots e autoplay removidos.");
        }

        /// <summary>Obtém os bots de um jogador dono (retorna como interface para consistência de acesso)</summary>
        public List<IBotPlayer> GetBotsFromOwner(int ownerPlayerId)
        {
            lock (_lock)
            {
                if (_ownerBots.TryGetValue(ownerPlayerId, out var bots))
                    return new List<IBotPlayer>(bots);
                return new List<IBotPlayer>();
            }
        }

        /// <summary>Obtém status dos bots em formato de string para o comando /bots status</summary>
        public string GetBotStatusString(GamePlayer player)
        {
            BaseRoom room = player.CurrentRoom;
            if (room == null) return "Você não está em uma sala.";

            var bots = GetBotsFromOwner(player.PlayerCharacter.ID);
            int maxSlots = Math.Max(room.PlacesCount, 10);
            int availableSlots = maxSlots - room.PlayerCount;

            string result = $"=== Status dos Bots ===\n";
            result += $"Bots ativos: {bots.Count}\n";
            result += $"Vagas disponíveis: {availableSlots}\n";
            result += $"Limite máximo: {BotConfig.Instance.MaximumBotsPerRoom}\n";
            result += $"Modo: {(BotConfig.Instance.Enabled ? "Ativado" : "Desativado")}\n";

            if (bots.Count > 0)
            {
                result += "\n--- Lista de Bots ---\n";
                foreach (var bot in bots)
                {
                    if (bot is PvEBotPlayer botPlayer)
                    {
                        result += $"[{botPlayer.PlayerCharacter?.NickName}] Nível:{botPlayer.PlayerCharacter?.Grade} ";
                        result += $"Poder:{botPlayer.PlayerCharacter?.FightPower} ";
                        result += $"Papel:{botPlayer.BotRole}\n";
                    }
                }
            }
            else
            {
                result += "\nNenhum bot ativo no momento.\n";
            }

            return result;
        }

        // Usar o ExitRoomAction existente em Game.Server.Rooms

        #region Autoplay

        /// <summary>Ativa ou desativa o autoplay em uma sala</summary>
        public bool ToggleAutoplay(int roomId)
        {
            return BotConfig.ToggleAutoplayRoom(roomId);
        }

        /// <summary>Verifica se o autoplay está ativo em uma sala</summary>
        public bool IsAutoplayEnabled(int roomId)
        {
            return BotConfig.IsAutoplayRoom(roomId);
        }

        #endregion
    }
}
