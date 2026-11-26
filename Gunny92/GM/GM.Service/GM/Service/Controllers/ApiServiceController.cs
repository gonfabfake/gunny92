// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.ApiServiceController
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Web.Http;
using Tank.Data;

namespace GM.Service.Controllers
{
  public class ApiServiceController : ApiController
  {
    public IEnumerable<string> Get() => (IEnumerable<string>) new string[2]
    {
      "Quest Award",
      "Unknow"
    };

    public string Get(int id)
    {
      string str;
      if (id != 34)
        str = "Do not suport";
      else if (DateTime.Now < DateTime.Parse("2016-08-31 00:00:00.000"))
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          try
          {
            foreach (QuestAwardInfo questAwardInfo in produceBussiness.GetAllQuestAwardOld())
            {
              questAwardInfo.RewardItemCount1 = questAwardInfo.RewardItemCount;
              questAwardInfo.RewardItemCount2 = questAwardInfo.RewardItemCount;
              questAwardInfo.RewardItemCount3 = questAwardInfo.RewardItemCount;
              questAwardInfo.RewardItemCount4 = questAwardInfo.RewardItemCount;
              questAwardInfo.RewardItemCount5 = questAwardInfo.RewardItemCount;
              produceBussiness.UpdateQuestAward(questAwardInfo);
            }
          }
          catch (Exception ex)
          {
            str = ex.ToString();
            goto label_14;
          }
        }
        str = "Quest Award move count to count 1 success!";
      }
      else
        str = "function expired!";
label_14:
      return str;
    }

    public ApiServiceController()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
