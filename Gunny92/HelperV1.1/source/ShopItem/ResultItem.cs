// Decompiled with JetBrains decompiler
// Type: ShopItem.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace ShopItem
{
  [XmlType(AnonymousType = true)]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DebuggerStepThrough]
  [DesignerCategory("code")]
  [Serializable]
  public class ResultItem
  {
    private uint idField;
    private ushort shopIDField;
    private byte groupIDField;
    private uint templateIDField;
    private byte buyTypeField;
    private string isContinueField;
    private byte isBindField;
    private byte isVouchField;
    private byte labelField;
    private Decimal beatField;
    private ushort aUnitField;
    private short aPrice1Field;
    private uint aValue1Field;
    private sbyte aPrice2Field;
    private byte aValue2Field;
    private sbyte aPrice3Field;
    private byte aValue3Field;
    private short bUnitField;
    private sbyte bPrice1Field;
    private int bValue1Field;
    private sbyte bPrice2Field;
    private byte bValue2Field;
    private sbyte bPrice3Field;
    private byte bValue3Field;
    private short cUnitField;
    private sbyte cPrice1Field;
    private int cValue1Field;
    private sbyte cPrice2Field;
    private byte cValue2Field;
    private sbyte cPrice3Field;
    private byte cValue3Field;
    private bool isCheapField;
    private short limitCountField;
    private DateTime startDateField;
    private DateTime endDateField;

    [XmlAttribute]
    public uint ID
    {
      get => this.idField;
      set => this.idField = value;
    }

    [XmlAttribute]
    public ushort ShopID
    {
      get => this.shopIDField;
      set => this.shopIDField = value;
    }

    [XmlAttribute]
    public byte GroupID
    {
      get => this.groupIDField;
      set => this.groupIDField = value;
    }

    [XmlAttribute]
    public uint TemplateID
    {
      get => this.templateIDField;
      set => this.templateIDField = value;
    }

    [XmlAttribute]
    public byte BuyType
    {
      get => this.buyTypeField;
      set => this.buyTypeField = value;
    }

    [XmlAttribute]
    public string IsContinue
    {
      get => this.isContinueField;
      set => this.isContinueField = value;
    }

    [XmlAttribute]
    public byte IsBind
    {
      get => this.isBindField;
      set => this.isBindField = value;
    }

    [XmlAttribute]
    public byte IsVouch
    {
      get => this.isVouchField;
      set => this.isVouchField = value;
    }

    [XmlAttribute]
    public byte Label
    {
      get => this.labelField;
      set => this.labelField = value;
    }

    [XmlAttribute]
    public Decimal Beat
    {
      get => this.beatField;
      set => this.beatField = value;
    }

    [XmlAttribute]
    public ushort AUnit
    {
      get => this.aUnitField;
      set => this.aUnitField = value;
    }

    [XmlAttribute]
    public short APrice1
    {
      get => this.aPrice1Field;
      set => this.aPrice1Field = value;
    }

    [XmlAttribute]
    public uint AValue1
    {
      get => this.aValue1Field;
      set => this.aValue1Field = value;
    }

    [XmlAttribute]
    public sbyte APrice2
    {
      get => this.aPrice2Field;
      set => this.aPrice2Field = value;
    }

    [XmlAttribute]
    public byte AValue2
    {
      get => this.aValue2Field;
      set => this.aValue2Field = value;
    }

    [XmlAttribute]
    public sbyte APrice3
    {
      get => this.aPrice3Field;
      set => this.aPrice3Field = value;
    }

    [XmlAttribute]
    public byte AValue3
    {
      get => this.aValue3Field;
      set => this.aValue3Field = value;
    }

    [XmlAttribute]
    public short BUnit
    {
      get => this.bUnitField;
      set => this.bUnitField = value;
    }

    [XmlAttribute]
    public sbyte BPrice1
    {
      get => this.bPrice1Field;
      set => this.bPrice1Field = value;
    }

    [XmlAttribute]
    public int BValue1
    {
      get => this.bValue1Field;
      set => this.bValue1Field = value;
    }

    [XmlAttribute]
    public sbyte BPrice2
    {
      get => this.bPrice2Field;
      set => this.bPrice2Field = value;
    }

    [XmlAttribute]
    public byte BValue2
    {
      get => this.bValue2Field;
      set => this.bValue2Field = value;
    }

    [XmlAttribute]
    public sbyte BPrice3
    {
      get => this.bPrice3Field;
      set => this.bPrice3Field = value;
    }

    [XmlAttribute]
    public byte BValue3
    {
      get => this.bValue3Field;
      set => this.bValue3Field = value;
    }

    [XmlAttribute]
    public short CUnit
    {
      get => this.cUnitField;
      set => this.cUnitField = value;
    }

    [XmlAttribute]
    public sbyte CPrice1
    {
      get => this.cPrice1Field;
      set => this.cPrice1Field = value;
    }

    [XmlAttribute]
    public int CValue1
    {
      get => this.cValue1Field;
      set => this.cValue1Field = value;
    }

    [XmlAttribute]
    public sbyte CPrice2
    {
      get => this.cPrice2Field;
      set => this.cPrice2Field = value;
    }

    [XmlAttribute]
    public byte CValue2
    {
      get => this.cValue2Field;
      set => this.cValue2Field = value;
    }

    [XmlAttribute]
    public sbyte CPrice3
    {
      get => this.cPrice3Field;
      set => this.cPrice3Field = value;
    }

    [XmlAttribute]
    public byte CValue3
    {
      get => this.cValue3Field;
      set => this.cValue3Field = value;
    }

    [XmlAttribute]
    public bool IsCheap
    {
      get => this.isCheapField;
      set => this.isCheapField = value;
    }

    [XmlAttribute]
    public short LimitCount
    {
      get => this.limitCountField;
      set => this.limitCountField = value;
    }

    [XmlAttribute]
    public DateTime StartDate
    {
      get => this.startDateField;
      set => this.startDateField = value;
    }

    [XmlAttribute]
    public DateTime EndDate
    {
      get => this.endDateField;
      set => this.endDateField = value;
    }
  }
}
