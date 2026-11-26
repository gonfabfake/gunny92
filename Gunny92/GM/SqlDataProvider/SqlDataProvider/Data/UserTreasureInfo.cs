// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserTreasureInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserTreasureInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private string _NickName;
    private int _logoinDays;
    private int _treasure;
    private int _treasureAdd;
    private int _friendHelpTimes;
    private bool _isEndTreasure;
    private bool _isBeginTreasure;
    private DateTime _lastLoginDay;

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

    public string NickName
    {
      get => this._NickName;
      set
      {
        this._NickName = value;
        this._isDirty = true;
      }
    }

    public int logoinDays
    {
      get => this._logoinDays;
      set
      {
        this._logoinDays = value;
        this._isDirty = true;
      }
    }

    public int treasure
    {
      get => this._treasure;
      set
      {
        this._treasure = value;
        this._isDirty = true;
      }
    }

    public int treasureAdd
    {
      get => this._treasureAdd;
      set
      {
        this._treasureAdd = value;
        this._isDirty = true;
      }
    }

    public int friendHelpTimes
    {
      get => this._friendHelpTimes;
      set
      {
        this._friendHelpTimes = value;
        this._isDirty = true;
      }
    }

    public bool isEndTreasure
    {
      get => this._isEndTreasure;
      set
      {
        this._isEndTreasure = value;
        this._isDirty = true;
      }
    }

    public bool isBeginTreasure
    {
      get => this._isBeginTreasure;
      set
      {
        this._isBeginTreasure = value;
        this._isDirty = true;
      }
    }

    public DateTime LastLoginDay
    {
      get => this._lastLoginDay;
      set
      {
        this._lastLoginDay = value;
        this._isDirty = true;
      }
    }

    public bool isValidDate() => this._lastLoginDay.Date < DateTime.Now.Date;
  }
}
