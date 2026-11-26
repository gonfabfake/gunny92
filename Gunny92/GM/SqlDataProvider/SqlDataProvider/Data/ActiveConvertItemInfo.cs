// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ActiveConvertItemInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ActiveConvertItemInfo
  {
    public int ID { set; get; }

    public int ActiveID { set; get; }

    public int TemplateID { set; get; }

    public int ItemType { set; get; }

    public int ItemCount { set; get; }

    public int LimitValue { set; get; }

    public bool IsBind { set; get; }

    public int ValidDate { set; get; }

    public bool IsExits { set; get; }
  }
}
