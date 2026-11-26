// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.AchievementDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class AchievementDataInfo : DataObject
  {
    private int _achievementID;
    private DateTime _completedDate;
    private bool _isComplete;
    private int _userID;

    public int AchievementID
    {
      get => this._achievementID;
      set
      {
        this._achievementID = value;
        this._isDirty = true;
      }
    }

    public DateTime CompletedDate
    {
      get => this._completedDate;
      set
      {
        this._completedDate = value;
        this._isDirty = true;
      }
    }

    public bool IsComplete
    {
      get => this._isComplete;
      set
      {
        this._isComplete = value;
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
  }
}
