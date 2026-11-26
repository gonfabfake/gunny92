// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.TreasureDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class TreasureDataInfo : DataObject
  {
    private int _ID;
    private int _UserID;
    private int _TemplateID;
    private int _ValidDate;
    private int _Count;
    private int _pos;
    private DateTime _BeginDate;
    private bool _IsExit;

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
      get => this._UserID;
      set
      {
        this._UserID = value;
        this._isDirty = true;
      }
    }

    public int TemplateID
    {
      get => this._TemplateID;
      set
      {
        this._TemplateID = value;
        this._isDirty = true;
      }
    }

    public int ValidDate
    {
      get => this._ValidDate;
      set
      {
        this._ValidDate = value;
        this._isDirty = true;
      }
    }

    public int Count
    {
      get => this._Count;
      set
      {
        this._Count = value;
        this._isDirty = true;
      }
    }

    public int pos
    {
      get => this._pos;
      set
      {
        this._pos = value;
        this._isDirty = true;
      }
    }

    public DateTime BeginDate
    {
      get => this._BeginDate;
      set
      {
        this._BeginDate = value;
        this._isDirty = true;
      }
    }

    public bool IsExit
    {
      get => this._IsExit;
      set
      {
        this._IsExit = value;
        this._isDirty = true;
      }
    }
  }
}
