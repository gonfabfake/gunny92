// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ActiveConditionInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ActiveConditionInfo
  {
    public int ActiveID { get; set; }

    public string AwardId { get; set; }

    public int Condition { get; set; }

    public int Conditiontype { get; set; }

    public DateTime EndTime { get; set; }

    public int ID { get; set; }

    public bool IsMult { get; set; }

    public string LimitGrade { get; set; }

    public DateTime StartTime { get; set; }
  }
}
