// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.GControl0
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using System.Web.Mvc;
using Tank.Data;

namespace GM.Service.Controllers
{
  public class GControl0 : Controller
  {
    [HttpPost]
    [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult EditableShopGood(FormCollection collection)
    {
      string column = collection["name"];
      string condition = " TemplateID = " + collection["pk"];
      RequestResultModel requestResultModel = new RequestResultModel()
      {
        NotiteType = NotifyType.Growl,
        InfoType = InfoType.Danger,
        Message = StaticFunction.GetTranslation("Users.UpdateEditable.Old.Fail", (object) collection["value"], (object) column)
      };
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        if (produceBussiness.UpdateEditable("Shop_Goods", column, collection["value"], condition))
        {
          requestResultModel.Message += StaticFunction.GetTranslation("Users.UpdateEditable.Success", (object) column, (object) collection["value"], (object) collection["pk"]);
          requestResultModel.InfoType = InfoType.Success;
          ItemTemplateMgr.Init();
        }
      }
      return (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
    }

    public GControl0()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
