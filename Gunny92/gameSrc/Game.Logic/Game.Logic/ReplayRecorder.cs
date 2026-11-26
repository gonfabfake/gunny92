using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using Game.Logic.Phy.Object;
using Newtonsoft.Json;

namespace Game.Logic
{
    /// <summary>
    /// Grava replays das partidas (PVP e PVE) para auditoria anti-cheat no painel admin.
    /// Captura por turno: atirador, posição, ângulo, força, vento, alvo, dano e estatísticas.
    /// </summary>
    public static class ReplayRecorder
    {
        private static readonly object _lock = new object();
        private static readonly Dictionary<int, ReplayBuffer> _buffers = new Dictionary<int, ReplayBuffer>();

        public static void BeginGame(BaseGame game)
        {
            if (game == null) return;
            try
            {
                var buf = new ReplayBuffer
                {
                    GameId = game.Id,
                    RoomId = game.RoomId,
                    RoomType = game.RoomType,
                    GameType = game.GameType,
                    MapId = (game.Map != null) ? game.Map.Info.ID : 0,
                    MapName = (game.Map != null) ? game.Map.Info.Name : "",
                    StartTime = DateTime.Now
                };
                // jogadores
                foreach (Player p in game.GetAllFightPlayers())
                {
                    if (p == null || p.PlayerDetail == null) continue;
                    buf.Players.Add(new ReplayPlayer
                    {
                        Id = p.PlayerDetail.PlayerCharacter.ID,
                        Name = p.PlayerDetail.PlayerCharacter.NickName,
                        Team = p.Team,
                        MaxBlood = p.MaxBlood
                    });
                }
                lock (_lock) { _buffers[game.Id] = buf; }
            }
            catch { }
        }

        public static void RecordShot(BaseGame game, Player player, int x, int y, int force, int angle)
        {
            if (game == null || player == null) return;
            try
            {
                ReplayBuffer buf;
                lock (_lock) { if (!_buffers.TryGetValue(game.Id, out buf)) return; }
                float wind = 0f;
                try { if (game.Map != null) wind = game.Map.wind; } catch { }
                buf.Shots.Add(new ReplayShot
                {
                    TurnNum = player.TurnNum,
                    ShooterId = (player.PlayerDetail != null) ? player.PlayerDetail.PlayerCharacter.ID : 0,
                    ShooterName = (player.PlayerDetail != null) ? player.PlayerDetail.PlayerCharacter.NickName : player.Name,
                    IsBot = (player.PlayerDetail != null && player.PlayerDetail.PlayerCharacter != null && player.PlayerDetail.PlayerCharacter.NickName != null && player.PlayerDetail.PlayerCharacter.NickName.StartsWith("[BOT]")),
                    ShooterX = player.X,
                    ShooterY = player.Y,
                    ShootX = x,
                    ShootY = y,
                    Force = force,
                    Angle = angle,
                    Wind = wind,
                    Time = DateTime.Now
                });
            }
            catch { }
        }

        public static void RecordTarget(BaseGame game, Player player, Living target)
        {
            if (game == null || player == null || target == null) return;
            try
            {
                ReplayBuffer buf;
                lock (_lock) { if (!_buffers.TryGetValue(game.Id, out buf)) return; }
                // anexar alvo ao último tiro desse atirador sem alvo
                var shot = buf.Shots.LastOrDefault(s => s.ShooterId == ((player.PlayerDetail != null) ? player.PlayerDetail.PlayerCharacter.ID : 0) && s.TargetId == 0);
                if (shot != null)
                {
                    shot.TargetId = target.Id;
                    shot.TargetName = target.Name;
                    shot.TargetX = target.X;
                    shot.TargetY = target.Y;
                }
            }
            catch { }
        }

        public static void EndGame(BaseGame game, int winTeam)
        {
            if (game == null) return;
            ReplayBuffer buf;
            lock (_lock)
            {
                if (!_buffers.TryGetValue(game.Id, out buf)) return;
                _buffers.Remove(game.Id);
            }
            try
            {
                buf.EndTime = DateTime.Now;
                buf.WinnerTeam = winTeam;
                // atualizar stats dos jogadores
                foreach (Player p in game.GetAllFightPlayers())
                {
                    if (p == null || p.PlayerDetail == null) continue;
                    var rp = buf.Players.FirstOrDefault(x => x.Id == p.PlayerDetail.PlayerCharacter.ID);
                    if (rp == null) continue;
                    rp.Score = p.PlayerDetail.PlayerCharacter.Grade;
                    rp.TotalDamage = p.TotalDamagePlayer;
                    rp.Kills = p.TotalKill;
                    rp.Shots = p.TotalShootCount;
                }
                // suspicion score
                var flags = new List<string>();
                int score = 0;
                foreach (var pl in buf.Players)
                {
                    if (pl.Shots >= 5)
                    {
                        // precisão alta demais (sem dados de hit, usar dano/tiro)
                        double dmgPerShot = pl.Shots > 0 ? (double)pl.TotalDamage / pl.Shots : 0;
                        if (dmgPerShot > 5000) { score += 20; flags.Add(pl.Name + ":dano/tiro alto"); }
                    }
                }
                // tiros com força/ângulo idênticos repetidos (bot-like)
                var groups = buf.Shots.GroupBy(s => s.Force + ":" + s.Angle).Where(g => g.Count() >= 4).ToList();
                if (groups.Count > 0) { score += 15; flags.Add("tiros repetidos (força+ângulo)"); }
                // tempo de reação muito curto: tiros disparados < 1s após início de turno não é medido aqui; placeholder
                if (score > 100) score = 100;

                string json = JsonConvert.SerializeObject(buf, Formatting.None);
                Persist(buf, score, string.Join("; ", flags), json);
                GameEventHooks.NotifyEnded(game);
            }
            catch (Exception ex)
            {
                try { BaseGame.log?.Error("[REPLAY] EndGame error: " + ex.Message); } catch { }
            }
        }

        private static void Persist(ReplayBuffer buf, int score, string flags, string json)
        {
            try
            {
                string conString = ConfigurationManager.AppSettings["conString"];
                if (string.IsNullOrWhiteSpace(conString)) return;
                using (SqlConnection con = new SqlConnection(conString))
                {
                    con.Open();
                    EnsureSchema(con);
                    using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO GameReplays (RoomID, GameType, RoomType, MapID, MapName, StartTime, EndTime, WinnerTeam, PlayerCount, SuspicionScore, SuspicionFlags, ReplayData)
VALUES (@RoomID, @GameType, @RoomType, @MapID, @MapName, @StartTime, @EndTime, @WinnerTeam, @PlayerCount, @SuspicionScore, @SuspicionFlags, @ReplayData);", con))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", buf.RoomId);
                        cmd.Parameters.AddWithValue("@GameType", (int)buf.GameType);
                        cmd.Parameters.AddWithValue("@RoomType", (int)buf.RoomType);
                        cmd.Parameters.AddWithValue("@MapID", buf.MapId);
                        cmd.Parameters.AddWithValue("@MapName", (object)buf.MapName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@StartTime", buf.StartTime);
                        cmd.Parameters.AddWithValue("@EndTime", buf.EndTime);
                        cmd.Parameters.AddWithValue("@WinnerTeam", buf.WinnerTeam);
                        cmd.Parameters.AddWithValue("@PlayerCount", buf.Players.Count);
                        cmd.Parameters.AddWithValue("@SuspicionScore", score);
                        cmd.Parameters.AddWithValue("@SuspicionFlags", (object)flags ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ReplayData", json);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                try { BaseGame.log?.Error("[REPLAY] Persist error: " + ex.Message); } catch { }
            }
        }

        private static void EnsureSchema(SqlConnection con)
        {
            string sql = @"
IF OBJECT_ID('dbo.GameReplays','U') IS NULL
CREATE TABLE dbo.GameReplays (
    ReplayID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoomID INT NOT NULL,
    GameType INT NOT NULL,
    RoomType INT NOT NULL,
    MapID INT NOT NULL,
    MapName NVARCHAR(120) NULL,
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    WinnerTeam INT NOT NULL,
    PlayerCount INT NOT NULL,
    SuspicionScore INT NOT NULL DEFAULT(0),
    SuspicionFlags NVARCHAR(500) NULL,
    ReplayData NVARCHAR(MAX) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT(GETDATE())
);";
            using (SqlCommand cmd = new SqlCommand(sql, con)) cmd.ExecuteNonQuery();
        }

        // ---- DTOs ----
        public class ReplayBuffer
        {
            public int GameId;
            public int RoomId;
            public eRoomType RoomType;
            public eGameType GameType;
            public int MapId;
            public string MapName;
            public DateTime StartTime;
            public DateTime EndTime;
            public int WinnerTeam;
            public List<ReplayPlayer> Players = new List<ReplayPlayer>();
            public List<ReplayShot> Shots = new List<ReplayShot>();
        }
        public class ReplayPlayer
        {
            public int Id;
            public string Name;
            public int Team;
            public int Score;
            public int TotalDamage;
            public int Kills;
            public int Shots;
            public int MaxBlood;
        }
        public class ReplayShot
        {
            public int TurnNum;
            public int ShooterId;
            public string ShooterName;
            public bool IsBot;
            public int ShooterX, ShooterY;
            public int ShootX, ShootY;
            public int Force, Angle;
            public float Wind;
            public int TargetId;
            public string TargetName;
            public int TargetX, TargetY;
            public DateTime Time;
        }
    }
}
