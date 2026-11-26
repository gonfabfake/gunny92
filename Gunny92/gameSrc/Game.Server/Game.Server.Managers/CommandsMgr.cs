using System.Collections.Generic;
using Bussiness;

namespace Game.Server.Managers
{
	public class CommandsMgr
	{
		private static Dictionary<int, List<string>> Commands;

		public static bool CheckAdmin(int UserID, string Command)
		{
			if (Commands == null || string.IsNullOrWhiteSpace(Command) || !Commands.TryGetValue(UserID, out List<string> commands))
			{
				return false;
			}
			foreach (string allowedCommand in commands)
			{
				if (string.Equals(allowedCommand?.Trim(), Command.Trim(), System.StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		public static bool Init()
		{
			Commands = new PlayerBussiness().LoadCommands();
			if (Commands != null)
			{
				return Commands.Count > 0;
			}
			return false;
		}
	}
}
