// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.BoguAdventureDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class BoguAdventureDataInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _currentIndex;
    private int _hp;
    private int _isAcquireAward1;
    private int _isAcquireAward2;
    private int _isAcquireAward3;
    private int _openCount;
    private bool _isFreeReset;
    private int _resetCount;
    private string _cellInfo;
    private string _awardCount;
    private DateTime _lastEnterGame;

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

    public int currentIndex
    {
      get => this._currentIndex;
      set
      {
        this._currentIndex = value;
        this._isDirty = true;
      }
    }

    public int hp
    {
      get => this._hp;
      set
      {
        this._hp = value;
        this._isDirty = true;
      }
    }

    public int isAcquireAward1
    {
      get => this._isAcquireAward1;
      set
      {
        this._isAcquireAward1 = value;
        this._isDirty = true;
      }
    }

    public int isAcquireAward2
    {
      get => this._isAcquireAward2;
      set
      {
        this._isAcquireAward2 = value;
        this._isDirty = true;
      }
    }

    public int isAcquireAward3
    {
      get => this._isAcquireAward3;
      set
      {
        this._isAcquireAward3 = value;
        this._isDirty = true;
      }
    }

    public int openCount
    {
      get => this._openCount;
      set
      {
        this._openCount = value;
        this._isDirty = true;
      }
    }

    public bool isFreeReset
    {
      get => this._isFreeReset;
      set
      {
        this._isFreeReset = value;
        this._isDirty = true;
      }
    }

    public int resetCount
    {
      get => this._resetCount;
      set
      {
        this._resetCount = value;
        this._isDirty = true;
      }
    }

    public string cellInfo
    {
      get => this._cellInfo;
      set
      {
        this._cellInfo = value;
        this._isDirty = true;
      }
    }

    public string awardCount
    {
      get => this._awardCount;
      set
      {
        this._awardCount = value;
        this._isDirty = true;
      }
    }

    public DateTime lastEnterGame
    {
      get => this._lastEnterGame;
      set
      {
        this._lastEnterGame = value;
        this._isDirty = true;
      }
    }
  }
}
