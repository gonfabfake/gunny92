// Decompiled with JetBrains decompiler
// Type: RuneTemplate.ResultRuneTemplateRune
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace RuneTemplate
{
  [XmlType(AnonymousType = true)]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [DesignerCategory("code")]
  [Serializable]
  public class ResultRuneTemplateRune
  {
    private string templateIDField;
    private string nextTemplateIDField;
    private string nameField;
    private string baseLevelField;
    private string maxLevelField;
    private string type1Field;
    private string attribute1Field;
    private string turn1Field;
    private string rate1Field;
    private string type2Field;
    private string attribute2Field;
    private string turn2Field;
    private string rate2Field;
    private string type3Field;
    private string attribute3Field;
    private string turn3Field;
    private string rate3Field;

    [XmlAttribute]
    public string TemplateID
    {
      get => this.templateIDField;
      set => this.templateIDField = value;
    }

    [XmlAttribute]
    public string NextTemplateID
    {
      get => this.nextTemplateIDField;
      set => this.nextTemplateIDField = value;
    }

    [XmlAttribute]
    public string Name
    {
      get => this.nameField;
      set => this.nameField = value;
    }

    [XmlAttribute]
    public string BaseLevel
    {
      get => this.baseLevelField;
      set => this.baseLevelField = value;
    }

    [XmlAttribute]
    public string MaxLevel
    {
      get => this.maxLevelField;
      set => this.maxLevelField = value;
    }

    [XmlAttribute]
    public string Type1
    {
      get => this.type1Field;
      set => this.type1Field = value;
    }

    [XmlAttribute]
    public string Attribute1
    {
      get => this.attribute1Field;
      set => this.attribute1Field = value;
    }

    [XmlAttribute]
    public string Turn1
    {
      get => this.turn1Field;
      set => this.turn1Field = value;
    }

    [XmlAttribute]
    public string Rate1
    {
      get => this.rate1Field;
      set => this.rate1Field = value;
    }

    [XmlAttribute]
    public string Type2
    {
      get => this.type2Field;
      set => this.type2Field = value;
    }

    [XmlAttribute]
    public string Attribute2
    {
      get => this.attribute2Field;
      set => this.attribute2Field = value;
    }

    [XmlAttribute]
    public string Turn2
    {
      get => this.turn2Field;
      set => this.turn2Field = value;
    }

    [XmlAttribute]
    public string Rate2
    {
      get => this.rate2Field;
      set => this.rate2Field = value;
    }

    [XmlAttribute]
    public string Type3
    {
      get => this.type3Field;
      set => this.type3Field = value;
    }

    [XmlAttribute]
    public string Attribute3
    {
      get => this.attribute3Field;
      set => this.attribute3Field = value;
    }

    [XmlAttribute]
    public string Turn3
    {
      get => this.turn3Field;
      set => this.turn3Field = value;
    }

    [XmlAttribute]
    public string Rate3
    {
      get => this.rate3Field;
      set => this.rate3Field = value;
    }
  }
}
