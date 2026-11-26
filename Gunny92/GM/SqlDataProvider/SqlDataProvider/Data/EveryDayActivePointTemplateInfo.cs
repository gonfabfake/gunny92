// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.EveryDayActivePointTemplateInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class EveryDayActivePointTemplateInfo
  {
    public int ID { get; set; }

    public int MinLevel { get; set; }

    public int MaxLevel { get; set; }

    public int ActivityType { get; set; }

    public int JumpType { get; set; }

    public string Description { get; set; }

    public int Count { get; set; }

    public int ActivePoint { get; set; }

    public int MoneyPoint { get; set; }
  }
}
