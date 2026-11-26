// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.EatPetsInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class EatPetsInfo : DataObject
  {
    private int _iD;
    private int _userID;
    private int _weaponExp;
    private int _weaponLevel;
    private int _clothesExp;
    private int _clothesLevel;
    private int _hatExp;
    private int _hatLevel;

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

    public int weaponExp
    {
      get => this._weaponExp;
      set
      {
        this._weaponExp = value;
        this._isDirty = true;
      }
    }

    public int weaponLevel
    {
      get => this._weaponLevel;
      set
      {
        this._weaponLevel = value;
        this._isDirty = true;
      }
    }

    public int clothesExp
    {
      get => this._clothesExp;
      set
      {
        this._clothesExp = value;
        this._isDirty = true;
      }
    }

    public int clothesLevel
    {
      get => this._clothesLevel;
      set
      {
        this._clothesLevel = value;
        this._isDirty = true;
      }
    }

    public int hatExp
    {
      get => this._hatExp;
      set
      {
        this._hatExp = value;
        this._isDirty = true;
      }
    }

    public int hatLevel
    {
      get => this._hatLevel;
      set
      {
        this._hatLevel = value;
        this._isDirty = true;
      }
    }
  }
}
