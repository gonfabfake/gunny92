// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.QuestDataInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class QuestDataInfo : DataObject
  {
    private int _userID;
    private int _questID;
    private int _questLevel;
    private int _condition1;
    private int _condition2;
    private int _condition3;
    private int _condition4;
    private int _condition5;
    private int _condition6;
    private int _condition7;
    private int _condition8;
    private bool _isComplete;
    private DateTime _completeDate;
    private bool _isExist;
    private int _repeatFinish;
    private int _randDobule;

    public int UserID
    {
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
      get => this._userID;
    }

    public int QuestID
    {
      set
      {
        this._questID = value;
        this._isDirty = true;
      }
      get => this._questID;
    }

    public int QuestLevel
    {
      set
      {
        this._questLevel = value;
        this._isDirty = true;
      }
      get => this._questLevel;
    }

    public int Condition1
    {
      set
      {
        this._condition1 = value;
        this._isDirty = true;
      }
      get => this._condition1;
    }

    public int Condition2
    {
      set
      {
        this._condition2 = value;
        this._isDirty = true;
      }
      get => this._condition2;
    }

    public int Condition3
    {
      set
      {
        this._condition3 = value;
        this._isDirty = true;
      }
      get => this._condition3;
    }

    public int Condition4
    {
      set
      {
        this._condition4 = value;
        this._isDirty = true;
      }
      get => this._condition4;
    }

    public int Condition5
    {
      set
      {
        this._condition5 = value;
        this._isDirty = true;
      }
      get => this._condition5;
    }

    public int Condition6
    {
      set
      {
        this._condition6 = value;
        this._isDirty = true;
      }
      get => this._condition6;
    }

    public int Condition7
    {
      set
      {
        this._condition7 = value;
        this._isDirty = true;
      }
      get => this._condition7;
    }

    public int Condition8
    {
      set
      {
        this._condition8 = value;
        this._isDirty = true;
      }
      get => this._condition8;
    }

    public bool IsComplete
    {
      set
      {
        this._isComplete = value;
        this._isDirty = true;
      }
      get => this._isComplete;
    }

    public DateTime CompletedDate
    {
      set
      {
        this._completeDate = value;
        this._isDirty = true;
      }
      get => this._completeDate;
    }

    public bool IsExist
    {
      set
      {
        this._isExist = value;
        this._isDirty = true;
      }
      get => this._isExist;
    }

    public int RepeatFinish
    {
      set
      {
        this._repeatFinish = value;
        this._isDirty = true;
      }
      get => this._repeatFinish;
    }

    public int RandDobule
    {
      set
      {
        this._randDobule = value;
        this._isDirty = true;
      }
      get => this._randDobule;
    }

    public int GetConditionValue(int index)
    {
      switch (index)
      {
        case 0:
          return this.Condition1;
        case 1:
          return this.Condition2;
        case 2:
          return this.Condition3;
        case 3:
          return this.Condition4;
        case 4:
          return this.Condition5;
        case 5:
          return this.Condition6;
        case 6:
          return this.Condition7;
        case 7:
          return this.Condition8;
        default:
          throw new Exception("Quest condition index out of range.");
      }
    }

    public int GetConditionNum()
    {
      int num = 0;
      if (this.Condition1 > 0)
        ++num;
      if (this.Condition2 > 0)
        ++num;
      if (this.Condition3 > 0)
        ++num;
      if (this.Condition4 > 0)
        ++num;
      if (this.Condition5 > 0)
        ++num;
      if (this.Condition6 > 0)
        ++num;
      if (this.Condition7 > 0)
        ++num;
      if (this.Condition8 > 0)
        ++num;
      return num;
    }

    public QuestDataInfo Clone(int num)
    {
      QuestDataInfo questDataInfo = new QuestDataInfo();
      questDataInfo.QuestID = this._questID;
      questDataInfo.UserID = this._userID;
      switch (num)
      {
        case 1:
          questDataInfo.Condition1 = this._condition1;
          break;
        case 2:
          questDataInfo.Condition1 = this._condition2;
          break;
        case 3:
          questDataInfo.Condition1 = this._condition3;
          break;
        case 4:
          questDataInfo.Condition1 = this._condition4;
          break;
        case 5:
          questDataInfo.Condition1 = this._condition5;
          break;
        case 6:
          questDataInfo.Condition1 = this._condition6;
          break;
        case 7:
          questDataInfo.Condition1 = this._condition7;
          break;
        case 8:
          questDataInfo.Condition1 = this._condition8;
          break;
      }
      questDataInfo.RandDobule = this._randDobule;
      questDataInfo.CompletedDate = this._completeDate;
      questDataInfo.IsComplete = this._isComplete;
      questDataInfo._isExist = this._isExist;
      questDataInfo.QuestLevel = this._questLevel;
      questDataInfo.RepeatFinish = this._repeatFinish;
      return questDataInfo;
    }

    public void SaveConditionValue(int index, int value)
    {
      switch (index)
      {
        case 0:
          this.Condition1 = value;
          break;
        case 1:
          this.Condition2 = value;
          break;
        case 2:
          this.Condition3 = value;
          break;
        case 3:
          this.Condition4 = value;
          break;
        case 4:
          this.Condition5 = value;
          break;
        case 5:
          this.Condition6 = value;
          break;
        case 6:
          this.Condition7 = value;
          break;
        case 7:
          this.Condition8 = value;
          break;
        default:
          throw new Exception("Quest condition index out of range.");
      }
    }
  }
}
