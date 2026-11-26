// Decompiled with JetBrains decompiler
// Type: QuestList.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace QuestList
{
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DesignerCategory("code")]
  [XmlType(AnonymousType = true)]
  [DebuggerStepThrough]
  [Serializable]
  public class ResultItem
  {
    private ResultItemItem_Condiction[] item_CondictionField;
    private ResultItemItem_Good[] item_GoodField;
    private string idField;
    private string questIDField;
    private string titleField;
    private string detailField;
    private string objectiveField;
    private string needMinLevelField;
    private string needMaxLevelField;
    private string preQuestIDField;
    private string nextQuestIDField;
    private string isOtherField;
    private string canRepeatField;
    private string repeatIntervalField;
    private string repeatMaxField;
    private string rewardGPField;
    private string rewardGoldField;
    private string rewardBindMoneyField;
    private string rewardOfferField;
    private string rewardRichesField;
    private string rewardBuffIDField;
    private string rewardBuffDateField;
    private string rewardMoneyField;
    private string randsField;
    private string randDoubleField;
    private string timeModeField;
    private string startDateField;
    private string endDateField;
    private string mapIDField;
    private string autoEquipField;
    private string oneKeyFinishNeedMoneyField;
    private string rankField;
    private string starLevField;
    private string notMustCountField;
    private string level2NeedMoneyField;
    private string level3NeedMoneyField;
    private string level4NeedMoneyField;
    private string level5NeedMoneyField;
    private string collocationCostField;
    private string collocationColdTimeField;

    [XmlElement("Item_Condiction", Form = XmlSchemaForm.Unqualified)]
    public ResultItemItem_Condiction[] Item_Condiction
    {
      get => this.item_CondictionField;
      set => this.item_CondictionField = value;
    }

    [XmlElement("Item_Good", Form = XmlSchemaForm.Unqualified)]
    public ResultItemItem_Good[] Item_Good
    {
      get => this.item_GoodField;
      set => this.item_GoodField = value;
    }

    [XmlAttribute]
    public string ID
    {
      get => this.idField;
      set => this.idField = value;
    }

    [XmlAttribute]
    public string QuestID
    {
      get => this.questIDField;
      set => this.questIDField = value;
    }

    [XmlAttribute]
    public string Title
    {
      get => this.titleField;
      set => this.titleField = value;
    }

    [XmlAttribute]
    public string Detail
    {
      get => this.detailField;
      set => this.detailField = value;
    }

    [XmlAttribute]
    public string Objective
    {
      get => this.objectiveField;
      set => this.objectiveField = value;
    }

    [XmlAttribute]
    public string NeedMinLevel
    {
      get => this.needMinLevelField;
      set => this.needMinLevelField = value;
    }

    [XmlAttribute]
    public string NeedMaxLevel
    {
      get => this.needMaxLevelField;
      set => this.needMaxLevelField = value;
    }

    [XmlAttribute]
    public string PreQuestID
    {
      get => this.preQuestIDField;
      set => this.preQuestIDField = value;
    }

    [XmlAttribute]
    public string NextQuestID
    {
      get => this.nextQuestIDField;
      set => this.nextQuestIDField = value;
    }

    [XmlAttribute]
    public string IsOther
    {
      get => this.isOtherField;
      set => this.isOtherField = value;
    }

    [XmlAttribute]
    public string CanRepeat
    {
      get => this.canRepeatField;
      set => this.canRepeatField = value;
    }

    [XmlAttribute]
    public string RepeatInterval
    {
      get => this.repeatIntervalField;
      set => this.repeatIntervalField = value;
    }

    [XmlAttribute]
    public string RepeatMax
    {
      get => this.repeatMaxField;
      set => this.repeatMaxField = value;
    }

    [XmlAttribute]
    public string RewardGP
    {
      get => this.rewardGPField;
      set => this.rewardGPField = value;
    }

    [XmlAttribute]
    public string RewardGold
    {
      get => this.rewardGoldField;
      set => this.rewardGoldField = value;
    }

    [XmlAttribute]
    public string RewardBindMoney
    {
      get => this.rewardBindMoneyField;
      set => this.rewardBindMoneyField = value;
    }

    [XmlAttribute]
    public string RewardOffer
    {
      get => this.rewardOfferField;
      set => this.rewardOfferField = value;
    }

    [XmlAttribute]
    public string RewardRiches
    {
      get => this.rewardRichesField;
      set => this.rewardRichesField = value;
    }

    [XmlAttribute]
    public string RewardBuffID
    {
      get => this.rewardBuffIDField;
      set => this.rewardBuffIDField = value;
    }

    [XmlAttribute]
    public string RewardBuffDate
    {
      get => this.rewardBuffDateField;
      set => this.rewardBuffDateField = value;
    }

    [XmlAttribute]
    public string RewardMoney
    {
      get => this.rewardMoneyField;
      set => this.rewardMoneyField = value;
    }

    [XmlAttribute]
    public string Rands
    {
      get => this.randsField;
      set => this.randsField = value;
    }

    [XmlAttribute]
    public string RandDouble
    {
      get => this.randDoubleField;
      set => this.randDoubleField = value;
    }

    [XmlAttribute]
    public string TimeMode
    {
      get => this.timeModeField;
      set => this.timeModeField = value;
    }

    [XmlAttribute]
    public string StartDate
    {
      get => this.startDateField;
      set => this.startDateField = value;
    }

    [XmlAttribute]
    public string EndDate
    {
      get => this.endDateField;
      set => this.endDateField = value;
    }

    [XmlAttribute]
    public string MapID
    {
      get => this.mapIDField;
      set => this.mapIDField = value;
    }

    [XmlAttribute]
    public string AutoEquip
    {
      get => this.autoEquipField;
      set => this.autoEquipField = value;
    }

    [XmlAttribute]
    public string OneKeyFinishNeedMoney
    {
      get => this.oneKeyFinishNeedMoneyField;
      set => this.oneKeyFinishNeedMoneyField = value;
    }

    [XmlAttribute]
    public string Rank
    {
      get => this.rankField;
      set => this.rankField = value;
    }

    [XmlAttribute]
    public string StarLev
    {
      get => this.starLevField;
      set => this.starLevField = value;
    }

    [XmlAttribute]
    public string NotMustCount
    {
      get => this.notMustCountField;
      set => this.notMustCountField = value;
    }

    [XmlAttribute]
    public string Level2NeedMoney
    {
      get => this.level2NeedMoneyField;
      set => this.level2NeedMoneyField = value;
    }

    [XmlAttribute]
    public string Level3NeedMoney
    {
      get => this.level3NeedMoneyField;
      set => this.level3NeedMoneyField = value;
    }

    [XmlAttribute]
    public string Level4NeedMoney
    {
      get => this.level4NeedMoneyField;
      set => this.level4NeedMoneyField = value;
    }

    [XmlAttribute]
    public string Level5NeedMoney
    {
      get => this.level5NeedMoneyField;
      set => this.level5NeedMoneyField = value;
    }

    [XmlAttribute]
    public string CollocationCost
    {
      get => this.collocationCostField;
      set => this.collocationCostField = value;
    }

    [XmlAttribute]
    public string CollocationColdTime
    {
      get => this.collocationColdTimeField;
      set => this.collocationColdTimeField = value;
    }
  }
}
