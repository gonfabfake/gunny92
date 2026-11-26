// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.GypsyItemDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class GypsyItemDataInfo : DataObject
  {
    private int _iD;
    private int _userID;
    private int _gypsyID;
    private int _infoID;
    private int _unit;
    private int _num;
    private int _price;
    private int _canBuy;
    private int _quality;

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

    public int GypsyID
    {
      get => this._gypsyID;
      set
      {
        this._gypsyID = value;
        this._isDirty = true;
      }
    }

    public int InfoID
    {
      get => this._infoID;
      set
      {
        this._infoID = value;
        this._isDirty = true;
      }
    }

    public int Unit
    {
      get => this._unit;
      set
      {
        this._unit = value;
        this._isDirty = true;
      }
    }

    public int Num
    {
      get => this._num;
      set
      {
        this._num = value;
        this._isDirty = true;
      }
    }

    public int Price
    {
      get => this._price;
      set
      {
        this._price = value;
        this._isDirty = true;
      }
    }

    public int CanBuy
    {
      get => this._canBuy;
      set
      {
        this._canBuy = value;
        this._isDirty = true;
      }
    }

    public int Quality
    {
      get => this._quality;
      set
      {
        this._quality = value;
        this._isDirty = true;
      }
    }
  }
}
