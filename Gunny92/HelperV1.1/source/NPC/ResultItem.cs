// Decompiled with JetBrains decompiler
// Type: NPC.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPC
{
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [DesignerCategory("code")]
  [XmlType(AnonymousType = true)]
  [Serializable]
  public class ResultItem
  {
    private string idField;
    private string nameField;
    private string levelField;
    private string campField;
    private string typeField;
    private string bloodField;
    private string moveMinField;
    private string moveMaxField;
    private string baseDamageField;
    private string baseGuardField;
    private string defenceField;
    private string agilityField;
    private string luckyField;
    private string modelIDField;
    private string resourcesPathField;
    private string dropRateField;
    private string experienceField;
    private string delayField;
    private string immunityField;
    private string alertField;
    private string rangeField;
    private string preserveField;
    private string scriptField;
    private string fireXField;
    private string fireYField;
    private string dropIdField;

    [XmlAttribute]
    public string ID
    {
      get => this.idField;
      set => this.idField = value;
    }

    [XmlAttribute]
    public string Name
    {
      get => this.nameField;
      set => this.nameField = value;
    }

    [XmlAttribute]
    public string Level
    {
      get => this.levelField;
      set => this.levelField = value;
    }

    [XmlAttribute]
    public string Camp
    {
      get => this.campField;
      set => this.campField = value;
    }

    [XmlAttribute]
    public string Type
    {
      get => this.typeField;
      set => this.typeField = value;
    }

    [XmlAttribute]
    public string Blood
    {
      get => this.bloodField;
      set => this.bloodField = value;
    }

    [XmlAttribute]
    public string MoveMin
    {
      get => this.moveMinField;
      set => this.moveMinField = value;
    }

    [XmlAttribute]
    public string MoveMax
    {
      get => this.moveMaxField;
      set => this.moveMaxField = value;
    }

    [XmlAttribute]
    public string BaseDamage
    {
      get => this.baseDamageField;
      set => this.baseDamageField = value;
    }

    [XmlAttribute]
    public string BaseGuard
    {
      get => this.baseGuardField;
      set => this.baseGuardField = value;
    }

    [XmlAttribute]
    public string Defence
    {
      get => this.defenceField;
      set => this.defenceField = value;
    }

    [XmlAttribute]
    public string Agility
    {
      get => this.agilityField;
      set => this.agilityField = value;
    }

    [XmlAttribute]
    public string Lucky
    {
      get => this.luckyField;
      set => this.luckyField = value;
    }

    [XmlAttribute]
    public string ModelID
    {
      get => this.modelIDField;
      set => this.modelIDField = value;
    }

    [XmlAttribute]
    public string ResourcesPath
    {
      get => this.resourcesPathField;
      set => this.resourcesPathField = value;
    }

    [XmlAttribute]
    public string DropRate
    {
      get => this.dropRateField;
      set => this.dropRateField = value;
    }

    [XmlAttribute]
    public string Experience
    {
      get => this.experienceField;
      set => this.experienceField = value;
    }

    [XmlAttribute]
    public string Delay
    {
      get => this.delayField;
      set => this.delayField = value;
    }

    [XmlAttribute]
    public string Immunity
    {
      get => this.immunityField;
      set => this.immunityField = value;
    }

    [XmlAttribute]
    public string Alert
    {
      get => this.alertField;
      set => this.alertField = value;
    }

    [XmlAttribute]
    public string Range
    {
      get => this.rangeField;
      set => this.rangeField = value;
    }

    [XmlAttribute]
    public string Preserve
    {
      get => this.preserveField;
      set => this.preserveField = value;
    }

    [XmlAttribute]
    public string Script
    {
      get => this.scriptField;
      set => this.scriptField = value;
    }

    [XmlAttribute]
    public string FireX
    {
      get => this.fireXField;
      set => this.fireXField = value;
    }

    [XmlAttribute]
    public string FireY
    {
      get => this.fireYField;
      set => this.fireYField = value;
    }

    [XmlAttribute]
    public string DropId
    {
      get => this.dropIdField;
      set => this.dropIdField = value;
    }
  }
}
