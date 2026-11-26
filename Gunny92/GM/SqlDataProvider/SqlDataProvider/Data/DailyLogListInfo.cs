// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.DailyLogListInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class DailyLogListInfo
  {
    public int ID { get; set; }

    public int UserAwardLog { get; set; }

    public int UserID { get; set; }

    public string DayLog { get; set; }

    public DateTime LastDate { get; set; }
  }
}
