// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UsersCardInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class UsersCardInfo : DataObject
  {
    private int _cardID;
    private int _cardType;
    private int _userID;
    private int _place;
    private int _type;
    private int _templateID;
    private bool _isFirstGet;
    private int _attack;
    private int _defence;
    private int _luck;
    private int _agility;
    private int _damage;
    private int _guard;
    private bool _isExit;
    private int _level;
    private int _cardGp;

    public int CardID
    {
      get => this._cardID;
      set
      {
        this._cardID = value;
        this._isDirty = true;
      }
    }

    public int CardType
    {
      get => this._cardType;
      set
      {
        this._cardType = value;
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

    public int Place
    {
      get => this._place;
      set
      {
        this._place = value;
        this._isDirty = true;
      }
    }

    public int Type
    {
      get => this._type;
      set
      {
        this._type = value;
        this._isDirty = true;
      }
    }

    public int TemplateID
    {
      get => this._templateID;
      set
      {
        this._templateID = value;
        this._isDirty = true;
      }
    }

    public bool isFirstGet
    {
      get => this._isFirstGet;
      set
      {
        this._isFirstGet = value;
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

    public bool IsExit
    {
      get => this._isExit;
      set
      {
        this._isExit = value;
        this._isDirty = true;
      }
    }

    public int Level
    {
      get => this._level;
      set
      {
        this._level = value;
        this._isDirty = true;
      }
    }

    public int CardGP
    {
      get => this._cardGp;
      set
      {
        this._cardGp = value;
        this._isDirty = true;
      }
    }
  }
}
