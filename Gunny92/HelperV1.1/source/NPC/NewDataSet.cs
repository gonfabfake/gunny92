// Decompiled with JetBrains decompiler
// Type: NPC.NewDataSet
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
  [DebuggerStepThrough]
  [XmlType(AnonymousType = true)]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [XmlRoot(IsNullable = false, Namespace = "")]
  [DesignerCategory("code")]
  [Serializable]
  public class NewDataSet
  {
    private Result[] itemsField;

    [XmlElement("Result")]
    public Result[] Items
    {
      get => this.itemsField;
      set => this.itemsField = value;
    }
  }
}
