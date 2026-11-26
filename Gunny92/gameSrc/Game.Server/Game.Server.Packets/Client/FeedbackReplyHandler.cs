using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using Bussiness;
using Game.Base.Packets;
using Game.Server.Packets;

namespace Game.Server.Packets.Client
{
    [PacketHandler((int)ePackageType.FEEDBACK_REPLY, "Feedback/Suporte do jogo")]
    public class FeedbackReplyHandler : IPacketHandler
    {
        public int HandlePacket(GameClient client, GSPacketIn packet)
        {
            try
            {
                List<string> parts = new List<string>();
                while (packet.DataLeft >= 2 && parts.Count < 12)
                {
                    int oldOffset = packet.Offset;
                    try
                    {
                        string value = packet.ReadString();
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            parts.Add(value.Trim());
                        }
                    }
                    catch
                    {
                        packet.Offset = oldOffset;
                        break;
                    }
                }

                string subject = parts.Count > 0 ? SafeLimit(parts[0], 120) : "Report enviado pelo jogo";
                string message = parts.Count > 1 ? string.Join("\n", parts.ToArray(), 1, parts.Count - 1) : "Report enviado pelo feedback do jogo.";
                int ticketId = CreateTicket(client.Player.PlayerCharacter.ID, subject, message);
                client.Player.SendMessage($"[SUPORTE] Report recebido no site. Chamado #{ticketId} aberto.");
            }
            catch (Exception ex)
            {
                GameServer.log.Error("FeedbackReplyHandler", ex);
                client.Player?.SendMessage("[SUPORTE] Não foi possível enviar o report agora. Use o suporte no site.");
            }

            return 0;
        }

        private static int CreateTicket(int userId, string subject, string message)
        {
            string conString = ConfigurationManager.AppSettings["conString"];
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                EnsureSchema(con);
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    int ticketId;
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO WebSupportTickets (UserID, Subject, Status) VALUES (@UserID, @Subject, 'open'); SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tran))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Subject", SafeLimit(subject, 120));
                        ticketId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("INSERT INTO WebSupportMessages (TicketID, SenderUserID, SenderRole, MessageText) VALUES (@TicketID, @SenderUserID, 'player', @MessageText);", con, tran))
                    {
                        cmd.Parameters.AddWithValue("@TicketID", ticketId);
                        cmd.Parameters.AddWithValue("@SenderUserID", userId);
                        cmd.Parameters.AddWithValue("@MessageText", message);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                    return ticketId;
                }
            }
        }

        private static void EnsureSchema(SqlConnection con)
        {
            string sql = @"
IF OBJECT_ID('dbo.WebSupportTickets','U') IS NULL
    CREATE TABLE dbo.WebSupportTickets (
        TicketID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        Subject NVARCHAR(120) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_WebSupportTickets_Status DEFAULT('open'),
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_WebSupportTickets_Created DEFAULT(GETDATE()),
        UpdatedDate DATETIME NOT NULL CONSTRAINT DF_WebSupportTickets_Updated DEFAULT(GETDATE()),
        ClosedDate DATETIME NULL,
        LastAdminID INT NULL
    );
IF OBJECT_ID('dbo.WebSupportMessages','U') IS NULL
    CREATE TABLE dbo.WebSupportMessages (
        MessageID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TicketID INT NOT NULL,
        SenderUserID INT NOT NULL,
        SenderRole NVARCHAR(20) NOT NULL,
        MessageText NVARCHAR(MAX) NOT NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_WebSupportMessages_Created DEFAULT(GETDATE()),
        CONSTRAINT FK_WebSupportMessages_Ticket FOREIGN KEY (TicketID) REFERENCES dbo.WebSupportTickets(TicketID)
    );";
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static string SafeLimit(string value, int max)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            value = value.Trim();
            return value.Length <= max ? value : value.Substring(0, max);
        }
    }
}
