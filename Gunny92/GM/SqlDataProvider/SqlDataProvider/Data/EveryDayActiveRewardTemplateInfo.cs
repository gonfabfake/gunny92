// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.EveryDayActiveRewardTemplateInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class EveryDayActiveRewardTemplateInfo
  {
    public int ID { get; set; }

    public int RewardID { get; set; }

    public int RewardItemID { get; set; }

    public bool IsSelect { get; set; }

    public int RewardItemValid { get; set; }

    public int RewardItemCount { get; set; }

    public int StrengthenLevel { get; set; }

    public int AttackCompose { get; set; }

    public int DefendCompose { get; set; }

    public int AgilityCompose { get; set; }

    public int LuckCompose { get; set; }

    public bool IsBind { get; set; }
  }
}
