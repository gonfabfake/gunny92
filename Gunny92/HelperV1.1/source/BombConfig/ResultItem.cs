// Decompiled with JetBrains decompiler
// Type: BombConfig.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace BombConfig
{
  [XmlType(AnonymousType = true)]
  [DebuggerStepThrough]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DesignerCategory("code")]
  [Serializable]
  public class ResultItem
  {
    private string templateIDField;
    private string commonField;
    private string commonAddWoundField;
    private string commonMultiBallField;
    private string specialField;

    [XmlAttribute]
    public string TemplateID
    {
      get => this.templateIDField;
      set => this.templateIDField = value;
    }

    [XmlAttribute]
    public string Common
    {
      get => this.commonField;
      set => this.commonField = value;
    }

    [XmlAttribute]
    public string CommonAddWound
    {
      get => this.commonAddWoundField;
      set => this.commonAddWoundField = value;
    }

    [XmlAttribute]
    public string CommonMultiBall
    {
      get => this.commonMultiBallField;
      set => this.commonMultiBallField = value;
    }

    [XmlAttribute]
    public string Special
    {
      get => this.specialField;
      set => this.specialField = value;
    }
  }
}
