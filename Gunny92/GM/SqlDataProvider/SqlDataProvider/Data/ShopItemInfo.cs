// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ShopItemInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ShopItemInfo
  {
    public int ID { get; set; }

    public int ShopID { get; set; }

    public int GroupID { get; set; }

    public int TemplateID { get; set; }

    public string Name { set; get; }

    public int CategoryID { get; set; }

    public int BuyType { get; set; }

    public bool IsContinue { get; set; }

    public int IsBind { get; set; }

    public int LimitGrade { get; set; }

    public int Label { get; set; }

    public Decimal Beat { get; set; }

    public int AUnit { get; set; }

    public int APrice1 { get; set; }

    public int AValue1 { get; set; }

    public int APrice2 { get; set; }

    public int AValue2 { get; set; }

    public int APrice3 { get; set; }

    public int AValue3 { get; set; }

    public int BUnit { get; set; }

    public int BPrice1 { get; set; }

    public int BValue1 { get; set; }

    public int BPrice2 { get; set; }

    public int BValue2 { get; set; }

    public int BPrice3 { get; set; }

    public int BValue3 { get; set; }

    public int CUnit { get; set; }

    public int CPrice1 { get; set; }

    public int CValue1 { get; set; }

    public int CPrice2 { get; set; }

    public int CValue2 { get; set; }

    public int CPrice3 { get; set; }

    public int CValue3 { get; set; }

    public bool IsCheap { get; set; }

    public int LimitCount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool CanBuy { get; set; }

    public int LimitPersonalCount { get; set; }

    public bool IsExits { get; set; }
  }
}
