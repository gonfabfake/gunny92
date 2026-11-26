// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.GroupModels.QuestGroupModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System.Collections.Generic;

namespace GM.Service.Models.GroupModels
{
  public class QuestGroupModel
  {
    private QuestInfo questInfo_0;
    private List<QuestConditionInfo> list_0;
    private List<QuestAwardInfo> list_1;
    private QuestRateInfo questRateInfo_0;

    public QuestInfo Quest
    {
      get => this.questInfo_0;
      set => this.questInfo_0 = value;
    }

    public List<QuestConditionInfo> Conditions
    {
      get => this.list_0;
      set => this.list_0 = value;
    }

    public List<QuestAwardInfo> Awards
    {
      get => this.list_1;
      set => this.list_1 = value;
    }

    public QuestRateInfo Rate
    {
      get => this.questRateInfo_0;
      set => this.questRateInfo_0 = value;
    }

    public QuestGroupModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
