// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ServerInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ServerInfo
  {
    public int ID { set; get; }

    public string Name { set; get; }

    public string IP { set; get; }

    public int Port { set; get; }

    public int State { set; get; }

    public int Online { set; get; }

    public int Total { set; get; }

    public int Room { set; get; }

    public string Remark { set; get; }

    public string RSA { set; get; }

    public int MustLevel { set; get; }

    public int LowestLevel { set; get; }

    public bool NewerServer { set; get; }

    public int ZoneId { set; get; }
  }
}
