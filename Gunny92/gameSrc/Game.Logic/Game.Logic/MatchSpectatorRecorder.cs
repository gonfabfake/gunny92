using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using Game.Logic.Phy.Maps;
using Game.Logic.Phy.Object;
using SqlDataProvider.Data;
using Bussiness.Managers;

namespace Game.Logic
{
    /// <summary>
    /// Gravador anti-cheat para observação de partidas ao vivo (painel admin "Partidas ao Vivo").
    ///
    /// A cada partida registra em [LiveMatchShots]: atirador, posição do cano (muzzle),
    /// ângulo/força, constantes físicas do tiro (gravidade, vento, arrasto, massa) e a
    /// verificação contra a tabela de ângulos permitidos da arma equipada (Property5/Property6
    /// do template = armMinAngle/armMaxAngle — o cliente legítimo NÃO consegue mirar fora desse
    /// arco, então qualquer tiro fora dele é evidência forte de hack/memória editada).
    ///
    /// Também exporta a silhueta do mapa (Tile 1-bit de colisão) como PNG em
    /// D:\site 2.0\cache\spectate\room-&lt;roomId&gt;.png para o canvas do observador desenhar
    /// terreno e trajetórias idênticos ao jogo real.
    /// </summary>
    public static class MatchSpectatorRecorder
    {
        private static readonly object _lock = new object();
        private const string ExportDir = @"D:\site 2.0\cache\spectate";

        // ---------------------------------------------------------------------
        //  Ciclo de vida da partida
        // ---------------------------------------------------------------------

        public static void OnGameStart(BaseGame game)
        {
            if (game == null) return;
            try
            {
                EnsureSchema();
                PurgeOldShots();
                ExportTerrain(game);
            }
            catch (Exception ex) { ServLog("OnGameStart error: " + ex.Message); }
        }

        public static void OnGameEnd(BaseGame game)
        {
            // Mantém a silhueta/JSON da última partida para inspeção no painel (sobrescrito no próximo jogo da sala).
            // Limpeza de registros antigos acontece em OnGameStart (PurgeOldShots).
        }

        public static void OnShot(BaseGame game, Player player, int x, int y, int force, int angle)
        {
            if (game == null || player == null) return;
            try
            {
                Map map = game.Map;
                if (map == null) return;

                // --- ângulo do terreno sob o jogador (mesma conta do cliente Flash) ---
                double playerAngle = ComputeTerrainAngle(map, player.X, player.Y);

                int dir = player.Direction >= 0 ? 1 : -1;
                // calcBombAngle() do cliente: dir>0 ? playerAngle - gunAngle : playerAngle + gunAngle - 180
                double gunAngle = dir > 0 ? playerAngle - angle : playerAngle + angle - 180;

                // --- tabela de ângulos da arma equipada (armMinAngle/armMaxAngle) ---
                int arcMin = 0, arcMax = 90;
                int weaponTemplateId = 0;
                try
                {
                    ItemInfo w = player.Weapon;
                    if (w != null)
                    {
                        weaponTemplateId = w.TemplateID;
                        ItemTemplateInfo t = ItemMgr.FindItemTemplate(weaponTemplateId);
                        if (t != null) { arcMin = t.Property5; arcMax = t.Property6; }
                    }
                }
                catch { }

                int shooterId = (player.PlayerDetail != null && player.PlayerDetail.PlayerCharacter != null)
                    ? player.PlayerDetail.PlayerCharacter.ID : 0;
                string shooterName = (player.PlayerDetail != null && player.PlayerDetail.PlayerCharacter != null
                    && !string.IsNullOrEmpty(player.PlayerDetail.PlayerCharacter.NickName))
                    ? player.PlayerDetail.PlayerCharacter.NickName : player.Name;
                bool isBot = shooterName != null && shooterName.StartsWith("[BOT]");

                // --- veredito anti-cheat ---
                // 1) Bots: nunca "hack" (IA do servidor ignora o arco por design).
                // 2) Fora do arco da arma com inclinação/virada contabilizadas = impossível no cliente => HACK.
                // 3) Reação < 120ms ao tiro anterior da sala = abaixo do reflexo humano => HACK.
                string flag = "ok";
                string reason = null;
                int reactionMs = -1;
                DateTime? prevShotAt = GetPreviousShotAt(game.RoomId);
                if (prevShotAt.HasValue)
                {
                    reactionMs = (int)Math.Max(0, (DateTime.Now - prevShotAt.Value).TotalMilliseconds);
                }
                if (isBot)
                {
                    flag = "bot";
                    reason = "bot PVE (IA do servidor)";
                }
                else if (force <= 0 || force > 2000)
                {
                    flag = "force";
                    reason = "forca fora do limite (1-2000)";
                }
                else if (gunAngle < arcMin - 1 || gunAngle > arcMax + 1)
                {
                    flag = "arc";
                    reason = "angulo efetivo " + Math.Round(gunAngle, 1).ToString("0.#") +
                             " graus fora do arco da arma (" + arcMin + "-" + arcMax + ") — impossivel no cliente";
                }
                else if (reactionMs >= 0 && reactionMs < 120)
                {
                    flag = "reaction";
                    reason = "reacao de " + reactionMs + "ms apos o tiro anterior — abaixo do reflexo humano";
                }

                // --- constantes físicas do tiro (espelho de ShootImp) ---
                BallInfo ball = player.CurrentBall;
                if (ball == null) return;
                float mass = Math.Max(1, ball.Mass);
                float gf = map.gravity * ball.Weight * mass;
                float wf = map.wind * ball.Wind;
                float af = map.airResistance * ball.DragIndex;
                double rad = angle * Math.PI / 180.0;
                double vx = Math.Cos(rad) * force;
                double vy = Math.Sin(rad) * force;

                InsertShot(game.RoomId, player.TurnNum, shooterId, shooterName, isBot, player.Team,
                           player.X, player.Y, x, y, force, angle,
                           map.wind, gf, wf, af, mass, vx, vy,
                           weaponTemplateId, (int)Math.Round(gunAngle), arcMin, arcMax, flag, reason, reactionMs);

                // terreno pode ter mudado (Dig) — exporta de novo para o canvas ficar fiel
                ExportTerrain(game);
            }
            catch (Exception ex) { ServLog("OnShot error: " + ex.Message); }
        }

        // ---------------------------------------------------------------------
        //  Ângulo do terreno — DEVE espelhar PhysicalObj.calcObjectAngle() do cliente,
        //  que calcula a inclinação média da superfície sob o jogador. Usada para
        //  recuperar o ângulo real do cano (gunAngle) enviado pelo cliente.
        // ---------------------------------------------------------------------

        private static double ComputeTerrainAngle(Map map, int x, int y)
        {
            var fwd = new List<Point>();
            var bwd = new List<Point>();
            for (int d = 1; d <= 16; d += 2)
            {
                for (int o = -10; o <= 10; o++)
                {
                    if (map.IsEmpty(x + d, y - o))
                    {
                        if (o != -10) fwd.Add(new Point(x + d, y - o));
                        break;
                    }
                }
                for (int o = -10; o <= 10; o++)
                {
                    if (map.IsEmpty(x - d, y - o))
                    {
                        if (o != -10) bwd.Add(new Point(x - d, y - o));
                        break;
                    }
                }
            }
            if (fwd.Count == 0 || bwd.Count == 0) return 0;

            double ax = x, ay = y, bx = x, by = y;
            foreach (Point p in fwd) { ax += p.X; ay += p.Y; }
            foreach (Point p in bwd) { bx += p.X; by += p.Y; }
            ax /= fwd.Count + 1; ay /= fwd.Count + 1;
            bx /= bwd.Count + 1; by /= bwd.Count + 1;

            double dx = ax - bx, dy = ay - by;
            return Math.Floor(Math.Atan2(dy, dx) * 180.0 / Math.PI);
        }

        // ---------------------------------------------------------------------
        //  Exportação da silhueta do mapa (PNG com transparência)
        // ---------------------------------------------------------------------

        private static string MapImagePath(int roomId)
        {
            return Path.Combine(ExportDir, "room-" + roomId + ".png");
        }

        private static string MapMetaPath(int roomId)
        {
            return Path.Combine(ExportDir, "room-" + roomId + ".json");
        }

        private static void ExportTerrain(BaseGame game)
        {
            Map map = game.Map;
            if (map == null) return;
            Tile ground = map.Ground ?? map.DeadTile;
            if (ground == null || ground.Width <= 0 || ground.Height <= 0) return;

            string path = MapImagePath(game.RoomId);
            Directory.CreateDirectory(ExportDir);

            int w = ground.Width, h = ground.Height;
            int bw = w / 8 + 1;
            byte[] tile = ground.Data;
            if (tile == null || tile.Length < bw * h) return;

            // sólido = #39415C (opaco), vazio = transparente
            const byte b = 92, g = 65, r = 57, a = 255;
            byte[] px = new byte[w * h * 4]; // BGRA
            for (int y = 0; y < h; y++)
            {
                int rowBase = y * bw;
                int pxRow = y * w * 4;
                for (int x = 0; x < w; x++)
                {
                    int bit = (tile[rowBase + (x >> 3)] >> (7 - (x & 7))) & 1;
                    if (bit == 1)
                    {
                        int o = pxRow + x * 4;
                        px[o] = b; px[o + 1] = g; px[o + 2] = r; px[o + 3] = a;
                    }
                }
            }

            using (Bitmap bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
            {
                Rectangle rect = new Rectangle(0, 0, w, h);
                BitmapData data = bmp.LockBits(rect, ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
                }
                finally
                {
                    bmp.UnlockBits(data);
                }
                // salva em arquivo temporário e troca o destino — evita PNG pela metade no meio de uma leitura
                string tmp = path + ".tmp";
                bmp.Save(tmp, ImageFormat.Png);
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }

            // Metadados para o observador (ID do mapa -> arte real, nome, dimensões)
            try
            {
                MapInfo info = map.Info;
                int mapId = (info != null) ? info.ID : 0;
                string mapName = (info != null) ? (info.Name ?? "") : "";
                string json = "{\"mapId\":" + mapId + ",\"mapName\":\"" + EscapeJson(mapName) + "\",\"width\":" + w + ",\"height\":" + h + "}";
                File.WriteAllText(MapMetaPath(game.RoomId), json);
            }
            catch { }
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }

        // ---------------------------------------------------------------------
        //  Persistência (SQL Server)
        // ---------------------------------------------------------------------

        public static void EnsureSchema()
        {
            string conString = ConfigurationManager.AppSettings["conString"];
            if (string.IsNullOrWhiteSpace(conString)) return;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.LiveMatchShots','U') IS NULL
CREATE TABLE dbo.LiveMatchShots (
    ShotID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoomID INT NOT NULL,
    TurnNum INT NULL,
    ShooterId INT NOT NULL,
    ShooterName NVARCHAR(80) NULL,
    IsBot BIT NULL,
    Team INT NULL,
    X INT NULL, Y INT NULL,
    ShootX INT NULL, ShootY INT NULL,
    Force INT NULL, Angle INT NULL,
    Wind FLOAT NULL,
    Gravity FLOAT NULL, WindForce FLOAT NULL, Drag FLOAT NULL, Mass FLOAT NULL,
    Vx FLOAT NULL, Vy FLOAT NULL,
    WeaponTemplateID INT NULL,
    GunAngle INT NULL, ArcMin INT NULL, ArcMax INT NULL,
    Flag NVARCHAR(16) NULL,
    HackReason NVARCHAR(220) NULL,
    ReactionMs INT NULL,
    OccurredAt DATETIME NOT NULL DEFAULT(GETDATE())
);
IF OBJECT_ID('dbo.LiveMatchShots','U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='LiveMatchShots' AND COLUMN_NAME='ReactionMs')
    ALTER TABLE LiveMatchShots ADD ReactionMs INT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_LiveMatchShots_Room')
    CREATE INDEX IX_LiveMatchShots_Room ON dbo.LiveMatchShots (RoomID, OccurredAt DESC);", con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void PurgeOldShots()
        {
            string conString = ConfigurationManager.AppSettings["conString"];
            if (string.IsNullOrWhiteSpace(conString)) return;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM LiveMatchShots WHERE OccurredAt < DATEADD(day, -30, GETDATE())", con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static DateTime? GetPreviousShotAt(int roomId)
        {
            string conString = ConfigurationManager.AppSettings["conString"];
            if (string.IsNullOrWhiteSpace(conString)) return null;
            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 OccurredAt FROM LiveMatchShots WHERE RoomID = @RoomID ORDER BY ShotID DESC", con))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomId);
                    con.Open();
                    object v = cmd.ExecuteScalar();
                    if (v == null || v == DBNull.Value) return null;
                    return (DateTime)v;
                }
            }
            catch { return null; }
        }

        private static void InsertShot(int roomId, int turnNum, int shooterId, string shooterName, bool isBot, int team,
                                       int x, int y, int shootX, int shootY, int force, int angle,
                                       float wind, float gravity, float windForce, float drag, float mass,
                                       double vx, double vy,
                                       int weaponTemplateId, int gunAngle, int arcMin, int arcMax,
                                       string flag, string reason, int reactionMs)
        {
            string conString = ConfigurationManager.AppSettings["conString"];
            if (string.IsNullOrWhiteSpace(conString)) return;
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO LiveMatchShots
(RoomID, TurnNum, ShooterId, ShooterName, IsBot, Team, X, Y, ShootX, ShootY, Force, Angle,
 Wind, Gravity, WindForce, Drag, Mass, Vx, Vy,
 WeaponTemplateID, GunAngle, ArcMin, ArcMax, Flag, HackReason, ReactionMs)
VALUES
(@RoomID, @TurnNum, @ShooterId, @ShooterName, @IsBot, @Team, @X, @Y, @ShootX, @ShootY, @Force, @Angle,
 @Wind, @Gravity, @WindForce, @Drag, @Mass, @Vx, @Vy,
 @WeaponTemplateID, @GunAngle, @ArcMin, @ArcMax, @Flag, @HackReason, @ReactionMs);", con))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomId);
                    cmd.Parameters.AddWithValue("@TurnNum", turnNum);
                    cmd.Parameters.AddWithValue("@ShooterId", shooterId);
                    cmd.Parameters.AddWithValue("@ShooterName", (object)shooterName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsBot", isBot);
                    cmd.Parameters.AddWithValue("@Team", team);
                    cmd.Parameters.AddWithValue("@X", x);
                    cmd.Parameters.AddWithValue("@Y", y);
                    cmd.Parameters.AddWithValue("@ShootX", shootX);
                    cmd.Parameters.AddWithValue("@ShootY", shootY);
                    cmd.Parameters.AddWithValue("@Force", force);
                    cmd.Parameters.AddWithValue("@Angle", angle);
                    cmd.Parameters.AddWithValue("@Wind", wind);
                    cmd.Parameters.AddWithValue("@Gravity", gravity);
                    cmd.Parameters.AddWithValue("@WindForce", windForce);
                    cmd.Parameters.AddWithValue("@Drag", drag);
                    cmd.Parameters.AddWithValue("@Mass", mass);
                    cmd.Parameters.AddWithValue("@Vx", vx);
                    cmd.Parameters.AddWithValue("@Vy", vy);
                    cmd.Parameters.AddWithValue("@WeaponTemplateID", weaponTemplateId);
                    cmd.Parameters.AddWithValue("@GunAngle", gunAngle);
                    cmd.Parameters.AddWithValue("@ArcMin", arcMin);
                    cmd.Parameters.AddWithValue("@ArcMax", arcMax);
                    cmd.Parameters.AddWithValue("@Flag", (object)flag ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HackReason", (object)reason ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ReactionMs", reactionMs >= 0 ? (object)reactionMs : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void ServLog(string message)
        {
            try { System.Diagnostics.Trace.WriteLine("[SPECTATE] " + message); } catch { }
        }
    }
}
