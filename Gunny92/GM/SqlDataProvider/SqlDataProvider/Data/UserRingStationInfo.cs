// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserRingStationInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserRingStationInfo : DataObject
  {
    private PlayerInfo m_player;
    private int _iD;
    private int _userID;
    private int _rank;
    private int _weaponID;
    private string _signMsg;
    private int _buyCount;
    private int _total;
    private int _challengeNum;
    private DateTime _challengeTime;
    private DateTime _lastDate;
    private int _baseDamage;
    private int _baseGuard;
    private int _baseEnergy;
    private bool _onFight;

    public PlayerInfo Info
    {
      get => this.m_player;
      set => this.m_player = value;
    }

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

    public int Rank
    {
      get => this._rank;
      set
      {
        this._rank = value;
        this._isDirty = true;
      }
    }

    public int WeaponID
    {
      get => this._weaponID;
      set
      {
        this._weaponID = value;
        this._isDirty = true;
      }
    }

    public string signMsg
    {
      get => this._signMsg;
      set
      {
        this._signMsg = value;
        this._isDirty = true;
      }
    }

    public int buyCount
    {
      get => this._buyCount;
      set
      {
        this._buyCount = value;
        this._isDirty = true;
      }
    }

    public int Total
    {
      get => this._total;
      set
      {
        this._total = value;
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

    public DateTime ChallengeTime
    {
      get => this._challengeTime;
      set
      {
        this._challengeTime = value;
        this._isDirty = true;
      }
    }

    public bool CanChallenge() => (600000 - (int) (DateTime.Now - this._challengeTime).TotalMilliseconds) / 10 / 60 / 1000 <= 0;

    public DateTime LastDate
    {
      get => this._lastDate;
      set
      {
        this._lastDate = value;
        this._isDirty = true;
      }
    }

    public int BaseDamage
    {
      get => this._baseDamage;
      set
      {
        this._baseDamage = value;
        this._isDirty = true;
      }
    }

    public int BaseGuard
    {
      get => this._baseGuard;
      set
      {
        this._baseGuard = value;
        this._isDirty = true;
      }
    }

    public int BaseEnergy
    {
      get => this._baseEnergy;
      set
      {
        this._baseEnergy = value;
        this._isDirty = true;
      }
    }

    public bool OnFight
    {
      get => this._onFight;
      set => this._onFight = value;
    }
  }
}
