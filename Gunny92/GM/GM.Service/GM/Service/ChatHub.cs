// Decompiled with JetBrains decompiler
// Type: GM.Service.ChatHub
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
using Microsoft.AspNet.SignalR;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Tank.Data;

namespace GM.Service
{
  public class ChatHub : Hub
  {
    public static ConcurrentDictionary<string, UserType> m_users;

    [Authorize]
    public void Send(string key, string name, string message)
    {
      //string str = CryptoEngine.md5(string.Format("{0}::{1}", (object) AppSettings.LoginKey, (object) this.Context.Request.User.Identity.Name));
      //if (!(key == str))
      //  return;
      //if (ChatHub.\u003C\u003Eo__1.\u003C\u003Ep__0 == null)
      //{
      //  ChatHub.\u003C\u003Eo__1.\u003C\u003Ep__0 = CallSite<Action<CallSite, object, string, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "addNewMessageToPage", (IEnumerable<Type>) null, typeof (ChatHub), (IEnumerable<CSharpArgumentInfo>) new CSharpArgumentInfo[3]
      //  {
      //    CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, (string) null),
      //    CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, (string) null),
      //    CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, (string) null)
      //  }));
      //}
      //ChatHub.\u003C\u003Eo__1.\u003C\u003Ep__0.Target((CallSite) ChatHub.\u003C\u003Eo__1.\u003C\u003Ep__0, this.Clients.All, name.Split('@')[0], message);
    }

    public ChatHub()
    {
      Class3.y8CGEj4zl5aJ5();
    }

    static ChatHub()
    {
      Class3.y8CGEj4zl5aJ5();
      ChatHub.m_users = new ConcurrentDictionary<string, UserType>();
    }
  }
}
