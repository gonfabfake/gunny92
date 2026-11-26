// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.GoodsCollectInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class GoodsCollectInfo
  {
    public int ID { get; set; }

    public int Type { get; set; }

    public int TemplateID { get; set; }

    public int Count { get; set; }

    public int ValidDate { get; set; }

    public bool IsBind { get; set; }

    public string GetFrom { get; set; }

    public string SondNode { get; set; }
  }
}
