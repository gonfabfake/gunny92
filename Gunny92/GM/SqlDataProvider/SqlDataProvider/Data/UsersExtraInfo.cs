// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UsersExtraInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UsersExtraInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _starlevel;
    private int _nowPosition;
    private int _freeCount;
    private int _score;
    private int _summerScore;
    private int _prizeStatus;
    private bool _cakeStatus;
    private string _catchInsectGetPrize;
    private int _scoreMagicstone;
    private int _normalFightNum;
    private int _hardFightNum;
    private bool _isDoubleScore;
    private string _magpieBridgeItems;
    private int _nowPositionMB;
    private int _lastNum;
    private int _magpieNum;
    private int _freeSendMailCount;
    private int _freeAddAutionCount;
    private int _missionEnergy;
    private int _buyEnergyCount;
    private string _searchGoodItems;
    private string _kingBlessInfo;
    private DateTime _kingBlessEnddate;
    private int _kingBlessIndex;
    private string _deedInfo;
    private DateTime _deedEnddate;
    private int _deedIndex;
    private int _curentDressModel;
    private string _dressModelArr;
    private int _freePresentGoodsCount;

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

    public int starlevel
    {
      get => this._starlevel;
      set
      {
        this._starlevel = value;
        this._isDirty = true;
      }
    }

    public int nowPosition
    {
      get => this._nowPosition;
      set
      {
        this._nowPosition = value;
        this._isDirty = true;
      }
    }

    public int FreeCount
    {
      get => this._freeCount;
      set
      {
        this._freeCount = value;
        this._isDirty = true;
      }
    }

    public int Score
    {
      get => this._score;
      set
      {
        this._score = value;
        this._isDirty = true;
      }
    }

    public int SummerScore
    {
      get => this._summerScore;
      set
      {
        this._summerScore = value;
        this._isDirty = true;
      }
    }

    public int PrizeStatus
    {
      get => this._prizeStatus;
      set
      {
        this._prizeStatus = value;
        this._isDirty = true;
      }
    }

    public bool CakeStatus
    {
      get => this._cakeStatus;
      set
      {
        this._cakeStatus = value;
        this._isDirty = true;
      }
    }

    public string CatchInsectGetPrize
    {
      get => this._catchInsectGetPrize;
      set
      {
        this._catchInsectGetPrize = value;
        this._isDirty = true;
      }
    }

    public int ScoreMagicstone
    {
      get => this._scoreMagicstone;
      set
      {
        this._scoreMagicstone = value;
        this._isDirty = true;
      }
    }

    public int NormalFightNum
    {
      get => this._normalFightNum;
      set
      {
        this._normalFightNum = value;
        this._isDirty = true;
      }
    }

    public int HardFightNum
    {
      get => this._hardFightNum;
      set
      {
        this._hardFightNum = value;
        this._isDirty = true;
      }
    }

    public bool IsDoubleScore
    {
      get => this._isDoubleScore;
      set
      {
        this._isDoubleScore = value;
        this._isDirty = true;
      }
    }

    public string MagpieBridgeItems
    {
      get => this._magpieBridgeItems;
      set
      {
        this._magpieBridgeItems = value;
        this._isDirty = true;
      }
    }

    public int NowPositionMB
    {
      get => this._nowPositionMB;
      set
      {
        this._nowPositionMB = value;
        this._isDirty = true;
      }
    }

    public int LastNum
    {
      get => this._lastNum;
      set
      {
        this._lastNum = value;
        this._isDirty = true;
      }
    }

    public int MagpieNum
    {
      get => this._magpieNum;
      set
      {
        this._magpieNum = value;
        this._isDirty = true;
      }
    }

    public int FreeSendMailCount
    {
      get => this._freeSendMailCount;
      set
      {
        this._freeSendMailCount = value;
        this._isDirty = true;
      }
    }

    public int FreeAddAutionCount
    {
      get => this._freeAddAutionCount;
      set
      {
        this._freeAddAutionCount = value;
        this._isDirty = true;
      }
    }

    public int MissionEnergy
    {
      get => this._missionEnergy;
      set
      {
        this._missionEnergy = value;
        this._isDirty = true;
      }
    }

    public int buyEnergyCount
    {
      get => this._buyEnergyCount;
      set
      {
        this._buyEnergyCount = value;
        this._isDirty = true;
      }
    }

    public string SearchGoodItems
    {
      get => this._searchGoodItems;
      set
      {
        this._searchGoodItems = value;
        this._isDirty = true;
      }
    }

    public string KingBlessInfo
    {
      get => this._kingBlessInfo;
      set
      {
        this._kingBlessInfo = value;
        this._isDirty = true;
      }
    }

    public DateTime KingBlessEnddate
    {
      get => this._kingBlessEnddate;
      set
      {
        this._kingBlessEnddate = value;
        this._isDirty = true;
      }
    }

    public int KingBlessIndex
    {
      get => this._kingBlessIndex;
      set
      {
        this._kingBlessIndex = value;
        this._isDirty = true;
      }
    }

    public bool KingBlessRenevalDays(int value, int index)
    {
      if (index < this._kingBlessIndex)
        return false;
      if (this._kingBlessEnddate < DateTime.Now)
        this._kingBlessEnddate = DateTime.Now;
      this._kingBlessEnddate = this._kingBlessEnddate.AddDays((double) value);
      this._kingBlessIndex = index;
      return true;
    }

    public bool DeedRenevalDays(int value, int index)
    {
      if (this._deedEnddate < DateTime.Now)
        this._deedEnddate = DateTime.Now;
      this._deedEnddate = this._deedEnddate.AddDays((double) value);
      this._deedIndex = index;
      return true;
    }

    public string DeedInfo
    {
      get => this._deedInfo;
      set
      {
        this._deedInfo = value;
        this._isDirty = true;
      }
    }

    public DateTime DeedEnddate
    {
      get => this._deedEnddate;
      set
      {
        this._deedEnddate = value;
        this._isDirty = true;
      }
    }

    public int DeedIndex
    {
      get => this._deedIndex;
      set
      {
        this._deedIndex = value;
        this._isDirty = true;
      }
    }

    public int CurentDressModel
    {
      get => this._curentDressModel;
      set
      {
        this._curentDressModel = value;
        this._isDirty = true;
      }
    }

    public string DressModelArr
    {
      get => this._dressModelArr;
      set
      {
        this._dressModelArr = value;
        this._isDirty = true;
      }
    }

    public int FreePresentGoodsCount
    {
      get => this._freePresentGoodsCount;
      set
      {
        this._freePresentGoodsCount = value;
        this._isDirty = true;
      }
    }
  }
}
