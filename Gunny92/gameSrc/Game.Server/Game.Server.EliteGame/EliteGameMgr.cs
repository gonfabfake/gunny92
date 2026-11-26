using Bussiness;
using Bussiness.Interface;
using Bussiness.Managers;
using Game.Base.Packets;
using Game.Logic;
using Game.Server.GameObjects;
using Game.Server.Rooms;
using log4net;
using Newtonsoft.Json.Linq;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;

namespace Game.Server.Managers.EliteGame
{
    public class Matchup
    {
        public Matchup()
        {
            Seed16 = new int[2] { 1, 16 };

            SeedL8a = new int[4] { 1, 16, 8, 9 };
            SeedL8b = new int[4] { 4, 13, 5, 12 };

            SeedR8a = new int[4] { 6, 11, 3, 14 };
            SeedR8b = new int[4] { 7, 10, 2, 15 };

            SeedL4 = new int[8] { 1, 16, 8, 9, 4, 13, 5, 12 };
            SeedR4 = new int[8] { 6, 11, 3, 14, 7, 10, 2, 15 };
        }

        public int MatchupID { get; set; }

        public int[] Seed16 { get; set; }

        public int[] SeedL8a { get; set; }
        public int[] SeedL8b { get; set; }
        public int[] SeedR8a { get; set; }
        public int[] SeedR8b { get; set; }

        public int[] SeedL4 { get; set; }
        public int[] SeedR4 { get; set; }
    }

    internal static class DictionaryExtensions
    {
        public static Dictionary<T1, T2> Merge<T1, T2>(this Dictionary<T1, T2> first, Dictionary<T1, T2> second)
        {
            if (first == null) throw new ArgumentNullException("first");
            if (second == null) throw new ArgumentNullException("second");

            var merged = new Dictionary<T1, T2>();
            first.ToList().ForEach(kv => merged[kv.Key] = kv.Value);
            second.ToList().ForEach(kv => merged[kv.Key] = kv.Value);

            return merged;
        }
    }

    public class EliteGameMgr
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static ReaderWriterLock m_lock = new ReaderWriterLock();

        private static Dictionary<string, ServerEventInfo> m_serverEvent;

        public static EliteGameStatusType EliteStatus { get; set; } = EliteGameStatusType.CLOSE;

        public static int EliteGameMode { get; set; } = (int)EliteGameModeType.CLOSE;

        public const int MinEliteGrade = 20;
        public const int MaxEliteGrade = 100;

        public static bool IsEligibleGrade(GamePlayer player)
        {
            return player != null && player.PlayerCharacter != null &&
                player.PlayerCharacter.Grade >= MinEliteGrade &&
                player.PlayerCharacter.Grade <= MaxEliteGrade;
        }

        private static bool IsValidEliteGradeGroup(int grade, int group)
        {
            return (group == 1 && grade >= MinEliteGrade && grade <= 40) ||
                (group == 2 && grade >= 41 && grade <= MaxEliteGrade);
        }

        private static bool IsValidEliteInfo(PlayerEliteGameInfo info, bool allowBots)
        {
            if (info == null || (info.GroupType != 1 && info.GroupType != 2))
                return false;
            return allowBots && info.UserID < 0 || IsValidEliteGradeGroup(info.Grade, info.GroupType);
        }

        public static bool IsChampionPlayerEligible(GamePlayer player)
        {
            if (!IsEligibleGrade(player) || EliteGameMode != (int)EliteGameModeType.CHAMPION_TIME)
                return false;

            int round = GetCurrentChampionRound();
            if (round == 0)
                return false;

            int group = player.EliteGroup();
            if (group == 0)
                return false;
            PlayerEliteGameInfo info = FindEliteRoundByUser(player.PlayerCharacter.ID, group);
            return info != null && info.GroupType == group && info.RoundType == round &&
                info.Status == GetChampionStatusByRound(round);
        }

        public static bool CanCreateEliteRoom(GamePlayer player, eRoomType roomType)
        {
            if (!IsEligibleGrade(player))
                return false;

            if (roomType == eRoomType.EliteGameScore)
                return EliteStatus == EliteGameStatusType.OPEN_SCORE &&
                    EliteGameMode == (int)EliteGameModeType.SCORE_TIME;

            if (roomType == eRoomType.EliteGameChampion)
                return IsChampionPlayerEligible(player);

            return false;
        }

        public static bool CanStartEliteRoom(IEnumerable<GamePlayer> players, eRoomType roomType)
        {
            if (players == null || (roomType != eRoomType.EliteGameScore && roomType != eRoomType.EliteGameChampion))
                return false;

            List<GamePlayer> snapshot = new List<GamePlayer>(players);

            if (snapshot.Count == 0 || snapshot.Any(player => player == null))
                return false;

            // Robôs/NPCs não contam como jogadores reais; eles podem permanecer no snapshot.
            List<GamePlayer> realPlayers = snapshot.FindAll(player =>
                !(player is RobotGamePlayer) && player.PlayerCharacter != null);

            if (roomType == eRoomType.EliteGameChampion && realPlayers.Count < 2)
                return false;

            return realPlayers.Count > 0 && realPlayers.TrueForAll(player => CanCreateEliteRoom(player, roomType));
        }

        private static Dictionary<int, Matchup> m_orderNumbers;

        private static int m_orderKey;

        // Elite config/reward guards (safe/idempotent helpers)
        private static DateTime m_lastConfigReload = DateTime.MinValue;
        private static bool m_testDayOverride = false; // ADMIN TEST: prevents config reload from overriding test day/state
        private static string m_lastEliteAwardsCycleKey = null;
        private static readonly object m_awardsLock = new object();
        private static string m_lastScoreResetKey = null;
        private static string m_lastAppliedEliteScheduleKey = null;
        private const string ElitePanelConfigPath = @"D:\site 2.0\elite_tournament_config.json";

        private static void Branch(int seed, int level, int limit, int round)
        {
            var levelSum = (int)Math.Pow(2, level) + 1;

            if (limit == level + 1)
            {
                m_orderKey++;
                var temp = new Matchup
                {
                    MatchupID = m_orderKey
                };
                temp.Seed16 = new int[2] { seed, levelSum - seed };

                m_orderNumbers.Add(m_orderKey, temp);
                return;
            }
            else if (seed % 2 == 1)
            {
                Branch(seed, level + 1, limit, round);
                Branch(levelSum - seed, level + 1, limit, round);
            }
            else
            {
                Branch(levelSum - seed, level + 1, limit, round);
                Branch(seed, level + 1, limit, round);
            }
        }

        private static void CreateMatchOrder()
        {
            m_orderNumbers = new Dictionary<int, Matchup>();
            m_orderKey = 0;

            var numberTeams = 16;
            var limit = (int)(Math.Log(numberTeams, 2) + 1);

            for (int round = 1; round < limit; round++)
            {
                Branch(1, 1, limit - round + 1, round);
            }
        }

        private static int GetOrderNumber(int rank, int gtype, int round = 2)
        {
            gtype = gtype == 1 ? 3000 : 4000;

            if (rank > 16)
                return 0;

            if (round == 5)
                return gtype + 15;
            foreach (var key in m_orderNumbers.Keys)
            {
                var temp = m_orderNumbers[key];
                switch (key)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 6:
                    case 7:
                    case 8://1/16
                        if (round == 2 && temp.Seed16.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;

                    case 9://1/8
                        if (round == 3 && temp.SeedL8a.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;
                    case 10://1/8
                        if (round == 3 && temp.SeedL8b.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;
                    case 11://1/8
                        if (round == 3&& temp.SeedR8a.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;
                    case 12://1/8
                        if (round == 3 && temp.SeedR8b.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;

                    case 13://1/4
                        if (round == 4 && temp.SeedL4.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;
                    case 14://1/4
                        if (round == 4 && temp.SeedR4.Contains(rank))
                            return gtype + temp.MatchupID;
                        break;
                }
            }
            Console.WriteLine("GetOrderNumber #{0} round:{1} gtype:{2}, fail!", rank, round, gtype);
            return 0;
        }

        private static Dictionary<int, PlayerEliteGameInfo> m_elitePlayersG3 = new Dictionary<int, PlayerEliteGameInfo>();
        private static Dictionary<int, PlayerEliteGameInfo> m_elitePlayersG4 = new Dictionary<int, PlayerEliteGameInfo>();

        private static Dictionary<int, List<EliteGameAwardInfo>> m_eliteGameAwards = new Dictionary<int, List<EliteGameAwardInfo>>();

        public static Dictionary<int, PlayerEliteGameInfo> EliteGameChampionPlayersList(int group)
        {
            if (group != 1 && group != 2)
                return null;
            if (group == 2)
                return m_elitePlayersG4;

            return m_elitePlayersG3;
        }

        private static List<int> EliteGameDayOpening = new List<int>();

        private static readonly string[] RequiredEliteServerEventKeys = new[]
        {
            "EliteStatus", "EliteGameMode", "EliteStartPoint",
            "EliteScoreStartTime", "EliteScoreEndTime",
            "EliteChampion16StartTime", "EliteChampion16EndTime",
            "EliteChampion8StartTime", "EliteChampion8EndTime",
            "EliteChampion4StartTime", "EliteChampion4EndTime",
            "EliteChampion2StartTime", "EliteChampion2EndTime"
        };

        private static bool IsValidEliteServerEvent(Dictionary<string, ServerEventInfo> serverEvent)
        {
            if (serverEvent == null)
                return false;

            foreach (string key in RequiredEliteServerEventKeys)
            {
                ServerEventInfo info;
                if (!serverEvent.TryGetValue(key, out info) || info == null || string.IsNullOrWhiteSpace(info.Value))
                    return false;
            }

            int status;
            int mode;
            int startPoint;
            if (!int.TryParse(serverEvent["EliteStatus"].Value, out status) ||
                !Enum.IsDefined(typeof(EliteGameStatusType), status) ||
                !int.TryParse(serverEvent["EliteGameMode"].Value, out mode) ||
                !Enum.IsDefined(typeof(EliteGameModeType), mode) ||
                !int.TryParse(serverEvent["EliteStartPoint"].Value, out startPoint))
                return false;

            for (int i = 3; i < RequiredEliteServerEventKeys.Length; i++)
            {
                DateTime parsed;
                if (!DateTime.TryParse(serverEvent[RequiredEliteServerEventKeys[i]].Value, out parsed))
                    return false;
            }

            return true;
        }

        public static bool Init()
        {
            // Fail-closed: nenhuma falha de configuração pode preservar/abrir um estado anterior.
            EliteStatus = EliteGameStatusType.CLOSE;
            EliteGameMode = (int)EliteGameModeType.CLOSE;
            m_serverEvent = new Dictionary<string, ServerEventInfo>();
            EliteGameDayOpening = new List<int>();

            m_elitePlayersG3.Clear();
            m_elitePlayersG4.Clear();
            AreaConfigInfo ac = WorldMgr.FindAreaConfig(GameServer.Instance.Configuration.AreaID);
            if (ac == null)
                return false;

            using (PlayerBussiness pb = new PlayerBussiness())
            {
                PlayerEliteGameInfo[] listPlayers = pb.GetAllPlayerEliteGame();

                var areaDatas = listPlayers.Where(s => s.AreaId == ac.AreaID && IsValidEliteInfo(s, false));

                foreach (PlayerEliteGameInfo b in areaDatas)
                {
                    if (b.GroupType == 1 && !m_elitePlayersG3.ContainsKey(b.UserID))
                        m_elitePlayersG3.Add(b.UserID, b);

                    if (b.GroupType == 2 && !m_elitePlayersG4.ContainsKey(b.UserID))
                        m_elitePlayersG4.Add(b.UserID, b);
                }
            }

            Dictionary<string, ServerEventInfo> loadedServerEvent = new Dictionary<string, ServerEventInfo>();
            try
            {
                if (!LoadServerEvent(loadedServerEvent) || !IsValidEliteServerEvent(loadedServerEvent))
                {
                    Console.WriteLine("[ELITE] Server_Event ausente/incompleto; Elite permanece fechado.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] Falha ao carregar Server_Event; Elite permanece fechado: {0}", ex.Message);
                log.Warn("[ELITE] Falha ao carregar Server_Event", ex);
                return false;
            }

            m_serverEvent = loadedServerEvent;

            // Reaplica config do painel após Server_Event carregado (open_time/close_time -> m_serverEvent/DB).
            LoadDaysOpening();

            EliteGameAwardInfo[] tempEliteGameAward = LoadEliteGameAwardDb();
            Dictionary<int, List<EliteGameAwardInfo>> tempEliteGameAwards = LoadEliteGameAwards(tempEliteGameAward);
            if (tempEliteGameAward.Length > 0)
            {
                Interlocked.Exchange(ref m_eliteGameAwards, tempEliteGameAwards);
            }

            //set current process
            EliteStatus = (EliteGameStatusType)int.Parse(m_serverEvent["EliteStatus"].Value);
            EliteGameMode = int.Parse(m_serverEvent["EliteGameMode"].Value);
            CreateMatchOrder();
            // ForceEliteOpenForTesting() removido do init: Elite abre apenas pelo painel/config do dia.
            return true;
        }

        public static EliteGameAwardInfo[] LoadEliteGameAwardDb()
        {
            using (ProduceBussiness pb = new ProduceBussiness())
            {
                EliteGameAwardInfo[] infos = pb.GetAllEliteGameAward();
                return infos;
            }
        }

        public static Dictionary<int, List<EliteGameAwardInfo>> LoadEliteGameAwards(EliteGameAwardInfo[] eliteGameAwards)
        {
            Dictionary<int, List<EliteGameAwardInfo>> infos = new Dictionary<int, List<EliteGameAwardInfo>>();
            foreach (EliteGameAwardInfo info in eliteGameAwards)
            {
                if (!infos.Keys.Contains(info.Result))
                {
                    IEnumerable<EliteGameAwardInfo> temp = eliteGameAwards.Where(s => s.Result == info.Result);
                    infos.Add(info.Result, temp.ToList());
                }
            }
            return infos;
        }

        public static List<EliteGameAwardInfo> FindEliteGameAwards(int id)
        {
            if (m_eliteGameAwards.ContainsKey(id))
            {
                List<EliteGameAwardInfo> items = m_eliteGameAwards[id];
                return items;
            }
            return null;
        }

        public static bool IsBlockWeapon(int templateid)
        {
            bool isBlock = false;

            string[] strList = GameProperties.EliteGameBlockWeapon.Split('|');
            if (strList.Contains(templateid.ToString()))
                isBlock = true;

            return isBlock;
        }

        private static void ResetEliteGameScoreData()
        {
            using (PlayerBussiness pb = new PlayerBussiness())
            {
                bool result = pb.ResetEliteGame(int.Parse(m_serverEvent["EliteStartPoint"].Value));
            }
        }

        private static void LoadDaysOpening()
        {
            try
            {
                if (m_testDayOverride)
                    return;

                List<int> parsedDays = null;
                string source = null;
                bool? enabled = null;

                // 1) Painel admin JSON
                if (File.Exists(ElitePanelConfigPath))
                {
                    try
                    {
                        JObject cfg = JObject.Parse(File.ReadAllText(ElitePanelConfigPath));
                        enabled = cfg["enabled"] == null ? true : cfg["enabled"].Value<bool?>();
                        JToken dayToken = cfg["event_day"];
                        parsedDays = ParseEventDays(dayToken);
                        source = ElitePanelConfigPath;

                        // Aplica open_time/close_time do painel (agenda compacta) somente quando habilitado e horários válidos.
                        // Preserva fallback para Server_Event DB quando o JSON não definir horários; test override não sobrescreve.
                        bool enabledEffective = !enabled.HasValue || enabled.Value;
                        TryApplyElitePanelSchedule(cfg, enabledEffective, DateTime.Now);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("[ELITE] Falha ao ler/parsear config do painel '{0}': {1}", ElitePanelConfigPath, ex.Message);
                        log.Warn("[ELITE] Falha ao ler/parsear elite_tournament_config.json", ex);
                        parsedDays = null;
                    }
                }

                if (source != null && enabled.HasValue && enabled.Value == false)
                {
                    EliteGameDayOpening = new List<int>();
                    Console.WriteLine("[ELITE] Config origem={0} enabled=false; Elite não abre automaticamente. Dias=[] DayOfWeek={1}", source, DateTime.Now.DayOfWeek);
                    return;
                }

                // 2) Fallback GameProperties.EliteGameDayOpening
                if ((parsedDays == null || parsedDays.Count == 0) && source == null)
                {
                    try
                    {
                        string gp = GameProperties.EliteGameDayOpening;
                        if (!string.IsNullOrWhiteSpace(gp))
                        {
                            parsedDays = ParseEventDays(gp);
                            if (parsedDays != null && parsedDays.Count > 0)
                                source = "GameProperties.EliteGameDayOpening";
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("[ELITE] Falha ao ler GameProperties.EliteGameDayOpening: {0}", ex.Message);
                        log.Warn("[ELITE] Falha ao ler GameProperties.EliteGameDayOpening", ex);
                    }
                }

                // 3) Conservador: vazio
                if (parsedDays == null || parsedDays.Count == 0)
                {
                    EliteGameDayOpening = new List<int>();
                    Console.WriteLine("[ELITE] ERRO/sem config: nenhum dia configurado. Elite não abrirá automaticamente. Configure {0} (enabled/event_day) ou GameProperties.EliteGameDayOpening. Dias=[] DayOfWeek={1}", ElitePanelConfigPath, DateTime.Now.DayOfWeek);
                    return;
                }

                EliteGameDayOpening = new List<int>(parsedDays.Distinct().OrderBy(x => x));
                Console.WriteLine("[ELITE] Config carregada. Origem={0} enabled={1} dias=[{2}] DayOfWeek={3}", source ?? "unknown", enabled.HasValue ? enabled.Value.ToString() : "n/a", string.Join(",", EliteGameDayOpening), DateTime.Now.DayOfWeek);
            }
            catch (Exception ex)
            {
                EliteGameDayOpening = new List<int>();
                Console.WriteLine("[ELITE] Erro inesperado em LoadDaysOpening; usando lista vazia (conservador). {0}", ex.Message);
                log.Error("[ELITE] Erro inesperado em LoadDaysOpening", ex);
            }
        }

        private static List<int> ParseEventDays(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return new List<int>();
            if (token.Type == JTokenType.Array)
            {
                List<int> days = new List<int>();
                foreach (JToken item in token)
                    days.AddRange(ParseEventDays(item));
                return days;
            }
            return ParseEventDays(token.ToString());
        }

        private static List<int> ParseEventDays(string value)
        {
            List<int> days = new List<int>();
            if (string.IsNullOrWhiteSpace(value))
                return days;

            string[] parts = value.Split(new[] { ',', ';', '|', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in parts)
            {
                string s = raw.Trim().ToLowerInvariant();
                if (string.IsNullOrEmpty(s))
                    continue;
                int d;
                if (int.TryParse(s, out d) && d >= 0 && d <= 6)
                {
                    days.Add(d);
                    continue;
                }
                // seg/segun/segunda=1, ter/terca/terça=2, qua/quar/quarta=3, qui/quinta=4, sex/sexta=5, sab/sabado/sábado=6, dom/domingo=0
                if (s.StartsWith("dom")) days.Add(0);
                else if (s.StartsWith("seg")) days.Add(1);
                else if (s == "ter" || s.StartsWith("terc") || s.StartsWith("terça") || s.StartsWith("terca")) days.Add(2);
                else if (s.StartsWith("qua")) days.Add(3);
                else if (s.StartsWith("qui")) days.Add(4);
                else if (s.StartsWith("sex")) days.Add(5);
                else if (s.StartsWith("sab") || s.StartsWith("sáb") || s.StartsWith("s\u00e1b")) days.Add(6);
            }
            return days;
        }

        private static bool IsEliteBot(int userId)
        {
            return userId < 0;
        }

        private static bool TryParseEliteTimeOfDay(string value, out TimeSpan timeOfDay)
        {
            timeOfDay = TimeSpan.Zero;
            if (string.IsNullOrWhiteSpace(value))
                return false;
            string s = value.Trim();
            if (TimeSpan.TryParseExact(s, @"hh\:mm", null, out timeOfDay))
                return true;
            if (TimeSpan.TryParseExact(s, @"h\:mm", null, out timeOfDay))
                return true;
            if (TimeSpan.TryParseExact(s, @"hh\:mm\:ss", null, out timeOfDay))
                return true;
            if (TimeSpan.TryParseExact(s, @"h\:mm\:ss", null, out timeOfDay))
                return true;
            DateTime dt;
            if (DateTime.TryParse(s, out dt))
            {
                timeOfDay = dt.TimeOfDay;
                return true;
            }
            return false;
        }

        private static DateTime EliteTimeOnToday(TimeSpan timeOfDay, DateTime now)
        {
            DateTime d = now.Date.Add(timeOfDay);
            return new DateTime(d.Year, d.Month, d.Day, d.Hour, d.Minute, d.Second, 0, now.Kind);
        }

        private static void SetEliteEventIfChanged(string key, DateTime value)
        {
            if (m_serverEvent == null)
                return;
            string formatted = value.ToString("yyyy-MM-dd HH:mm:ss");
            if (m_serverEvent.ContainsKey(key))
            {
                DateTime existing;
                if (DateTime.TryParse(m_serverEvent[key].Value, out existing))
                {
                    DateTime exNorm = new DateTime(existing.Year, existing.Month, existing.Day, existing.Hour, existing.Minute, existing.Second);
                    DateTime vNorm = new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
                    if (exNorm == vNorm)
                        return;
                }
            }
            UpdateServerEvent(key, formatted);
            Console.WriteLine("[ELITE] Agenda aplicada: {0}={1}", key, formatted);
        }

        private static void TryApplyElitePanelSchedule(JObject cfg, bool enabledEffective, DateTime now)
        {
            try
            {
                if (m_testDayOverride)
                    return;
                if (!enabledEffective || cfg == null)
                    return;

                TimeSpan openTs;
                TimeSpan closeTs;
                if (!TryParseEliteTimeOfDay(cfg["open_time"] != null ? cfg["open_time"].ToString() : null, out openTs))
                    return;
                if (!TryParseEliteTimeOfDay(cfg["close_time"] != null ? cfg["close_time"].ToString() : null, out closeTs))
                    return;
                if (closeTs <= openTs)
                {
                    Console.WriteLine("[ELITE] open_time/close_time inválidos no painel (close <= open). Mantendo Server_Event/DB.");
                    return;
                }

                DateTime scoreStart = EliteTimeOnToday(openTs, now);
                DateTime scoreEnd = scoreStart.AddMinutes(1);
                DateTime c16Start = scoreStart.AddMinutes(2);
                DateTime c16End = scoreStart.AddMinutes(5);
                DateTime c8Start = scoreStart.AddMinutes(6);
                DateTime c8End = scoreStart.AddMinutes(9);
                DateTime c4Start = scoreStart.AddMinutes(10);
                DateTime c4End = scoreStart.AddMinutes(13);
                DateTime c2Start = scoreStart.AddMinutes(14);
                DateTime c2End = scoreStart.AddMinutes(17);
                DateTime hardClose = EliteTimeOnToday(closeTs, now);

                // Garante ordem e que caiba na janela curta (último end <= close_time)
                if (c2End > hardClose) c2End = hardClose;
                if (c2Start >= c2End) c2Start = c2End.AddMinutes(-1);
                if (c4End > c2Start) c4End = c2Start.AddSeconds(-1);
                if (c4Start >= c4End) c4Start = c4End.AddMinutes(-1);
                if (c8End > c4Start) c8End = c4Start.AddSeconds(-1);
                if (c8Start >= c8End) c8Start = c8End.AddMinutes(-1);
                if (c16End > c8Start) c16End = c8Start.AddSeconds(-1);
                if (c16Start >= c16End) c16Start = c16End.AddMinutes(-1);
                if (scoreEnd > c16Start) scoreEnd = c16Start.AddSeconds(-1);
                if (scoreEnd <= scoreStart) scoreEnd = scoreStart.AddSeconds(30);

                string scheduleKey = string.Join("|", new[] { scoreStart, scoreEnd, c16Start, c16End, c8Start, c8End, c4Start, c4End, c2Start, c2End }.Select(x => x.ToString("HH:mm:ss")));
                if (m_lastAppliedEliteScheduleKey == scheduleKey)
                    return;

                SetEliteEventIfChanged("EliteScoreStartTime", scoreStart);
                SetEliteEventIfChanged("EliteScoreEndTime", scoreEnd);
                SetEliteEventIfChanged("EliteChampion16StartTime", c16Start);
                SetEliteEventIfChanged("EliteChampion16EndTime", c16End);
                SetEliteEventIfChanged("EliteChampion8StartTime", c8Start);
                SetEliteEventIfChanged("EliteChampion8EndTime", c8End);
                SetEliteEventIfChanged("EliteChampion4StartTime", c4Start);
                SetEliteEventIfChanged("EliteChampion4EndTime", c4End);
                SetEliteEventIfChanged("EliteChampion2StartTime", c2Start);
                SetEliteEventIfChanged("EliteChampion2EndTime", c2End);
                m_lastAppliedEliteScheduleKey = scheduleKey;
                Console.WriteLine("[ELITE] Agenda compacta do painel aplicada (open={0} close={1}). Atualiza Server_Event apenas quando diferente.", openTs, closeTs);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] Falha ao aplicar open_time/close_time do painel: {0}", ex.Message);
                log.Warn("[ELITE] Falha ao aplicar agenda do painel", ex);
            }
        }

        private static void MaybeReloadEliteConfig()
        {
            try
            {
                if (m_testDayOverride)
                {
                    m_lastConfigReload = DateTime.Now;
                    return;
                }

                if ((DateTime.Now - m_lastConfigReload).TotalMinutes < 5)
                    return;
                m_lastConfigReload = DateTime.Now;
                LoadDaysOpening();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] Falha no reload throttled de config: {0}", ex.Message);
                log.Warn("[ELITE] Falha no reload throttled de config", ex);
            }
        }

        private static void ForceEliteOpenForTesting()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMinutes(-5);
            DateTime end = now.Date.AddHours(23).AddMinutes(59);

            EliteStatus = EliteGameStatusType.OPEN_SCORE;
            EliteGameMode = (int)EliteGameModeType.SCORE_TIME;
            m_timeBeforeScoreNotice = 5;
            m_updateRoundElite = false;
            m_sendInviteGameRoom = false;

            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
            UpdateServerEvent("EliteScoreStartTime", start.ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteScoreEndTime", end.ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion16StartTime", now.Date.AddHours(19).AddMinutes(30).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion16EndTime", now.Date.AddHours(19).AddMinutes(45).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion8StartTime", now.Date.AddHours(20).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion8EndTime", now.Date.AddHours(20).AddMinutes(15).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion4StartTime", now.Date.AddHours(20).AddMinutes(25).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion4EndTime", now.Date.AddHours(20).AddMinutes(40).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion2StartTime", now.Date.AddHours(20).AddMinutes(50).ToString("yyyy-MM-dd HH:mm:ss"));
            UpdateServerEvent("EliteChampion2EndTime", now.Date.AddHours(21).AddMinutes(10).ToString("yyyy-MM-dd HH:mm:ss"));

            Console.WriteLine("[ELITE] Torneio Elite forçado ABERTO: Score até 23:59 todos os dias.");
        }

        private static void UpdateServerEvent(string condition, string value)
        {
            if (m_serverEvent != null && m_serverEvent.ContainsKey(condition))
            {
                m_serverEvent[condition].Value = value;
            }

            using (PlayerBussiness pb = new PlayerBussiness())
                pb.UpdateEditable("Server_Event", "Value", value, "Name = '" + condition + "'");
        }

        private static void UpdatePlayerEliteRank(string rank, string Uid)
        {
            using (PlayerBussiness pb = new PlayerBussiness())
                pb.UpdateEditable("Sys_Users_Detail", "EliteRank", rank, "UserID = " + Uid);
        }

        private static bool LoadServerEvent(Dictionary<string, ServerEventInfo> serverEvent)
        {
            using (PlayerBussiness db = new PlayerBussiness())
            {
                ServerEventInfo[] infos = db.GetServerEvent();
                foreach (ServerEventInfo info in infos)
                {
                    if (!serverEvent.ContainsKey(info.Name))
                    {
                        serverEvent.Add(info.Name, info);
                    }
                }
                Console.WriteLine($"serverEvent Count:{serverEvent.Count}");
            }

            return true;
        }

        public static ServerEventInfo ServerEvent(string key)
        {
            if (m_serverEvent.ContainsKey(key))
                return m_serverEvent[key];
            return null;
        }

        public static void EliteGameUpdateScore(PlayerInfo player, int group)
        {
            EliteGameUpdateScore(player, group, -1);
        }

        public static void EliteGameUpdateScore(PlayerInfo player, int group, int winner)
        {
            if (player == null || !IsValidEliteGradeGroup(player.Grade, group))
                return;

            PlayerEliteGameInfo pinfo = new PlayerEliteGameInfo
            {
                UserID = player.ID,
                AreaId = GameServer.Instance.Configuration.AreaID,
                NickName = player.NickName,
                GroupType = group,
                CurrentPoint = player.EliteScore,
                Grade = player.Grade,
                Blood = player.EliteHpEndMatch,
                FightPower = player.FightPower          
            };
            if(winner != -1)
            {
                pinfo.Winer = winner;
            }
            pinfo.TotalMatch = 1;
            AddEliteGamePlayer(pinfo, group);
        }
        private static bool IsBreakTour30To40()
        {
            // Pragmático: permite completar bracket com bots; fecha champion apenas se não houver
            // pelo menos 1 jogador real elegível no fluxo G3 (CurrentPoint>0 ou já qualificado).
            lock (m_elitePlayersG3)
            {
                return m_elitePlayersG3.Values.Count(p => p != null && p.UserID > 0 && (p.CurrentPoint > 0 || p.Status >= 1)) < 1;
            }
        }
        private static void EnsureEliteBots(int group, int minPlayers)
        {
            var dict = group == 1 ? m_elitePlayersG3 : m_elitePlayersG4;
            int missing = minPlayers - dict.Count;
            for (int i = 0; i < missing; i++)
            {
                int botId = -(1000 + i);
                if (!dict.ContainsKey(botId))
                {
                    var bot = new PlayerEliteGameInfo
                    {
                        UserID = botId,
                        GroupType = group,
                        Status = 2,
                        ReadyStatus = true,
                        RoundType = 16,
                        FightPower = 99999,
                        Blood = 100,
                        Grade = 10,
                        CurrentPoint = 0,
                        Winer = 0,
                        TotalMatch = 0,
                        UserMoneyPay = 0
                    };
                    dict.Add(botId, bot);
                }
            }
        }

        private static bool IsBreakTour41Up()
        {
            return m_elitePlayersG4.Count < 8;
        }
        
        #region EliteGameCreateTOP
        private static void CreateTOP16EliteGameRound()
        {
            CreateTop16ForGroup(1, m_elitePlayersG3);
            CreateTop16ForGroup(2, m_elitePlayersG4);
            Save();
        }

        private static void CreateTop16ForGroup(int group, Dictionary<int, PlayerEliteGameInfo> dict)
        {
            if (dict == null)
                return;

            List<PlayerEliteGameInfo> selected = new List<PlayerEliteGameInfo>();
            lock (dict)
            {
                // Remove apenas bots de preenchimento automático anteriores (faixa estável -7000..-7299).
                // Preserva jogadores reais e bots de teste (-9000+), evitando acúmulo entre ciclos.
                var autoFillBotKeys = dict.Keys.Where(id => id <= -7000 && id > -7300).ToList();
                foreach (int k in autoFillBotKeys)
                    dict.Remove(k);

                var reals = dict.Values
                    .Where(p => p != null && p.UserID > 0 && p.GroupType == group &&
                        IsValidEliteGradeGroup(p.Grade, group) && p.CurrentPoint > 0)
                    .OrderByDescending(p => p.CurrentPoint)
                    .Take(16)
                    .ToList();
                selected.AddRange(reals);

                int areaId = GameServer.Instance != null && GameServer.Instance.Configuration != null ? GameServer.Instance.Configuration.AreaID : 0;
                int fillSeed = 1;
                while (selected.Count < 16)
                {
                    int botId = -(7000 + group * 100 + fillSeed);
                    // Evita colisão improvável com entradas existentes
                    while (dict.ContainsKey(botId) || selected.Any(p => p.UserID == botId))
                    {
                        fillSeed++;
                        botId = -(7000 + group * 100 + fillSeed);
                    }
                    var bot = new PlayerEliteGameInfo
                    {
                        UserID = botId,
                        NickName = "[BOT]EliteG" + group + "-" + fillSeed,
                        GroupType = group,
                        AreaId = areaId,
                        Status = 2,
                        RoundType = 16,
                        Winer = 0,
                        ReadyStatus = true,
                        CheckedWon = false,
                        CurrentPoint = 1,
                        TotalMatch = 0,
                        FightPower = 1,
                        Blood = 1,
                        Grade = 1
                    };
                    dict[botId] = bot;
                    selected.Add(bot);
                    fillSeed++;
                }

                int rank = 1;
                foreach (PlayerEliteGameInfo ep in selected)
                {
                    ep.Rank = rank;
                    ep.Status = 2;
                    ep.Winer = 0;
                    ep.RoundType = 16;
                    ep.MatchOrderNumber = GetOrderNumber(rank, group);
                    if (IsEliteBot(ep.UserID))
                    {
                        ep.ReadyStatus = true;
                        ep.CheckedWon = false;
                        ep.FightPower = 1;
                        ep.Blood = 1;
                        ep.Grade = 1;
                        ep.CurrentPoint = Math.Max(1, ep.CurrentPoint);
                        if (string.IsNullOrEmpty(ep.NickName))
                            ep.NickName = "[BOT]EliteG" + group + "-" + rank;
                    }
                    else
                    {
                        ep.ReadyStatus = false;
                        ep.CheckedWon = false;
                    }
                    rank++;
                }

                if (reals.Count < 16)
                {
                    Console.WriteLine("[ELITE] TOP16 grupo={0}: {1} reais + {2} bots de preenchimento.", group, reals.Count, 16 - reals.Count);
                }
            }
        }

        public static void CreateTOP8EliteGameRound()
        {
            CheckRoundWinner(16);

            var gameRound = m_elitePlayersG3.
                Where(a => a.Value.RoundType == 16 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();//

            lock (m_elitePlayersG3)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG3[key];
                    ep.Status = 3;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 8;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);
                }

            gameRound = m_elitePlayersG4.
                Where(a => a.Value.RoundType == 16 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();

            lock (m_elitePlayersG4)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG4[key];
                    ep.Status = 3;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 8;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);
                }

            Save();
        }

        public static void CreateTOP4EliteGameRound()
        {
            CheckRoundWinner(8);

            var gameRound = m_elitePlayersG3.
                Where(a => a.Value.RoundType == 8 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();//

            lock (m_elitePlayersG3)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG3[key];
                    ep.Status = 4;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 4;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);

                }

            gameRound = m_elitePlayersG4.
                Where(a => a.Value.RoundType == 8 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();

            lock (m_elitePlayersG4)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG4[key];
                    ep.Status = 4;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 4;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);

                }

            Save();
        }

        public static void CreateTOP2EliteGameRound()
        {
            CheckRoundWinner(4);

            var gameRound = m_elitePlayersG3.
                Where(a => a.Value.RoundType == 4 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();

            lock (m_elitePlayersG3)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG3[key];
                    ep.Status = 5;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 2;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);

                }

            gameRound = m_elitePlayersG4.
                Where(a => a.Value.RoundType == 4 && a.Value.Winer == 1).
                OrderBy(a => a.Value.MatchOrderNumber).
                Select(a => a.Key).ToList();

            lock (m_elitePlayersG4)
                foreach (var key in gameRound)
                {
                    var ep = m_elitePlayersG4[key];
                    ep.Status = 5;
                    ep.Winer = 0;
                    ep.ReadyStatus = false;
                    ep.RoundType = 2;
                    ep.MatchOrderNumber = GetOrderNumber(ep.Rank, ep.GroupType, ep.Status);
                }

            Save();
        }

        public static void CreateChampionEliteGameRound()
        {
            CheckRoundWinner(2);
            var gameRound = m_elitePlayersG3.Where(a => a.Value.RoundType == 2 && a.Value.Winer == 1).Select(a => a.Value).ToList();

            foreach (PlayerEliteGameInfo ep in gameRound)
            {
                Console.WriteLine("G3 Uid#{2} NickName:{0}, roundType:{1}, become champion this round!", ep.NickName, ep.RoundType, ep.UserID);
            }

            gameRound = m_elitePlayersG4.Where(a => a.Value.RoundType == 2 && a.Value.Winer == 1).Select(a => a.Value).ToList();
            foreach (PlayerEliteGameInfo ep in gameRound)
            {
                Console.WriteLine("G4 Uid#{2} NickName:{0}, roundType:{1}, become champion this round!", ep.NickName, ep.RoundType, ep.UserID);
            }

            Save();
        }

        /// <summary>
        /// test function
        /// </summary>
        public static void TestChampionEliteGame(string value)
        {
            Console.WriteLine($"value = {value}");
            switch (value)
            {
                case "16":
                    ReloadEliteScoreRank();//test func
                    CreateTOP16EliteGameRound();
                    break;
                case "8":
                    CreateTOP8EliteGameRound();
                    break;
                case "4":
                    CreateTOP4EliteGameRound();
                    break;
                case "2":
                    CreateTOP2EliteGameRound();
                    break;
                case "1":
                    CreateChampionEliteGameRound();
                    break;
                case "200":
                    List<PlayerEliteGameInfo> playersList = m_elitePlayersG3.
                                                               Where(a => a.Value.Status >= 1).
                                                               Take(200).Select(a => a.Value).ToList();
                    Console.WriteLine("top 200:{0}", playersList.Count);
                    break;
            }
        }

        public static string ManualStartScore(bool resetData)
        {
            if (resetData)
            {
                ResetEliteGameData();
            }

            EliteStatus = EliteGameStatusType.OPEN_SCORE;
            EliteGameMode = (int)EliteGameModeType.SCORE_TIME;
            m_timeBeforeScoreNotice = 5;
            m_updateRoundElite = false;
            m_sendInviteGameRoom = false;

            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
            WorldMgr.SendSysNotice("Torneio Elite aberto manualmente. Jogadores já podem entrar na fila.");
            int invited = ManualInviteScoreRooms();
            return "Elite Score aberto manualmente" + (resetData ? " com reset" : "") + $". Convite de sala enviado para {invited} jogador(es).";
        }

        public static string ManualStartChampionRound(int round)
        {
            int inviteStatus;
            switch (round)
            {
                case 16:
                    ReloadEliteScoreRank();
                    CreateTOP16EliteGameRound();
                    EliteStatus = EliteGameStatusType.START_16_CHAP;
                    inviteStatus = 2;
                    break;
                case 8:
                    CreateTOP8EliteGameRound();
                    EliteStatus = EliteGameStatusType.START_8_CHAP;
                    inviteStatus = 3;
                    break;
                case 4:
                    CreateTOP4EliteGameRound();
                    EliteStatus = EliteGameStatusType.START_4_CHAP;
                    inviteStatus = 4;
                    break;
                case 2:
                    CreateTOP2EliteGameRound();
                    EliteStatus = EliteGameStatusType.START_2_CHAP;
                    inviteStatus = 5;
                    break;
                default:
                    return "Rodada inválida. Use 16, 8, 4 ou 2.";
            }

            EliteGameMode = (int)EliteGameModeType.CHAMPION_TIME;
            m_timeBeforeScoreNotice = 3;
            m_updateRoundElite = true;
            m_sendInviteGameRoom = true;

            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
            SendEliteInviteGameRoom(inviteStatus);
            WorldMgr.SendSysNotice($"Rodada TOP {round} do Torneio Elite aberta manualmente.");
            return $"Elite Champion TOP {round} aberto manualmente.";
        }

        public static string ManualFinishChampion()
        {
            try
            {
                CreateChampionEliteGameRound();
                DistributeChampionRewards();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] ERRO em ManualFinishChampion ao distribuir prêmios: {0}", ex.Message);
                log.Error("[ELITE] ERRO em ManualFinishChampion ao distribuir prêmios", ex);
            }

            EliteStatus = EliteGameStatusType.CLOSE;
            EliteGameMode = (int)EliteGameModeType.CLOSE;
            m_updateRoundElite = false;
            m_sendInviteGameRoom = false;

            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
            WorldMgr.SendSysNotice("Torneio Elite finalizado manualmente.");
            return "Elite finalizado manualmente.";
        }

        public static string ManualClose()
        {
            EliteStatus = EliteGameStatusType.CLOSE;
            EliteGameMode = (int)EliteGameModeType.CLOSE;
            m_updateRoundElite = false;
            m_sendInviteGameRoom = false;

            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
            WorldMgr.SendSysNotice("Torneio Elite fechado manualmente.");
            return "Elite fechado manualmente.";
        }

        public static string ManualInviteCurrentRound()
        {
            int inviteStatus;
            switch (EliteStatus)
            {
                case EliteGameStatusType.START_16_CHAP:
                    inviteStatus = 2;
                    break;
                case EliteGameStatusType.START_8_CHAP:
                    inviteStatus = 3;
                    break;
                case EliteGameStatusType.START_4_CHAP:
                    inviteStatus = 4;
                    break;
                case EliteGameStatusType.START_2_CHAP:
                    inviteStatus = 5;
                    break;
                default:
                    return "Nenhuma rodada champion aberta para reenviar convite.";
            }

            SendEliteInviteGameRoom(inviteStatus);
            return "Convites Elite reenviados.";
        }

        public static int ManualInviteScoreRooms()
        {
            int count = 0;
            foreach (GamePlayer p in WorldMgr.GetAllPlayers())
            {
                if (IsEligibleGrade(p))
                {
                    p.Out.SendEliteGameStartRoom();
                    count++;
                }
            }

            return count;
        }

        public static string ManualEnsureChampionPlayer(GamePlayer player)
        {
            if (player == null || player.PlayerCharacter == null)
            {
                return "Jogador inválido.";
            }

            int round = GetCurrentChampionRound();
            if (round == 0)
            {
                ManualStartChampionRound(16);
                round = 16;
            }

            if (!IsEligibleGrade(player))
                return "Jogador inelegível para Elite.";
            int group = player.EliteGroup();
            if (group == 0)
                return "Grupo Elite inválido.";
            Dictionary<int, PlayerEliteGameInfo> list = EliteGameChampionPlayersList(group);
            PlayerEliteGameInfo info = null;
            if (list != null && list.ContainsKey(player.PlayerCharacter.ID))
            {
                info = list[player.PlayerCharacter.ID];
            }

            int status = GetChampionStatusByRound(round);
            if (info == null)
            {
                info = new PlayerEliteGameInfo
                {
                    UserID = player.PlayerCharacter.ID,
                    AreaId = GameServer.Instance.Configuration.AreaID,
                    NickName = player.PlayerCharacter.NickName,
                    GroupType = group,
                    CurrentPoint = Math.Max(player.PlayerCharacter.EliteScore, 1),
                    Grade = player.PlayerCharacter.Grade,
                    Blood = player.PlayerCharacter.EliteHpEndMatch,
                    FightPower = player.PlayerCharacter.FightPower,
                    TotalMatch = 1,
                    Rank = 1,
                    Status = status,
                    Winer = 0,
                    ReadyStatus = false,
                    RoundType = round,
                    MatchOrderNumber = GetOrderNumber(1, group, status)
                };
                if (info.MatchOrderNumber == 0)
                {
                    info.MatchOrderNumber = (group == 1 ? 3000 : 4000) + 1;
                }
                AddEliteGamePlayer(info, group);
            }
            else
            {
                info.Status = status;
                info.RoundType = round;
                info.Winer = 0;
                info.ReadyStatus = false;
                if (info.Rank <= 0)
                {
                    info.Rank = 1;
                }
                if (info.MatchOrderNumber == 0)
                {
                    info.MatchOrderNumber = GetOrderNumber(info.Rank, group, status);
                    if (info.MatchOrderNumber == 0)
                    {
                        info.MatchOrderNumber = (group == 1 ? 3000 : 4000) + 1;
                    }
                }
            }

            Save();
            return $"Jogador {player.PlayerCharacter.NickName} liberado para Champion TOP {round}.";
        }

        public static int GetCurrentChampionRound()
        {
            switch (EliteStatus)
            {
                case EliteGameStatusType.START_16_CHAP:
                    return 16;
                case EliteGameStatusType.START_8_CHAP:
                    return 8;
                case EliteGameStatusType.START_4_CHAP:
                    return 4;
                case EliteGameStatusType.START_2_CHAP:
                    return 2;
                default:
                    return 0;
            }
        }

        private static int GetChampionStatusByRound(int round)
        {
            switch (round)
            {
                case 16:
                    return 2;
                case 8:
                    return 3;
                case 4:
                    return 4;
                case 2:
                    return 5;
                default:
                    return 2;
            }
        }

        public static string ManualStatus()
        {
            int scoreRooms = RoomMgr.GetUsingRoom((int)eRoomType.EliteGameScore).Count;
            int championRooms = RoomMgr.GetUsingRoom((int)eRoomType.EliteGameChampion).Count;
            return $"EliteStatus={(int)EliteStatus} ({EliteStatus}), EliteGameMode={EliteGameMode}, ScoreRooms={scoreRooms}, ChampionRooms={championRooms}";
        }

        private static void CheckRoundWinner(int roundType)
        {
            CheckRoundWinnerForGroup(roundType, m_elitePlayersG3, "G3");
            CheckRoundWinnerForGroup(roundType, m_elitePlayersG4, "G4");
        }

        private static void ApplyElitePairResult(PlayerEliteGameInfo winner, PlayerEliteGameInfo loser)
        {
            if (winner == null || loser == null)
                return;
            winner.Winer = 1;
            winner.ReadyStatus = true;
            winner.CheckedWon = true;
            // Não sobrescreve perdedor já resolvido incorretamente; mantém Winer=0/estado de derrota.
            if (loser.Winer != 1)
                loser.Winer = 0;
        }

        private static void CheckRoundWinnerForGroup(int roundType, Dictionary<int, PlayerEliteGameInfo> dict, string groupLabel)
        {
            if (dict == null)
                return;
            var redList = dict.Where(a => a.Value != null && a.Value.RoundType == roundType).Select(a => a.Key).ToList();
            lock (dict)
                foreach (var key in redList)
                {
                    if (!dict.ContainsKey(key))
                        continue;
                    var red = dict[key];
                    if (red == null || red.Winer == 1)
                        continue;

                    PlayerEliteGameInfo matchPlayer = null;
                    foreach (PlayerEliteGameInfo blue in dict.Values)
                    {
                        if (blue == null || red == blue || blue.Winer == 1 || blue.CheckedWon)
                            continue;
                        if (red.MatchOrderNumber != blue.MatchOrderNumber)
                            continue;

                        matchPlayer = blue;
                        bool redBot = IsEliteBot(red.UserID);
                        bool blueBot = IsEliteBot(blue.UserID);

                        // Bot (UserID<0) vs real (UserID>0): real vence com prioridade justa.
                        if (redBot != blueBot)
                        {
                            PlayerEliteGameInfo real = redBot ? blue : red;
                            PlayerEliteGameInfo bot = redBot ? red : blue;
                            ApplyElitePairResult(real, bot);
                            Console.WriteLine("[ELITE] Par bot/real resolvido: {0} real={1} bot={2} round={3}", groupLabel, real.UserID, bot.UserID, roundType);
                            break;
                        }

                        // Bot vs bot: heurística determinística (ambos podem estar ReadyStatus=true).
                        if (redBot && blueBot)
                        {
                            bool redWins = CanWin(red, blue);
                            ApplyElitePairResult(redWins ? red : blue, redWins ? blue : red);
                            Console.WriteLine("[ELITE] Par bot/bot resolvido: {0} winner={1} loser={2} round={3}", groupLabel, redWins ? red.UserID : blue.UserID, redWins ? blue.UserID : red.UserID, roundType);
                            break;
                        }

                        if (red.ReadyStatus && !blue.ReadyStatus)
                        {
                            ApplyElitePairResult(red, blue);
                        }
                        else if (!red.ReadyStatus && blue.ReadyStatus)
                        {
                            ApplyElitePairResult(blue, red);
                        }
                        else if (!red.ReadyStatus && !blue.ReadyStatus)
                        {
                            red.ReadyStatus = CanWin(red, blue);
                            if (red.ReadyStatus)
                            {
                                red.CheckedWon = true;
                                Console.WriteLine("[ELITE] CheckRoundWinner heurístico: {0} red={1} vs blue={2} round={3}", groupLabel, red.UserID, blue.UserID, roundType);
                            }
                        }
                        break;
                    }

                    if (matchPlayer == null && red.ReadyStatus && red.Winer != 1) // adversário ausente/offline sem aceite
                        red.Winer = 1;
                }
        }

        static int GetMinBattle(int RoundType)
        {
            int min = 3;
            switch (RoundType)
            {
                case 16:
                    return min;//offline and have join less 3 war
                case 8:
                    return min + 1;//offline and join round 1/16
                case 4:
                    return min + 2;//offline and join round 1/16 + 1/8
                case 2:
                    return min + 3;//offline and join round 1/16 + 1/8 + 1/4
            }
            return 1;
        }
        /// <summary>
        /// this function use for 2 player offline
        /// </summary>
        /// <param name="red"></param>
        /// <param name="blue"></param>
        /// <returns></returns>
        private static bool CanWin(PlayerEliteGameInfo red, PlayerEliteGameInfo blue)
        {
            if (red == null || blue == null)
                return red != null;

            bool redBot = IsEliteBot(red.UserID);
            bool blueBot = IsEliteBot(blue.UserID);
            // Bot (UserID<0) vs real (UserID>0): real vence com prioridade justa; bot vs bot usa heurística.
            if (redBot != blueBot)
                return !redBot;

            if (blue.CheckedWon)//blue been set won will set red lost
                return false;

            if (red.TotalMatch > blue.TotalMatch && red.TotalMatch > GetMinBattle(red.RoundType))//1: etapa mínima baseada no RoundType da disputa
                return true;
            if (red.CurrentPoint > blue.CurrentPoint)//2: if 1 same count will check point
                return true;
            if (red.FightPower > blue.FightPower)//3: if 2 same point will check this
                return true;
            if (red.Blood > blue.Blood)//4: if 3 same FightPower will check this
                return true;
            if (red.Grade > blue.Grade)//5: if 4 same FightPower will check this
                return true;

            Console.WriteLine("[ELITE] CanWin heurístico (empate total): red={0} blue={1} round={2}", red.UserID, blue.UserID, red.RoundType);
            return true;//if 1 2 3 4 5 false => red win
        }

        #endregion

        public static void UpdateEliteGameInfo(PlayerInfo pinfo, int group)
        {
            if (pinfo == null || (group != 1 && group != 2) ||
                !IsValidEliteGradeGroup(pinfo.Grade, group))
                return;

            if (group == 1)
                lock (m_elitePlayersG3)
                {
                    PlayerEliteGameInfo info;
                    if (m_elitePlayersG3.TryGetValue(pinfo.ID, out info) &&
                        IsValidEliteInfo(info, false) && info.GroupType == group)
                    {
                        info.FightPower = pinfo.FightPower;
                        info.Grade = pinfo.Grade;
                    }
                }

            if (group == 2)
                lock (m_elitePlayersG4)
                {
                    PlayerEliteGameInfo info;
                    if (m_elitePlayersG4.TryGetValue(pinfo.ID, out info) &&
                        IsValidEliteInfo(info, false) && info.GroupType == group)
                    {
                        info.FightPower = pinfo.FightPower;
                        info.Grade = pinfo.Grade;
                    }
                }           
        }

        public static void AddEliteGamePlayer(PlayerEliteGameInfo pinfo, int group)
        {
            if (pinfo == null || !IsValidEliteInfo(pinfo, true) || pinfo.GroupType != group)
                return;

            // Keep the two in-memory brackets mutually exclusive. This also
            // repairs a stale Champion entry when a player's grade crosses 40.
            lock (m_elitePlayersG3)
            lock (m_elitePlayersG4)
            {
                Dictionary<int, PlayerEliteGameInfo> target = group == 1 ? m_elitePlayersG3 : m_elitePlayersG4;
                Dictionary<int, PlayerEliteGameInfo> other = group == 1 ? m_elitePlayersG4 : m_elitePlayersG3;
                other.Remove(pinfo.UserID);

                if (target.ContainsKey(pinfo.UserID))
                {
                    target[pinfo.UserID].UserMoneyPay = pinfo.UserMoneyPay;
                    target[pinfo.UserID].FightPower = pinfo.FightPower;
                    target[pinfo.UserID].Blood = pinfo.Blood;
                    target[pinfo.UserID].Grade = pinfo.Grade;
                    target[pinfo.UserID].GroupType = pinfo.GroupType;
                    target[pinfo.UserID].CurrentPoint = pinfo.CurrentPoint;
                    target[pinfo.UserID].Winer = pinfo.Winer;
                    if (pinfo.TotalMatch != 0)
                        target[pinfo.UserID].TotalMatch += pinfo.TotalMatch;
                }
                else
                {
                    target.Add(pinfo.UserID, pinfo);
                }
            }
        }

        public static void UpdateEliteBattleStatus(int userId, bool isReady, int group)
        {
            if (group != 1 && group != 2)
                return;

            if (group == 1)
                lock (m_elitePlayersG3)
                {
                    PlayerEliteGameInfo info;
                    if (m_elitePlayersG3.TryGetValue(userId, out info) &&
                        IsValidEliteInfo(info, false) && info.GroupType == group)
                    {
                        // check point
                        info.ReadyStatus = isReady;
                    }
                }

            if (group == 2)
                lock (m_elitePlayersG4)
                {
                    PlayerEliteGameInfo info;
                    if (m_elitePlayersG4.TryGetValue(userId, out info) &&
                        IsValidEliteInfo(info, false) && info.GroupType == group)
                    {
                        // check point
                        info.ReadyStatus = isReady;
                    }
                }
        }

        public static void SendEliteInviteGameRoom(int status)
        {
            var merged = m_elitePlayersG3.Merge(m_elitePlayersG4);
            List<PlayerEliteGameInfo> eliteGames = merged.Where(a => a.Value.Status == status).Select(a => a.Value).ToList();
            if (eliteGames == null)
            {
                WorldMgr.SendSysNotice($"EliteInviteGameRoom can not get list player status #{status}");
                return;
            }

            foreach (PlayerEliteGameInfo elite in eliteGames)
            {
                GamePlayer p = WorldMgr.GetPlayerById(elite.UserID);
                WorldMgr.SendSysNotice($"EliteInviteGameRoom #{elite.NickName} [{elite.UserID}] status:{status}");
                if (p != null)
                    p.Out.SendEliteGameStartRoom();
            }
        }

        public static void EliteGameReload(int startPoint)
        {
            foreach (GamePlayer p in WorldMgr.GetAllPlayers())
            {
                p.PlayerCharacter.EliteScore = startPoint;
                p.PlayerCharacter.EliteRank = 0;

            }
        }

        public static void EliteGameKickOut(int type)
        {
            // find all server
            RoomMgr.KickUsingRoom(type);
        }

        public static void ReloadEliteScoreRank()
        {
            BuildEliteMatchPlayerList();//Build:elitematchplayerlist.xml

            int rank = 1;

            List<PlayerEliteGameInfo> listSort = m_elitePlayersG3.
                   Where(a => IsValidEliteInfo(a.Value, false)).
                   OrderByDescending(a => a.Value.CurrentPoint).
                   Select(a => a.Value).ToList();

            lock (m_elitePlayersG3)
            {
                if (listSort != null)
                {
                    foreach (PlayerEliteGameInfo p in listSort)
                    {
                        p.Rank = rank;
                        GamePlayer gp = WorldMgr.GetPlayerById(p.UserID);
                        if (gp != null)
                            gp.UpdateEliteRank(rank);
                        else
                            UpdatePlayerEliteRank(rank.ToString(), p.UserID.ToString());

                        if (rank <= 100 && p.TotalMatch > 0)//filter player have 1000point and dont have any battle
                            p.Status = 1;

                        rank++;
                    }
                }
            }

            rank = 1;

            listSort = m_elitePlayersG4.
                   Where(a => IsValidEliteInfo(a.Value, false)).
                   OrderByDescending(a => a.Value.CurrentPoint).
                   Select(a => a.Value).ToList();

            lock (m_elitePlayersG4)
            {
                if (listSort != null)
                {
                    foreach (PlayerEliteGameInfo p in listSort)
                    {
                        p.Rank = rank;
                        var gp = WorldMgr.GetPlayerById(p.UserID);
                        if (gp != null)
                            gp.UpdateEliteRank(rank);
                        else
                            UpdatePlayerEliteRank(rank.ToString(), p.UserID.ToString());

                        if (rank <= 100 && p.TotalMatch > 0)//filter player have 1000point and dont have any battle
                            p.Status = 1;

                        rank++;
                    }
                }
            }

            Save();
        }

        public static PlayerEliteGameInfo FindEliteRoundByUser(int userId, int group)
        {
            if (group != 1 && group != 2)
                return null;
            List<PlayerEliteGameInfo> roundSort = m_elitePlayersG3.Values.OrderByDescending(a => a.RoundType).ToList();
            if (group == 2)
            {
                roundSort = m_elitePlayersG4.Values.OrderByDescending(a => a.RoundType).ToList();
            }
            foreach (PlayerEliteGameInfo round in roundSort)
            {
                if (round.UserID == userId && IsValidEliteInfo(round, false))
                    return round;
            }

            return null;
        }

        private static int m_timeBeforeScoreNotice = 5;

        private static bool m_updateRoundElite = false;

        private static bool m_sendInviteGameRoom = false;

        private static DateTime m_nextOpenNotice = DateTime.MinValue;

        public static void ResetEliteGameData()
        {
            EliteGameReload(int.Parse(m_serverEvent["EliteStartPoint"].Value));
            m_elitePlayersG3 = new Dictionary<int, PlayerEliteGameInfo>();
            m_elitePlayersG4 = new Dictionary<int, PlayerEliteGameInfo>();
            m_sendInviteGameRoom = false;
            m_updateRoundElite = false;
            ResetEliteGameScoreData();
            ClearEliteGameData();
        }

        public static void ClearEliteGameData()
        {
            using (PlayerBussiness pb = new PlayerBussiness())
                pb.ClearEliteGameData();
        }

        private static void BuildEliteMatchPlayerList()
        {
            AreaConfigInfo ac = WorldMgr.FindAreaConfig(GameServer.Instance.Configuration.AreaID);
            if (ac != null && !string.IsNullOrEmpty(ac.RequestUrl))
            {
                string url = ac.RequestUrl + "elitematchplayerlist.ashx";
                try
                {
                    string resultStr = BaseInterface.RequestContent(url);
                    Console.WriteLine(resultStr);
                }
                catch { Console.WriteLine("Wrong url {0}", url); }
            }
        }

        public static void Save()
        {
            var merged = m_elitePlayersG3.Merge(m_elitePlayersG4);

            List<PlayerEliteGameInfo> list = merged.
                    Where(a => a.Value.CurrentPoint > 0 && IsValidEliteInfo(a.Value, false)).
                    OrderByDescending(a => a.Value.CurrentPoint).
                    Select(a => a.Value).ToList();

            using (PlayerBussiness pb = new PlayerBussiness())
            {
                foreach (var p in list)
                {
                    pb.AddPlayerEliteGame(p);
                }
            }
        }

        #region EliteAdminTestHelpers
        /// <summary>
        /// ADMIN/TEST USE ONLY. Enables in-memory day gating override so the Elite scheduler does not reload/override test days.
        /// Does NOT change Server_Event day config in DB. Config reload is deferred while override is active (this process only).
        /// </summary>
        public static string ManualTestOpenNow()
        {
            m_testDayOverride = true;
            EliteGameDayOpening = new List<int> { (int)DateTime.Now.DayOfWeek };
            m_lastConfigReload = DateTime.Now.AddMinutes(5);
            Console.WriteLine("[ELITE][TEST] ManualTestOpenNow: testDayOverride=true day={0}", DateTime.Now.DayOfWeek);
            return "[ELITE][TEST] Override de dia ATIVADO (memória/processo atual). " +
                   "EliteGameDayOpening inclui apenas o dia de hoje; recarga de config adiada por ~5 min enquanto o override estiver ativo. " +
                   "Não altera Server_Event no DB. Use @elite testclearoverride para restaurar recarga normal.";
        }

        /// <summary>
        /// ADMIN/TEST USE ONLY. Clears in-memory test day override and allows the scheduler to reload config on the next tick.
        /// </summary>
        public static string ManualTestClearOverride()
        {
            m_testDayOverride = false;
            m_lastConfigReload = DateTime.MinValue;
            Console.WriteLine("[ELITE][TEST] ManualTestClearOverride: testDayOverride=false");
            return "[ELITE][TEST] Override de dia DESATIVADO. A recarga de config do Elite voltará no próximo ciclo do scheduler.";
        }

        /// <summary>
        /// ADMIN/TEST USE ONLY. Resolves a player (online preferred; offline via DB when possible), mounts a synthetic 16-player
        /// bracket for the target group in memory, sets CHAMPION_TIME/START_16_CHAP, and persists with Save().
        /// Controlled memory reset for the target group: removes test bots (UserID &lt; 0) and bracket participants (Status &gt;= 2).
        /// Side effects: may update Server_Event EliteStatus/EliteGameMode in DB (consistent with manual commands).
        /// </summary>
        public static string ManualTestSetupBracket(string nickOrId, int group = 0)
        {
            if (string.IsNullOrWhiteSpace(nickOrId))
                return "[ELITE][TEST] Erro: informe nick ou ID do jogador.";

            try
            {
                int userId = 0;
                string nick = null;
                int grade = 30;
                int fightPower = 10000;
                int blood = 100000;
                bool resolved = false;

                if (int.TryParse(nickOrId.Trim(), out int uid))
                {
                    GamePlayer gpById = WorldMgr.GetPlayerById(uid);
                    if (gpById != null && gpById.PlayerCharacter != null)
                    {
                        userId = gpById.PlayerCharacter.ID;
                        nick = gpById.PlayerCharacter.NickName;
                        grade = gpById.PlayerCharacter.Grade;
                        fightPower = gpById.PlayerCharacter.FightPower;
                        blood = gpById.PlayerCharacter.EliteHpEndMatch;
                        resolved = true;
                    }
                    else
                    {
                        try
                        {
                            using (PlayerBussiness pb = new PlayerBussiness())
                            {
                                var pi = pb.GetUserSingleByUserID(uid);
                                if (pi != null)
                                {
                                    userId = pi.ID;
                                    nick = pi.NickName;
                                    grade = pi.Grade;
                                    fightPower = pi.FightPower;
                                    blood = 100000;
                                    resolved = true;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            return "[ELITE][TEST] Erro ao buscar jogador por ID no DB: " + ex.Message + ". Informe um jogador online ou nick/ID válido.";
                        }
                    }
                }

                if (!resolved)
                {
                    GamePlayer gpByNick = WorldMgr.GetAllPlayers()
                        .FirstOrDefault(p => p != null && p.PlayerCharacter != null &&
                                             string.Equals(p.PlayerCharacter.NickName, nickOrId.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (gpByNick != null)
                    {
                        userId = gpByNick.PlayerCharacter.ID;
                        nick = gpByNick.PlayerCharacter.NickName;
                        grade = gpByNick.PlayerCharacter.Grade;
                        fightPower = gpByNick.PlayerCharacter.FightPower;
                        blood = gpByNick.PlayerCharacter.EliteHpEndMatch;
                        resolved = true;
                    }
                    else
                    {
                        try
                        {
                            using (PlayerBussiness pb = new PlayerBussiness())
                            {
                                var pi = pb.GetUserSingleByNickName(nickOrId.Trim());
                                if (pi != null)
                                {
                                    userId = pi.ID;
                                    nick = pi.NickName;
                                    grade = pi.Grade;
                                    fightPower = pi.FightPower;
                                    blood = 100000;
                                    resolved = true;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            return "[ELITE][TEST] Jogador não encontrado (online/offline): " + nickOrId + ". " +
                                   "GetUserSingleByNickName falhou: " + ex.Message + ". Use jogador online ou nick válido no DB.";
                        }
                    }
                }

                if (!resolved || userId <= 0)
                    return "[ELITE][TEST] Jogador não encontrado (online/offline): " + nickOrId;

                if (group == 0)
                    group = grade <= 40 ? 1 : 2;
                if (group != 1 && group != 2)
                    return "[ELITE][TEST] Grupo inválido. Use 1 (30-40/G3) ou 2 (41+/G4).";

                var dict = group == 1 ? m_elitePlayersG3 : m_elitePlayersG4;
                int areaId = GameServer.Instance.Configuration.AreaID;
                int removed = 0;
                lock (dict)
                {
                    var keysToRemove = dict.Where(kv => kv.Value != null && (kv.Value.UserID < 0 || kv.Value.Status >= 2))
                        .Select(kv => kv.Key).ToList();
                    foreach (var k in keysToRemove)
                    {
                        dict.Remove(k);
                        removed++;
                    }
                }

                if (m_orderNumbers == null || m_orderNumbers.Count == 0)
                    CreateMatchOrder();

                List<PlayerEliteGameInfo> participants = new List<PlayerEliteGameInfo>();
                PlayerEliteGameInfo target = new PlayerEliteGameInfo
                {
                    UserID = userId,
                    NickName = nick,
                    GroupType = group,
                    AreaId = areaId,
                    Grade = grade,
                    FightPower = fightPower > 0 ? fightPower : 10000,
                    Blood = blood > 0 ? blood : 100000,
                    Rank = 1,
                    Status = 2,
                    RoundType = 16,
                    Winer = 0,
                    ReadyStatus = false,
                    CheckedWon = false,
                    CurrentPoint = 1000,
                    TotalMatch = 1,
                    UserMoneyPay = 0,
                    MatchOrderNumber = GetOrderNumber(1, group, 2)
                };
                participants.Add(target);

                for (int rank = 2; rank <= 16; rank++)
                {
                    int botId = -(9000 + rank); // rank2=-9002 ... rank16=-9016 (15 bots; IDs únicos negativos)
                    participants.Add(new PlayerEliteGameInfo
                    {
                        UserID = botId,
                        NickName = $"BotElite{(rank - 1):D2}",
                        GroupType = group,
                        AreaId = areaId,
                        Grade = grade,
                        FightPower = Math.Max(1000, (fightPower > 0 ? fightPower : 10000) - rank * 100),
                        Blood = 100000,
                        Rank = rank,
                        Status = 2,
                        RoundType = 16,
                        Winer = 0,
                        ReadyStatus = false,
                        CheckedWon = false,
                        CurrentPoint = 1000 - (rank - 1),
                        TotalMatch = 1,
                        UserMoneyPay = 0,
                        MatchOrderNumber = GetOrderNumber(rank, group, 2)
                    });
                }

                lock (dict)
                {
                    foreach (var entry in participants)
                        dict[entry.UserID] = entry;
                }

                EliteGameMode = (int)EliteGameModeType.CHAMPION_TIME;
                EliteStatus = EliteGameStatusType.START_16_CHAP;
                m_timeBeforeScoreNotice = 3;
                m_updateRoundElite = false;
                m_sendInviteGameRoom = false;
                UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
                Save();

                Console.WriteLine("[ELITE][TEST] ManualTestSetupBracket nick={0} userId={1} group={2}", nick, userId, group);
                return $"[ELITE][TEST] Bracket TOP16 montado. Alvo={nick}({userId}) Rank=1 Grupo={group} " +
                       $"Status={EliteStatus} Round=16 Match={target.MatchOrderNumber} Participantes=16(removidos={removed} do grupo: bots/UserID<0 e Status>=2). " +
                       $"AVISOS: dados de bracket/bots do grupo-alvo foram limpos em memória; Server_Event EliteStatus/EliteGameMode atualizados no DB; estado em memória deste processo.";
            }
            catch (Exception ex)
            {
                log.Error("[ELITE][TEST] ManualTestSetupBracket falhou", ex);
                return "[ELITE][TEST] Erro ao montar bracket: " + ex.Message;
            }
        }

        /// <summary>
        /// ADMIN/TEST USE ONLY. Forces the target player as winner of the current bracket match in memory and persists.
        /// Does not advance the bracket automatically; use @elite 8/4/2 and @elite finish/testfinish as indicated.
        /// </summary>
        public static string ManualTestAdvanceWinner(string nickOrId)
        {
            if (string.IsNullOrWhiteSpace(nickOrId))
                return "[ELITE][TEST] Erro: informe nick ou ID do jogador.";

            try
            {
                int uidFilter = 0;
                int.TryParse(nickOrId.Trim(), out uidFilter);
                string nickFilter = nickOrId.Trim();

                PlayerEliteGameInfo FindTarget(Dictionary<int, PlayerEliteGameInfo> d)
                {
                    lock (d)
                    {
                        return d.Values.FirstOrDefault(p => p != null && p.Status >= 2 && p.RoundType > 0 &&
                            ((uidFilter > 0 && p.UserID == uidFilter) || string.Equals(p.NickName, nickFilter, StringComparison.OrdinalIgnoreCase)));
                    }
                }

                var target = FindTarget(m_elitePlayersG3);
                var dict = m_elitePlayersG3;
                if (target == null)
                {
                    target = FindTarget(m_elitePlayersG4);
                    dict = m_elitePlayersG4;
                }
                if (target == null)
                    return "[ELITE][TEST] Jogador não encontrado no bracket atual (G3/G4, Status>=2): " + nickOrId;

                int roundType = target.RoundType > 0 ? target.RoundType : GetCurrentChampionRound();
                if (roundType <= 0)
                    return "[ELITE][TEST] Não foi possível determinar a rodada do bracket para o jogador.";

                PlayerEliteGameInfo opponent = null;
                lock (dict)
                {
                    opponent = dict.Values.FirstOrDefault(p => p != null && p.UserID != target.UserID &&
                        p.MatchOrderNumber == target.MatchOrderNumber && p.RoundType == roundType && p.GroupType == target.GroupType);
                    target.Winer = 1;
                    target.ReadyStatus = true;
                    target.CheckedWon = false;
                    if (opponent != null)
                    {
                        opponent.Winer = 0;
                        opponent.ReadyStatus = false;
                        opponent.CheckedWon = false;
                    }
                }

                Save();

                string next;
                switch (roundType)
                {
                    case 16: next = "@elite 8 (ou testflow step seguinte) para gerar TOP8"; break;
                    case 8: next = "@elite 4 para gerar TOP4"; break;
                    case 4: next = "@elite 2 para gerar TOP2"; break;
                    case 2: next = "@elite finish (ou testfinish no handler) para resolver campeão/distribuir prêmios"; break;
                    default: next = "avance conforme o estado do bracket"; break;
                }

                string oppText = opponent != null ? $"{opponent.NickName}({opponent.UserID})" : "(sem oponente no mesmo match)";
                Console.WriteLine("[ELITE][TEST] ManualTestAdvanceWinner user={0} round={1} match={2}", target.UserID, roundType, target.MatchOrderNumber);
                return $"[ELITE][TEST] Vencedor forçado. Alvo={target.NickName}({target.UserID}) Grupo={target.GroupType} " +
                       $"Round={roundType} Match={target.MatchOrderNumber} Oponente={oppText}. " +
                       $"Próximo passo: {next}. AVISO: não avança automaticamente; idempotência de prêmios no finish depende do ciclo atual em memória.";
            }
            catch (Exception ex)
            {
                log.Error("[ELITE][TEST] ManualTestAdvanceWinner falhou", ex);
                return "[ELITE][TEST] Erro ao avançar vencedor: " + ex.Message;
            }
        }

        /// <summary>
        /// ADMIN/TEST USE ONLY. Returns ManualStatus() plus compact bracket participant listing for the current champion round.
        /// </summary>
        public static string ManualTestBracketStatus()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(ManualStatus());
                int round = GetCurrentChampionRound();
                if (round == 0)
                {
                    int Infer(Dictionary<int, PlayerEliteGameInfo> d)
                    {
                        lock (d) { return d.Values.Where(p => p != null && p.Status >= 2 && p.RoundType > 0).Select(p => p.RoundType).DefaultIfEmpty(0).Max(); }
                    }
                    round = Math.Max(Infer(m_elitePlayersG3), Infer(m_elitePlayersG4));
                }
                if (round <= 0)
                {
                    sb.AppendLine("[ELITE][TEST] Sem bracket champion ativo/detectável em memória.");
                    return sb.ToString().TrimEnd();
                }

                sb.AppendLine($"[ELITE][TEST] Bracket round={round}");
                void Dump(string label, Dictionary<int, PlayerEliteGameInfo> d)
                {
                    List<PlayerEliteGameInfo> list;
                    lock (d)
                    {
                        list = d.Values.Where(p => p != null && p.Status >= 2 && (p.RoundType == round || (round == 16 && p.RoundType == 16)))
                            .OrderBy(p => p.MatchOrderNumber).ThenBy(p => p.Rank).Take(20).ToList();
                    }
                    sb.AppendLine($"-- {label} ({list.Count}) --");
                    foreach (var p in list)
                        sb.AppendLine($"UID={p.UserID} Nick={p.NickName} Rank={p.Rank} Match={p.MatchOrderNumber} Win={p.Winer} Ready={p.ReadyStatus} St={p.Status} RT={p.RoundType}");
                }
                Dump("G3/Grupo1", m_elitePlayersG3);
                Dump("G4/Grupo2", m_elitePlayersG4);
                return sb.ToString().TrimEnd();
            }
            catch (Exception ex)
            {
                return ManualStatus() + " | [ELITE][TEST] Erro teststatus: " + ex.Message;
            }
        }
        #endregion

        public static void CheckEliteGameEvent()
        {          
            if (!IsValidEliteServerEvent(m_serverEvent))
            {
                EliteStatus = EliteGameStatusType.CLOSE;
                EliteGameMode = (int)EliteGameModeType.CLOSE;
                return;
            }

            DateTime now = DateTime.Now;
            MaybeReloadEliteConfig(); // throttled; reflete painel sem restart
            if (EliteGameMode == (int)EliteGameModeType.SCORE_TIME && EliteStatus == EliteGameStatusType.OPEN_SCORE && now >= m_nextOpenNotice)
            {
                m_nextOpenNotice = now.AddMinutes(3);
                WorldMgr.SendSysNotice("Torneio Elite está ABERTO! Clique no painel Elite e em 'Tạo phòng' para criar sala.");
            }

            #region Checked
            //Console.WriteLine($"EliteGameDayOpening = {!EliteGameDayOpening.Contains((int)now.DayOfWeek)}");
            //Console.WriteLine($"EliteStatus = {EliteStatus}");
            #endregion
            if (EliteGameDayOpening == null || !EliteGameDayOpening.Contains((int)now.DayOfWeek))
                return;
            switch (EliteStatus)
            {
                case EliteGameStatusType.CLOSE:
                    {
                        DateTime timeOpenScore = TimeWithToday(m_serverEvent["EliteScoreStartTime"].Value, now);
                        if (IsEliteScheduleTime(timeOpenScore, now))
                        {
                            string scoreResetKey = "scoreopen|" + timeOpenScore.ToString("yyyyMMddHHmm");
                            if (m_lastScoreResetKey != scoreResetKey)
                            {
                                EliteStatus = EliteGameStatusType.OPEN_SCORE;
                                UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                                Console.WriteLine("-- EliteGame Event SCORE STATUS Is OPEN!");
                                m_timeBeforeScoreNotice = 5;
                                ResetEliteGameData();
                                m_lastScoreResetKey = scoreResetKey;
                                EliteGameMode = (int)EliteGameModeType.SCORE_TIME;
                                UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
                                WorldMgr.SendSysNotice("Giải đấu Vua Gà đã mở. Tham gia ngay để nhận 'Long Thương Chiến' và phần thưởng hấp dẫn mỗi tuần.");
                            }
                        }
                        else if (now < timeOpenScore)
                        {
                            TimeSpan spanTime = timeOpenScore - now;
                            if (Math.Ceiling(spanTime.TotalMinutes) <= 5 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Giải đấu Vua Gà chuẩn bị mở trong vòng {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;
                case EliteGameStatusType.OPEN_SCORE:
                    {
                        DateTime timeCloseScore = TimeWithToday(m_serverEvent["EliteScoreEndTime"].Value, now);
                        if (IsEliteScheduleTime(timeCloseScore, now))
                        {
                            EliteStatus = EliteGameStatusType.WATING_CHAMPION;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            m_updateRoundElite = false;
                            m_sendInviteGameRoom = false;
                            Console.WriteLine("-- EliteGame Event SCORE STATUS Is CLOSED!");
                            ReloadEliteScoreRank();
                            EliteGameKickOut(12);
                            EliteGameMode = (int)EliteGameModeType.CHAMPION_TIME;
                            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
                            WorldMgr.SendSysNotice("Vòng 1 giải Vua Gà đã kết thúc.");
                        }
                        else if (timeCloseScore > now)
                        {
                            TimeSpan spanTime = timeCloseScore - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 5 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng 1 giải Vua Gà sẽ đóng lại trong {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;
                case EliteGameStatusType.WATING_CHAMPION:
                    {
                        if(IsBreakTour30To40() && DateTime.Now.DayOfWeek != DayOfWeek.Saturday)// && IsBreakTour41Up() && DateTime.Now.DayOfWeek != DayOfWeek.Saturday)
                        {
                            EliteStatus = EliteGameStatusType.CLOSE;
                            Console.WriteLine("EliteGame close because total player < 8!");
                            break;
                        }
                        DateTime timeOpenCham16 = TimeWithToday(m_serverEvent["EliteChampion16StartTime"].Value, now);
                        if (IsEliteScheduleTime(timeOpenCham16, now))
                        {
                            EliteStatus = EliteGameStatusType.START_16_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 16 STATUS is OPEN!");
                            WorldMgr.SendSysNotice("Vòng loại giải Vua Gà đã mở.");
                        }
                        else if (timeOpenCham16 > now)
                        {
                            TimeSpan spanTime = timeOpenCham16 - now;
                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng loại giải Vua Gà sẽ mở sau {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                            if (!m_updateRoundElite)
                            {
                                m_updateRoundElite = true;
                                CreateTOP16EliteGameRound();
                            }
                            if (Math.Ceiling(spanTime.TotalSeconds) <= 30 && !m_sendInviteGameRoom)
                            {
                                m_sendInviteGameRoom = true;
                                SendEliteInviteGameRoom(2);
                            }
                        }
                    }
                    break;
                case EliteGameStatusType.START_16_CHAP:
                    {
                        DateTime timeEndCham16 = TimeWithToday(m_serverEvent["EliteChampion16EndTime"].Value, now);
                        if (IsEliteScheduleTime(timeEndCham16, now))
                        {
                            EliteStatus = EliteGameStatusType.END_16_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_updateRoundElite = false;
                            m_sendInviteGameRoom = false;
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 16 STATUS is CLOSED!");
                            EliteGameKickOut(13);
                            WorldMgr.SendSysNotice("Vòng loại giải Vua Gà đã đóng. Người chơi lọt vào Tứ Kết vui lòng chờ thông báo.");
                        }
                        else if (timeEndCham16 > now)
                        {
                            TimeSpan spanTime = timeEndCham16 - now;
                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng loại giải Vua Gà sẽ đóng lại sau {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;
                case EliteGameStatusType.END_16_CHAP:
                    {
                        DateTime timeStartCham8 = TimeWithToday(m_serverEvent["EliteChampion8StartTime"].Value, now);
                        if (IsEliteScheduleTime(timeStartCham8, now))
                        {
                            EliteStatus = EliteGameStatusType.START_8_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 8 STATUS is OPEN!");
                            WorldMgr.SendSysNotice(LanguageMgr.GetTranslation("Vòng Tứ Kết giải Vua Gà đã mở."));
                        }
                        else if (timeStartCham8 > now)
                        {
                            TimeSpan spanTime = timeStartCham8 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Tứ Kết giải Vua Gà sẽ mở trong {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                            if (!m_updateRoundElite)
                            {
                                m_updateRoundElite = true;
                                CreateTOP8EliteGameRound();
                            }
                            if (Math.Ceiling(spanTime.TotalSeconds) <= 30 && !m_sendInviteGameRoom)
                            {
                                m_sendInviteGameRoom = true;
                                SendEliteInviteGameRoom(3);
                            }
                        }
                    }
                    break;
                case EliteGameStatusType.START_8_CHAP:
                    {
                        DateTime timeEndCham8 = TimeWithToday(m_serverEvent["EliteChampion8EndTime"].Value, now);
                        if (IsEliteScheduleTime(timeEndCham8, now))
                        {
                            EliteStatus = EliteGameStatusType.END_8_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            m_updateRoundElite = false;
                            m_sendInviteGameRoom = false;
                            Console.WriteLine("-- EliteGame Event CHAMPION 8 STATUS is CLOSED!");
                            EliteGameKickOut(13);
                            WorldMgr.SendSysNotice("Vòng Tứ Kết giải Vua Gà đã đóng lại. Người chơi lọt vào vòng Bán Kết vui lòng chờ thông báo.");
                        }
                        else if (timeEndCham8 > now)
                        {
                            TimeSpan spanTime = timeEndCham8 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Tứ Kết giải Vua Gà sẽ đóng lại sau {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;

                case EliteGameStatusType.END_8_CHAP:
                    {
                        DateTime timeStartCham4 = TimeWithToday(m_serverEvent["EliteChampion4StartTime"].Value, now);
                        if (IsEliteScheduleTime(timeStartCham4, now))
                        {
                            // mở vòng tứ kết
                            EliteStatus = EliteGameStatusType.START_4_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 4 STATUS is OPEN!");
                            WorldMgr.SendSysNotice("Vòng Bán Kết giải Vua Gà đã mở.");
                        }
                        else if (timeStartCham4 > now)
                        {
                            TimeSpan spanTime = timeStartCham4 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Bán Kết giải Vua Gà sẽ mở trong {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }

                            if (!m_updateRoundElite)
                            {
                                m_updateRoundElite = true;
                                CreateTOP4EliteGameRound();
                            }

                            if (Math.Ceiling(spanTime.TotalSeconds) <= 30 && !m_sendInviteGameRoom)
                            {
                                m_sendInviteGameRoom = true;
                                SendEliteInviteGameRoom(4);
                            }
                        }
                    }
                    break;

                case EliteGameStatusType.START_4_CHAP:
                    {
                        DateTime timeEndCham4 = TimeWithToday(m_serverEvent["EliteChampion4EndTime"].Value, now);
                        if (IsEliteScheduleTime(timeEndCham4, now))
                        {
                            EliteStatus = EliteGameStatusType.END_4_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            m_updateRoundElite = false;
                            m_sendInviteGameRoom = false;
                            Console.WriteLine("-- EliteGame Event CHAMPION 4 STATUS is CLOSED!");

                            EliteGameKickOut(13);
                            WorldMgr.SendSysNotice("Vòng Bán Kết giải Vua Gà đã đóng lại. Người chơi lọt vào vòng Chung Kết vui lòng chờ thông báo.");
                        }
                        else if (timeEndCham4 > now)
                        {
                            TimeSpan spanTime = timeEndCham4 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Bán Kết giải Vua Gà sẽ đóng lại sau {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;

                case EliteGameStatusType.END_4_CHAP:
                    {
                        DateTime timeStartCham2 = TimeWithToday(m_serverEvent["EliteChampion2StartTime"].Value, now);
                        if (IsEliteScheduleTime(timeStartCham2, now))
                        {
                            EliteStatus = EliteGameStatusType.START_2_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 2 STATUS is OPEN!");

                            WorldMgr.SendSysNotice("Vòng Chung Kết giải Vua Gà đã mở.");
                        }
                        else if (timeStartCham2 > now)
                        {
                            TimeSpan spanTime = timeStartCham2 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Chung Kết giải Vua Gà sẽ mở trong {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }

                            if (!m_updateRoundElite)
                            {
                                m_updateRoundElite = true;
                                CreateTOP2EliteGameRound();
                            }

                            if (Math.Ceiling(spanTime.TotalSeconds) <= 30 && !m_sendInviteGameRoom)
                            {
                                m_sendInviteGameRoom = true;
                                SendEliteInviteGameRoom(5);
                            }
                        }
                    }
                    break;

                case EliteGameStatusType.START_2_CHAP:
                    {
                        DateTime timeEndCham2 = TimeWithToday(m_serverEvent["EliteChampion2EndTime"].Value, now);
                        if (IsEliteScheduleTime(timeEndCham2, now))
                        {
                            EliteStatus = EliteGameStatusType.END_2_CHAP;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            m_timeBeforeScoreNotice = 3;
                            Console.WriteLine("-- EliteGame Event CHAMPION 2 STATUS is CLOSED!");

                            EliteGameKickOut(13);
                            EliteGameMode = (int)EliteGameModeType.CLOSE;
                            UpdateServerEvent("EliteGameMode", EliteGameMode.ToString());
                            WorldMgr.SendSysNotice("Vòng Chung Kết giải Vua Gà đã đóng lại. Phần thưởng sẽ được trao sau ít minutos.");
                        }
                        else if (timeEndCham2 > now)
                        {
                            TimeSpan spanTime = timeEndCham2 - now;

                            if (Math.Ceiling(spanTime.TotalMinutes) <= 3 && Math.Ceiling(spanTime.TotalMinutes) == m_timeBeforeScoreNotice)
                            {
                                m_timeBeforeScoreNotice--;
                                WorldMgr.SendSysNotice(string.Format("Vòng Chung Kết giải Vua Gà sẽ đóng lại sau {0} phút nữa.", Math.Ceiling(spanTime.TotalMinutes)));
                            }
                        }
                    }
                    break;

                case EliteGameStatusType.END_2_CHAP:
                    {
                        // Resolve campeão, distribui prêmios (idempotente por ciclo) e fecha com segurança.
                        string cycleKey = GetEliteAwardsCycleKey();
                        if (m_lastEliteAwardsCycleKey == cycleKey)
                        {
                            EliteStatus = EliteGameStatusType.CLOSE;
                            UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                            Console.WriteLine("[ELITE] END_2_CHAP: prêmios já distribuídos para o ciclo; transição para CLOSE garantida. cycle={0}", cycleKey);
                            break;
                        }

                        try
                        {
                            CreateChampionEliteGameRound();
                            DistributeChampionRewards();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("[ELITE] ERRO em END_2_CHAP ao distribuir prêmios: {0}", ex.Message);
                            log.Error("[ELITE] ERRO em END_2_CHAP ao distribuir prêmios", ex);
                        }

                        EliteStatus = EliteGameStatusType.CLOSE;
                        UpdateServerEvent("EliteStatus", ((int)EliteStatus).ToString());
                        Console.WriteLine("-- EliteGame Event CHAMPION encerrado: CLOSE. cycle={0}", GetEliteAwardsCycleKey());
                    }
                    break;
            }
        }

        private static string SafeEliteTranslation(string key, string fallback)
        {
            try
            {
                string text = LanguageMgr.GetTranslation(key);
                return string.IsNullOrEmpty(text) ? fallback : text;
            }
            catch
            {
                return fallback;
            }
        }

        private static string GetEliteAwardsCycleKey()
        {
            try
            {
                string start = m_serverEvent != null && m_serverEvent.ContainsKey("EliteScoreStartTime") ? m_serverEvent["EliteScoreStartTime"].Value : "";
                string end2 = m_serverEvent != null && m_serverEvent.ContainsKey("EliteChampion2EndTime") ? m_serverEvent["EliteChampion2EndTime"].Value : "";
                if (!string.IsNullOrEmpty(start) || !string.IsNullOrEmpty(end2))
                    return (start ?? "") + "|" + (end2 ?? "");
            }
            catch { }
            return "elite|" + DateTime.Now.ToString("yyyyMMdd");
        }

        private static void LogEliteUser228Presence(string phase, Dictionary<int, PlayerEliteGameInfo> dict, int group)
        {
            try
            {
                if (dict == null) return;
                PlayerEliteGameInfo p;
                lock (dict)
                {
                    dict.TryGetValue(228, out p);
                }
                if (p != null)
                    Console.WriteLine("[ELITE][DIAG] user=228 presente {0} grupo={1} status={2} round={3} rank={4} winer={5} pts={6}", phase, group, p.Status, p.RoundType, p.Rank, p.Winer, p.CurrentPoint);
            }
            catch { }
        }

        private static void DistributeChampionRewards()
        {
            lock (m_awardsLock)
            {
                string currentCycleKey = GetEliteAwardsCycleKey();
                if (m_lastEliteAwardsCycleKey == currentCycleKey)
                {
                    Console.WriteLine("[ELITE] DistributeChampionRewards ignorado (idempotente). cycle={0}", currentCycleKey);
                    return;
                }

                int g3Count = m_elitePlayersG3 != null ? m_elitePlayersG3.Count : 0;
                int g4Count = m_elitePlayersG4 != null ? m_elitePlayersG4.Count : 0;
                Console.WriteLine("[ELITE] DistributeChampionRewards iniciando. cycle={0} G3={1} G4={2}", currentCycleKey, g3Count, g4Count);
                LogEliteUser228Presence("antes", m_elitePlayersG3, 1);
                LogEliteUser228Presence("antes", m_elitePlayersG4, 2);

                HashSet<int> awarded = new HashSet<int>();

                // (a) Bracket top16 por grupo - DB/SP awards 3001-3005/4001-4005 (fallback JSON painel se DB vazio)
                DistributeBracketRewardsForGroup(1, m_elitePlayersG3, awarded);
                DistributeBracketRewardsForGroup(2, m_elitePlayersG4, awarded);

                // (b) Score Status==1 separado (top 100 por grupo) - 3000/4000, sem Take(200) misturado
                DistributeScoreRewardsForGroup(1, m_elitePlayersG3, awarded);
                DistributeScoreRewardsForGroup(2, m_elitePlayersG4, awarded);

                m_lastEliteAwardsCycleKey = currentCycleKey;
                Console.WriteLine("[ELITE] DistributeChampionRewards concluído. cycle={0} totalUsuariosPremiados={1} user228Premiado={2}", currentCycleKey, awarded.Count, awarded.Contains(228));
            }
        }

        private static void DistributeBracketRewardsForGroup(int group, Dictionary<int, PlayerEliteGameInfo> dict, HashSet<int> awarded)
        {
            if (dict == null)
                return;
            List<PlayerEliteGameInfo> players;
            lock (dict)
            {
                players = dict.Values.Where(p => p != null).ToList();
            }

            int baseAward = group == 1 ? 3000 : 4000;
            // 1º/2º do final
            foreach (var p in players.Where(x => x.Status == 5 && x.Winer == 1))
                SendBracketAwardOnce(p, baseAward + 5, group, "1º", awarded, "GameServer.EliteGame.Msg17", "Recompensa Torneio de Elite - Campeão");
            foreach (var p in players.Where(x => x.Status == 5 && x.Winer != 1))
                SendBracketAwardOnce(p, baseAward + 4, group, "2º", awarded, "GameServer.EliteGame.Msg18", "Recompensa Torneio de Elite - Vice-campeão");
            // 3º-4º (perdedores da semi)
            foreach (var p in players.Where(x => x.Status == 4 && x.Winer == 0))
                SendBracketAwardOnce(p, baseAward + 3, group, "3º-4º", awarded, "GameServer.EliteGame.Msg18", "Recompensa Torneio de Elite - 3º/4º");
            // 5º-8º
            foreach (var p in players.Where(x => x.Status == 3 && x.Winer == 0))
                SendBracketAwardOnce(p, baseAward + 2, group, "5º-8º", awarded, "GameServer.EliteGame.Msg18", "Recompensa Torneio de Elite - 5º/8º");
            // 9º-16º: top16 que perdeu na primeira rodada do bracket
            foreach (var p in players.Where(x => x.Status == 2 && x.Winer == 0 && (x.Rank > 0 && x.Rank <= 16 || x.MatchOrderNumber != 0 || x.RoundType == 16)))
                SendBracketAwardOnce(p, baseAward + 1, group, "9º-16º", awarded, "GameServer.EliteGame.Msg18", "Recompensa Torneio de Elite - 9º/16º");
        }

        private static void DistributeScoreRewardsForGroup(int group, Dictionary<int, PlayerEliteGameInfo> dict, HashSet<int> awarded)
        {
            if (dict == null)
                return;
            List<PlayerEliteGameInfo> scorePlayers;
            lock (dict)
            {
                scorePlayers = dict.Values
                    .Where(p => p != null && p.Status == 1 && p.TotalMatch > 0)
                    .OrderBy(p => p.Rank <= 0 ? int.MaxValue : p.Rank)
                    .ThenByDescending(p => p.CurrentPoint)
                    .Take(100)
                    .ToList();
            }
            int awardId = group == 1 ? 3000 : 4000;
            foreach (var p in scorePlayers)
            {
                if (awarded.Contains(p.UserID))
                    continue; // não conflita com prêmio de bracket no mesmo ciclo
                var awards = FindEliteGameAwards(awardId);
                if (awards == null || awards.Count == 0)
                {
                    Console.WriteLine("[ELITE] Sem award DB id={0} (3000=G1/4000=G2) para user={1} grupo={2} (score). Verifique EliteGame_Award/DB; fallback JSON não aplicado para score.", awardId, p.UserID, group);
                    continue;
                }
                SendAward(p.UserID, awards, SafeEliteTranslation("GameServer.EliteGame.Msg16", "Recompensa Torneio de Elite - Pontuação"));
                awarded.Add(p.UserID);
                Console.WriteLine("[ELITE] Prêmio score enviado. user={0} grupo={1} award={2}", p.UserID, group, awardId);
            }
        }

        private static string GetBracketTierJsonKey(string tier)
        {
            if (tier == "1º") return "1";
            if (tier == "2º") return "2";
            if (tier == "3º-4º") return "4";
            if (tier == "5º-8º") return "8";
            if (tier == "9º-16º") return "16";
            return null;
        }

        private static List<EliteGameAwardInfo> TryLoadBracketAwardsFallbackFromPanel(string tier, int awardId)
        {
            try
            {
                string key = GetBracketTierJsonKey(tier);
                if (string.IsNullOrEmpty(key))
                    return null;
                if (!File.Exists(ElitePanelConfigPath))
                {
                    Console.WriteLine("[ELITE] FALLBACK JSON painel indisponível (arquivo ausente). tier={0} award={1}. Configure EliteGame_Award 3001-3005/4001-4005 no DB.", tier, awardId);
                    return null;
                }

                JObject cfg = JObject.Parse(File.ReadAllText(ElitePanelConfigPath));
                JToken rewardsToken = cfg["rewards"];
                if (rewardsToken == null || rewardsToken[key] == null || rewardsToken[key].Type != JTokenType.Array)
                {
                    Console.WriteLine("[ELITE] FALLBACK JSON painel sem rewards[{0}]. tier={1} award={2}. Configure EliteGame_Award 3001-3005/4001-4005 no DB.", key, tier, awardId);
                    return null;
                }

                List<EliteGameAwardInfo> list = new List<EliteGameAwardInfo>();
                bool anyTemplate = false;
                foreach (JToken it in (JArray)rewardsToken[key])
                {
                    if (it == null || it.Type != JTokenType.Object)
                        continue;
                    int templateId = it["id"] != null ? it["id"].Value<int?>() ?? 0 : 0;
                    if (templateId <= 0)
                        continue;
                    int count = it["count"] != null ? Math.Max(1, it["count"].Value<int?>() ?? 1) : 1;
                    int validDays = it["valid_days"] != null ? it["valid_days"].Value<int?>() ?? 0 : 0;
                    var award = new EliteGameAwardInfo
                    {
                        Result = awardId,
                        TemplateID = templateId,
                        Count = count,
                        Valid = validDays,
                        IsBind = 1,
                        StrengthenLevel = it["strengthen"] != null ? it["strengthen"].Value<int?>() ?? 0 : 0,
                        Attack = it["attack"] != null ? it["attack"].Value<int?>() ?? 0 : 0,
                        Defend = it["defense"] != null ? it["defense"].Value<int?>() ?? 0 : 0,
                        Agility = it["agility"] != null ? it["agility"].Value<int?>() ?? 0 : 0,
                        Luck = it["luck"] != null ? it["luck"].Value<int?>() ?? 0 : 0,
                        GoldValidate = 0,
                        Hole1 = 0,
                        Hole2 = 0,
                        Hole3 = 0,
                        Hole4 = 0,
                        Hole5 = 0,
                        Hole5Exp = 0,
                        Hole5Level = 0,
                        Hole6 = 0,
                        Hole6Exp = 0,
                        Hole6Level = 0
                    };
                    if (ItemMgr.FindItemTemplate(templateId) != null)
                        anyTemplate = true;
                    list.Add(award);
                }

                if (list.Count == 0)
                {
                    Console.WriteLine("[ELITE] FALLBACK JSON painel sem itens válidos. tier={0} award={1}. Configure EliteGame_Award 3001-3005/4001-4005 no DB.", tier, awardId);
                    return null;
                }

                Console.WriteLine("[ELITE] FALLBACK JSON painel usado para bracket. tier={0} key={1} award={2} itens={3} templatesValidos={4}. Configure EliteGame_Award 3001-3005/4001-4005 no DB.", tier, key, awardId, list.Count, anyTemplate);
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ELITE] FALLBACK JSON painel falhou (tier={0} award={1}): {2}", tier, awardId, ex.Message);
                log.Warn("[ELITE] FALLBACK JSON painel falhou", ex);
                return null;
            }
        }

        private static void SendBracketAwardOnce(PlayerEliteGameInfo player, int awardId, int group, string tier, HashSet<int> awarded, string langKey, string fallbackTitle)
        {
            if (player == null || player.UserID <= 0)
                return;
            if (awarded.Contains(player.UserID))
            {
                Console.WriteLine("[ELITE] Prêmio bracket duplicado ignorado. user={0} grupo={1} tier={2}", player.UserID, group, tier);
                return;
            }
            var awards = FindEliteGameAwards(awardId);
            string source = "DB";
            if (awards == null || awards.Count == 0)
            {
                Console.WriteLine("[ELITE] Sem award DB/SP id={0} para user={1} grupo={2} tier={3} - tentando FALLBACK JSON painel.", awardId, player.UserID, group, tier);
                awards = TryLoadBracketAwardsFallbackFromPanel(tier, awardId);
                source = "FALLBACK_JSON";
            }
            if (awards == null || awards.Count == 0)
            {
                Console.WriteLine("[ELITE] Sem prêmio bracket (DB e fallback). user={0} grupo={1} tier={2} award={3}", player.UserID, group, tier, awardId);
                return;
            }
            SendAward(player.UserID, awards, SafeEliteTranslation(langKey, fallbackTitle));
            awarded.Add(player.UserID);
            Console.WriteLine("[ELITE] Prêmio bracket enviado. user={0} grupo={1} tier={2} award={3} source={4}", player.UserID, group, tier, awardId, source);
        }

        private static void SendAward(int userId, List<EliteGameAwardInfo> awards, string title)
        {
            if (awards == null)
            {
                Console.WriteLine("[ELITE] SendAward: awards nulo. user={0} title={1}", userId, title);
                return;
            }
            using (PlayerBussiness pb = new PlayerBussiness())
            {
                List<ItemInfo> items = new List<ItemInfo>();
                foreach (EliteGameAwardInfo a in awards)
                {
                    if (a == null)
                        continue;
                    ItemTemplateInfo temp = ItemMgr.FindItemTemplate(a.TemplateID);
                    if (temp == null)
                        continue;

                    ItemInfo item = ItemInfo.CreateFromTemplate(temp, 1, 106);
                    item.Count = a.Count;
                    item.ValidDate = a.Valid;
                    item.IsBinds = a.IsBind == 0 ? false : true;
                    if (a.GoldValidate != 0)
                    {
                        item.goldBeginTime = DateTime.Now;
                        item.goldValidDate = a.GoldValidate;
                    }
                    item.StrengthenLevel = a.StrengthenLevel;
                    item.AgilityCompose = a.Agility;
                    item.LuckCompose = a.Luck;
                    item.DefendCompose = a.Defend;
                    item.AttackCompose = a.Attack;
                    item.Hole1 = a.Hole1;
                    item.Hole2 = a.Hole2;
                    item.Hole3 = a.Hole3;
                    item.Hole4 = a.Hole4;
                    item.Hole5 = a.Hole5;
                    item.Hole5Exp = a.Hole5Exp;
                    item.Hole5Level = a.Hole5Level;
                    item.Hole6 = a.Hole6;
                    item.Hole6Exp = a.Hole6Exp;
                    item.Hole6Level = a.Hole6Level;
                    items.Add(item);
                }
                if (items.Count == 0)
                {
                    Console.WriteLine("[ELITE] SendAward: 0 itens válidos (templates ausentes?) user={0} title={1} - correio NÃO enviado", userId, title);
                    return;
                }
                pb.SendItemsToMail(items, userId, GameServer.Instance.Configuration.AreaID, LanguageMgr.GetTranslation("GameServer.EliteGame.Msg19"), title);
                Console.WriteLine("[ELITE] SendAward: correio enviado. user={0} itens={1} title={2}", userId, items.Count, title);
            }

        }

        public static DateTime TimeWithToday(string date, DateTime now)
        {
            return TimeWithToday(Convert.ToDateTime(date), now);
        }

        public static DateTime TimeWithToday(DateTime date, DateTime now)
        {
            return new DateTime(now.Year, now.Month, now.Day, date.Hour, date.Minute, date.Second, date.Millisecond, now.Kind);
            //string dateTime = string.Format("{0}/{1}/{2} {3}:{4}:{5}.{6}", now.Month, now.Day, now.Year, date.Hour, date.Minute, now.Second, now.Millisecond);
            //return Convert.ToDateTime(dateTime);
        }

        public static bool SameDateTime(DateTime t1, DateTime t2)
        {
            DateTime v1 = new DateTime(t1.Year, t1.Month, t1.Day, t1.Hour, t1.Minute, 0);
            DateTime v2 = new DateTime(t2.Year, t2.Month, t2.Day, t2.Hour, t2.Minute, 0);

            if (v1.CompareTo(v2) == 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Tolerância de tick para transições do scheduler: minuto normalizado (segundos 0) e diff [0,1] minuto.
        /// Evita perder transição quando o tick não cai exatamente no mesmo minuto.
        /// </summary>
        private static bool IsEliteScheduleTime(DateTime target, DateTime now)
        {
            DateTime t = TimeWithToday(target, now);
            DateTime tNorm = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);
            DateTime nNorm = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            double diffMinutes = (nNorm - tNorm).TotalMinutes;
            return diffMinutes >= 0 && diffMinutes <= 1;
        }
    }
}
