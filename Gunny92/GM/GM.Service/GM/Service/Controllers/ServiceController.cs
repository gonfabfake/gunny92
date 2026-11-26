using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using GM.Service.Models;
using Helpers;
using MvcPaging;
using Newtonsoft.Json;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Controllers
{
	// Token: 0x020000EA RID: 234
	public class ServiceController : BaseController
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Index()
		{
			return base.View();
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00037B4C File Offset: 0x00035D4C
		[RolesAuthorize(Roles = "Develop, Admin")]
		public ActionResult RemoteControl()
		{
			return base.View(this.ServerList());
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00037B68 File Offset: 0x00035D68
		[RolesAuthorize(Roles = "Develop, Admin")]
		public ActionResult GetServerList()
		{
			return base.View("_GetServerList", this.ServerList());
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00037B88 File Offset: 0x00035D88
		public List<ServerInfo> ServerList()
		{
			List<ServerInfo> result;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				List<ServerInfo> list = new List<ServerInfo>();
				IEnumerable<AreaConfigInfo> allAreaConfig = serverBussiness.GetAllAreaConfig();
				foreach (AreaConfigInfo areaConfigInfo in allAreaConfig)
				{
					List<ServerInfo> collection = GameService.ServerList(areaConfigInfo.AreaID);
					list.AddRange(collection);
				}
				result = list;
			}
			return result;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00037C14 File Offset: 0x00035E14
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ChatMonitor()
		{
			string allChat = GameService.GetAllChat();
			List<ChatInfo> source = new List<ChatInfo>();
			if (!string.IsNullOrEmpty(allChat))
			{
				string value = StringCompressor.Decompress(allChat);
				source = JsonConvert.DeserializeObject<List<ChatInfo>>(value);
			}
			List<ChatInfo> model = (from entry in source
									orderby entry.ChatTime descending
									select entry).ToList<ChatInfo>();
			return base.Json(new
			{
				Html = base.RenderPartialView("ChatMonitor", model),
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00037C90 File Offset: 0x00035E90
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ServerManager()
		{
			List<AreaConfigInfo> allAreaConfig = AreaConfigMgr.GetAllAreaConfig();
			return base.Json(new
			{
				Html = base.RenderPartialView("ServerManager", allAreaConfig),
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00037CC0 File Offset: 0x00035EC0
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ServerCombine(int? type)
		{
			CombineTableMgr.Init((type != null) ? type.Value : 1);
			CombineModel model = new CombineModel
			{
				Areas = AreaConfigMgr.GetAllAreaConfig(),
				Tables = CombineTableMgr.GetAllCombineTable()
			};
			return base.Json(new
			{
				Html = base.RenderPartialView("ServerCombine", model),
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00037D20 File Offset: 0x00035F20
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ProcessCombine(int srva, int srvb)
		{
			return base.Json(new
			{
				Html = CombineTableMgr.ProcessCombine(srva, srvb),
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00037D44 File Offset: 0x00035F44
		[RolesJsonAuthorize(Roles = "Develop, Admin")]
		[CompressFilter]
		public JsonResult SendReloadToService(string cmd)
		{
			string translation = StaticFunction.GetTranslation("ServiceController.SendReloadToService.Fail", new object[]
			{
				cmd
			});
			bool result = false;
			if (GameService.Reload(cmd))
			{
				translation = StaticFunction.GetTranslation("ServiceController.SendReloadToService.Ok", new object[]
				{
					cmd
				});
				result = true;
			}
			return base.Json(new
			{
				Result = result,
				Html = translation
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00037D98 File Offset: 0x00035F98
		[RolesJsonAuthorize(Roles = "Develop, Admin")]
		[CompressFilter]
		public JsonResult SendShutdown(string ids)
		{
			string[] array = ids.Split(new char[]
			{
				','
			});
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in array)
			{
				if (GameService.Shutdown(text))
				{
					stringBuilder.Append(StaticFunction.GetTranslation("ServiceController.SendShutdown.Ok", new object[]
					{
						text
					}));
				}
				else
				{
					stringBuilder.Append(StaticFunction.GetTranslation("ServiceController.SendShutdown.Fail", new object[]
					{
						text
					}));
				}
			}
			return base.Json(new
			{
				Result = true,
				Html = stringBuilder.ToString()
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00037E2C File Offset: 0x0003602C
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SendSystermNotice()
		{
			return base.View("_SendSystermNotice");
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00037E48 File Offset: 0x00036048
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult SendSystermNotice(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			string text = collect["MSG"].ToString();
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.SendSystermNotice.Fail");
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			if (GameService.SystemNotice(text, "3"))
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Controllers.SendSystermNotice.OK", new object[]
				{
					text
				});
				requestResultModel.InfoType = InfoType.Success;
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00037EC8 File Offset: 0x000360C8
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Create()
		{
			return base.View("_CreateAreaConfig");
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00037EE4 File Offset: 0x000360E4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult Create(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["AreaID"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				num
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				AreaConfigInfo areaConfigInfo = serverBussiness.GetAreaConfig(num);
				if (areaConfigInfo == null)
				{
					areaConfigInfo = DeserializeForm.InitAreaConfig(new AreaConfigInfo
					{
						AreaID = num
					}, collect);
					if (serverBussiness.AddAreaConfig(areaConfigInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							areaConfigInfo.AreaID,
							areaConfigInfo.AreaName
						});
						requestResultModel.InfoType = InfoType.Success;
						AreaConfigMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00037FE0 File Offset: 0x000361E0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Edit(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				AreaConfigInfo areaConfig = serverBussiness.GetAreaConfig(id);
				if (areaConfig != null)
				{
					return this.PartialView("_EditAreaConfig", areaConfig);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00038070 File Offset: 0x00036270
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Edit(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				AreaConfigInfo areaConfigInfo = serverBussiness.GetAreaConfig(id);
				if (areaConfigInfo != null)
				{
					areaConfigInfo = DeserializeForm.InitAreaConfig(areaConfigInfo, collect);
					if (serverBussiness.UpdateAreaConfig(areaConfigInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							areaConfigInfo.AreaID,
							areaConfigInfo.AreaName
						});
						requestResultModel.InfoType = InfoType.Success;
						AreaConfigMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail", new object[]
						{
							id
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0003815C File Offset: 0x0003635C
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Delete(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				AreaConfigInfo areaConfig = serverBussiness.GetAreaConfig(id);
				if (areaConfig != null)
				{
					return this.PartialView("_DeleteAreaConfigConfirm", areaConfig);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x000381EC File Offset: 0x000363EC
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Delete(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				if (serverBussiness.DeleteAreaConfig(id))
				{
					serverBussiness.DeleteServerByZone(id);
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					AreaConfigMgr.Init();
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
					{
						id
					});
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000382B0 File Offset: 0x000364B0
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ChannelList(int id, int? page, string key)
		{
			bool result = false;
			base.ViewData["key"] = key;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 10;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
			string html;
			if (areaConfigInfo == null)
			{
				html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					id
				});
			}
			else
			{
				using (ServerBussiness serverBussiness = new ServerBussiness())
				{
					IEnumerable<ServerInfo> source = serverBussiness.GetAllServerByZone(id);
					if (!string.IsNullOrWhiteSpace(key))
					{
						key = key.ToLower();
						source = from p in source
								 where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) != -1 || p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) != -1
								 select p;
					}
					html = base.RenderPartialView("_ChannelList", source.ToPagedList(pageIndex, pageSize, null));
					result = true;
				}
			}
			return base.Json(new
			{
				Result = result,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000383C4 File Offset: 0x000365C4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateChannel()
		{
			return base.View("_CreateChannel");
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x000383E0 File Offset: 0x000365E0
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult CreateChannel(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["ID"]);
			int num2 = Convert.ToInt32(collect["Port"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddChannel.Fail", new object[]
			{
				num,
				num2
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				ServerInfo serverInfo = serverBussiness.GetSingleServer(num, num2);
				if (serverInfo == null)
				{
					serverInfo = DeserializeForm.InitServer(new ServerInfo
					{
						ID = num
					}, collect);
					if (serverBussiness.AddServer(serverInfo))
					{
						GameService.ReLoadServerList();
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							serverInfo.ID,
							serverInfo.Name
						});
						requestResultModel.InfoType = InfoType.Success;
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00038500 File Offset: 0x00036700
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditChannel(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				ServerInfo singleServer = serverBussiness.GetSingleServer(id, -1);
				if (singleServer != null)
				{
					return this.PartialView("_EditChannel", singleServer);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00038590 File Offset: 0x00036790
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult EditChannel(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				ServerInfo serverInfo = serverBussiness.GetSingleServer(id, -1);
				if (serverInfo != null)
				{
					serverInfo = DeserializeForm.InitServer(serverInfo, collect);
					if (serverBussiness.UpdateServer(serverInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							serverInfo.ID,
							serverInfo.Name
						});
						requestResultModel.InfoType = InfoType.Success;
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail", new object[]
						{
							id
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00038678 File Offset: 0x00036878
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteChannel(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				ServerInfo singleServer = serverBussiness.GetSingleServer(id, -1);
				if (singleServer != null)
				{
					return this.PartialView("_DeleteChannelConfirm", singleServer);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00038708 File Offset: 0x00036908
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult DeleteChannel(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				if (serverBussiness.DeleteServer(id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
					{
						id
					});
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000387BC File Offset: 0x000369BC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult UpdateChannelStatus(int channelId)
		{
			string result = "OK";
			using (ServerBussiness serverBussiness = new ServerBussiness())
			{
				ServerInfo singleServer = serverBussiness.GetSingleServer(channelId, -1);
				if (singleServer == null)
				{
					result = "Channel id:: " + channelId + " not found!";
				}
			}
			return base.Json(new
			{
				Result = result
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0000489A File Offset: 0x00002A9A
		public ServiceController()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
