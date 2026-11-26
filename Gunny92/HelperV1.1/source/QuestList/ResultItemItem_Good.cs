// Decompiled with JetBrains decompiler
// Type: QuestList.ResultItemItem_Good
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace QuestList
{
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [XmlType(AnonymousType = true)]
  [DesignerCategory("code")]
  [Serializable]
  public class ResultItemItem_Good
  {
    private string questIDField;
    private string rewardItemIDField;
    private string isSelectField;
    private string rewardItemValidField;
    private string rewardItemCount1Field;
    private string rewardItemCount2Field;
    private string rewardItemCount3Field;
    private string rewardItemCount4Field;
    private string rewardItemCount5Field;
    private string strengthenLevelField;
    private string attackComposeField;
    private string defendComposeField;
    private string agilityComposeField;
    private string luckComposeField;
    private string isCountField;
    private string isBindField;

    [XmlAttribute]
    public string QuestID
    {
      get => this.questIDField;
      set => this.questIDField = value;
    }

    [XmlAttribute]
    public string RewardItemID
    {
      get => this.rewardItemIDField;
      set => this.rewardItemIDField = value;
    }

    [XmlAttribute]
    public string IsSelect
    {
      get => this.isSelectField;
      set => this.isSelectField = value;
    }

    [XmlAttribute]
    public string RewardItemValid
    {
      get => this.rewardItemValidField;
      set => this.rewardItemValidField = value;
    }

    [XmlAttribute]
    public string RewardItemCount1
    {
      get => this.rewardItemCount1Field;
      set => this.rewardItemCount1Field = value;
    }

    [XmlAttribute]
    public string RewardItemCount2
    {
      get => this.rewardItemCount2Field;
      set => this.rewardItemCount2Field = value;
    }

    [XmlAttribute]
    public string RewardItemCount3
    {
      get => this.rewardItemCount3Field;
      set => this.rewardItemCount3Field = value;
    }

    [XmlAttribute]
    public string RewardItemCount4
    {
      get => this.rewardItemCount4Field;
      set => this.rewardItemCount4Field = value;
    }

    [XmlAttribute]
    public string RewardItemCount5
    {
      get => this.rewardItemCount5Field;
      set => this.rewardItemCount5Field = value;
    }

    [XmlAttribute]
    public string StrengthenLevel
    {
      get => this.strengthenLevelField;
      set => this.strengthenLevelField = value;
    }

    [XmlAttribute]
    public string AttackCompose
    {
      get => this.attackComposeField;
      set => this.attackComposeField = value;
    }

    [XmlAttribute]
    public string DefendCompose
    {
      get => this.defendComposeField;
      set => this.defendComposeField = value;
    }

    [XmlAttribute]
    public string AgilityCompose
    {
      get => this.agilityComposeField;
      set => this.agilityComposeField = value;
    }

    [XmlAttribute]
    public string LuckCompose
    {
      get => this.luckComposeField;
      set => this.luckComposeField = value;
    }

    [XmlAttribute]
    public string IsCount
    {
      get => this.isCountField;
      set => this.isCountField = value;
    }

    [XmlAttribute]
    public string IsBind
    {
      get => this.isBindField;
      set => this.isBindField = value;
    }
  }
}
