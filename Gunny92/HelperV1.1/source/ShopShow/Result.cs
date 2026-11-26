// Decompiled with JetBrains decompiler
// Type: ShopShow.Result
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace ShopShow
{
  [XmlRoot(IsNullable = false, Namespace = "")]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [DesignerCategory("code")]
  [XmlType(AnonymousType = true)]
  [Serializable]
  public class Result
  {
    private ResultStoreItem[] storeField;
    private string valueField;
    private string messageField;

    [XmlArrayItem("Item", typeof (ResultStoreItem), Form = XmlSchemaForm.Unqualified, IsNullable = false)]
    [XmlArray(Form = XmlSchemaForm.Unqualified)]
    public ResultStoreItem[] Store
    {
      get => this.storeField;
      set => this.storeField = value;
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
