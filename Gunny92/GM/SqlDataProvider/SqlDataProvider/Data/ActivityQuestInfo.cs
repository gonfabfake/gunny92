// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ActivityQuestInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ActivityQuestInfo
  {
    public int ID { get; set; }

    public int QuestType { get; set; }

    public string Title { get; set; }

    public string Detail { get; set; }

    public string Objective { get; set; }

    public int NeedMinLevel { get; set; }

    public int NeedMaxLevel { get; set; }

    public int Period { get; set; }
  }
}
