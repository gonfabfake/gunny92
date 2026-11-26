// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UsersMagicHouseInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UsersMagicHouseInfo : DataObject
  {
    private int _iD;
    private int _userID;
    private bool _isOpen;
    private bool _isMagicRoomShow;
    private int _magicJuniorLv;
    private int _magicJuniorExp;
    private int _magicMidLv;
    private int _magicMidExp;
    private int _magicSeniorLv;
    private int _magicSeniorExp;
    private int _freeGetCount;
    private DateTime _freeGetTime;
    private int _chargeGetCount;
    private DateTime _chargeGetTime;
    private int _depotCount;
    private int _essence;
    private string _activityWeapons;

    public int ID
    {
      get => this._iD;
      set
      {
        this._iD = value;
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

    public bool isOpen
    {
      get => this._isOpen;
      set
      {
        this._isOpen = value;
        this._isDirty = true;
      }
    }

    public bool isMagicRoomShow
    {
      get => this._isMagicRoomShow;
      set
      {
        this._isMagicRoomShow = value;
        this._isDirty = true;
      }
    }

    public int magicJuniorLv
    {
      get => this._magicJuniorLv;
      set
      {
        this._magicJuniorLv = value;
        this._isDirty = true;
      }
    }

    public int magicJuniorExp
    {
      get => this._magicJuniorExp;
      set
      {
        this._magicJuniorExp = value;
        this._isDirty = true;
      }
    }

    public int magicMidLv
    {
      get => this._magicMidLv;
      set
      {
        this._magicMidLv = value;
        this._isDirty = true;
      }
    }

    public int magicMidExp
    {
      get => this._magicMidExp;
      set
      {
        this._magicMidExp = value;
        this._isDirty = true;
      }
    }

    public int magicSeniorLv
    {
      get => this._magicSeniorLv;
      set
      {
        this._magicSeniorLv = value;
        this._isDirty = true;
      }
    }

    public int magicSeniorExp
    {
      get => this._magicSeniorExp;
      set
      {
        this._magicSeniorExp = value;
        this._isDirty = true;
      }
    }

    public int freeGetCount
    {
      get => this._freeGetCount;
      set
      {
        this._freeGetCount = value;
        this._isDirty = true;
      }
    }

    public DateTime freeGetTime
    {
      get => this._freeGetTime;
      set
      {
        this._freeGetTime = value;
        this._isDirty = true;
      }
    }

    public int chargeGetCount
    {
      get => this._chargeGetCount;
      set
      {
        this._chargeGetCount = value;
        this._isDirty = true;
      }
    }

    public DateTime chargeGetTime
    {
      get => this._chargeGetTime;
      set
      {
        this._chargeGetTime = value;
        this._isDirty = true;
      }
    }

    public int depotCount
    {
      get => this._depotCount;
      set
      {
        this._depotCount = value;
        this._isDirty = true;
      }
    }

    public int essence
    {
      get => this._essence;
      set
      {
        this._essence = value;
        this._isDirty = true;
      }
    }

    public string activityWeapons
    {
      get => this._activityWeapons;
      set
      {
        this._activityWeapons = value;
        this._isDirty = true;
      }
    }
  }
}
