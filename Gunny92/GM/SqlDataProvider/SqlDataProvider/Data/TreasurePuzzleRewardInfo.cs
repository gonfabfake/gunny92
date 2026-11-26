// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.TreasurePuzzleRewardInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class TreasurePuzzleRewardInfo
  {
    public int PuzzleID { get; set; }

    public int TemplateID { get; set; }

    public int Count { get; set; }

    public int ValidDate { get; set; }

    public int StrengthenLevel { get; set; }

    public int AttackCompose { get; set; }

    public int DefendCompose { get; set; }

    public int AgilityCompose { get; set; }

    public int LuckCompose { get; set; }

    public bool IsBinds { get; set; }
  }
}
