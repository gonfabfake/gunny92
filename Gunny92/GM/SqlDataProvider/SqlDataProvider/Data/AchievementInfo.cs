// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.AchievementInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class AchievementInfo : DataObject
  {
    public int ID { get; set; }

    public int AchievementPoint { get; set; }

    public int AchievementType { get; set; }

    public bool CanHide { get; set; }

    public string Detail { get; set; }

    public DateTime EndDate { get; set; }

    public int IsActive { get; set; }

    public int IsOther { get; set; }

    public bool IsShare { get; set; }

    public int NeedMaxLevel { get; set; }

    public int NeedMinLevel { get; set; }

    public int PicID { get; set; }

    public int PlaceID { get; set; }

    public string PreAchievementID { get; set; }

    public DateTime StartDate { get; set; }

    public string Title { get; set; }
  }
}
