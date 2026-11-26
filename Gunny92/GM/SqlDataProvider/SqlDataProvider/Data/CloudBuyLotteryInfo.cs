// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.CloudBuyLotteryInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class CloudBuyLotteryInfo
  {
    public int ID { get; set; }

    public int GroupId { get; set; }

    public int templateId { get; set; }

    public int templatedIdCount { get; set; }

    public int validDate { get; set; }

    public string property { get; set; }

    public string buyItemsArr { get; set; }

    public int buyMoney { get; set; }

    public int maxNum { get; set; }

    public int currentNum { get; set; }
  }
}
