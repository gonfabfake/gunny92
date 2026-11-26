// Decompiled with JetBrains decompiler
// Type: QuestList.ResultRate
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
  public class ResultRate
  {
    private string bindMoneyRateField;
    private string expRateField;
    private string goldRateField;
    private string exploitRateField;
    private string canOneKeyFinishTimeField;

    [XmlAttribute]
    public string BindMoneyRate
    {
      get => this.bindMoneyRateField;
      set => this.bindMoneyRateField = value;
    }

    [XmlAttribute]
    public string ExpRate
    {
      get => this.expRateField;
      set => this.expRateField = value;
    }

    [XmlAttribute]
    public string GoldRate
    {
      get => this.goldRateField;
      set => this.goldRateField = value;
    }

    [XmlAttribute]
    public string ExploitRate
    {
      get => this.exploitRateField;
      set => this.exploitRateField = value;
    }

    [XmlAttribute]
    public string CanOneKeyFinishTime
    {
      get => this.canOneKeyFinishTimeField;
      set => this.canOneKeyFinishTimeField = value;
    }
  }
}
