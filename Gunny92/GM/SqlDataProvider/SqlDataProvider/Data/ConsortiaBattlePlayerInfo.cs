// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ConsortiaBattlePlayerInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ConsortiaBattlePlayerInfo
  {
    public int PlayerID { get; set; }

    public bool Sex { get; set; }

    public int curHp { get; set; }

    public int posX { get; set; }

    public int posY { get; set; }

    public int consortiaID { get; set; }

    public string consortiaName { get; set; }

    public DateTime tombstoneEndTime { get; set; }

    public byte status { get; set; }

    public int victoryCount { get; set; }

    public int winningStreak { get; set; }

    public int failBuffCount { get; set; }

    public int score { get; set; }

    public bool isPowerFullUsed { get; set; }

    public bool isDoubleScoreUsed { get; set; }
  }
}
