// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.PetEquipDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class PetEquipDataInfo : DataObject
  {
    private ItemTemplateInfo _template;
    private int _ID;
    private int _userID;
    private int _petID;
    private int _eqtemplateID;
    private int _eqType;
    private DateTime _startTime;
    private int _validDate;
    private bool _isExit;

    public PetEquipDataInfo(ItemTemplateInfo temp) => this._template = temp;

    public ItemTemplateInfo Template => this._template;

    public PetEquipDataInfo addTempalte(ItemTemplateInfo Template) => new PetEquipDataInfo(Template)
    {
      _ID = this._ID,
      _userID = this._userID,
      _petID = this._petID,
      _eqType = this._eqType,
      _eqtemplateID = this._eqtemplateID,
      _validDate = this._validDate,
      _startTime = this._startTime,
      _isExit = this._isExit
    };

    public int ID
    {
      get => this._ID;
      set
      {
        this._ID = value;
        this._isDirty = true;
      }
    }

    public int UserID
    {
      get => this._userID;
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
    }

    public int PetID
    {
      get => this._petID;
      set
      {
        this._petID = value;
        this._isDirty = true;
      }
    }

    public int eqTemplateID
    {
      get => this._eqtemplateID;
      set
      {
        this._eqtemplateID = value;
        this._isDirty = true;
      }
    }

    public int eqType
    {
      get => this._eqType;
      set
      {
        this._eqType = value;
        this._isDirty = true;
      }
    }

    public DateTime startTime
    {
      get => this._startTime;
      set
      {
        this._startTime = value;
        this._isDirty = true;
      }
    }

    public int ValidDate
    {
      get => this._validDate;
      set
      {
        this._validDate = value;
        this._isDirty = true;
      }
    }

    public bool IsValidate() => (uint) this._validDate <= 0U || DateTime.Compare(this._startTime.AddDays((double) this._validDate), DateTime.Now) > 0;

    public bool IsExit
    {
      get => this._isExit;
      set
      {
        this._isExit = value;
        this._isDirty = true;
      }
    }
  }
}
