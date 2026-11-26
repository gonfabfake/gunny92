// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.SubActiveInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class SubActiveInfo
  {
    public int ID { get; set; }

    public int ActiveID { get; set; }

    public int SubID { get; set; }

    public bool IsOpen { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsContinued { get; set; }

    public string ActiveInfo { get; set; }
  }
}
