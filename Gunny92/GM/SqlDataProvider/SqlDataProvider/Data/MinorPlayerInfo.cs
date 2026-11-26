// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MinorPlayerInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class MinorPlayerInfo
  {
    public int value => this.ID;

    public string caption => this.NickName;

    public int ID { get; set; }

    public string UserName { get; set; }

    public string NickName { get; set; }
  }
}
