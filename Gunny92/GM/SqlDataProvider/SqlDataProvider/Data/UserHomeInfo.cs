// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserHomeInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserHomeInfo : DataObject
  {
    private int _id;
    private int _userID;
    private int _houseStage;
    private int _energyCount;
    private int _drinkCount;
    private DateTime _cdEndTime;
    private int _pourCount;
    private int _tasteCount;
    private int _enableFight;
    private int _gold;
    private int _blood;
    private string _yardAdornInfo;
    private string _houseAdornInfo;
    private string _logTaste;
    private DateTime _lastLogin;
    private int _fishGameTime;
    private int _fishScore;
    private int _dayScore;
    private int _maxScore;
    private int _remainCount;
    private string _moneyTrees;
    private int _numRedPkgRemain;

    public int ID
    {
      get => this._id;
      set
      {
        this._id = value;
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

    public int houseStage
    {
      get => this._houseStage;
      set
      {
        this._houseStage = value;
        this._isDirty = true;
      }
    }

    public int energyCount
    {
      get => this._energyCount;
      set
      {
        this._energyCount = value;
        this._isDirty = true;
      }
    }

    public int drinkCount
    {
      get => this._drinkCount;
      set
      {
        this._drinkCount = value;
        this._isDirty = true;
      }
    }

    public DateTime cdEndTime
    {
      get => this._cdEndTime;
      set
      {
        this._cdEndTime = value;
        this._isDirty = true;
      }
    }

    public int pourCount
    {
      get => this._pourCount;
      set
      {
        this._pourCount = value;
        this._isDirty = true;
      }
    }

    public int tasteCount
    {
      get => this._tasteCount;
      set
      {
        this._tasteCount = value;
        this._isDirty = true;
      }
    }

    public int enableFight
    {
      get => this._enableFight;
      set
      {
        this._enableFight = value;
        this._isDirty = true;
      }
    }

    public int Gold
    {
      get => this._gold;
      set
      {
        this._gold = value;
        this._isDirty = true;
      }
    }

    public int Blood
    {
      get => this._blood;
      set
      {
        this._blood = value;
        this._isDirty = true;
      }
    }

    public string yardAdornInfo
    {
      get => this._yardAdornInfo;
      set
      {
        this._yardAdornInfo = value;
        this._isDirty = true;
      }
    }

    public string houseAdornInfo
    {
      get => this._houseAdornInfo;
      set
      {
        this._houseAdornInfo = value;
        this._isDirty = true;
      }
    }

    public string LogTaste
    {
      get => this._logTaste;
      set
      {
        this._logTaste = value;
        this._isDirty = true;
      }
    }

    public DateTime LastLogin
    {
      get => this._lastLogin;
      set
      {
        this._lastLogin = value;
        this._isDirty = true;
      }
    }

    public int fishGameTime
    {
      get => this._fishGameTime;
      set
      {
        this._fishGameTime = value;
        this._isDirty = true;
      }
    }

    public int fishScore
    {
      get => this._fishScore;
      set
      {
        this._fishScore = value;
        this._isDirty = true;
      }
    }

    public int dayScore
    {
      get => this._dayScore;
      set
      {
        this._dayScore = value;
        this._isDirty = true;
      }
    }

    public int maxScore
    {
      get => this._maxScore;
      set
      {
        this._maxScore = value;
        this._isDirty = true;
      }
    }

    public int remainCount
    {
      get => this._remainCount;
      set
      {
        this._remainCount = value;
        this._isDirty = true;
      }
    }

    public string MoneyTrees
    {
      get => this._moneyTrees;
      set
      {
        this._moneyTrees = value;
        this._isDirty = true;
      }
    }

    public int NumRedPkgRemain
    {
      get => this._numRedPkgRemain;
      set
      {
        this._numRedPkgRemain = value;
        this._isDirty = true;
      }
    }
  }
}
