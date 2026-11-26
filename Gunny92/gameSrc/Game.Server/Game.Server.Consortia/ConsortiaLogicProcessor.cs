using System;
using System.Reflection;
using Game.Base.Packets;
using Game.Server.Consortia.Handle;
using Game.Server.GameObjects;
using Game.Server.Packets;
using log4net;

namespace Game.Server.Consortia
{
	[ConsortiaProcessorAtribute(99, "礼堂逻辑")]
	public class ConsortiaLogicProcessor : AbstractConsortiaProcessor
	{
		private static readonly ILog ilog_0;

		private ConsortiaHandleMgr consortiaHandleMgr_0;

		public ConsortiaLogicProcessor()
		{
			consortiaHandleMgr_0 = new ConsortiaHandleMgr();
		}

		public override void OnGameData(GamePlayer player, GSPacketIn packet)
		{
			int packageCode = -1;
			try
			{
				if (packet == null || packet.DataLeft < 4)
				{
					Console.WriteLine("ConsortiaLogicProcessor received a truncated package type.");
					return;
				}

				packageCode = packet.ReadInt();
				ConsortiaPackageType consortiaPackageType = (ConsortiaPackageType)packageCode;
				IConsortiaCommandHadler consortiaCommandHadler = consortiaHandleMgr_0.LoadCommandHandler(packageCode);
				if (consortiaCommandHadler != null)
				{
					consortiaCommandHadler.CommandHandler(player, packet);
					return;
				}
				Console.WriteLine("ConsortiaLogicProcessor unknown package type {0}; package discarded.", packageCode);
			}
			catch (Exception ex)
			{
				Console.WriteLine("______________ERROR______________");
				Console.WriteLine("ConsortiaLogicProcessor PackageType {0} failed! Log: {1}", packageCode, ex);
				Console.WriteLine("_______________END_______________");
			}
		}

		static ConsortiaLogicProcessor()
		{
			ilog_0 = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
		}
	}
}
