// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.EveryDayActiveProgressInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class EveryDayActiveProgressInfo
  {
    public int ID { get; set; }

    public string ActiveName { get; set; }

    public string ActiveTime { get; set; }

    public string Count { get; set; }

    public string Description { get; set; }

    public int JumpType { get; set; }

    public int LevelLimit { get; set; }

    public string DayOfWeek { get; set; }
  }
}
