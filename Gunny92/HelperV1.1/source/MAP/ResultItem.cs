// Decompiled with JetBrains decompiler
// Type: MAP.ResultItem
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace MAP
{
  [DebuggerStepThrough]
  [XmlType(AnonymousType = true)]
  [GeneratedCode("xsd", "2.0.50727.3038")]
  [DesignerCategory("code")]
  [Serializable]
  public class ResultItem
  {
    private string idField;
    private string nameField;
    private string descriptionField;
    private string foregroundWidthField;
    private string foregroundHeightField;
    private string backroundWidhtField;
    private string backroundHeightField;
    private string deadWidthField;
    private string deadHeightField;
    private string weightField;
    private string dragIndexField;
    private string forePicField;
    private string backPicField;
    private string deadPicField;
    private string picField;
    private string backMusicField;
    private string remarkField;
    private string typeField;

    [XmlAttribute]
    public string ID
    {
      get => this.idField;
      set => this.idField = value;
    }

    [XmlAttribute]
    public string Name
    {
      get => this.nameField;
      set => this.nameField = value;
    }

    [XmlAttribute]
    public string Description
    {
      get => this.descriptionField;
      set => this.descriptionField = value;
    }

    [XmlAttribute]
    public string ForegroundWidth
    {
      get => this.foregroundWidthField;
      set => this.foregroundWidthField = value;
    }

    [XmlAttribute]
    public string ForegroundHeight
    {
      get => this.foregroundHeightField;
      set => this.foregroundHeightField = value;
    }

    [XmlAttribute]
    public string BackroundWidht
    {
      get => this.backroundWidhtField;
      set => this.backroundWidhtField = value;
    }

    [XmlAttribute]
    public string BackroundHeight
    {
      get => this.backroundHeightField;
      set => this.backroundHeightField = value;
    }

    [XmlAttribute]
    public string DeadWidth
    {
      get => this.deadWidthField;
      set => this.deadWidthField = value;
    }

    [XmlAttribute]
    public string DeadHeight
    {
      get => this.deadHeightField;
      set => this.deadHeightField = value;
    }

    [XmlAttribute]
    public string Weight
    {
      get => this.weightField;
      set => this.weightField = value;
    }

    [XmlAttribute]
    public string DragIndex
    {
      get => this.dragIndexField;
      set => this.dragIndexField = value;
    }

    [XmlAttribute]
    public string ForePic
    {
      get => this.forePicField;
      set => this.forePicField = value;
    }

    [XmlAttribute]
    public string BackPic
    {
      get => this.backPicField;
      set => this.backPicField = value;
    }

    [XmlAttribute]
    public string DeadPic
    {
      get => this.deadPicField;
      set => this.deadPicField = value;
    }

    [XmlAttribute]
    public string Pic
    {
      get => this.picField;
      set => this.picField = value;
    }

    [XmlAttribute]
    public string BackMusic
    {
      get => this.backMusicField;
      set => this.backMusicField = value;
    }

    [XmlAttribute]
    public string Remark
    {
      get => this.remarkField;
      set => this.remarkField = value;
    }

    [XmlAttribute]
    public string Type
    {
      get => this.typeField;
      set => this.typeField = value;
    }
  }
}
