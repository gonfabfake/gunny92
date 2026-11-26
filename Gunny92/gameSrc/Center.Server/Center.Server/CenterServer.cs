using Bussiness;
using Bussiness.Managers;
using Bussiness.Protocol;
using Center.Server.Managers;
using Center.Server.Statics;
using Game.Base;
using Game.Base.Events;
using Game.Base.Packets;
using Game.Server.Managers;
using log4net;
using log4net.Config;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;

namespace Center.Server
{
    public class CenterServer : BaseServer
	{
		private bool _aSSState;

		private CenterServerConfig _config;

		private bool _dailyAwardState;

		private static CenterServer _instance;

		private readonly int awardTime = 20;

		private bool boss = true;

		private bool close = true;

		private string Edition = "2612558";

		private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		private int TimeOpenWorldBoss = int.Parse(ConfigurationManager.AppSettings["TimeOpenWorldBoss"]);

		private int TimeCloseWorldBoss = int.Parse(ConfigurationManager.AppSettings["TimeCloseWorldBoss"]);

		private Timer m_autoReloadTimer;

		private Timer m_xmlAutoBuildTimer;

		private Timer m_consortiaboss;

		private Timer m_loginLapseTimer;

		private Timer m_saveDBTimer;

		private Timer m_saveRecordTimer;

		private Timer m_scanAuction;

		private Timer m_scanConsortia;

		private Timer m_scanMail;

		private Timer m_sytemNotice;

		private Timer m_worldEvent;

		private static readonly eReloadType[] AutoReloadTypes = Array.FindAll((eReloadType[])Enum.GetValues(typeof(eReloadType)), t => t != eReloadType.server);

		private int minute = 5;

		private DateTime minute1;

		private Random rand = new Random();

		public bool ASSState
		{
			get
			{
				return _aSSState;
			}
			set
			{
				_aSSState = value;
			}
		}

		public bool DailyAwardState
		{
			get
			{
				return _dailyAwardState;
			}
			set
			{
				_dailyAwardState = value;
			}
		}

		public static CenterServer Instance => _instance;

		public CenterServer(CenterServerConfig config)
		{
			_config = config;
			LoadConfig();
		}

		public bool AvailTime(DateTime startTime, int min)
		{
			int num = min - (int)(DateTime.Now - startTime).TotalMinutes;
			return num > 0;
		}

		public static void CreateInstance(CenterServerConfig config)
		{
			if (Instance == null)
			{
				FileInfo configFile = new FileInfo(config.LogConfigFile);
				if (!configFile.Exists)
				{
					ResourceUtil.ExtractResource(configFile.Name, configFile.FullName, Assembly.GetAssembly(typeof(CenterServer)));
				}
				XmlConfigurator.ConfigureAndWatch(configFile);
				_instance = new CenterServer(config);
			}
		}

		private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			log.Fatal("Unhandled exception!\n" + e.ExceptionObject.ToString());
			if (e.IsTerminating)
			{
				LogManager.Shutdown();
			}
		}

		public void DisposeGlobalTimers()
		{
			if (m_saveDBTimer != null)
			{
				m_saveDBTimer.Dispose();
			}
			if (m_loginLapseTimer != null)
			{
				m_loginLapseTimer.Dispose();
			}
			if (m_saveRecordTimer != null)
			{
				m_saveRecordTimer.Dispose();
			}
			if (m_scanAuction != null)
			{
				m_scanAuction.Dispose();
			}
			if (m_scanMail != null)
			{
				m_scanMail.Dispose();
			}
			if (m_scanConsortia != null)
			{
				m_scanConsortia.Dispose();
			}
			if (m_worldEvent != null)
			{
				m_worldEvent.Dispose();
			}
			if (m_sytemNotice != null)
			{
				m_sytemNotice.Dispose();
			}
			if (m_consortiaboss != null)
			{
				m_consortiaboss.Dispose();
			}
		}

		public new ServerClient[] GetAllClients()
		{
			ServerClient[] array = null;
			lock (_clients.SyncRoot)
			{
				array = new ServerClient[_clients.Count];
				_clients.Keys.CopyTo(array, 0);
			}
			return array;
		}

		protected override BaseClient GetNewClient()
		{
			return new ServerClient(this);
		}

		protected bool InitComponent(bool componentInitState, string text)
		{
			log.Info(text + ": " + componentInitState);
			if (!componentInitState)
			{
				Stop();
			}
			return componentInitState;
		}

		public bool InitGlobalTimers()
		{
			int dueTime = _config.SaveIntervalInterval * 60 * 1000;
			if (m_saveDBTimer == null)
			{
				m_saveDBTimer = new Timer(SaveTimerProc, null, dueTime, dueTime);
			}
			else
			{
				m_saveDBTimer.Change(dueTime, dueTime);
			}
			dueTime = _config.SystemNoticeInterval * 60 * 1000;
			if (m_sytemNotice == null)
			{
				m_sytemNotice = new Timer(SystemNoticeTimerProc, null, dueTime, dueTime);
			}
			else
			{
				m_sytemNotice.Change(dueTime, dueTime);
			}
			dueTime = _config.LoginLapseInterval * 60 * 1000;
			if (m_loginLapseTimer == null)
			{
				m_loginLapseTimer = new Timer(LoginLapseTimerProc, null, dueTime, dueTime);
			}
			else
			{
				m_loginLapseTimer.Change(dueTime, dueTime);
			}
			dueTime = _config.SaveRecordInterval * 60 * 1000;
			if (m_saveRecordTimer == null)
			{
				m_saveRecordTimer = new Timer(SaveRecordProc, null, dueTime, dueTime);
			}
			else
			{
				m_saveRecordTimer.Change(dueTime, dueTime);
			}
			dueTime = _config.ScanAuctionInterval * 60 * 1000;
			if (m_scanAuction == null)
			{
				m_scanAuction = new Timer(ScanAuctionProc, null, dueTime, dueTime);
			}
			else
			{
				m_scanAuction.Change(dueTime, dueTime);
			}
			dueTime = _config.ScanMailInterval * 60 * 1000;
			if (m_scanMail == null)
			{
				m_scanMail = new Timer(ScanMailProc, null, dueTime, dueTime);
			}
			else
			{
				m_scanMail.Change(dueTime, dueTime);
			}
			dueTime = _config.ScanConsortiaInterval * 60 * 1000;
			if (m_scanConsortia == null)
			{
				m_scanConsortia = new Timer(ScanConsortiaProc, null, dueTime, dueTime);
			}
			else
			{
				m_scanConsortia.Change(dueTime, dueTime);
			}
			dueTime = 60000;
			if (m_worldEvent == null)
			{
				m_worldEvent = new Timer(ScanWorldEventProc, null, dueTime, dueTime);
			}
			else
			{
				m_worldEvent.Change(dueTime, dueTime);
			}
			dueTime = 60000;
			if (m_consortiaboss == null)
			{
				m_consortiaboss = new Timer(ScanConsortiabossProc, null, dueTime, dueTime);
			}
			else
			{
				m_consortiaboss.Change(dueTime, dueTime);
			}
			if (_config.AutoReloadEnabled)
			{
				dueTime = Math.Max(_config.AutoReloadInterval, 5) * 1000;
				if (m_autoReloadTimer == null)
				{
					m_autoReloadTimer = new Timer(AutoReloadTimerProc, null, dueTime, dueTime);
				}
				else
				{
					m_autoReloadTimer.Change(dueTime, dueTime);
				}
			}
			else if (m_autoReloadTimer != null)
			{
				m_autoReloadTimer.Change(Timeout.Infinite, Timeout.Infinite);
			}
			if (_config.XmlAutoBuildEnabled)
			{
				dueTime = Math.Max(_config.XmlAutoBuildInterval, 10) * 1000;
				if (m_xmlAutoBuildTimer == null)
				{
					m_xmlAutoBuildTimer = new Timer(XmlAutoBuildTimerProc, null, dueTime, dueTime);
				}
				else
				{
					m_xmlAutoBuildTimer.Change(dueTime, dueTime);
				}
			}
			else if (m_xmlAutoBuildTimer != null)
			{
				m_xmlAutoBuildTimer.Change(Timeout.Infinite, Timeout.Infinite);
			}
			return true;
		}

		/// <summary>
		/// Reload periodico: manda os servidores conectados recarregarem item/fusion/shop/etc
		/// direto do banco, pra alteracoes no banco refletirem no jogo sem reload manual ou restart.
		/// </summary>
		protected void AutoReloadTimerProc(object sender)
		{
			try
			{
				eReloadType[] autoReloadTypes = AutoReloadTypes;
				foreach (eReloadType type in autoReloadTypes)
				{
					SendReload(type);
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("AutoReloadTimerProc", exception);
				}
			}
		}

		/// <summary>
		/// Chama periodicamente o endpoint CreateAllXml do site Request, que reconstroi todos os
		/// XMLs (TemplateAlllist, ShopItemList, etc) direto do banco -- os mesmos XMLs que antes so
		/// eram atualizados quando alguem clicava manualmente no dashboard. Roda numa thread separada
		/// pra nao travar o timer thread do CenterServer enquanto a request HTTP (alguns segundos) esta em curso.
		/// </summary>
		protected void XmlAutoBuildTimerProc(object sender)
		{
			if (!_config.XmlAutoBuildEnabled)
			{
				return;
			}

			ThreadPool.QueueUserWorkItem(delegate
			{
				int maxAttempts = 3;
				int delayMs = 2000;

				for (int attempt = 1; attempt <= maxAttempts; attempt++)
				{
					try
					{
						HttpWebRequest request = (HttpWebRequest)WebRequest.Create(_config.XmlAutoBuildUrl);
						request.Method = "GET";
						request.Timeout = 15000; // menor que o intervalo de 60 s, evita sobreposição
						request.UserAgent = "CenterServer/XmlAutoBuild";
						request.KeepAlive = false; // evita reutilização de conexão problemática

						using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
						{
							if (response.StatusCode != HttpStatusCode.OK)
							{
								if (log.IsWarnEnabled)
								{
									log.Warn("XmlAutoBuildTimerProc: HTTP " + response.StatusCode);
								}
							}
							else if (log.IsDebugEnabled)
							{
								log.Debug("XmlAutoBuildTimerProc: XMLs atualizados com sucesso.");
							}
						}

						break; // sucesso — encerra loop de retry
					}
					catch (WebException webEx)
					{
						if (log.IsWarnEnabled)
						{
							log.Warn("XmlAutoBuildTimerProc: endpoint indisponível (" +
								 webEx.Status + ") - " + webEx.Message);
						}
					}
					catch (IOException ioEx)
					{
						if (log.IsWarnEnabled)
						{
							log.Warn("XmlAutoBuildTimerProc: erro de rede - " + ioEx.Message);
						}
					}
					catch (SocketException sockEx)
					{
						if (log.IsWarnEnabled)
						{
							log.Warn("XmlAutoBuildTimerProc: socket - " + sockEx.Message);
						}
					}
					catch (Exception exception)
					{
						if (log.IsErrorEnabled)
						{
							log.Error("XmlAutoBuildTimerProc", exception);
						}
					}

					if (attempt < maxAttempts)
					{
						Thread.Sleep(delayMs);
						delayMs *= 2; // backoff exponencial: 2s, 4s, 8s...
					}
				}
			});
		}

		public void LoadConfig()
		{
			_aSSState = bool.Parse(ConfigurationManager.AppSettings["AAS"]);
			_dailyAwardState = bool.Parse(ConfigurationManager.AppSettings["DailyAwardState"]);
		}

		protected void LoginLapseTimerProc(object sender)
		{
			try
			{
				Player[] allPlayer = LoginMgr.GetAllPlayer();
				long ticks = DateTime.Now.Ticks;
				long num2 = (long)_config.LoginLapseInterval * 10L * 1000;
				Player[] array = allPlayer;
				foreach (Player player in array)
				{
					if (player.State == ePlayerState.NotLogin)
					{
						if (player.LastTime + num2 < ticks)
						{
							LoginMgr.RemovePlayer(player.Id);
						}
					}
					else
					{
						player.LastTime = ticks;
					}
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("LoginLapseTimer callback", exception);
				}
			}
		}

		public int NoticeServerUpdate(int serverId, int type)
		{
			ServerClient[] allClients = GetAllClients();
			if (allClients != null)
			{
				ServerClient[] array = allClients;
				foreach (ServerClient client in array)
				{
					if (client.Info.ID == serverId)
					{
						GSPacketIn pkg = new GSPacketIn(11);
						pkg.WriteInt(type);
						client.SendTCP(pkg);
						return 0;
					}
				}
			}
			return 1;
		}

		public int RateUpdate(int serverId)
		{
			ServerClient[] allClients = GetAllClients();
			if (allClients != null)
			{
				ServerClient[] array = allClients;
				foreach (ServerClient client in array)
				{
					if (client.Info.ID == serverId)
					{
						GSPacketIn pkg = new GSPacketIn(177);
						pkg.WriteInt(serverId);
						client.SendTCP(pkg);
						return 0;
					}
				}
			}
			return 1;
		}

		public bool RecompileScripts()
		{
			string path = _config.RootDirectory + Path.DirectorySeparatorChar + "scripts";
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string[] strArray = _config.ScriptAssemblies.Split(',');
			return ScriptMgr.CompileScripts(compileVB: false, path, _config.ScriptCompilationTarget, strArray);
		}

		protected void SaveRecordProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving Record...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				LogMgr.Save();
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving Record complete!");
				}
				if (tickCount > 120000)
				{
					log.WarnFormat("Saved all Record  in {0} ms!", tickCount);
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("SaveRecordProc", exception);
				}
			}
		}

		protected void SaveTimerProc(object state)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving database...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				ServerMgr.SaveToDatabase();
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving database complete!");
					log.Info("Saved all databases " + tickCount + "ms");
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("SaveTimerProc", exception);
				}
			}
		}

		protected void ScanAuctionProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving Record...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				string noticeUserID = "";
				using (PlayerBussiness bussiness = new PlayerBussiness())
				{
					bussiness.ScanAuction(ref noticeUserID, GameProperties.Cess);
				}
				string[] array = noticeUserID.Split(',');
				foreach (string str2 in array)
				{
					if (!string.IsNullOrEmpty(str2))
					{
						GSPacketIn pkg = new GSPacketIn(117);
						pkg.WriteInt(int.Parse(str2));
						pkg.WriteInt(1);
						SendToALL(pkg);
					}
				}
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan Auction complete!");
				}
				if (tickCount > 120000)
				{
					log.WarnFormat("Scan all Auction  in {0} ms", tickCount);
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("ScanAuctionProc", exception);
				}
			}
		}

		protected void ScanConsortiabossProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan Consortiaboss...");
					log.Debug("Scan ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				ConsortiaBossMgr.UpdateTime();
				ConsortiaBossMgr.TimeCheckingAward++;
				if (ConsortiaBossMgr.TimeCheckingAward > 5)
				{
					List<int> allConsortiaGetAward = ConsortiaBossMgr.GetAllConsortiaGetAward();
					GSPacketIn pkg = new GSPacketIn(185);
					pkg.WriteInt(allConsortiaGetAward.Count);
					foreach (int num2 in allConsortiaGetAward)
					{
						pkg.WriteInt(num2);
					}
					SendToALL(pkg);
					ConsortiaBossMgr.TimeCheckingAward = 0;
					log.Info("Scan Consortiaboss award complete!");
				}
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan Consortiaboss complete!");
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("ScanConsortiabossProc", exception);
				}
			}
		}

		protected void ScanConsortiaProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving Record...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				string noticeID = "";
				using (ConsortiaBussiness bussiness = new ConsortiaBussiness())
				{
					bussiness.ScanConsortia(ref noticeID);
				}
				string[] array = noticeID.Split(',');
				foreach (string str2 in array)
				{
					if (!string.IsNullOrEmpty(str2))
					{
						GSPacketIn pkg = new GSPacketIn(128);
						pkg.WriteByte(2);
						pkg.WriteInt(int.Parse(str2));
						SendToALL(pkg);
					}
				}
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan Consortia complete!");
				}
				if (tickCount > 120000)
				{
					log.WarnFormat("Scan all Consortia in {0} ms", tickCount);
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("ScanConsortiaProc", exception);
				}
			}
		}

		protected void ScanMailProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Saving Record...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				string noticeUserID = "";
				using (PlayerBussiness bussiness = new PlayerBussiness())
				{
					bussiness.ScanMail(ref noticeUserID);
				}
				string[] array = noticeUserID.Split(',');
				foreach (string str2 in array)
				{
					if (!string.IsNullOrEmpty(str2))
					{
						GSPacketIn pkg = new GSPacketIn(117);
						pkg.WriteInt(int.Parse(str2));
						pkg.WriteInt(1);
						SendToALL(pkg);
					}
				}
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan Mail complete!");
				}
				if (tickCount > 120000)
				{
					log.WarnFormat("Scan all Mail in {0} ms", tickCount);
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("ScanMailProc", exception);
				}
			}
		}

		protected void ScanWorldEventProc(object sender)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan  WorldEvent ...");
					log.Debug("Scan ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				//SendUpdateWorldEvent();
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("Scan WorldEvent complete!");
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("Scan WorldEvent Proc", exception);
				}
			}
		}

		public bool SendAAS(bool state)
		{
			if (StaticFunction.UpdateConfig("Center.Service.exe.config", "AAS", state.ToString()))
			{
				ASSState = state;
				GSPacketIn pkg = new GSPacketIn(7);
				pkg.WriteBoolean(state);
				SendToALL(pkg);
				return true;
			}
			return false;
		}

		public void SendBattleGoundOpenClose(bool value)
		{
			GSPacketIn pkg = new GSPacketIn(88);
			pkg.WriteBoolean(value);
			SendToALL(pkg);
		}

		public void SendConfigState()
		{
			GSPacketIn pkg = new GSPacketIn(8);
			pkg.WriteBoolean(ASSState);
			pkg.WriteBoolean(DailyAwardState);
			SendToALL(pkg);
		}

		public bool SendConfigState(int type, bool state)
		{
			string name = string.Empty;
			switch (type)
			{
			case 1:
				name = "AAS";
				break;
			case 2:
				name = "DailyAwardState";
				break;
			default:
				return false;
			}
			if (!StaticFunction.UpdateConfig("Center.Service.exe.config", name, state.ToString()))
			{
				return false;
			}
			switch (type)
			{
			case 1:
				ASSState = state;
				break;
			case 2:
				DailyAwardState = state;
				break;
			}
			SendConfigState();
			return true;
		}

		public void SendConsortiaDelete(int consortiaID)
		{
			GSPacketIn pkg = new GSPacketIn(128);
			pkg.WriteByte(5);
			pkg.WriteInt(consortiaID);
			SendToALL(pkg);
		}

		public void SendFightFootballTime(bool value)
		{
			GSPacketIn pkg = new GSPacketIn(89);
			pkg.WriteBoolean(value);
			SendToALL(pkg);
		}

		public void SendLeagueOpenClose(bool value)
		{
			GSPacketIn pkg = new GSPacketIn((byte)ePackageType.LEAGUE_OPEN_CLOSE);
			pkg.WriteBoolean(value);
			SendToALL(pkg);
		}

		public bool SendReload(eReloadType type)
		{
			return SendReload(type.ToString());
		}

		public bool SendReload(string str)
		{
			try
			{
				eReloadType type = (eReloadType)Enum.Parse(typeof(eReloadType), str, ignoreCase: true);
				if (type == eReloadType.server)
				{
					_config.Refresh();
					InitGlobalTimers();
					LoadConfig();
					ServerMgr.ReLoadServerList();
					SendConfigState();
				}
				GSPacketIn pkg = new GSPacketIn(11);
				pkg.WriteInt((int)type);
				SendToALL(pkg, null);
				return true;
			}
			catch (Exception exception)
			{
				log.Error("Order is not Exist!", exception);
			}
			return false;
		}

		public void SendRoomClose(byte type)
		{
			GSPacketIn pkg = new GSPacketIn(83);
			pkg.WriteByte(type);
			SendToALL(pkg);
		}

		public void SendShutdown()
		{
			GSPacketIn pkg = new GSPacketIn(15);
			SendToALL(pkg);
		}

		public void SendSystemNotice(string msg)
		{
			GSPacketIn pkg = new GSPacketIn(10);
			pkg.WriteInt(0);
			pkg.WriteString(msg);
			SendToALL(pkg, null);
		}

		public void SendToALL(GSPacketIn pkg)
		{
			SendToALL(pkg, null);
		}

		public void SendToALL(GSPacketIn pkg, ServerClient except)
		{
			ServerClient[] allClients = GetAllClients();
			if (allClients == null)
			{
				return;
			}
			ServerClient[] array = allClients;
			foreach (ServerClient client in array)
			{
				if (client != except)
				{
					client.SendTCP(pkg);
				}
			}
		}

		/*public void SendUpdateWorldEvent()
		{
			int hour = DateTime.Now.Hour;
			DayOfWeek today = DateTime.Today.DayOfWeek;
			if ((hour == 0 || hour == 10 || hour == 18) && boss == false)
            {
				boss = true;
            }
			if (!WorldMgr.worldOpen)
			{
				if (hour == TimeOpenWorldBoss)
				{
					this.SendPrivateInfo();
					WorldMgr.SetupWorldBoss(0);
					this.SendSystemNotice(string.Format("Boss mundial {0} abriu, participe já!", WorldMgr.name[0]));
					boss = true;
				}
				else
				{
					this.SendRoomClose(1);
					this.SendRoomClose(0);
				}
			}
			if (WorldMgr.worldOpen)
			{
				if (hour == TimeCloseWorldBoss || WorldMgr.current_blood <= 0) // || hour == 20 || WorldMgr.current_blood <= 0)
				{
					if (boss)
					{
						minute1 = System.DateTime.Now.AddMinutes(5.0);
						int currentPVE_ID = WorldMgr.currentPVE_ID;
						this.SendSystemNotice(string.Format("Boss mundial {0} terminou. A sala fechará em {1} minutos.", WorldMgr.name[currentPVE_ID], 5));
						boss = false;
					}
					if (!WorldMgr.fightOver)
					{
						WorldMgr.WorldBossFightOver();
						this.SendWorldBossFightOver();
					}
					if (DateTime.Now >= minute1)
					{
						if (!WorldMgr.roomClose)
						{
							WorldMgr.WorldBossRoomClose();
							WorldMgr.WorldBossClose();
							//WorldMgr.SendWorldBossTopTenAward();
							this.SendRoomClose(0);
							this.SendUpdateRank(true);
						}
					}
				}
				this.SendPrivateInfo();
				WorldMgr.UpdateFightTime();
			}
		}*/

		public void SendUpdateWorldEvent()
        {
			int minute = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")).Minute;
			int hour = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")).Hour;
			int week = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")).GetWeekOfYear();
			bool CantOpen = DateTime.Now.DayOfWeek == DayOfWeek.Sunday;
			bool CantOpen1 = DateTime.Now.DayOfWeek == DayOfWeek.Saturday;
			//Console.WriteLine($"{CantOpen} and {CantOpen1}");
			if (!WorldMgr.IsLeagueOpen)
			{
				if (!CantOpen && !CantOpen1)
				{
					switch (hour)
					{
						case 21:
							//Console.WriteLine("Running");
							SendLeagueOpenClose(true);
							WorldMgr.IsLeagueOpen = true;
							WorldMgr.LeagueOpenTime = DateTime.Now;
							SendSystemNotice("O Deus da Guerra abriu: guerreiros, criem salas de combate já!");
							break;
					}
				}
			}
			else
			{
				if (hour == 22)
				{
					SendLeagueOpenClose(false);
					WorldMgr.IsLeagueOpen = false;
					SendSystemNotice("Evento do Deus da Guerra fechou, até amanhã, guerreiros!");
				}
			}
			//Console.WriteLine($"{hour}h, {minute}m, {WorldMgr.worldOpen} open");
			if (!WorldMgr.worldOpen)
			{
				switch (hour)
				{
					case 13:
					case 19:
						if (minute == 30)
						{
							WorldMgr.SetupWorldBoss(0);
							WorldMgr.WorldBossClearRank();
							SendPrivateInfo();
							SendSystemNotice("Boss Dragão Feroz abre em 1 minuto, prepare-se para lutar.");
						}
						break;
					default:
						SendRoomClose(0);
						SendRoomClose(1);
						break;
				}
			}
			else
			{
				if (hour == 14 || hour == 20)
				{
					var isNotFightOver = !WorldMgr.fightOver;
					if (isNotFightOver)
					{
						WorldMgr.WorldBossFightOver();
						SendWorldBossFightOver();
					}
					if (minute < 5)
					{
						SendSystemNotice("Boss mundial Dragão Feroz fechará em 5 minutos, troque seus pontos.");
					}
					else
					{
						if (!WorldMgr.roomClose)
						{
							WorldMgr.WorldBossRoomClose();
							WorldMgr.WorldBossClose();
							SendRoomClose(0);
							SendUpdateRank(true);
						}
					}
				}
				SendPrivateInfo();
				WorldMgr.UpdateFightTime();
			}
		}

		public override bool Start()
		{
			try
			{
				Thread.CurrentThread.Priority = ThreadPriority.Normal;
				AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
				GameProperties.Refresh();
				if (!InitComponent(RecompileScripts(), "Recompile Scripts"))
				{
					return false;
				}
				if (!InitComponent(StartScriptComponents(), "Script components"))
				{
					return false;
				}
				if (!InitComponent(GameProperties.EDITION == Edition, "Check Server Edition:" + Edition))
				{
					return false;
				}
				if (!InitComponent(InitSocket(IPAddress.Parse(_config.Ip), _config.Port), "InitSocket Port:" + _config.Port))
				{
					return false;
				}
				if (!InitComponent(CenterService.Start(), "Center Service"))
				{
					return false;
				}
				if (!InitComponent(ServerMgr.Start(), "Load serverlist"))
				{
					return false;
				}
				if (!InitComponent(MacroDropMgr.Init(), "Init MacroDropMgr"))
				{
					return false;
				}
				if (!InitComponent(LanguageMgr.Setup(""), "LanguageMgr Init"))
				{
					return false;
				}
				if (!InitComponent(WorldMgr.Start(), "WorldMgr Init"))
				{
					return false;
				}
				if (!InitComponent(InitGlobalTimers(), "Init Global Timers"))
				{
					return false;
				}
				if (!InitComponent(NewTitleMgr.Init(), "NewTitleMgr Init"))
                {
					return false;
                }
				GameEventMgr.Notify(ScriptEvent.Loaded);
				MacroDropMgr.Start();
				if (!InitComponent(base.Start(), "base.Start()"))
				{
					return false;
				}
				GameEventMgr.Notify(GameServerEvent.Started, this);
				GC.Collect(GC.MaxGeneration);
				log.Info("GameServer is now open for connections!");
				GameProperties.Save();
				return true;
			}
			catch (Exception exception)
			{
				log.Error("Failed to start the server", exception);
				return false;
			}
		}

		protected bool StartScriptComponents()
		{
			try
			{
				ScriptMgr.InsertAssembly(typeof(CenterServer).Assembly);
				ScriptMgr.InsertAssembly(typeof(BaseServer).Assembly);
				Assembly[] scripts = ScriptMgr.Scripts;
				foreach (Assembly assembly in scripts)
				{
					GameEventMgr.RegisterGlobalEvents(assembly, typeof(GameServerStartedEventAttribute), GameServerEvent.Started);
					GameEventMgr.RegisterGlobalEvents(assembly, typeof(GameServerStoppedEventAttribute), GameServerEvent.Stopped);
					GameEventMgr.RegisterGlobalEvents(assembly, typeof(ScriptLoadedEventAttribute), ScriptEvent.Loaded);
					GameEventMgr.RegisterGlobalEvents(assembly, typeof(ScriptUnloadedEventAttribute), ScriptEvent.Unloaded);
				}
				log.Info("Registering global event handlers: true");
				return true;
			}
			catch (Exception exception)
			{
				log.Error("StartScriptComponents", exception);
				return false;
			}
		}

		public override void Stop()
		{
			DisposeGlobalTimers();
			SaveTimerProc(null);
			SaveRecordProc(null);
			CenterService.Stop();
			base.Stop();
		}

		protected void SystemNoticeTimerProc(object state)
		{
			try
			{
				int tickCount = Environment.TickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("System Notice ...");
					log.Debug("Save ThreadId=" + Thread.CurrentThread.ManagedThreadId);
				}
				ThreadPriority priority = Thread.CurrentThread.Priority;
				Thread.CurrentThread.Priority = ThreadPriority.Lowest;
				List<string> notceList = WorldMgr.NotceList;
				if (notceList.Count > 0)
				{
					int num2 = rand.Next(notceList.Count);
					Instance.SendSystemNotice(notceList[num2]);
				}
				Thread.CurrentThread.Priority = priority;
				tickCount = Environment.TickCount - tickCount;
				if (log.IsInfoEnabled)
				{
					log.Info("System Notice complete!");
				}
			}
			catch (Exception exception)
			{
				if (log.IsErrorEnabled)
				{
					log.Error("SystemNoticeTimerProc", exception);
				}
			}
		}

		public void SendUpdateRank(bool type)
		{
			List<RankingPersonInfo> list = WorldMgr.SelectTopTen();
			if (list.Count == 0)
			{
				return;
			}
			GSPacketIn gSPacketIn = new GSPacketIn(81);
			gSPacketIn.WriteBoolean(type);
			gSPacketIn.WriteInt(list.Count);
			foreach (RankingPersonInfo current in list)
			{
				gSPacketIn.WriteInt(current.ID);
				gSPacketIn.WriteString(current.Name);
				gSPacketIn.WriteInt(current.Damage);
			}
			this.SendToALL(gSPacketIn);
		}

		public void SendWorldBossFightOver()
		{
			GSPacketIn pkg = new GSPacketIn(82);
			this.SendToALL(pkg);
		}

		public void SendUpdateWorldBlood()
		{
			GSPacketIn gSPacketIn = new GSPacketIn(79);
			gSPacketIn.WriteLong(WorldMgr.MAX_BLOOD);
			gSPacketIn.WriteLong(WorldMgr.current_blood);
			this.SendToALL(gSPacketIn);
		}

		public void SendPrivateInfo(string name)
		{
			if (!WorldMgr.CheckName(name))
			{
				return;
			}
			GSPacketIn gSPacketIn = new GSPacketIn(85);
			RankingPersonInfo singleRank = WorldMgr.GetSingleRank(name);
			gSPacketIn.WriteString(name);
			gSPacketIn.WriteInt(singleRank.Damage);
			gSPacketIn.WriteInt(singleRank.Honor);
			this.SendToALL(gSPacketIn);
		}

		public void SendPrivateInfo()
		{
			int currentPVE_ID = WorldMgr.currentPVE_ID;
			GSPacketIn gSPacketIn = new GSPacketIn(80);
			gSPacketIn.WriteLong(WorldMgr.MAX_BLOOD);
			gSPacketIn.WriteLong(WorldMgr.current_blood);
			gSPacketIn.WriteString(WorldMgr.name[currentPVE_ID]);
			gSPacketIn.WriteString(WorldMgr.bossResourceId[currentPVE_ID]);
			gSPacketIn.WriteInt(WorldMgr.Pve_Id[currentPVE_ID]);
			gSPacketIn.WriteBoolean(WorldMgr.fightOver);
			gSPacketIn.WriteBoolean(WorldMgr.roomClose);
			gSPacketIn.WriteDateTime(WorldMgr.begin_time);
			gSPacketIn.WriteDateTime(WorldMgr.end_time);
			gSPacketIn.WriteInt(WorldMgr.fight_time);
			gSPacketIn.WriteBoolean(WorldMgr.worldOpen);
			//Console.WriteLine($"Test PKG = {WorldMgr.worldOpen}");
			this.SendToALL(gSPacketIn);
		}
	}
}
