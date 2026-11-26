// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UsersPetInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System.Collections.Generic;

namespace SqlDataProvider.Data
{
  public class UsersPetInfo : DataObject
  {
    private string _skillEquip;
    private string _skill;
    private int _ID;
    private int _petID;
    private int _templateID;
    private string _name;
    private int _userID;
    private string _nickName;
    private string _userName;
    private int _attack;
    private int _defence;
    private int _luck;
    private int _agility;
    private int _blood;
    private int _damage;
    private int _guard;
    private int _attackGrow;
    private int _defenceGrow;
    private int _luckGrow;
    private int _agilityGrow;
    private int _bloodGrow;
    private int _damageGrow;
    private int _guardGrow;
    private int _level;
    private int _gp;
    private int _maxGP;
    private int _hunger;
    private int _mp;
    private bool _isEquip;
    private int _place;
    private int _currentStarExp;
    private bool _isExit;
    private List<ItemInfo> m_peEquip;
    private int addProp = 0;

    public List<string> GetSkill()
    {
      List<string> stringList = new List<string>();
      string skill = this._skill;
      char[] chArray = new char[1]{ '|' };
      foreach (string str in skill.Split(chArray))
        stringList.Add(str);
      return stringList;
    }

    public List<string> GetSkillEquip()
    {
      List<string> stringList = new List<string>();
      string skillEquip = this._skillEquip;
      char[] chArray = new char[1]{ '|' };
      foreach (string str in skillEquip.Split(chArray))
        stringList.Add(str);
      return stringList;
    }

    public string SkillEquip
    {
      get => this._skillEquip;
      set
      {
        this._skillEquip = value;
        this._isDirty = true;
      }
    }

    public string Skill
    {
      get => this._skill;
      set
      {
        this._skill = value;
        this._isDirty = true;
      }
    }

    public int ID
    {
      get => this._ID;
      set
      {
        this._ID = value;
        this._isDirty = true;
      }
    }

    public int PetID
    {
      get => this._petID;
      set
      {
        this._petID = value;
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

    public string Name
    {
      get => this._name;
      set
      {
        this._name = value;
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

    public string NickName
    {
      get => this._nickName;
      set
      {
        this._nickName = value;
        this._isDirty = true;
      }
    }

    public string UserName
    {
      get => this._userName;
      set
      {
        this._userName = value;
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

    public int Blood
    {
      get => this._blood;
      set
      {
        this._blood = value;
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

    public int AttackGrow
    {
      get => this._attackGrow;
      set
      {
        this._attackGrow = value;
        this._isDirty = true;
      }
    }

    public int DefenceGrow
    {
      get => this._defenceGrow;
      set
      {
        this._defenceGrow = value;
        this._isDirty = true;
      }
    }

    public int LuckGrow
    {
      get => this._luckGrow;
      set
      {
        this._luckGrow = value;
        this._isDirty = true;
      }
    }

    public int AgilityGrow
    {
      get => this._agilityGrow;
      set
      {
        this._agilityGrow = value;
        this._isDirty = true;
      }
    }

    public int BloodGrow
    {
      get => this._bloodGrow;
      set
      {
        this._bloodGrow = value;
        this._isDirty = true;
      }
    }

    public int DamageGrow
    {
      get => this._damageGrow;
      set
      {
        this._damageGrow = value;
        this._isDirty = true;
      }
    }

    public int GuardGrow
    {
      get => this._guardGrow;
      set
      {
        this._guardGrow = value;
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

    public int GP
    {
      get => this._gp;
      set
      {
        this._gp = value;
        this._isDirty = true;
      }
    }

    public int MaxGP
    {
      get => this._maxGP;
      set
      {
        this._maxGP = value;
        this._isDirty = true;
      }
    }

    public int Hunger
    {
      get => this._hunger;
      set
      {
        this._hunger = value;
        this._isDirty = true;
      }
    }

    private int happyPercent()
    {
      double num1 = (double) this._hunger / 10000.0 * 100.0;
      int num2 = 0;
      if (num1 >= 80.0)
        num2 = 3;
      if (num1 < 80.0 && num1 >= 60.0)
        num2 = 2;
      if (num1 < 60.0 && num1 > 0.0)
        num2 = 1;
      return num2;
    }

    public int PetHappyStar => this.happyPercent();

    public int MP
    {
      get => this._mp;
      set
      {
        this._mp = value;
        this._isDirty = true;
      }
    }

    public bool IsEquip
    {
      get => this._isEquip;
      set
      {
        this._isEquip = value;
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

    public int currentStarExp
    {
      get => this._currentStarExp;
      set
      {
        this._currentStarExp = value;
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

    private int ReduceProp(int val)
    {
      if (this.happyPercent() == 2)
        return val * 20 / 100;
      return this.happyPercent() == 1 ? val * 40 / 100 : 0;
    }

    public List<ItemInfo> PetEquip
    {
      get => this.m_peEquip;
      set => this.m_peEquip = value;
    }

    public int TotalAttack
    {
      get
      {
        this.addProp = 0;
        if (this.PetEquip != null)
        {
          foreach (ItemInfo itemInfo in this.PetEquip)
          {
            if (itemInfo.IsValidItem() && itemInfo.Template != null)
              this.addProp += itemInfo.Template.Attack;
          }
        }
        return this._attack - this.ReduceProp(this._attack) + this.addProp;
      }
    }

    public int TotalDefence
    {
      get
      {
        this.addProp = 0;
        if (this.PetEquip != null)
        {
          foreach (ItemInfo itemInfo in this.PetEquip)
          {
            if (itemInfo.IsValidItem() && itemInfo.Template != null)
              this.addProp += itemInfo.Template.Defence;
          }
        }
        return this._defence - this.ReduceProp(this._defence) + this.addProp;
      }
    }

    public int TotalLuck
    {
      get
      {
        this.addProp = 0;
        if (this.PetEquip != null)
        {
          foreach (ItemInfo itemInfo in this.PetEquip)
          {
            if (itemInfo.IsValidItem() && itemInfo.Template != null)
              this.addProp += itemInfo.Template.Luck;
          }
        }
        return this._luck - this.ReduceProp(this._luck) + this.addProp;
      }
    }

    public int TotalAgility
    {
      get
      {
        this.addProp = 0;
        if (this.PetEquip != null)
        {
          foreach (ItemInfo itemInfo in this.PetEquip)
          {
            if (itemInfo.IsValidItem() && itemInfo.Template != null)
              this.addProp += itemInfo.Template.Agility;
          }
        }
        return this._agility - this.ReduceProp(this._agility) + this.addProp;
      }
    }

    public int TotalBlood => this._blood - this.ReduceProp(this._blood);

    public int TotalDamage => this._damage - this.ReduceProp(this._damage);

    public int TotalGuard => this._guard - this.ReduceProp(this._guard);
  }
}
