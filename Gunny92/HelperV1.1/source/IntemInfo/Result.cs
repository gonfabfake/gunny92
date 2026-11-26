// Decompiled with JetBrains decompiler
// Type: IntemInfo.Result
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace IntemInfo
{
  [DesignerCategory("code")]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [XmlRoot(IsNullable = false, Namespace = "")]
  [XmlType(AnonymousType = true)]
  [DebuggerStepThrough]
  [Serializable]
  public class Result
  {
    private Result[] itemTemplateField;
    private bool valueField;
    private string messageField;
    private string addTimeField;
    private int agilityField;
    private int attackField;
    private bool canComposeField;
    private bool canDeleteField;
    private bool canDropField;
    private bool canEquipField;
    private bool canStrengthenField;
    private bool canUseField;
    private int categoryIDField;
    private string colorsField;
    private int defenceField;
    private string descriptionField;
    private int levelField;
    private int luckField;
    private int maxCountField;
    private string nameField;
    private int needLevelField;
    private int needSexField;
    private string picField;
    private string dataField;
    private int property1Field;
    private int property2Field;
    private int property3Field;
    private int property4Field;
    private int property5Field;
    private int property6Field;
    private int property7Field;
    private int property8Field;
    private int qualityField;
    private string scriptField;
    private int bindTypeField;
    private int fusionTypeField;
    private int fusionRateField;
    private int fusionNeedRateField;
    private int templateIDField;
    private int refineryLevelField;
    private string holeField;
    private int reclaimValueField;
    private int reclaimTypeField;
    private int canRecycleField;
    private int floorPriceField;
    private int suitIdField;

    [XmlArrayItem("Item", IsNullable = false)]
    public Result[] ItemTemplate
    {
      get => this.itemTemplateField;
      set => this.itemTemplateField = value;
    }

    [XmlAttribute]
    public bool value
    {
      get => this.valueField;
      set => this.valueField = value;
    }

    [XmlAttribute]
    public string message
    {
      get => this.messageField;
      set => this.messageField = value;
    }

    [XmlAttribute]
    public string AddTime
    {
      get => this.addTimeField;
      set => this.addTimeField = value;
    }

    [XmlAttribute]
    public int Agility
    {
      get => this.agilityField;
      set => this.agilityField = value;
    }

    [XmlAttribute]
    public int Attack
    {
      get => this.attackField;
      set => this.attackField = value;
    }

    [XmlAttribute]
    public bool CanCompose
    {
      get => this.canComposeField;
      set => this.canComposeField = value;
    }

    [XmlAttribute]
    public bool CanDelete
    {
      get => this.canDeleteField;
      set => this.canDeleteField = value;
    }

    [XmlAttribute]
    public bool CanDrop
    {
      get => this.canDropField;
      set => this.canDropField = value;
    }

    [XmlAttribute]
    public bool CanEquip
    {
      get => this.canEquipField;
      set => this.canEquipField = value;
    }

    [XmlAttribute]
    public bool CanStrengthen
    {
      get => this.canStrengthenField;
      set => this.canStrengthenField = value;
    }

    [XmlAttribute]
    public bool CanUse
    {
      get => this.canUseField;
      set => this.canUseField = value;
    }

    [XmlAttribute]
    public int CategoryID
    {
      get => this.categoryIDField;
      set => this.categoryIDField = value;
    }

    [XmlAttribute]
    public string Colors
    {
      get => this.colorsField;
      set => this.colorsField = value;
    }

    [XmlAttribute]
    public int Defence
    {
      get => this.defenceField;
      set => this.defenceField = value;
    }

    [XmlAttribute]
    public string Description
    {
      get => this.descriptionField;
      set => this.descriptionField = value;
    }

    [XmlAttribute]
    public int Level
    {
      get => this.levelField;
      set => this.levelField = value;
    }

    [XmlAttribute]
    public int Luck
    {
      get => this.luckField;
      set => this.luckField = value;
    }

    [XmlAttribute]
    public int MaxCount
    {
      get => this.maxCountField;
      set => this.maxCountField = value;
    }

    [XmlAttribute]
    public string Name
    {
      get => this.nameField;
      set => this.nameField = value;
    }

    [XmlAttribute]
    public int NeedLevel
    {
      get => this.needLevelField;
      set => this.needLevelField = value;
    }

    [XmlAttribute]
    public int NeedSex
    {
      get => this.needSexField;
      set => this.needSexField = value;
    }

    [XmlAttribute]
    public string Pic
    {
      get => this.picField;
      set => this.picField = value;
    }

    [XmlAttribute]
    public string Data
    {
      get => this.dataField;
      set => this.dataField = value;
    }

    [XmlAttribute]
    public int Property1
    {
      get => this.property1Field;
      set => this.property1Field = value;
    }

    [XmlAttribute]
    public int Property2
    {
      get => this.property2Field;
      set => this.property2Field = value;
    }

    [XmlAttribute]
    public int Property3
    {
      get => this.property3Field;
      set => this.property3Field = value;
    }

    [XmlAttribute]
    public int Property4
    {
      get => this.property4Field;
      set => this.property4Field = value;
    }

    [XmlAttribute]
    public int Property5
    {
      get => this.property5Field;
      set => this.property5Field = value;
    }

    [XmlAttribute]
    public int Property6
    {
      get => this.property6Field;
      set => this.property6Field = value;
    }

    [XmlAttribute]
    public int Property7
    {
      get => this.property7Field;
      set => this.property7Field = value;
    }

    [XmlAttribute]
    public int Property8
    {
      get => this.property8Field;
      set => this.property8Field = value;
    }

    [XmlAttribute]
    public int Quality
    {
      get => this.qualityField;
      set => this.qualityField = value;
    }

    [XmlAttribute]
    public string Script
    {
      get => this.scriptField;
      set => this.scriptField = value;
    }

    [XmlAttribute]
    public int BindType
    {
      get => this.bindTypeField;
      set => this.bindTypeField = value;
    }

    [XmlAttribute]
    public int FusionType
    {
      get => this.fusionTypeField;
      set => this.fusionTypeField = value;
    }

    [XmlAttribute]
    public int FusionRate
    {
      get => this.fusionRateField;
      set => this.fusionRateField = value;
    }

    [XmlAttribute]
    public int FusionNeedRate
    {
      get => this.fusionNeedRateField;
      set => this.fusionNeedRateField = value;
    }

    [XmlAttribute]
    public int TemplateID
    {
      get => this.templateIDField;
      set => this.templateIDField = value;
    }

    [XmlAttribute]
    public int RefineryLevel
    {
      get => this.refineryLevelField;
      set => this.refineryLevelField = value;
    }

    [XmlAttribute]
    public string Hole
    {
      get => this.holeField;
      set => this.holeField = value;
    }

    [XmlAttribute]
    public int ReclaimValue
    {
      get => this.reclaimValueField;
      set => this.reclaimValueField = value;
    }

    [XmlAttribute]
    public int ReclaimType
    {
      get => this.reclaimTypeField;
      set => this.reclaimTypeField = value;
    }

    [XmlAttribute]
    public int CanRecycle
    {
      get => this.canRecycleField;
      set => this.canRecycleField = value;
    }

    [XmlAttribute]
    public int FloorPrice
    {
      get => this.floorPriceField;
      set => this.floorPriceField = value;
    }

    [XmlAttribute]
    public int SuitId
    {
      get => this.suitIdField;
      set => this.suitIdField = value;
    }
  }
}
