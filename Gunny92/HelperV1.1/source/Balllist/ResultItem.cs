// Decompiled with JetBrains decompiler
// Type: Balllist.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Balllist
{
  [XmlType(AnonymousType = true)]
  [DesignerCategory("code")]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [Serializable]
  public class ResultItem
  {
    private string idField;
    private string powerField;
    private string radiiField;
    private string flyingParticalField;
    private string bombParticalField;
    private string craterField;
    private string attackResponseField;
    private string isSpinField;
    private string spinVField;
    private string spinVAField;
    private string amountField;
    private string windField;
    private string dragIndexField;
    private string weightField;
    private string shakeField;
    private string shootSoundField;
    private string bombSoundField;
    private string actionTypeField;
    private string massField;

    [XmlAttribute]
    public string ID
    {
      get => this.idField;
      set => this.idField = value;
    }

    [XmlAttribute]
    public string Power
    {
      get => this.powerField;
      set => this.powerField = value;
    }

    [XmlAttribute]
    public string Radii
    {
      get => this.radiiField;
      set => this.radiiField = value;
    }

    [XmlAttribute]
    public string FlyingPartical
    {
      get => this.flyingParticalField;
      set => this.flyingParticalField = value;
    }

    [XmlAttribute]
    public string BombPartical
    {
      get => this.bombParticalField;
      set => this.bombParticalField = value;
    }

    [XmlAttribute]
    public string Crater
    {
      get => this.craterField;
      set => this.craterField = value;
    }

    [XmlAttribute]
    public string AttackResponse
    {
      get => this.attackResponseField;
      set => this.attackResponseField = value;
    }

    [XmlAttribute]
    public string IsSpin
    {
      get => this.isSpinField;
      set => this.isSpinField = value;
    }

    [XmlAttribute]
    public string SpinV
    {
      get => this.spinVField;
      set => this.spinVField = value;
    }

    [XmlAttribute]
    public string SpinVA
    {
      get => this.spinVAField;
      set => this.spinVAField = value;
    }

    [XmlAttribute]
    public string Amount
    {
      get => this.amountField;
      set => this.amountField = value;
    }

    [XmlAttribute]
    public string Wind
    {
      get => this.windField;
      set => this.windField = value;
    }

    [XmlAttribute]
    public string DragIndex
    {
      get => this.dragIndexField;
      set => this.dragIndexField = value;
    }

    [XmlAttribute]
    public string Weight
    {
      get => this.weightField;
      set => this.weightField = value;
    }

    [XmlAttribute]
    public string Shake
    {
      get => this.shakeField;
      set => this.shakeField = value;
    }

    [XmlAttribute]
    public string ShootSound
    {
      get => this.shootSoundField;
      set => this.shootSoundField = value;
    }

    [XmlAttribute]
    public string BombSound
    {
      get => this.bombSoundField;
      set => this.bombSoundField = value;
    }

    [XmlAttribute]
    public string ActionType
    {
      get => this.actionTypeField;
      set => this.actionTypeField = value;
    }

    [XmlAttribute]
    public string Mass
    {
      get => this.massField;
      set => this.massField = value;
    }
  }
}
