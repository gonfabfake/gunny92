// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserChickActiveInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserChickActiveInfo
  {
    public int IsKeyOpened { get; set; }

    public int KeyOpenedType { get; set; }

    public DateTime KeyOpenedTime { get; set; }

    public DateTime EveryDay { get; set; }

    public DateTime Weekly { get; set; }

    public DateTime AfterThreeDays { get; set; }

    public int CurrentLvAward { get; set; }

    public DateTime StartOfWeek(DateTime dt, DayOfWeek startOfWeek)
    {
      int num = dt.DayOfWeek - startOfWeek;
      if (num < 0)
        num += 7;
      return dt.AddDays((double) (-1 * num)).Date;
    }

    public void Active(int type)
    {
      this.IsKeyOpened = 1;
      this.KeyOpenedType = type;
      this.KeyOpenedTime = DateTime.Now;
      this.EveryDay = DateTime.Now.AddDays(-1.0);
      this.AfterThreeDays = DateTime.Now.AddDays(-1.0);
      this.Weekly = this.StartOfWeek(DateTime.Now, DayOfWeek.Saturday).AddDays(-7.0);
    }

    public bool OnThreeDay(DateTime dt) => dt.DayOfWeek == DayOfWeek.Friday || dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday;
  }
}
