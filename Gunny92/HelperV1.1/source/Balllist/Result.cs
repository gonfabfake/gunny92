// Decompiled with JetBrains decompiler
// Type: Balllist.Result
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Balllist
{
  [XmlType(AnonymousType = true)]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [XmlRoot(IsNullable = false, Namespace = "")]
  [DebuggerStepThrough]
  [DesignerCategory("code")]
  [Serializable]
  public class Result
  {
    private ResultItem[] itemField;
    private string valueField;
    private string messageField;

    [XmlElement("Item", Form = XmlSchemaForm.Unqualified)]
    public ResultItem[] Item
    {
      get => this.itemField;
      set => this.itemField = value;
    }

    [XmlAttribute]
    public string value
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
  }
}
