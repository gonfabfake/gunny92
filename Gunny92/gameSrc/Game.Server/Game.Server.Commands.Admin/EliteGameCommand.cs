using System;
using Game.Base;
using Game.Server.Managers.EliteGame;

namespace Game.Server.Commands.Admin
{
	[Cmd("@elite", ePrivLevel.Admin, "Controle manual do Torneio Elite", new string[]
	{
		"   @elite status",
		"   @elite score [reset]        : abre o modo pontuação manualmente",
		"   @elite 16|8|4|2             : abre rodada champion TOP informada",
		"   @elite invite               : reenvia convite da rodada champion atual",
		"   @elite finish               : finaliza o champion e fecha",
		"   @elite close                : fecha o Elite"
	})]
	public class EliteGameCommand : AbstractCommandHandler, ICommandHandler
	{
		public bool OnCommand(BaseClient client, string[] args)
		{
			if (args.Length < 2)
			{
				DisplaySyntax(client);
				return true;
			}

			string option = args[1].ToLowerInvariant();
			try
			{
				switch (option)
				{
					case "status":
						DisplayMessage(client, EliteGameMgr.ManualStatus());
						return true;

				case "score":
						DisplayMessage(client, EliteGameMgr.ManualStartScore(HasArg(args, "reset") || HasArg(args, "/reset")));
						return true;

					case "16":
					case "8":
					case "4":
					case "2":
						DisplayMessage(client, EliteGameMgr.ManualStartChampionRound(int.Parse(option)));
						return true;

					case "invite":
						DisplayMessage(client, EliteGameMgr.ManualInviteCurrentRound());
						return true;

					case "finish":
						DisplayMessage(client, EliteGameMgr.ManualFinishChampion());
						return true;

					case "close":
						DisplayMessage(client, EliteGameMgr.ManualClose());
						return true;
				}
			}
			catch (Exception ex)
			{
				DisplayMessage(client, "Erro ao executar comando Elite: " + ex.Message);
				return false;
			}

			DisplaySyntax(client);
			return true;
		}

		private static bool HasArg(string[] args, string expected)
		{
			for (int i = 2; i < args.Length; i++)
			{
				if (string.Equals(args[i], expected, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		}
	}
}
