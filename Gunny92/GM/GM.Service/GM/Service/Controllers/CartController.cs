// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.CartController
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using Helpers;
using Microsoft.AspNet.Identity;
using MvcPaging;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Tank.Data;

namespace GM.Service.Controllers
{
  public class CartController : BaseController
  {
    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult Index() => (ActionResult) this.View((object) this.method_0(new int?(), (string) null));

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult LoadCart(int? page, string key) => (ActionResult) this.PartialView("_LoadCart", (object) this.method_0(page, key));

    private IPagedList<SqlDataProvider.Data.ItemInfo> method_0(
      int? PI9P7HkBtW88Ss8w5go,
      string string_0)
    {
      IEnumerable<SqlDataProvider.Data.ItemInfo> source = (IEnumerable<SqlDataProvider.Data.ItemInfo>) ClientMgr.GetSingleClient(this.User.Identity.GetUserId()).Cache.GetAllItem();
      this.ViewData["cartkey"] = (object) string_0;
      int pageIndex = PI9P7HkBtW88Ss8w5go.HasValue ? PI9P7HkBtW88Ss8w5go.Value - 1 : 0;
      int pageSize = 10;
      if (!string.IsNullOrWhiteSpace(string_0))
      {
        string_0 = string_0.ToLower();
        source = source.Where<SqlDataProvider.Data.ItemInfo>((Func<SqlDataProvider.Data.ItemInfo, bool>) (p => p.ItemID.ToString().IndexOf(string_0) >= 0 || p.TemplateID.ToString().IndexOf(string_0) >= 0));
      }
      return source.ToPagedList<SqlDataProvider.Data.ItemInfo>(pageIndex, pageSize);
    }

    [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult SendToGame()
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      return (ActionResult) this.View((object) new SeletedItemModel()
      {
        Areas = AreaConfigMgr.GetAllAreaConfig(),
        Items = singleClient.Cache.GetAllItem()
      });
    }

    [HttpPost]
    [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult SendToGame(string ids, FormCollection collect)
    {
      string str = collect["UserID"] == null ? "null" : collect["UserID"].ToString();
      int int32 = Convert.ToInt32(collect["ZoneID"]);
      string[] strArray = str.Split(',');
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.InfoType = InfoType.Danger;
      requestResultModel.NotiteType = NotifyType.Growl;
      ActionResult actionResult;
      using (new ProduceBussiness())
      {
        AreaConfigInfo areaConfig = AreaConfigMgr.FindAreaConfig(int32);
        string translation1 = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Sender");
        StringBuilder stringBuilder = new StringBuilder();
        using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfig))
        {
          ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
          if (singleClient.Cache.CartCount() == 0)
          {
            requestResultModel.NotiteType = NotifyType.PageInline;
            requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Session.TimeOut.Msg1");
            actionResult = (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
            goto label_21;
          }
          else
          {
            try
            {
              foreach (string s in strArray)
              {
                PlayerInfo userSingleByUserId = playerBussiness.GetUserSingleByUserID(int.Parse(s));
                if (userSingleByUserId != null)
                {
                  List<SqlDataProvider.Data.ItemInfo> allItemResetItemId = singleClient.Cache.GetAllItemResetItemID();
                  string translation2 = StaticFunction.GetTranslation("GameController.SendSeletedItem.Title");
                  if (SendToGames.SendItemsToMail(allItemResetItemId, userSingleByUserId.ID, userSingleByUserId.NickName, areaConfig, translation2, 83, translation1))
                    stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.Completed", (object) userSingleByUserId.NickName));
                  else
                    stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.SendFail"));
                }
                else
                  stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.Fail", (object) s));
              }
              requestResultModel.InfoType = InfoType.Success;
              requestResultModel.Message = stringBuilder.ToString();
            }
            catch (Exception ex)
            {
              requestResultModel.Message = ex.ToString();
            }
          }
        }
      }
      actionResult = (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
label_21:
      return actionResult;
    }

    [CompressFilter]
    [RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
    public JsonResult AddToCart(int id)
    {
      bool Result = false;
      string translation = StaticFunction.GetTranslation("CartControl.AddToCart.Fail");
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(id);
      if (itemTemplate != null)
      {
        SqlDataProvider.Data.ItemInfo fromTemplate = SqlDataProvider.Data.ItemInfo.CreateFromTemplate(itemTemplate, 1, 103);
        Result = singleClient.Cache.AddItem(fromTemplate);
        translation = StaticFunction.GetTranslation("CartControl.AddToCart.Success");
      }
      if (Result)
        singleClient.Cache.SaveItemsToFile(this.User.Identity.GetUserId());
      return base.Json(new
            {
                Result = Result,
                Msg = translation,
                CartCount = singleClient.Cache.CartCount()
            }, JsonRequestBehavior.AllowGet);
        }

    [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult EditItem(int id)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.ThemedType = ThemeType.Fire;
      requestResultModel.InfoType = InfoType.Danger;
      SqlDataProvider.Data.ItemInfo itemInfo = singleClient.Cache.FindItem(id);
      ActionResult actionResult;
      if (itemInfo != null)
      {
        actionResult = (ActionResult) this.PartialView("_EditItem", (object) itemInfo);
      }
      else
      {
        requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", (object) id);
        actionResult = (ActionResult) this.PartialView("_RequestResult", (object) requestResultModel);
      }
      return actionResult;
    }

    [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
    [HttpPost]
    public ActionResult EditItem(int id, FormCollection collect)
    {
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.NotiteType = NotifyType.Growl;
      requestResultModel.InfoType = InfoType.Danger;
      requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", (object) id);
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      SqlDataProvider.Data.ItemInfo info = singleClient.Cache.FindItem(id);
      if (info != null)
      {
        SqlDataProvider.Data.ItemInfo itemInfo = DeserializeForm.InitItem(info, collect);
        if (singleClient.Cache.UpdateItem(itemInfo))
        {
          requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", (object) itemInfo.ItemID, (object) itemInfo.Template.Name);
          requestResultModel.InfoType = InfoType.Success;
          singleClient.Cache.SaveItemsToFile(this.User.Identity.GetUserId());
        }
        else
          requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail", (object) id);
      }
      return (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
    }

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult DeleteItem(int id)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.ThemedType = ThemeType.Fire;
      requestResultModel.InfoType = InfoType.Danger;
      SqlDataProvider.Data.ItemInfo itemInfo = singleClient.Cache.FindItem(id);
      ActionResult actionResult;
      if (itemInfo != null)
      {
        actionResult = (ActionResult) this.PartialView("_DeleteItemConfirm", (object) itemInfo);
      }
      else
      {
        requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", (object) id);
        actionResult = (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
      }
      return actionResult;
    }

    [HttpPost]
    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult DeleteItem(int id, string func, FormCollection collect)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.InfoType = InfoType.Danger;
      if (singleClient.Cache.RemoveItem(id))
      {
        requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", (object) collect["ID"], (object) collect["Name"]);
        requestResultModel.JSCallBack = func;
        requestResultModel.InfoType = InfoType.Success;
        singleClient.Cache.SaveItemsToFile(this.User.Identity.GetUserId());
      }
      else
        requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", (object) id);
      return (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
    }

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult DeleteSelectItem(string ids)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.ThemedType = ThemeType.Fire;
      requestResultModel.InfoType = InfoType.Danger;
      string[] strArray = ids.Split(',');
      List<SqlDataProvider.Data.ItemInfo> itemInfoList = new List<SqlDataProvider.Data.ItemInfo>();
      foreach (string str in strArray)
      {
        if (StringHelper.IsValidNumber(str))
        {
          SqlDataProvider.Data.ItemInfo itemInfo = singleClient.Cache.FindItem(int.Parse(str));
          if (itemInfo != null)
            itemInfoList.Add(itemInfo);
        }
      }
      ActionResult actionResult;
      if (itemInfoList.Count > 0)
      {
        actionResult = (ActionResult) this.PartialView("_DeleteItemSelectConfirm", (object) itemInfoList);
      }
      else
      {
        requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", (object) ids);
        actionResult = (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
      }
      return actionResult;
    }

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    [HttpPost]
    public ActionResult DeleteSelectItem(
      string ids,
      string func,
      FormCollection collect)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.InfoType = InfoType.Danger;
      string[] strArray = ids.Split(',');
      StringBuilder stringBuilder = new StringBuilder();
      foreach (string str in strArray)
      {
        if (StringHelper.IsValidNumber(str))
        {
          SqlDataProvider.Data.ItemInfo itemInfo = singleClient.Cache.FindItem(int.Parse(str));
          if (singleClient.Cache.RemoveItem(int.Parse(str)))
          {
            stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", (object) str, itemInfo == null ? (object) StaticFunction.GetTranslation("LoadData.Null") : (object) itemInfo.Template.Name));
            requestResultModel.JSCallBack = func;
            requestResultModel.InfoType = InfoType.Success;
          }
          else
            stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", (object) str));
        }
      }
      singleClient.Cache.SaveItemsToFile(this.User.Identity.GetUserId());
      requestResultModel.Message = stringBuilder.ToString();
      return (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
    }

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult DeleteAllItem() => (ActionResult) this.PartialView("_DeleteAllConfirm");

    [RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
    [HttpPost]
    public ActionResult DeleteAllItem(string func)
    {
      ClientModel singleClient = ClientMgr.GetSingleClient(this.User.Identity.GetUserId());
      RequestResultModel requestResultModel = new RequestResultModel();
      requestResultModel.JSCallBack = func;
      requestResultModel.InfoType = InfoType.Success;
      singleClient.Cache.RemoveAll();
      singleClient.Cache.SaveItemsToFile(this.User.Identity.GetUserId());
      requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteAllConfirm.OK");
      return (ActionResult) this.PartialView("_RequestResultModel", (object) requestResultModel);
    }

    public CartController()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
