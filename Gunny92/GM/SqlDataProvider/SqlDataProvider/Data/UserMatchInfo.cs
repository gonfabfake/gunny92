// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserMatchInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class UserMatchInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _dailyScore;
    private int _dailyWinCount;
    private int _dailyGameCount;
    private bool _DailyLeagueFirst;
    private int _DailyLeagueLastScore;
    private int _weeklyScore;
    private int _weeklyGameCount;
    private int _weeklyRanking;
    private int _addDayPrestge;
    private int _totalPrestige;
    private int _weekPrestige;
    private int _restCount;
    private int _maxCount;
    private int _rank;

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

    public int dailyScore
    {
      get => this._dailyScore;
      set
      {
        this._dailyScore = value;
        this._isDirty = true;
      }
    }

    public int dailyWinCount
    {
      get => this._dailyWinCount;
      set
      {
        this._dailyWinCount = value;
        this._isDirty = true;
      }
    }

    public int dailyGameCount
    {
      get => this._dailyGameCount;
      set
      {
        this._dailyGameCount = value;
        this._isDirty = true;
      }
    }

    public bool DailyLeagueFirst
    {
      get => this._DailyLeagueFirst;
      set
      {
        this._DailyLeagueFirst = value;
        this._isDirty = true;
      }
    }

    public int DailyLeagueLastScore
    {
      get => this._DailyLeagueLastScore;
      set
      {
        this._DailyLeagueLastScore = value;
        this._isDirty = true;
      }
    }

    public int weeklyScore
    {
      get => this._weeklyScore;
      set
      {
        this._weeklyScore = value;
        this._isDirty = true;
      }
    }

    public int weeklyGameCount
    {
      get => this._weeklyGameCount;
      set
      {
        this._weeklyGameCount = value;
        this._isDirty = true;
      }
    }

    public int weeklyRanking
    {
      get => this._weeklyRanking;
      set
      {
        this._weeklyRanking = value;
        this._isDirty = true;
      }
    }

    public int addDayPrestge
    {
      get => this._addDayPrestge;
      set
      {
        this._addDayPrestge = value;
        this._isDirty = true;
      }
    }

    public int totalPrestige
    {
      get => this._totalPrestige;
      set
      {
        this._totalPrestige = value;
        this._isDirty = true;
      }
    }

    public int weekPrestige
    {
      get => this._weekPrestige;
      set
      {
        this._weekPrestige = value;
        this._isDirty = true;
      }
    }

    public int restCount
    {
      get => this._restCount;
      set
      {
        this._restCount = value;
        this._isDirty = true;
      }
    }

    public int maxCount
    {
      get => this._maxCount;
      set
      {
        this._maxCount = value;
        this._isDirty = true;
      }
    }

    public int rank
    {
      get => this._rank;
      set
      {
        this._rank = value;
        this._isDirty = true;
      }
    }
  }
}
