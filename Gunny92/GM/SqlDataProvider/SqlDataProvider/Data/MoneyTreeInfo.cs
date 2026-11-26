// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MoneyTreeInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class MoneyTreeInfo
  {
    private int _itemId;
    private DateTime _timeGrown;
    private int _priceSpeedUp;
    private int _positon;
    private int _pickDaily;

    public int ItemID
    {
      get => this._itemId;
      set => this._itemId = value;
    }

    public DateTime timeGrown
    {
      get => this._timeGrown;
      set => this._timeGrown = value;
    }

    public int priceSpeedUp
    {
      get => this._priceSpeedUp;
      set => this._priceSpeedUp = value;
    }

    public int positon
    {
      get => this._positon;
      set => this._positon = value;
    }

    public int PickDaily
    {
      get => this._pickDaily;
      set => this._pickDaily = value;
    }

    public bool CanDrop() => DateTime.Compare(this._timeGrown, DateTime.Now) > 0;
  }
}
