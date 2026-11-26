// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserAvatarColectionInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserAvatarColectionInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private DateTime _endTime;
    private int _dataId;
    private int _activeCount;
    private int _sex;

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

    public DateTime endTime
    {
      get => this._endTime;
      set
      {
        this._endTime = value;
        this._isDirty = true;
      }
    }

    public bool isValidate => this._endTime.Date >= DateTime.Now.Date;

    public int dataId
    {
      get => this._dataId;
      set
      {
        this._dataId = value;
        this._isDirty = true;
      }
    }

    public int ActiveCount
    {
      get => this._activeCount;
      set
      {
        this._activeCount = value;
        this._isDirty = true;
      }
    }

    public int Sex
    {
      get => this._sex;
      set
      {
        this._sex = value;
        this._isDirty = true;
      }
    }
  }
}
