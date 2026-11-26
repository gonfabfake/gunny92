// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MountDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class MountDataInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _curUseHorse;
    private int _curLevel;
    private int _curExp;
    private string _curHasSkill;
    private string _horsePicCherish;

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

    public int curUseHorse
    {
      get => this._curUseHorse;
      set
      {
        this._curUseHorse = value;
        this._isDirty = true;
      }
    }

    public int curLevel
    {
      get => this._curLevel;
      set
      {
        this._curLevel = value;
        this._isDirty = true;
      }
    }

    public int curExp
    {
      get => this._curExp;
      set
      {
        this._curExp = value;
        this._isDirty = true;
      }
    }

    public string curHasSkill
    {
      get => this._curHasSkill;
      set
      {
        this._curHasSkill = value;
        this._isDirty = true;
      }
    }

    public string horsePicCherish
    {
      get => this._horsePicCherish;
      set
      {
        this._horsePicCherish = value;
        this._isDirty = true;
      }
    }
  }
}
