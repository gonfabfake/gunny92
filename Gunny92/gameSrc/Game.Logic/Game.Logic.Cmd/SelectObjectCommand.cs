using Game.Base.Packets;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;

namespace Game.Logic.Cmd
{
	[GameCommand(138, "副武器")]
	public class SelectObjectCommand : ICommandHandler
	{
		public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
		{
			int firstId = packet.ReadInt();
			int secondId = packet.ReadInt();
			BotMirrorTracker.RecordSelectedTarget(game, player, firstId, secondId);
			Living target = null;
			try
			{
				int tid = (firstId > 0) ? firstId : secondId;
				foreach (Living l in game.GetAllFightPlayers()) { if (l.Id == tid) { target = l; break; } }
				if (target == null)
				{
					foreach (Living l in game.FindAllNpcLiving()) { if (l.Id == tid) { target = l; break; } }
				}
			}
			catch { }
			if (target != null) ReplayRecorder.RecordTarget(game, player, target);
		}
	}
}
