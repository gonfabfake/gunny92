using Game.Base.Packets;
using Game.Logic.Phy.Object;
using Game.Logic.PvEBot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Logic.Cmd
{
	[GameCommand(2, "用户开炮")]
	public class FireCommand : ICommandHandler
	{
		public void HandleCommand(BaseGame game, Player player, GSPacketIn packet)
		{
			if (player.IsAttacking)
			{
				int x = packet.ReadInt();
				int y = packet.ReadInt();
				if (player.CheckShootPoint(x, y))
				{
					int force = packet.ReadInt();
					int angle = packet.ReadInt();
					// Grava antes de executar o tiro para o bot conseguir repetir a jogada mesmo que o
					// Shoot finalize o ataque e avance o estado da batalha logo em seguida.
					BotMirrorTracker.RecordShoot(game, player, x, y, force, angle);
					ReplayRecorder.RecordShot(game, player, x, y, force, angle);
					player.Shoot(x, y, force, angle);
				}
			}
		}
	}
}
