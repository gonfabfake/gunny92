using System;
using System.Collections.Generic;
using Game.Logic;
using Game.Logic.PvEBot;
using Game.Server.GameObjects;
using Game.Server.Games;
using Game.Server.Rooms;
using SqlDataProvider.Data;

namespace Game.Server.Managers
{
    public static class ReplayTestRunner
    {
        public static void Run()
        {
            try
            {
                Console.WriteLine("[REPLAYTEST] Iniciando partida de teste (PVE) com bots para replay...");

                var allBots = new List<IGamePlayer>();
                string[] names = { "[BOT] TesteA", "[BOT] TesteB", "[BOT] TesteC" };
                eBotRole[] roles = { eBotRole.Attacker, eBotRole.Supporter, eBotRole.Defender };

                int idCounter = -600000;
                foreach (var name in names)
                {
                    int id = idCounter--;
                    PlayerInfo info = MakeInfo(id, name);
                    var bot = new PvEBotPlayer(id, info, null, roles[0]);
                    try { bot.SetBotAttributes(info); } catch { }
                    try { if (bot.MainWeapon == null) bot.Equip(7001, 0, 0); } catch { }
                    try { WorldMgr.AddPlayer(id, bot); } catch { }
                    allBots.Add(bot);
                    Console.WriteLine($"[REPLAYTEST] Bot criado: {name} (ID={id})");
                }

                BaseGame game = null;
                var pves = PveInfoMgr.GetPveInfo();
                Console.WriteLine($"[REPLAYTEST] {pves.Length} instancias PVE disponiveis.");
                int tried = 0;
                foreach (var pve in pves)
                {
                    if (game != null) break;
                    if (tried >= 8) break;
                    tried++;
                    Console.WriteLine($"[REPLAYTEST] Tentando instancia ID={pve.ID} Name={pve.Name}");
                    game = GameMgr.StartPVEGame(0, allBots, pve.ID, eRoomType.Dungeon, eGameType.Free, 3, eHardLevel.Easy, 0, 0);
                }
                if (game == null)
                {
                    Console.WriteLine("[REPLAYTEST] Falha ao criar a partida PVE (nenhuma instancia disponivel).");
                    return;
                }
                if (game is PVEGame pg) pg.Prepare();
                Console.WriteLine("[REPLAYTEST] Partida iniciada. Bots jogarao automaticamente; replay sera gravado ao fim.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[REPLAYTEST] Erro: " + ex);
            }
        }

        private static PlayerInfo MakeInfo(int id, string name)
        {
            return new PlayerInfo
            {
                ID = id,
                NickName = name,
                Sex = (id % 2 == 0),
                Grade = 20,
                Attack = 5000,
                Defence = 3000,
                Agility = 2000,
                Luck = 1000,
                hp = 5000,
                FightPower = 100000,
                UserName = "bot_test_" + id,
                IsFirst = 0,
                IsBanChat = true,
                Texp = new TexpInfo(),
                VIPLevel = 0,
                typeVIP = 0
            };
        }
    }
}
