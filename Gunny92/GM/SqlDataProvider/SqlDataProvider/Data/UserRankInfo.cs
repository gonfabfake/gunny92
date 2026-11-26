// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserRankInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserRankInfo : DataObject
  {
    private bool _isExit;
    private int _userID;
    private DateTime _endDate;
    private DateTime _beginDate;
    private int _id;
    private int _newTitleid;
    private string _name;
    private int _validate;
    private int _attack;
    private int _defence;
    private int _luck;
    private int _agility;
    private int _hp;
    private int _damage;
    private int _guard;

    public DateTime EndDate
    {
      get => this._endDate;
      set
      {
        this._endDate = value;
        this._isDirty = true;
      }
    }

    public DateTime BeginDate
    {
      get => this._beginDate;
      set
      {
        this._beginDate = value;
        this._isDirty = true;
      }
    }

    public bool IsExit
    {
      get => this._isExit;
      set
      {
        this._isExit = value;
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

    public int ID
    {
      get => this._id;
      set
      {
        this._id = value;
        this._isDirty = true;
      }
    }

    public int NewTitleID
    {
      get => this._newTitleid;
      set
      {
        this._newTitleid = value;
        this._isDirty = true;
      }
    }

    public string Name
    {
      get => this._name;
      set
      {
        this._name = value;
        this._isDirty = true;
      }
    }

    public int Validate
    {
      get => this._validate;
      set
      {
        this._validate = value;
        this._isDirty = true;
      }
    }

    public int Attack
    {
      get => this._attack;
      set
      {
        this._attack = value;
        this._isDirty = true;
      }
    }

    public int Defence
    {
      get => this._defence;
      set
      {
        this._defence = value;
        this._isDirty = true;
      }
    }

    public int Luck
    {
      get => this._luck;
      set
      {
        this._luck = value;
        this._isDirty = true;
      }
    }

    public int Agility
    {
      get => this._agility;
      set
      {
        this._agility = value;
        this._isDirty = true;
      }
    }

    public int HP
    {
      get => this._hp;
      set
      {
        this._hp = value;
        this._isDirty = true;
      }
    }

    public int Damage
    {
      get => this._damage;
      set
      {
        this._damage = value;
        this._isDirty = true;
      }
    }

    public int Guard
    {
      get => this._guard;
      set
      {
        this._guard = value;
        this._isDirty = true;
      }
    }

    public bool IsValidRank() => (uint) this._validate <= 0U || DateTime.Compare(this._beginDate.AddDays((double) this._validate), DateTime.Now) > 0;

    public bool IsTop()
    {
      switch (this._newTitleid)
      {
        case 602:
        case 603:
        case 611:
        case 612:
        case 613:
        case 615:
          return true;
        default:
          return false;
      }
    }
  }
}
