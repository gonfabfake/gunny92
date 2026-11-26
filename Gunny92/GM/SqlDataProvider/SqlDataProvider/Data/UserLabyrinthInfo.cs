// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserLabyrinthInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserLabyrinthInfo : DataObject
  {
    private int _userID;
    private int _myProgress;
    private int _myRanking;
    private bool _completeChallenge;
    private bool _isDoubleAward;
    private int _currentFloor;
    private int _accumulateExp;
    private int _remainTime;
    private int _currentRemainTime;
    private int _cleanOutAllTime;
    private int _cleanOutGold;
    private bool _tryAgainComplete;
    private bool _isInGame;
    private bool _isCleanOut;
    private bool _serverMultiplyingPower;
    private DateTime _lastDate;
    private string _processAward;

    public int UserID
    {
      get => this._userID;
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
    }

    public int myProgress
    {
      get => this._myProgress;
      set
      {
        this._myProgress = value;
        this._isDirty = true;
      }
    }

    public int myRanking
    {
      get => this._myRanking;
      set
      {
        this._myRanking = value;
        this._isDirty = true;
      }
    }

    public bool completeChallenge
    {
      get => this._completeChallenge;
      set
      {
        this._completeChallenge = value;
        this._isDirty = true;
      }
    }

    public bool isDoubleAward
    {
      get => this._isDoubleAward;
      set
      {
        this._isDoubleAward = value;
        this._isDirty = true;
      }
    }

    public int currentFloor
    {
      get => this._currentFloor;
      set
      {
        this._currentFloor = value;
        this._isDirty = true;
      }
    }

    public int accumulateExp
    {
      get => this._accumulateExp;
      set
      {
        this._accumulateExp = value;
        this._isDirty = true;
      }
    }

    public int remainTime
    {
      get => this._remainTime;
      set
      {
        this._remainTime = value;
        this._isDirty = true;
      }
    }

    public int currentRemainTime
    {
      get => this._currentRemainTime;
      set
      {
        this._currentRemainTime = value;
        this._isDirty = true;
      }
    }

    public int cleanOutAllTime
    {
      get => this._cleanOutAllTime;
      set
      {
        this._cleanOutAllTime = value;
        this._isDirty = true;
      }
    }

    public int cleanOutGold
    {
      get => this._cleanOutGold;
      set
      {
        this._cleanOutGold = value;
        this._isDirty = true;
      }
    }

    public bool tryAgainComplete
    {
      get => this._tryAgainComplete;
      set
      {
        this._tryAgainComplete = value;
        this._isDirty = true;
      }
    }

    public bool isInGame
    {
      get => this._isInGame;
      set
      {
        this._isInGame = value;
        this._isDirty = true;
      }
    }

    public bool isCleanOut
    {
      get => this._isCleanOut;
      set
      {
        this._isCleanOut = value;
        this._isDirty = true;
      }
    }

    public bool serverMultiplyingPower
    {
      get => this._serverMultiplyingPower;
      set
      {
        this._serverMultiplyingPower = value;
        this._isDirty = true;
      }
    }

    public DateTime LastDate
    {
      get => this._lastDate;
      set
      {
        this._lastDate = value;
        this._isDirty = true;
      }
    }

    public string ProcessAward
    {
      get => this._processAward;
      set
      {
        this._processAward = value;
        this._isDirty = true;
      }
    }

    public bool isValidDate() => this._lastDate.Date < DateTime.Now.Date;
  }
}
