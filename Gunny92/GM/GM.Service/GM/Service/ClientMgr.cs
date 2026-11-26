// Decompiled with JetBrains decompiler
// Type: GM.Service.ClientMgr
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.Collections.Generic;

namespace GM.Service
{
  public class ClientMgr
  {
    private static Dictionary<string, ClientModel> dictionary_0;

    public static void AddClient(string id)
    {
      if (ClientMgr.dictionary_0.ContainsKey(id))
        return;
      ClientModel clientModel = new ClientModel(id);
      ClientMgr.dictionary_0.Add(id, clientModel);
    }

    public static ClientModel GetSingleClient(string id)
    {
      if (!ClientMgr.dictionary_0.ContainsKey(id))
        ClientMgr.AddClient(id);
      return ClientMgr.dictionary_0[id];
    }

    public ClientMgr()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }

    static ClientMgr()
    {
      Class3.y8CGEj4zl5aJ5();
      ClientMgr.dictionary_0 = new Dictionary<string, ClientModel>();
    }
  }
}
