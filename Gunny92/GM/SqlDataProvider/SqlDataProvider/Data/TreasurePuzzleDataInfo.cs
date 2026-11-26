// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.TreasurePuzzleDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class TreasurePuzzleDataInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _puzzleID;
    private int _hole1Need;
    private int _hole1Have;
    private int _hole2Need;
    private int _hole2Have;
    private int _hole3Need;
    private int _hole3Have;
    private int _hole4Need;
    private int _hole4Have;
    private int _hole5Need;
    private int _hole5Have;
    private int _hole6Need;
    private int _hole6Have;
    private bool _isGetAward;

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

    public int PuzzleID
    {
      get => this._puzzleID;
      set
      {
        this._puzzleID = value;
        this._isDirty = true;
      }
    }

    public int hole1Need
    {
      get => this._hole1Need;
      set
      {
        this._hole1Need = value;
        this._isDirty = true;
      }
    }

    public int hole1Have
    {
      get => this._hole1Have;
      set
      {
        this._hole1Have = value;
        this._isDirty = true;
      }
    }

    public int hole2Need
    {
      get => this._hole2Need;
      set
      {
        this._hole2Need = value;
        this._isDirty = true;
      }
    }

    public int hole2Have
    {
      get => this._hole2Have;
      set
      {
        this._hole2Have = value;
        this._isDirty = true;
      }
    }

    public int hole3Need
    {
      get => this._hole3Need;
      set
      {
        this._hole3Need = value;
        this._isDirty = true;
      }
    }

    public int hole3Have
    {
      get => this._hole3Have;
      set
      {
        this._hole3Have = value;
        this._isDirty = true;
      }
    }

    public int hole4Need
    {
      get => this._hole4Need;
      set
      {
        this._hole4Need = value;
        this._isDirty = true;
      }
    }

    public int hole4Have
    {
      get => this._hole4Have;
      set
      {
        this._hole4Have = value;
        this._isDirty = true;
      }
    }

    public int hole5Need
    {
      get => this._hole5Need;
      set
      {
        this._hole5Need = value;
        this._isDirty = true;
      }
    }

    public int hole5Have
    {
      get => this._hole5Have;
      set
      {
        this._hole5Have = value;
        this._isDirty = true;
      }
    }

    public int hole6Need
    {
      get => this._hole6Need;
      set
      {
        this._hole6Need = value;
        this._isDirty = true;
      }
    }

    public int hole6Have
    {
      get => this._hole6Have;
      set
      {
        this._hole6Have = value;
        this._isDirty = true;
      }
    }

    public bool IsGetAward
    {
      get => this._isGetAward;
      set
      {
        this._isGetAward = value;
        this._isDirty = true;
      }
    }

    public bool canGetReward() => !this._isGetAward && this._hole1Need + this._hole2Need + this._hole3Need + this._hole4Need + this._hole5Need + this._hole6Need == this._hole1Have + this._hole2Have + this._hole3Have + this._hole4Have + this._hole5Have + this._hole6Have;
  }
}
