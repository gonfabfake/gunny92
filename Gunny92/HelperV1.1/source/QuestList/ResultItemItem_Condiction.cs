// Decompiled with JetBrains decompiler
// Type: QuestList.ResultItemItem_Condiction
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
  [DesignerCategory("code")]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [XmlType(AnonymousType = true)]
  [DebuggerStepThrough]
  [Serializable]
  public class ResultItemItem_Condiction
  {
    private string questIDField;
    private string condictionIDField;
    private string condictionTitleField;
    private string condictionTypeField;
    private string para1Field;
    private string para2Field;
    private string isOpitionalField;

    [XmlAttribute]
    public string QuestID
    {
      get => this.questIDField;
      set => this.questIDField = value;
    }

    [XmlAttribute]
    public string CondictionID
    {
      get => this.condictionIDField;
      set => this.condictionIDField = value;
    }

    [XmlAttribute]
    public string CondictionTitle
    {
      get => this.condictionTitleField;
      set => this.condictionTitleField = value;
    }

    [XmlAttribute]
    public string CondictionType
    {
      get => this.condictionTypeField;
      set => this.condictionTypeField = value;
    }

    [XmlAttribute]
    public string Para1
    {
      get => this.para1Field;
      set => this.para1Field = value;
    }

    [XmlAttribute]
    public string Para2
    {
      get => this.para2Field;
      set => this.para2Field = value;
    }

    [XmlAttribute]
    public string isOpitional
    {
      get => this.isOpitionalField;
      set => this.isOpitionalField = value;
    }
  }
}
