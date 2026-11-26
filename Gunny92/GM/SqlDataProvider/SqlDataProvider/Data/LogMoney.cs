// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.LogMoney
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class LogMoney
  {
    public int ApplicationId { get; set; }

    public int SubId { get; set; }

    public int LineId { get; set; }

    public int MastType { get; set; }

    public int SonType { get; set; }

    public int UserId { get; set; }

    public DateTime EnterTime { get; set; }

    public int Moneys { get; set; }

    public int Gold { get; set; }

    public int GiftToken { get; set; }

    public int Offer { get; set; }

    public string OtherPay { get; set; }

    public string GoodId { get; set; }

    public string GoodsType { get; set; }
  }
}
