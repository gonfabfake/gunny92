// Decompiled with JetBrains decompiler
// Type: ShopShow.ResultStoreItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ShopShow
{
  [DesignerCategory("code")]
  [XmlType(AnonymousType = true)]
  [DebuggerStepThrough]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [Serializable]
  public class ResultStoreItem
  {
    private string typeField;
    private string shopIdField;

    [XmlAttribute]
    public string Type
    {
      get => this.typeField;
      set => this.typeField = value;
    }

    [XmlAttribute]
    public string ShopId
    {
      get => this.shopIdField;
      set => this.shopIdField = value;
    }
  }
}
