// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.AreaConfigInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class AreaConfigInfo
  {
    public int AreaID { get; set; }

    public string AreaServer { get; set; }

    public string AreaName { get; set; }

    public string DataSource { get; set; }

    public string Catalog { get; set; }

    public string UserID { get; set; }

    public string Password { get; set; }

    public string RequestUrl { get; set; }

    public bool CrossChatAllow { get; set; }

    public bool CrossPrivateChat { get; set; }

    public string Version { set; get; }

    }
}
