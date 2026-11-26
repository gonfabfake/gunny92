// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ShopInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ShopInfo
  {
    public int ID { set; get; }

    public int ShopID { set; get; }

    public int GoodsID { set; get; }

    public string Name { set; get; }

    public int Count { set; get; }

    public int Sort { set; get; }

    public int IsVouch { set; get; }

    public int IsHot { set; get; }

    public int IsNew { set; get; }

    public int IsLtime { set; get; }

    public int IsSpecial { set; get; }
  }
}
