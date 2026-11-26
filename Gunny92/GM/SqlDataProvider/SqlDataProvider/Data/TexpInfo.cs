// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.TexpInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class TexpInfo : DataObject
  {
    private int _userID;
    private int _spdTexpExp;
    private int _attTexpExp;
    private int _defTexpExp;
    private int _hpTexpExp;
    private int _lukTexpExp;
    private int _texpTaskCount;
    private int _texpCount;
    private DateTime _texpTaskDate;
    private int _magicAtkTexpExp;
    private int _magicDefTexpExp;
    private int _magicTexpCount;

    public int ID { get; set; }

    public int UserID
    {
      get => this._userID;
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
    }

    public int spdTexpExp
    {
      get => this._spdTexpExp;
      set
      {
        this._spdTexpExp = value;
        this._isDirty = true;
      }
    }

    public int attTexpExp
    {
      get => this._attTexpExp;
      set
      {
        this._attTexpExp = value;
        this._isDirty = true;
      }
    }

    public int defTexpExp
    {
      get => this._defTexpExp;
      set
      {
        this._defTexpExp = value;
        this._isDirty = true;
      }
    }

    public int hpTexpExp
    {
      get => this._hpTexpExp;
      set
      {
        this._hpTexpExp = value;
        this._isDirty = true;
      }
    }

    public int lukTexpExp
    {
      get => this._lukTexpExp;
      set
      {
        this._lukTexpExp = value;
        this._isDirty = true;
      }
    }

    public int texpTaskCount
    {
      get => this._texpTaskCount;
      set
      {
        this._texpTaskCount = value;
        this._isDirty = true;
      }
    }

    public int texpCount
    {
      get => this._texpCount;
      set
      {
        this._texpCount = value;
        this._isDirty = true;
      }
    }

    public DateTime texpTaskDate
    {
      get => this._texpTaskDate;
      set
      {
        this._texpTaskDate = value;
        this._isDirty = true;
      }
    }

    public bool IsValidadteTexp() => this._texpTaskDate.Date < DateTime.Now.Date;

    public int magicAtkTexpExp
    {
      get => this._magicAtkTexpExp;
      set
      {
        this._magicAtkTexpExp = value;
        this._isDirty = true;
      }
    }

    public int magicDefTexpExp
    {
      get => this._magicDefTexpExp;
      set
      {
        this._magicDefTexpExp = value;
        this._isDirty = true;
      }
    }

    public int magicTexpCount
    {
      get => this._magicTexpCount;
      set
      {
        this._magicTexpCount = value;
        this._isDirty = true;
      }
    }
  }
}
