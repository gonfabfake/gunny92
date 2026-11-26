// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.GroupModels.DailyLeagueGroupModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System.Collections.Generic;

namespace GM.Service.Models.GroupModels
{
  public class DailyLeagueGroupModel
  {
    private DailyLeagueRewardGroupInfo dailyLeagueRewardGroupInfo_0;
    private List<DailyLeagueRewardItemInfo> list_0;

    public DailyLeagueRewardGroupInfo League
    {
      get => this.dailyLeagueRewardGroupInfo_0;
      set => this.dailyLeagueRewardGroupInfo_0 = value;
    }

    public List<DailyLeagueRewardItemInfo> Awards
    {
      get => this.list_0;
      set => this.list_0 = value;
    }

    public DailyLeagueGroupModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
