using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Data.SqlClient;
using System.Threading;
using Bussiness;
using Bussiness.Managers;
using Game.Logic;
using Game.Logic.Phy.Object;
using Game.Server.GameObjects;
using SqlDataProvider.Data;

namespace Game.Server.Managers
{
    /// <summary>
    /// Acompanha partidas ao vivo para observação no painel admin e aplica bans/suspensões em tempo real.
    /// </summary>
    public static class LiveMatchTracker
    {
        private static readonly object _lock = new object();
        private static readonly HashSet<BaseGame> _games = new HashSet<BaseGame>();
        private static Timer _timer;
        private static bool _started;

        public static void Start()
        {
            if (_started) return;
            _started = true;
            EnsureSchema();
            _timer = new Timer(_ => Tick(), null, 5000, 5000);
        }

        public static void Register(BaseGame game)
        {
            if (game == null) return;
            lock (_lock) { _games.Add(game); }
        }

        public static void Unregister(BaseGame game)
        {
            if (game == null) return;
            lock (_lock) { _games.Remove(game); }
            try { RemoveLive(game); } catch { }
        }

        public static void Update(BaseGame game)
        {
            // trigger immediate flush for this game
            try { Flush(game); } catch { }
        }

        private static void Tick()
        {
            List<BaseGame> snapshot;
            lock (_lock) { snapshot = new List<BaseGame>(_games); }
            foreach (var g in snapshot)
            {
                try { Flush(g); } catch { }
            }
            try { ApplyPendingBans(); } catch { }
        }

        private static void Flush(BaseGame game)
        {
            if (game == null) return;
            if (game.GameState == eGameState.GameOver || game.GameState == eGameState.Stopped) { Unregister(game); return; }
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (string.IsNullOrWhiteSpace(conString)) return;
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    EnsureSchema(con);
                    // build state json
                    var sb = new System.Text.StringBuilder();
                    sb.Append("{\"players\":[");
                    bool first = true;
                    foreach (Player p in game.GetAllFightPlayers())
                    {
                        if (p == null || p.PlayerDetail == null) continue;
                        if (!first) sb.Append(",");
                        first = false;
                        sb.Append("{\"id\":").Append(p.PlayerDetail.PlayerCharacter.ID)
                          .Append(",\"name\":\"").Append(Esc(p.PlayerDetail.PlayerCharacter.NickName)).Append("\"")
                          .Append(",\"team\":").Append(p.Team)
                          .Append(",\"x\":").Append(p.X)
                          .Append(",\"y\":").Append(p.Y)
                          .Append(",\"hp\":").Append(p.Blood)
                          .Append(",\"maxHp\":").Append(p.MaxBlood)
                          .Append(",\"turn\":").Append(p.TurnNum)
                          .Append(",\"avatar\":").Append(LoadAvatarJson(p))
                          .Append("}");
                    }
                    sb.Append("],\"turnIndex\":").Append(game.TurnIndex).Append("}");
                    string state = sb.ToString();

                    // upsert
                    using (SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM LiveMatches WHERE RoomID=@RoomID)
    UPDATE LiveMatches SET MapName=@MapName, GameState=@GameState, StateJson=@StateJson, UpdatedAt=GETDATE() WHERE RoomID=@RoomID
ELSE
    INSERT INTO LiveMatches (RoomID, MapName, GameState, StateJson, CreatedAt, UpdatedAt) VALUES (@RoomID, @MapName, @GameState, @StateJson, GETDATE(), GETDATE());", con))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", game.RoomId);
                        cmd.Parameters.AddWithValue("@MapName", (object)(game.Map != null ? game.Map.Info.Name : "") ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@GameState", (int)game.GameState);
                        cmd.Parameters.AddWithValue("@StateJson", state);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private static void RemoveLive(BaseGame game)
        {
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (string.IsNullOrWhiteSpace(conString)) return;
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM LiveMatches WHERE RoomID=@RoomID", con))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", game.RoomId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private static void EnsureSchema()
        {
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (string.IsNullOrWhiteSpace(conString)) return;
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    EnsureSchema(con);
                }
            }
            catch { }
        }

        private static void EnsureSchema(SqlConnection con)
        {
            string sql = @"
IF OBJECT_ID('dbo.LiveMatches','U') IS NULL
CREATE TABLE dbo.LiveMatches (
    MatchID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoomID INT NOT NULL,
    MapName NVARCHAR(120) NULL,
    GameState INT NOT NULL,
    StateJson NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT(GETDATE()),
    UpdatedAt DATETIME NOT NULL DEFAULT(GETDATE())
);
IF OBJECT_ID('dbo.WebBans','U') IS NULL
CREATE TABLE dbo.WebBans (
    BanID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserID INT NOT NULL,
    Reason NVARCHAR(200) NULL,
    DurationMinutes INT NOT NULL DEFAULT(30),
    BannedAt DATETIME NOT NULL DEFAULT(GETDATE()),
    ExpiresAt DATETIME NOT NULL,
    Applied BIT NOT NULL DEFAULT(0),
    AppliedAt DATETIME NULL
);";
            using (SqlCommand cmd = new SqlCommand(sql, con)) cmd.ExecuteNonQuery();
        }

        private static void ApplyPendingBans()
        {
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (string.IsNullOrWhiteSpace(conString)) return;
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    EnsureSchema(con);
                    // get unapplied bans
                    using (SqlCommand cmd = new SqlCommand("SELECT BanID, UserID, DurationMinutes FROM WebBans WHERE Applied=0", con))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        var bans = new List<Tuple<int,int,int>>();
                        while (r.Read()) bans.Add(Tuple.Create(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2)));
                        r.Close();
                        foreach (var b in bans)
                        {
                            // find online player
                            GamePlayer gp = WorldMgr.GetPlayerById(b.Item2);
                            if (gp != null)
                            {
                                // remove from current game if playing
                                try
                                {
                                    if (gp.CurrentRoom != null && gp.CurrentRoom.Game != null)
                                    {
                                        gp.CurrentRoom.Game.RemovePlayer(gp, true);
                                    }
                                }
                                catch { }
                                // mark applied
                                using (SqlCommand up = new SqlCommand("UPDATE WebBans SET Applied=1, AppliedAt=GETDATE() WHERE BanID=@id", con))
                                {
                                    up.Parameters.AddWithValue("@id", b.Item1);
                                    up.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", " ").Replace("\r", "");
        }

        // -----------------------------------------------------------------
        //  Avatar do jogador (composição real = cloth/face/eff/head + arma)
        //  Cacheado por UserID para não consultar o banco a cada flush.
        // -----------------------------------------------------------------
        private static readonly ConcurrentDictionary<int, string> _avatarCache = new ConcurrentDictionary<int, string>();

        private static string LoadAvatarJson(Player p)
        {
            if (p == null || p.PlayerDetail == null || p.PlayerDetail.PlayerCharacter == null) return "null";
            int uid = p.PlayerDetail.PlayerCharacter.ID;
            if (uid <= 0) return "null"; // bot/NPC: sem avatar composto (usa fallback)
            string cached;
            if (_avatarCache.TryGetValue(uid, out cached)) return cached;

            string sexStr = "m";
            string head = null, cloth = null, face = null, eff = null, weaponPic = null;
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (!string.IsNullOrWhiteSpace(conString))
                {
                    using (SqlConnection con = new SqlConnection(conString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT Sex FROM Sys_Users_Detail WHERE UserID=@u", con))
                        {
                            cmd.Parameters.AddWithValue("@u", uid);
                            object r = cmd.ExecuteScalar();
                            if (r != null && r != DBNull.Value)
                                sexStr = (Convert.ToInt32(r) == 0) ? "f" : "m";
                        }
                        using (SqlCommand cmd = new SqlCommand("SELECT g.Place, sg.Pic FROM Sys_Users_Goods g JOIN Shop_Goods sg ON sg.TemplateID = g.TemplateID WHERE g.UserID=@u AND g.IsUsed=1 AND g.Place IN (0,3,4,5)", con))
                        {
                            cmd.Parameters.AddWithValue("@u", uid);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                while (r.Read())
                                {
                                    string pic = r.GetString(1);
                                    int place = r.GetInt32(0);
                                    if (place == 0) head = pic;
                                    else if (place == 3) eff = pic;
                                    else if (place == 4) cloth = pic;
                                    else if (place == 5) face = pic;
                                }
                            }
                        }
                    }
                }
                try
                {
                    ItemInfo w = p.Weapon;
                    if (w != null && w.TemplateID > 0)
                    {
                        ItemTemplateInfo t = ItemMgr.FindItemTemplate(w.TemplateID);
                        if (t != null) weaponPic = t.Pic;
                    }
                }
                catch { }
            }
            catch { }

            StringBuilder sb = new StringBuilder();
            sb.Append("{\"sex\":\"").Append(sexStr).Append("\"");
            if (!string.IsNullOrEmpty(head)) sb.Append(",\"head\":\"").Append(EscJson(head)).Append("\"");
            if (!string.IsNullOrEmpty(cloth)) sb.Append(",\"cloth\":\"").Append(EscJson(cloth)).Append("\"");
            if (!string.IsNullOrEmpty(face)) sb.Append(",\"face\":\"").Append(EscJson(face)).Append("\"");
            if (!string.IsNullOrEmpty(eff)) sb.Append(",\"eff\":\"").Append(EscJson(eff)).Append("\"");
            if (!string.IsNullOrEmpty(weaponPic)) sb.Append(",\"weapon\":\"").Append(EscJson(weaponPic)).Append("\"");
            sb.Append("}");
            string json = sb.ToString();
            _avatarCache[uid] = json;
            return json;
        }

        private static string EscJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }
    }
}
