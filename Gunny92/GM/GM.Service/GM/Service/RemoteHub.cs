using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Helpers;
using Microsoft.AspNet.SignalR;
using Microsoft.CSharp.RuntimeBinder;
using Tank.Data;

namespace GM.Service
{
	// Token: 0x02000027 RID: 39
	public class RemoteHub : Hub
	{
		// Token: 0x060000DB RID: 219 RVA: 0x0000AFD0 File Offset: 0x000091D0
		[Authorize]
		public void SendByHost(string key, string name, string command)
		{
			string b = CryptoEngine.md5(string.Format("{0}::{1}", AppSettings.LoginKey, base.Context.Request.User.Identity.Name));
			if (key == b)
			{
				//if (RemoteHub.<> o__1.<> p__0 == null)
				//{
				//	RemoteHub.<> o__1.<> p__0 = CallSite<Action<CallSite, object, string, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SendRemoteCommand", null, typeof(RemoteHub), new CSharpArgumentInfo[]
				//	{
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				//	}));
				//}
				//RemoteHub.<> o__1.<> p__0.Target(RemoteHub.<> o__1.<> p__0, base.Clients.All, name, command);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000B088 File Offset: 0x00009288
		public void SendRemote(string key, string clientId, string command)
		{
			if (RemoteHub.m_users.ContainsKey(clientId))
			{
				string b = CryptoEngine.md5(string.Format("{0}::{1}", AppSettings.LoginKey, RemoteHub.m_users[clientId].ConnectionId));
				if (key == b)
				{
					//if (RemoteHub.<> o__2.<> p__0 == null)
					//{
					//	RemoteHub.<> o__2.<> p__0 = CallSite<Action<CallSite, object, string, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "SendRemoteCommand", null, typeof(RemoteHub), new CSharpArgumentInfo[]
					//	{
					//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					//	}));
					//}
					//RemoteHub.<> o__2.<> p__0.Target(RemoteHub.<> o__2.<> p__0, base.Clients.All, clientId, command);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000B144 File Offset: 0x00009344
		public override Task OnConnected()
		{
			RemoteHub.m_users.TryAdd(base.Context.ConnectionId, new UserType
			{
				ConnectionId = base.Context.ConnectionId
			});
			return base.OnConnected();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000B188 File Offset: 0x00009388
		public override Task OnDisconnected(bool stopCall)
		{
			UserType userType;
			RemoteHub.m_users.TryRemove(base.Context.ConnectionId, out userType);
			return base.OnDisconnected(true);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000028CA File Offset: 0x00000ACA
		public RemoteHub()
		{
			Class3.y8CGEj4zl5aJ5();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000028E8 File Offset: 0x00000AE8
		static RemoteHub()
		{
			Class3.y8CGEj4zl5aJ5();
			RemoteHub.m_users = new ConcurrentDictionary<string, UserType>();
		}

		// Token: 0x04000047 RID: 71
		public static ConcurrentDictionary<string, UserType> m_users;
	}
}
