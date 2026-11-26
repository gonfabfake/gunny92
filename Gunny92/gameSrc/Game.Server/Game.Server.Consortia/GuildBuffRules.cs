using System;

namespace Game.Server.Consortia
{
	/// <summary>
	/// Regras puras para validar e calcular um tier de guild buff.
	/// A camada chamadora deve persistir/consumir os valores somente após sucesso.
	/// </summary>
	public static class GuildBuffRules
	{
		public static bool TryCalculate(
			int tier,
			int guildLevel,
			bool hasLeaderOrVicePermission,
			int richesOffer,
			DateTime buffEnd,
			DateTime now,
			out int hpPercent,
			out int otherStatsPercent,
			out int honorCost,
			out int activatorGoldCost,
			out DateTime end,
			out string error)
		{
			hpPercent = 0;
			otherStatsPercent = 0;
			honorCost = 0;
			activatorGoldCost = 0;
			end = DateTime.MinValue;
			error = null;

			if (tier < 1 || tier > 9)
			{
				error = "Tier deve estar entre 1 e 9.";
				return false;
			}
			if (tier > guildLevel)
			{
				error = "Tier não pode exceder o nível da guild.";
				return false;
			}
			if (!hasLeaderOrVicePermission)
			{
				error = "Permissão para ativar o buff não concedida.";
				return false;
			}
			if (richesOffer <= 0)
			{
				error = "RichesOffer deve ser maior que zero.";
				return false;
			}
			if (buffEnd > now)
			{
				error = "O buff atual ainda não expirou.";
				return false;
			}

			hpPercent = tier;
			otherStatsPercent = Math.Min(3 * tier, 12);
			honorCost = 3000 + (tier - 1) * 4000;
			activatorGoldCost = 20000 + (tier - 1) * 7500;
			end = now.AddDays(7);
			return true;
		}
	}
}
