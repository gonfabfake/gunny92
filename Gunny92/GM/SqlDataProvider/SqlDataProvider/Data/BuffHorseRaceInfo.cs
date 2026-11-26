// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.BuffHorseRaceInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class BuffHorseRaceInfo
  {
    public BuffHorseRaceInfo()
    {
    }

    public BuffHorseRaceInfo(int type, int vaildDate)
    {
      this.UserID = 0;
      this.OwerID = 0;
      this.Type = type;
      this.VaildTime = vaildDate;
      this.StartTime = DateTime.Now;
    }

    public int UserID { get; set; }

    public int OwerID { get; set; }

    public int Type { get; set; }

    public DateTime StartTime { get; set; }

    public int VaildTime { get; set; }
  }
}
