// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ActiveSystemInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ActiveSystemInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _myRank;
    private string _nickName;
    private int _zoneID;
    private string _zoneName;
    private int _totalScore;
    private int _useableScore;
    private int _entertamentPoint;
    private int _dayScore;
    private bool _CanGetGift;
    private int _AvailTime;
    private int _canOpenCounts;
    private int _canEagleEyeCounts;
    private DateTime _lastFlushTime;
    private bool _isShowAll;
    private int _isBuy;
    private int _activeMoney;
    private int _activityTanabataNum;
    private int _challengeNum;
    private int _buyBuffNum;
    private int _damageNum;
    private int _luckystarCoins;
    private DateTime _lastEnterYearMonter;
    private string _boxState;
    private string _CryptBoss;
    private int _dDPlayPoint;
    private DateTime _lastEnterWorshiped;
    private int _updateFreeCounts;
    private int _updateWorshipedCounts;
    private int _update200State;
    private int _luckCount;
    private int _remainTimes;
    private DateTime _lastRefresh;
    private int _curRefreshedTimes;
    private string _chickActiveData;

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

    public int myRank
    {
      get => this._myRank;
      set
      {
        this._myRank = value;
        this._isDirty = true;
      }
    }

    public string NickName
    {
      get => this._nickName;
      set
      {
        this._nickName = value;
        this._isDirty = true;
      }
    }

    public int ZoneID
    {
      get => this._zoneID;
      set
      {
        this._zoneID = value;
        this._isDirty = true;
      }
    }

    public string ZoneName
    {
      get => this._zoneName;
      set
      {
        this._zoneName = value;
        this._isDirty = true;
      }
    }

    public int totalScore
    {
      get => this._totalScore;
      set
      {
        this._totalScore = value;
        this._isDirty = true;
      }
    }

    public int useableScore
    {
      get => this._useableScore;
      set
      {
        this._useableScore = value;
        this._isDirty = true;
      }
    }

    public int EntertamentPoint
    {
      get => this._entertamentPoint;
      set
      {
        this._entertamentPoint = value;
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

    public bool CanGetGift
    {
      get => this._CanGetGift;
      set
      {
        this._CanGetGift = value;
        this._isDirty = true;
      }
    }

    public int AvailTime
    {
      get => this._AvailTime;
      set
      {
        this._AvailTime = value;
        this._isDirty = true;
      }
    }

    public int canOpenCounts
    {
      get => this._canOpenCounts;
      set
      {
        this._canOpenCounts = value;
        this._isDirty = true;
      }
    }

    public int canEagleEyeCounts
    {
      get => this._canEagleEyeCounts;
      set
      {
        this._canEagleEyeCounts = value;
        this._isDirty = true;
      }
    }

    public DateTime lastFlushTime
    {
      get => this._lastFlushTime;
      set
      {
        this._lastFlushTime = value;
        this._isDirty = true;
      }
    }

    public bool isShowAll
    {
      get => this._isShowAll;
      set
      {
        this._isShowAll = value;
        this._isDirty = true;
      }
    }

    public int isBuy
    {
      get => this._isBuy;
      set
      {
        this._isBuy = value;
        this._isDirty = true;
      }
    }

    public int ActiveMoney
    {
      get => this._activeMoney;
      set
      {
        this._activeMoney = value;
        this._isDirty = true;
      }
    }

    public int activityTanabataNum
    {
      get => this._activityTanabataNum;
      set
      {
        this._activityTanabataNum = value;
        this._isDirty = true;
      }
    }

    public int ChallengeNum
    {
      get => this._challengeNum;
      set
      {
        this._challengeNum = value;
        this._isDirty = true;
      }
    }

    public int BuyBuffNum
    {
      get => this._buyBuffNum;
      set
      {
        this._buyBuffNum = value;
        this._isDirty = true;
      }
    }

    public int DamageNum
    {
      get => this._damageNum;
      set
      {
        this._damageNum = value;
        this._isDirty = true;
      }
    }

    public int LuckystarCoins
    {
      get => this._luckystarCoins;
      set
      {
        this._luckystarCoins = value;
        this._isDirty = true;
      }
    }

    public DateTime lastEnterYearMonter
    {
      get => this._lastEnterYearMonter;
      set
      {
        this._lastEnterYearMonter = value;
        this._isDirty = true;
      }
    }

    public string BoxState
    {
      get => this._boxState;
      set
      {
        this._boxState = value;
        this._isDirty = true;
      }
    }

    public string CryptBoss
    {
      get => this._CryptBoss;
      set
      {
        this._CryptBoss = value;
        this._isDirty = true;
      }
    }

    public int DDPlayPoint
    {
      get => this._dDPlayPoint;
      set
      {
        this._dDPlayPoint = value;
        this._isDirty = true;
      }
    }

    public DateTime lastEnterWorshiped
    {
      get => this._lastEnterWorshiped;
      set
      {
        this._lastEnterWorshiped = value;
        this._isDirty = true;
      }
    }

    public int updateFreeCounts
    {
      get => this._updateFreeCounts;
      set
      {
        this._updateFreeCounts = value;
        this._isDirty = true;
      }
    }

    public int updateWorshipedCounts
    {
      get => this._updateWorshipedCounts;
      set
      {
        this._updateWorshipedCounts = value;
        this._isDirty = true;
      }
    }

    public int update200State
    {
      get => this._update200State;
      set
      {
        this._update200State = value;
        this._isDirty = true;
      }
    }

    public int luckCount
    {
      get => this._luckCount;
      set
      {
        this._luckCount = value;
        this._isDirty = true;
      }
    }

    public int remainTimes
    {
      get => this._remainTimes;
      set
      {
        this._remainTimes = value;
        this._isDirty = true;
      }
    }

    public DateTime LastRefresh
    {
      get => this._lastRefresh;
      set
      {
        this._lastRefresh = value;
        this._isDirty = true;
      }
    }

    public int CurRefreshedTimes
    {
      get => this._curRefreshedTimes;
      set
      {
        this._curRefreshedTimes = value;
        this._isDirty = true;
      }
    }

    public string ChickActiveData
    {
      get => this._chickActiveData;
      set
      {
        this._chickActiveData = value;
        this._isDirty = true;
      }
    }
  }
}
