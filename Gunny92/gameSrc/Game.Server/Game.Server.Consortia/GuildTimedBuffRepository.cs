using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Game.Server.Packets;

namespace Game.Server.Consortia
{
	internal sealed class GuildTimedBuffState
	{
		public int GuildLevel;
		public int GuildRiches;
		public int Gold;
		public int RichesOffer;
		public int Tier;
		public DateTime ExpiresAt;
		public bool IsActive { get { return Tier > 0 && ExpiresAt > DateTime.UtcNow; } }
	}

	/// <summary>SQL access for timed guild buffs. All activation debits and the buff row commit together.</summary>
	internal sealed class GuildTimedBuffRepository
	{
		private readonly string connectionString;

		public GuildTimedBuffRepository()
		{
			connectionString = ConfigurationManager.AppSettings["conString"];
			if (String.IsNullOrEmpty(connectionString)) throw new ConfigurationErrorsException("AppConfig conString is missing.");
		}

		public GuildTimedBuffState Read(int userId, int guildId)
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			using (SqlCommand command = new SqlCommand(@"
SELECT c.Level, c.Riches, d.Gold, d.RichesOffer,
       ISNULL(b.Tier, 0) AS Tier, ISNULL(b.ExpiresAt, CONVERT(datetime2(0), '19000101')) AS ExpiresAt
FROM dbo.Consortia c
JOIN dbo.Sys_Users_Detail d ON d.UserID = @UserID AND d.ConsortiaID = c.ConsortiaID
LEFT JOIN dbo.GuildTimedBuff b ON b.GuildID = c.ConsortiaID
WHERE c.ConsortiaID = @GuildID;", connection))
			{
				command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
				command.Parameters.Add("@GuildID", SqlDbType.Int).Value = guildId;
				connection.Open();
				using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
				{
					if (!reader.Read()) return null;
					return new GuildTimedBuffState {
						GuildLevel = reader.GetInt32(0), GuildRiches = reader.GetInt32(1), Gold = reader.GetInt32(2),
						RichesOffer = reader.GetInt32(3), Tier = Convert.ToInt32(reader.GetValue(4)),
						ExpiresAt = DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc)
					};
				}
			}
		}

		public bool TryActivate(int userId, int guildId, int tier, DateTime nowUtc, out GuildTimedBuffState state, out string error)
		{
			state = null;
			error = "Guild buff activation failed.";
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				connection.Open();
				try
				{
					using (SqlCommand preflight = new SqlCommand("SELECT CASE WHEN OBJECT_ID(N'dbo.GuildTimedBuff', N'U') IS NULL THEN 0 ELSE 1 END;", connection))
					{
						if (Convert.ToInt32(preflight.ExecuteScalar()) != 1)
						{
							error = "Guild timed buff table is unavailable.";
							return false;
						}
					}
				}
				catch (SqlException)
				{
					error = "Guild timed buff table is unavailable.";
					return false;
				}
				using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
				{
				try
					{
						int guildLevel, guildRiches, gold, richesOffer, dutyLevel;
						DateTime buffEnd;
						using (SqlCommand command = new SqlCommand(@"
						SELECT c.Level, c.Riches, d.Gold, d.RichesOffer,
							       CASE WHEN EXISTS (SELECT 1 FROM dbo.Consortia_Users cu
					               JOIN dbo.Consortia_Duty cd ON cd.DutyID = cu.DutyID AND cd.ConsortiaID = cu.ConsortiaID
					               WHERE cu.UserID = @UserID AND cu.ConsortiaID = c.ConsortiaID AND cd.[Level] <= 2) THEN 1 ELSE 0 END,
       ISNULL(b.ExpiresAt, CONVERT(datetime2(0), '19000101'))
FROM dbo.Consortia c WITH (UPDLOCK, HOLDLOCK)
JOIN dbo.Sys_Users_Detail d WITH (UPDLOCK, HOLDLOCK) ON d.UserID = @UserID AND d.ConsortiaID = c.ConsortiaID
LEFT JOIN dbo.GuildTimedBuff b WITH (UPDLOCK, HOLDLOCK) ON b.GuildID = c.ConsortiaID
WHERE c.ConsortiaID = @GuildID;", connection, transaction))
						{
							command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
							command.Parameters.Add("@GuildID", SqlDbType.Int).Value = guildId;
							using (SqlDataReader reader = command.ExecuteReader(CommandBehavior.SingleRow))
							{
								if (!reader.Read()) { error = "Guild/member not found."; transaction.Rollback(); return false; }
								guildLevel = reader.GetInt32(0); guildRiches = reader.GetInt32(1); gold = reader.GetInt32(2);
								richesOffer = reader.GetInt32(3); dutyLevel = Convert.ToInt32(reader.GetValue(4));
								buffEnd = DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc);
							}
						}
						int hp, other, honorCost, goldCost; DateTime end; string ruleError;
						// A autorização depende do nível persistido do cargo, não de _9_ConsortiaUp.
						bool hasLeaderOrVicePermission = dutyLevel <= 2;
						if (!GuildBuffRules.TryCalculate(tier, guildLevel, hasLeaderOrVicePermission, richesOffer, buffEnd, nowUtc,
							out hp, out other, out honorCost, out goldCost, out end, out ruleError))
						{ error = ruleError; transaction.Rollback(); return false; }
						if (guildRiches < honorCost || gold < goldCost)
						{ error = "Insufficient guild honor or Gold."; transaction.Rollback(); return false; }
						using (SqlCommand debitHonor = new SqlCommand("UPDATE dbo.Consortia SET Riches = Riches - @Honor WHERE ConsortiaID = @GuildID AND Riches >= @Honor; SELECT @@ROWCOUNT;", connection, transaction))
						{
							debitHonor.Parameters.Add("@Honor", SqlDbType.Int).Value = honorCost;
							debitHonor.Parameters.Add("@GuildID", SqlDbType.Int).Value = guildId;
							if (Convert.ToInt32(debitHonor.ExecuteScalar()) != 1) { error = "Insufficient guild honor."; transaction.Rollback(); return false; }
						}
						using (SqlCommand debitGold = new SqlCommand("UPDATE dbo.Sys_Users_Detail SET Gold = Gold - @Gold WHERE UserID = @UserID AND ConsortiaID = @GuildID AND Gold >= @Gold; SELECT @@ROWCOUNT;", connection, transaction))
						{
							debitGold.Parameters.Add("@Gold", SqlDbType.Int).Value = goldCost;
							debitGold.Parameters.Add("@GuildID", SqlDbType.Int).Value = guildId;
							debitGold.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
							if (Convert.ToInt32(debitGold.ExecuteScalar()) != 1) { error = "Insufficient Gold."; transaction.Rollback(); return false; }
						}
						using (SqlCommand save = new SqlCommand(@"DECLARE @SavedRows int;
IF EXISTS (SELECT 1 FROM dbo.GuildTimedBuff WITH (UPDLOCK, HOLDLOCK) WHERE GuildID = @GuildID)
BEGIN
	UPDATE dbo.GuildTimedBuff SET Tier = @Tier, ActivatedByUserID = @UserID, ActivatedAt = @Now, ExpiresAt = @End WHERE GuildID = @GuildID;
	SET @SavedRows = @@ROWCOUNT;
END
ELSE
BEGIN
	INSERT dbo.GuildTimedBuff (GuildID, Tier, ActivatedByUserID, ActivatedAt, ExpiresAt) VALUES (@GuildID, @Tier, @UserID, @Now, @End);
	SET @SavedRows = @@ROWCOUNT;
END;
SELECT @SavedRows;", connection, transaction))
						{
							save.Parameters.Add("@GuildID", SqlDbType.Int).Value = guildId;
							save.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
							save.Parameters.Add("@Tier", SqlDbType.TinyInt).Value = tier;
							save.Parameters.Add("@Now", SqlDbType.DateTime2).Value = nowUtc;
							save.Parameters.Add("@End", SqlDbType.DateTime2).Value = end;
							if (Convert.ToInt32(save.ExecuteScalar()) != 1)
							{
								error = "Guild timed buff could not be saved.";
								transaction.Rollback();
								return false;
							}
						}
						transaction.Commit();
						state = new GuildTimedBuffState { GuildLevel = guildLevel, GuildRiches = guildRiches - honorCost, Gold = gold - goldCost, RichesOffer = richesOffer, Tier = tier, ExpiresAt = end };
						return true;
					}
					catch
					{
						try { transaction.Rollback(); } catch { }
						throw;
					}
				}
			}
		}
	}
}
