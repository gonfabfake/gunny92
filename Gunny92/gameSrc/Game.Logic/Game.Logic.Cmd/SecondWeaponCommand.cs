using Game.Base.Packets;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;

namespace Game.Logic.Cmd
{
	[GameCommand(84, "副武器")]
	public class SecondWeaponCommand : ICommandHandler
	{
		public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
		{
			if (player.DeputyWeapon == null || player.DeputyWeapon.Template == null)
			{
				return;
			}
			int secondWeaponType = player.DeputyWeapon.Template.Property3;
			player.UseSecondWeapon();
			BotMirrorTracker.RecordSecondWeapon(game, player, secondWeaponType);
			GSPacketIn pkg = new GSPacketIn(91);
			pkg.WriteByte(84);
			pkg.WriteInt(player.deputyWeaponCount);
			player.PlayerDetail.SendTCP(pkg);
		}
	}
}
