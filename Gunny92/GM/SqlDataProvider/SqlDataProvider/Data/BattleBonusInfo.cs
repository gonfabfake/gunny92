// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.BattleBonusInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class BattleBonusInfo
  {
    public int ID { get; set; }

    public int Rate { get; set; }

    public int MinValue { get; set; }

    public int MaxValue { get; set; }

    public DateTime BeginTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Notice { get; set; }

    public int TemplateID { get; set; }

    public int Type { get; set; }

    public bool IsLog { get; set; }

    public bool IsBinds { get; set; }

    public int ValidDate { get; set; }

    public int StrengthenLevel { get; set; }

    public int AttackCompose { get; set; }

    public int DefendCompose { get; set; }

    public int AgilityCompose { get; set; }

    public int LuckCompose { get; set; }

    public int Random { get; set; }

    public int MagicAttack { get; set; }

    public int MagicDefence { get; set; }

    public bool HasValidate { get; set; }

    public int goldValidate { get; set; }

    public string Detail { get; set; }

    public bool DisableRandom { get; set; }

    public bool IsExist { get; set; }
  }
}
