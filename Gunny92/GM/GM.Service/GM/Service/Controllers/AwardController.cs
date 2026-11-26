using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using GM.Service.Models;
using MvcPaging;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Controllers
{
	// Token: 0x020000B8 RID: 184
	public class AwardController : BaseController
	{
		// Token: 0x06000830 RID: 2096 RVA: 0x0002CEA0 File Offset: 0x0002B0A0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadTopAward(int id, int zid)
		{
			base.ViewData["id"] = id;
			base.ViewData["zid"] = zid;
			TopMgr.Init();
			List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(id);
			return base.View("_LoadTopAward", topGoods);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadOnlineAward(int id, int zid)
		{
			base.ViewData["id"] = id;
			base.ViewData["zid"] = zid;
			TopMgr.Init();
			List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(id);
			return base.View("_LoadOnlineAward", topGoods);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0002CF48 File Offset: 0x0002B148
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ViewTopAward(int id, int zid)
		{
			base.ViewData["id"] = id;
			base.ViewData["zid"] = zid;
			TopMgr.Init();
			List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(id);
			return base.View("_ViewTopAward", topGoods);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002CF9C File Offset: 0x0002B19C
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ViewOnlineAward(int id, int zid)
		{
			base.ViewData["id"] = id;
			base.ViewData["zid"] = zid;
			TopMgr.Init();
			List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(id);
			return base.View("_ViewOnlineAward", topGoods);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0002CFF0 File Offset: 0x0002B1F0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult PopOverTopAward(int id, int tid)
		{
			TopAwardModel topAwardModel = new TopAwardModel();
			List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(tid);
			foreach (TopAwardInfo topAwardInfo in topGoods)
			{
				if (topAwardInfo.TemplateID == id)
				{
					topAwardModel.Award = topAwardInfo;
					break;
				}
			}
			topAwardModel.Avatar = new AvatarViewModel();
			if (topAwardModel.Award != null && topAwardModel.Award.Type > 0)
			{
				topAwardModel.Avatar.TempalteId = topAwardModel.Award.TemplateID;
				if (topAwardModel.Award.StrengthenLevel != 0)
				{
					topAwardModel.Avatar.StrengthenLevel = topAwardModel.Award.StrengthenLevel;
				}
				topAwardModel.Avatar.IsGold = topAwardModel.Award.IsGold;
				topAwardModel.Avatar.Sex = topAwardModel.Award.Sex;
			}
			return base.View("_PopOverTopAward", topAwardModel);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0002D0F8 File Offset: 0x0002B2F8
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditTopAward(int id, int rank, int tid)
		{
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopAwardInfo singleTopAward = webBussiness.GetSingleTopAward(id, rank, tid);
				if (singleTopAward != null)
				{
					return this.PartialView("_EditTopAward", singleTopAward);
				}
			}
			return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
			{
				string.Format("topId {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> rank {1} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> id {2}", tid, rank, id)
			}));
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0002D184 File Offset: 0x0002B384
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult EditTopAward(int id, int rankNum, int tid, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopAwardInfo topAwardInfo = webBussiness.GetSingleTopAward(id, rankNum, tid);
				if (topAwardInfo != null)
				{
					topAwardInfo = DeserializeForm.InitTopAward(topAwardInfo, collect);
					if (webBussiness.UpdateTopAward(topAwardInfo, id, rankNum, tid))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							topAwardInfo.TemplateID,
							topAwardInfo.Name
						});
						requestResultModel.InfoType = InfoType.Success;
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
						{
							string.Format("topId {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> rank {1} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> id {2}", tid, rankNum, id)
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0002D268 File Offset: 0x0002B468
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteTopAward(int id, int rank, int tid)
		{
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopAwardInfo singleTopAward = webBussiness.GetSingleTopAward(id, rank, tid);
				if (singleTopAward != null)
				{
					return this.PartialView("_DeleteTopAwardConfirm", singleTopAward);
				}
			}
			return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
			{
				string.Format("topId {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> rank {1} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> id {2}", tid, rank, id)
			}));
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0002D2F4 File Offset: 0x0002B4F4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult DeleteTopAward(int id, int rank, int tid, string func, FormCollection collection)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				if (webBussiness.DeleteTopAward(tid, rank, id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collection["TemplateID"],
						collection["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
					{
						string.Format("topId {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> rank {1} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> id {2}", tid, rank, id)
					});
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0002D3C4 File Offset: 0x0002B5C4
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SendAward()
		{
			return this.Index();
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0002D3C4 File Offset: 0x0002B5C4
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult OnlineAward()
		{
			return this.Index();
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0002D3C4 File Offset: 0x0002B5C4
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SendOnlineAward()
		{
			return this.Index();
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002D3DC File Offset: 0x0002B5DC
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadSendAward(int zid, int? page)
		{
			return base.View("_LoadSendAward", (IPagedList<TopInfo>)this.method_0(zid, page, -1));
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0002D404 File Offset: 0x0002B604
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadSendOnlineAward(int zid, int? page)
		{
			return base.View("_LoadSendOnlineAward", this.method_0(zid, page, 99) as IPagedList<TopInfo>);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0002D430 File Offset: 0x0002B630
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Index()
		{
			List<AreaConfigInfo> allAreaConfig = AreaConfigMgr.GetAllAreaConfig();
			return base.View(allAreaConfig);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0002D44C File Offset: 0x0002B64C
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadOnline(int zid, int? page)
		{
			return base.View("_LoadOnline", (IPagedList<TopInfo>)this.method_0(zid, page, 99));
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0002D478 File Offset: 0x0002B678
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadTop(int zid, int? page)
		{
			return base.View("_LoadTop", (IPagedList<TopInfo>)this.method_0(zid, page, -1));
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0002D4A0 File Offset: 0x0002B6A0
		private IPagedList method_0(int int_0, int? J68ohUkC4uoEoxIIGTV, int int_1)
		{
			int pageIndex = (J68ohUkC4uoEoxIIGTV != null) ? (J68ohUkC4uoEoxIIGTV.Value - 1) : 0;
			int pageSize = 7;
			base.ViewData["zid"] = int_0;
			IEnumerable<TopInfo> source = TopMgr.GetAllTops();
			if (int_0 > 0)
			{
				source = from p in source
						 where p.ZoneID == int_0
						 select p;
			}
			if (int_1 > 0)
			{
				source = from p in source
						 where p.Type == int_1
						 orderby p.ID descending
						 select p;
			}
			else
			{
				source = from p in source
						 where p.Type < 99
						 select p;
			}
			return source.ToPagedList(pageIndex, pageSize, null);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0002D598 File Offset: 0x0002B798
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateTop()
		{
			ActionResult result;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				IEnumerable<TopInfo> topTemplate = webBussiness.GetTopTemplate();
				result = base.View(topTemplate);
			}
			return result;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0002D5D8 File Offset: 0x0002B7D8
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateOnlineAward()
		{
			return this.CreateTop();
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0002D5F0 File Offset: 0x0002B7F0
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateTop(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["ZoneID"]);
			int num2 = Convert.ToInt32(collect["Type"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				string.Format("ZoneID: {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> Type: {1}", num, num2)
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopInfo topInfo = new TopInfo();
				topInfo = DeserializeForm.InitTop(topInfo, collect);
				if (webBussiness.AddTop(topInfo))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
					{
						topInfo.ID,
						topInfo.Name
					});
					requestResultModel.JSCallBack = "loadTop('" + num + "')";
					requestResultModel.NotiteType = NotifyType.Dialog;
					requestResultModel.InfoType = InfoType.Success;
					requestResultModel.IsSeftModel = false;
					TopMgr.Init();
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0002D728 File Offset: 0x0002B928
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult GetTopTemplate(int type)
		{
			using (WebBussiness webBussiness = new WebBussiness())
			{
				IEnumerable<TopInfo> topTemplate = webBussiness.GetTopTemplate();
				foreach (TopInfo topInfo in topTemplate)
				{
					if (topInfo.Type == type)
					{
						return base.Json(new
						{
							Result = true,
							Template = topInfo
						}, JsonRequestBehavior.AllowGet);
					}
				}
			}
			return base.Json(new
			{
				Result = false,
				Error = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					type
				})
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0002D7D8 File Offset: 0x0002B9D8
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditTop(int id)
		{
			ActionResult result;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopInfo singleTop = webBussiness.GetSingleTop(id);
				if (singleTop == null)
				{
					result = this.PartialView("_RequestResultModel", new RequestResultModel
					{
						Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
						{
							id
						}),
						ThemedType = ThemeType.Fire,
						InfoType = InfoType.Danger
					});
				}
				else
				{
					result = base.View(singleTop);
				}
			}
			return result;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0002D860 File Offset: 0x0002BA60
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult EditTop(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["ZoneID"]);
			string arg = (collect["Name"] == null) ? StaticFunction.GetTranslation("Controllers.Array.Error") : collect["Name"].ToString();
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.Fail", new object[]
			{
				string.Format("TopID {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> {1}", id, arg)
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			ActionResult result;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopInfo topInfo = webBussiness.GetSingleTop(id);
				if (topInfo != null)
				{
					topInfo = DeserializeForm.InitTop(topInfo, collect);
					if (webBussiness.UpdateTop(topInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							topInfo.ID,
							topInfo.Name
						});
						requestResultModel.JSCallBack = "loadTop('" + num + "')";
						requestResultModel.NotiteType = NotifyType.Dialog;
						requestResultModel.InfoType = InfoType.Success;
						requestResultModel.IsSeftModel = false;
						TopMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
				result = this.PartialView("_RequestResultModel", requestResultModel);
			}
			return result;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteTop(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
			{
				id
			});
			requestResultModel.InfoType = InfoType.Danger;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopInfo singleTop = webBussiness.GetSingleTop(id);
				if (singleTop != null)
				{
					requestResultModel.ID = singleTop.ID;
					requestResultModel.Name = singleTop.Name;
					requestResultModel.ThemedType = ThemeType.Fire;
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm", new object[]
					{
						string.Format("TopID {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> {1}", singleTop.ID, singleTop.Name)
					});
					return base.View(requestResultModel);
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0002DA8C File Offset: 0x0002BC8C
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult DeleteTop(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			string arg = (collect["Name"] == null) ? StaticFunction.GetTranslation("Controllers.Array.Error") : collect["Name"].ToString();
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
			{
				string.Format("TopID {0} <i class=\"gi gi-chevron-right\" style=\"font-size:8px\"></i> {1}", id, arg)
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (WebBussiness webBussiness = new WebBussiness())
			{
				TopInfo singleTop = webBussiness.GetSingleTop(id);
				if (singleTop != null)
				{
					if (webBussiness.DeleteTop(id) && webBussiness.DeleteTopAward(id))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
						{
							singleTop.ID,
							singleTop.Name
						});
						requestResultModel.JSCallBack = "loadTop('" + singleTop.ZoneID + "')";
						requestResultModel.NotiteType = NotifyType.Dialog;
						requestResultModel.InfoType = InfoType.Success;
						TopMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0000489A File Offset: 0x00002A9A
		public AwardController()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
