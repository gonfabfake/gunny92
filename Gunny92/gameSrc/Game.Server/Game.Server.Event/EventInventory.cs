using System;
using System.Reflection;
using Bussiness.Managers;
using Game.Server.GameObjects;
using log4net;
using SqlDataProvider.Data;

namespace Game.Server.Event
{
	public class EventInventory
	{
		private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		private object m_lock;

		private GamePlayer m_player;

		public EventInventory(GamePlayer player)
		{
			m_player = player;
			m_lock = new object();
		}

		public void LoadFromDatabase()
		{
			lock (m_lock)
			{
				int activeCount = 0;
				foreach (EventLiveInfo eventL in EventLiveMgr.GetAllEventInfo())
				{
					// FIX 2026-11-08: antes Start<Now<End estrito escondia
					// eventos na borda e permanentes; agora usa IsActive
					// (bordas inclusivas, Start==End = permanente).
					if (eventL.IsActive)
					{
						EventCondition.CreateCondition(eventL, m_player);
						activeCount++;
					}
					else if (log.IsDebugEnabled)
					{
						log.Debug(string.Format("EventLive {0} inativo (Start={1} End={2})", eventL.EventID, eventL.StartDate, eventL.EndDate));
					}
				}
				if (log.IsInfoEnabled)
					log.Info(string.Format("EventInventory player {0}: {1} EventLive ativo(s).", m_player.PlayerCharacter.ID, activeCount));
			}
		}
	}
}
