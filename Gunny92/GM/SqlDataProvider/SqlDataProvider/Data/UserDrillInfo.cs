// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserDrillInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class UserDrillInfo : DataObject
  {
    private int _userID;
    private int _beadPlace;
    private int _holeExp;
    private int _holeLv;
    private int _drillPlace;

    public int UserID
    {
      get => this._userID;
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
    }

    public int BeadPlace
    {
      get => this._beadPlace;
      set
      {
        this._beadPlace = value;
        this._isDirty = true;
      }
    }

    public int HoleExp
    {
      get => this._holeExp;
      set
      {
        this._holeExp = value;
        this._isDirty = true;
      }
    }

    public int HoleLv
    {
      get => this._holeLv;
      set
      {
        this._holeLv = value;
        this._isDirty = true;
      }
    }

    public int DrillPlace
    {
      get => this._drillPlace;
      set
      {
        this._drillPlace = value;
        this._isDirty = true;
      }
    }
  }
}
