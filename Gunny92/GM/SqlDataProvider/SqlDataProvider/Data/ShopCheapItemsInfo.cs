// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ShopCheapItemsInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ShopCheapItemsInfo
  {
    public int ID { get; set; }

    public int TemplateID { get; set; }

    public int LableType { get; set; }

    public int LimitGrade { get; set; }

    public int AUnit { get; set; }

    public int APrice { get; set; }

    public int AValue { get; set; }

    public int BUnit { get; set; }

    public int BPrice { get; set; }

    public int BValue { get; set; }

    public int CUnit { get; set; }

    public int CPrice { get; set; }

    public int CValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int BuyType { get; set; }
  }
}
