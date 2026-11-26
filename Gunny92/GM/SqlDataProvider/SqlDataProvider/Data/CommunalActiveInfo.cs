// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.CommunalActiveInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class CommunalActiveInfo
  {
    public int ActiveID { get; set; }

    public DateTime BeginTime { get; set; }

    public DateTime EndTime { get; set; }

    public int LimitGrade { get; set; }

    public int DayMaxScore { get; set; }

    public int MinScore { get; set; }

    public string AddPropertyByMoney { get; set; }

    public string AddPropertyByProp { get; set; }

    public bool IsReset { get; set; }

    public bool IsSendAward { get; set; }

    public bool IsOpen { get; set; }
  }
}
