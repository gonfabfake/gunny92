// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.GetSingleDataController
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using MvcPaging;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Tank.Data;

namespace GM.Service.Controllers
{
  public class GetSingleDataController : BaseController
  {
    [RolesAuthorize(Roles = "Develop, Admin, Moderator")]
    public ActionResult ItemsBox(int id, int? page, string searchKey)
    {
      this.ViewData[nameof (id)] = (object) id;
      this.ViewData[nameof (searchKey)] = (object) searchKey;
      int pageIndex = page.HasValue ? page.Value - 1 : 0;
      int pageSize = 9;
      List<ItemBoxInfo> itemBoxs = ItemBoxMgr.FindItemBoxs(id);
      List<ItemBoxModel> source = new List<ItemBoxModel>();
      foreach (ItemBoxInfo itemBoxInfo in itemBoxs)
      {
        ItemBoxModel itemBoxModel = new ItemBoxModel()
        {
          ID = itemBoxInfo.ID,
          Template = ItemTemplateMgr.FindItemTemplate(itemBoxInfo.TemplateId),
          Box = itemBoxInfo
        };
        source.Add(itemBoxModel);
      }
      if (!string.IsNullOrWhiteSpace(searchKey))
      {
        searchKey = searchKey.ToLower();
        source = source.Where<ItemBoxModel>((Func<ItemBoxModel, bool>) (p => p.TemplateID.ToString().IndexOf(searchKey, StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf(searchKey, StringComparison.OrdinalIgnoreCase) >= 0)).ToList<ItemBoxModel>();
      }
      return (ActionResult) this.View("GetSingleItemsBox", (object) source.ToPagedList<ItemBoxModel>(pageIndex, pageSize, new int?()));
    }

    public GetSingleDataController()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
