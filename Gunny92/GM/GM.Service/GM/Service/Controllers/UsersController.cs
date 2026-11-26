using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Web.Mvc;
using GM.Service.Models;
using Helpers;
using MvcPaging;
using Newtonsoft.Json;
using SqlDataProvider.Data;
using Tank.Data;
using Tank.Data.DDTService;

namespace GM.Service.Controllers
{
	// Token: 0x020000EF RID: 239
	public class UsersController : BaseController
	{
		// Token: 0x06000977 RID: 2423 RVA: 0x00038878 File Offset: 0x00036A78
		[RolesAuthorize(Roles = "Develop")]
		public ActionResult method_0(int id)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
			ActionResult result;
			using (new PlayerBussiness(areaConfigInfo))
			{
				List<PlayerInfo> list = new List<PlayerInfo>();
				result = new CsvActionResult<PlayerInfo>(list, "Players_" + areaConfigInfo.AreaID + ".csv", ',');
			}
			return result;
		}

		private uint ComputeStringHash(string s)
		{
			uint num = 2166136261U;
			if (s != null)
			{
				num = 2166136261U;
				for (int i = 0; i < s.Length; i++)
				{
					num = ((uint)s[i] ^ num) * 16777619U;
				}
			}
			return num;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000388DC File Offset: 0x00036ADC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult KickOrForbid(int id, string userIds)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			ActionResult result;
			if (string.IsNullOrWhiteSpace(userIds))
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Fail");
				result = this.PartialView("_RequestResultModel", requestResultModel);
			}
			else
			{
				string[] array = userIds.Split(new char[]
				{
					','
				});
				AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
				if (areaConfigInfo == null)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
					{
						id
					});
					result = this.PartialView("_RequestResultModel", requestResultModel);
				}
				else
				{
					List<string> list = new List<string>();
					foreach (string s in array)
					{
						using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
						{
							PlayerInfo userSingleByUserID = playerBussiness.GetUserSingleByUserID(int.Parse(s));
							if (userSingleByUserID != null)
							{
								list.Add(userSingleByUserID.NickName);
							}
						}
					}
					result = this.PartialView("_KickOrForbid", list);
				}
			}
			return result;
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x000389F4 File Offset: 0x00036BF4
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult KickOrForbid(int id, string userIds, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			int num = string.IsNullOrWhiteSpace(collect["days"]) ? 0 : int.Parse(collect["days"]);
			bool flag = string.IsNullOrWhiteSpace(collect["isExist"]) || bool.Parse(collect["isExist"]);
			int num2 = string.IsNullOrWhiteSpace(collect["type"]) ? -1 : int.Parse(collect["type"]);
			string msg = collect["msg"];
			string text = collect["list"];
			string[] array = userIds.Split(new char[]
			{
				','
			});
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					id
				});
			}
			else if (num2 < 0)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Msg");
			}
			else
			{
				string[] array2 = text.Split(new char[]
				{
					','
				});
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					int num3;
					for (int i = 0; i < array.Length; i = num3 + 1)
					{
						try
						{
							string s = array[i];
							if (num2 == 1)
							{
								Logger.Error("ICenterService" + JsonConvert.SerializeObject(areaConfigInfo));
                                if (GameService.KickPlayer(int.Parse(s), id, msg))
								{
									RequestResultModel requestResultModel2 = requestResultModel;
									requestResultModel2.Message += StaticFunction.GetTranslation("Users.KickOrForbid.Msg1", new object[]
									{
										array2[i]
									});
								}
								else
								{
									RequestResultModel requestResultModel2 = requestResultModel;
									requestResultModel2.Message += StaticFunction.GetTranslation("Users.KickOrForbid.Msg2", new object[]
									{
										array2[i]
									});
								}
							}
							else
							{
								playerBussiness.ForbidPlayerByUserID(int.Parse(s), id, DateTime.Now.AddDays((double)num).Date, flag);
								if (!flag)
								{
									RequestResultModel requestResultModel2 = requestResultModel;
									requestResultModel2.Message += StaticFunction.GetTranslation("Users.KickOrForbid.Msg3", new object[]
									{
										array2[i]
									});
								}
								else
								{
									RequestResultModel requestResultModel2 = requestResultModel;
									requestResultModel2.Message += StaticFunction.GetTranslation("Users.KickOrForbid.Msg4", new object[]
									{
										array2[i]
									});
								}
							}
						}
						catch
						{
						}
						num3 = i;
					}
				}
				requestResultModel.InfoType = InfoType.Success;
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00038CAC File Offset: 0x00036EAC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult KickPlayer(int id, int zid, string nick)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				using (new PlayerBussiness(areaConfigInfo))
				{
					Logger.Error("ICenterService" + JsonConvert.SerializeObject(areaConfigInfo));
					if (GameService.KickPlayer(id, zid, "Kick by GM!"))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Msg1", new object[]
						{
							nick
						});
						requestResultModel.InfoType = InfoType.Success;
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Msg2", new object[]
						{
							nick
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00038D78 File Offset: 0x00036F78
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ForbidPlayer(int id, int zid, string nick, int? type)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			int num = (type != null) ? type.Value : 3;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					if (playerBussiness.ForbidPlayerByUserID(id, zid, DateTime.Now.AddDays((double)num).Date, false))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Msg3", new object[]
						{
							nick
						});
						requestResultModel.InfoType = InfoType.Success;
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00038E54 File Offset: 0x00037054
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult UnForbidPlayer(int id, int zid, string nick)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					if (playerBussiness.ForbidPlayerByUserID(id, zid, DateTime.Now.AddDays(-3.0).Date, true))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Users.KickOrForbid.Msg4", new object[]
						{
							nick
						});
						requestResultModel.InfoType = InfoType.Success;
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00038F20 File Offset: 0x00037120
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ChangeServer(int id, int zid)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Function.NotOpen");
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00038F90 File Offset: 0x00037190
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Index()
		{
			using (PlayerBussiness playerBussiness = new PlayerBussiness())
			{
				playerBussiness.GetColumnsName("Shop_Goods");
			}
			List<AreaConfigInfo> allAreaConfig = AreaConfigMgr.GetAllAreaConfig();
			return base.View(allAreaConfig);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00038FDC File Offset: 0x000371DC
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult UsersPopover(int id, int zid)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			string html = string.Empty;
			string title = string.Empty;
			bool result = false;
			if (areaConfigInfo == null)
			{
				html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					PlayerInfo userSingleByUserID = playerBussiness.GetUserSingleByUserID(id);
					if (userSingleByUserID == null)
					{
						html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
						{
							id
						});
					}
					else
					{
						html = "<div style=\"margin-left:-30px\">" + base.RenderPartialView("Avatar", new AvatarViewModel
						{
							Style = userSingleByUserID.Style,
							Nimbus = userSingleByUserID.Nimbus,
							Sex = userSingleByUserID.Sex,
							ShowOption = true
						}) + "</div>";
						title = StaticFunction.GetTranslation("Controllers.UsersPopover.Title", new object[]
						{
							userSingleByUserID.UserName,
							userSingleByUserID.NickName
						});
						result = true;
					}
				}
			}
			return base.Json(new
			{
				Title = title,
				Html = html,
				Result = result
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00039108 File Offset: 0x00037308
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult Avatar()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div class=\"text-center\" id=\"avatar-empty-body-m\" style=\"position:relative; width:100%\">");
			stringBuilder.Append(StaticFunction.GetTranslation("Views.Empty"));
			stringBuilder.Append("<div id=\"avatar-empty-content-m\" style=\"position:absolute\">");
			stringBuilder.Append(base.RenderPartialView("_Empty", null));
			stringBuilder.Append("</div></div>");
			return base.Json(new
			{
				Html = stringBuilder.ToString(),
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00039178 File Offset: 0x00037378
		public ActionResult LoadTableNames()
		{
			List<TableInfo> model = (from tb in TablesMgr.GetAllTableGames()
									 where tb.Type == 1
									 select tb).ToList<TableInfo>();
			return this.PartialView("_LoadTableName", model);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000391C4 File Offset: 0x000373C4
		public ActionResult ItemsPopover(int id, int zid)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				}));
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					ItemInfo sigleItem = playerBussiness.GetSigleItem("ItemID = " + id);
					result = this.PartialView("_ItemsPopover", sigleItem);
				}
			}
			return result;
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00039250 File Offset: 0x00037450
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadOnlinePlayer(int zid, string cond1, string cond2, string table, int? page)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				}));
			}
			else
			{
				int num = 10;
				int pageIndex = (page != null) ? (page.Value - 1) : 0;
				string text = string.Format("{0} DESC, {1} DESC", cond1, cond2);
				int num2 = 0;
				base.ViewData["zid"] = zid;
				base.ViewData["cond1"] = cond1;
				base.ViewData["cond2"] = cond2;
				base.ViewData["table"] = table;
				text += ", UserID ";
				List<PlayerInfo> list = new List<PlayerInfo>();
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					DataTable page2 = playerBussiness.GetPage(table, "IsExist = 1 AND State > 0", 1, num * 100, "*", text, " UserID ", ref num2);
					foreach (object obj in page2.Rows)
					{
						DataRow reader = (DataRow)obj;
						list.Add(playerBussiness.InitDataRow<PlayerInfo>(reader));
					}
				}
				result = this.PartialView("_LoadOnlineUsers", list.ToPagedList(pageIndex, num + 3, null));
			}
			return result;
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000393E4 File Offset: 0x000375E4
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadTopPlayer(int zid, string cond1, string cond2, string table)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				}));
			}
			else
			{
				int pageSize = 15;
				string text = string.Format("{0} DESC, {1} DESC", cond1, cond2);
				int num = 0;
				base.ViewData["cond"] = cond1;
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					if (table == "V_Sys_Users_Detail")
					{
						text += ", UserID ";
						List<PlayerInfo> list = new List<PlayerInfo>();
						DataTable page = playerBussiness.GetPage(table, "IsExist = 1", 1, pageSize, "*", text, " UserID ", ref num);
						foreach (object obj in page.Rows)
						{
							DataRow reader = (DataRow)obj;
							list.Add(playerBussiness.InitDataRow<PlayerInfo>(reader));
						}
						return this.PartialView("_LoadTopUsers", list);
					}
					if (table == "V_Consortia")
					{
						text += ", ConsortiaID ";
						List<ConsortiaInfo> list2 = new List<ConsortiaInfo>();
						DataTable page2 = playerBussiness.GetPage(table, "IsExist = 1", 1, pageSize, "*", text, " ConsortiaID ", ref num);
						foreach (object obj2 in page2.Rows)
						{
							DataRow reader2 = (DataRow)obj2;
							list2.Add(playerBussiness.InitDataRow<ConsortiaInfo>(reader2));
						}
						return this.PartialView("_LoadTopConsortias", list2);
					}
					if (table == "V_Sys_Users_Pet")
					{
						text += ", ID ";
						List<UsersPetInfo> list3 = new List<UsersPetInfo>();
						DataTable page3 = playerBussiness.GetPage(table, "IsExit = 1", 1, pageSize, "*", text, " ID ", ref num);
						foreach (object obj3 in page3.Rows)
						{
							DataRow reader3 = (DataRow)obj3;
							list3.Add(playerBussiness.InitDataRow<UsersPetInfo>(reader3));
						}
						return this.PartialView("_LoadTopUsersPets", list3);
					}
				}
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					table
				}));
			}
			return result;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x000396DC File Offset: 0x000378DC
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadData(int id, int? page, string key, string table)
		{
			int num = (page != null) ? (page.Value - 1) : 0;
			int num2 = 10;
			int value = 0;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					id
				}));
			}
			else
			{
				if (string.IsNullOrWhiteSpace(table))
				{
					table = "Sys_Users_Detail";
				}
				base.ViewData["table"] = table;
				base.ViewData["key"] = key;
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					string a = table;
					if (a == "Sys_Users_Detail")
					{
						string swhere = "UserID <> 0";
						if (!string.IsNullOrWhiteSpace(key))
						{
							swhere = string.Concat(new string[]
							{
								"UserID LIKE N'%",
								key,
								"%' OR UserName  LIKE N'%",
								key,
								"%' OR NickName  LIKE N'%",
								key,
								"%'"
							});
						}
						IEnumerable<PlayerInfo> enumerable = playerBussiness.GetAllPlayer(swhere, num, num2, ref value);
						enumerable = enumerable.ToPagedList(num, num2, new int?(value));
						return this.PartialView("_LoadUsers", enumerable);
					}
					if (a == "Consortia")
					{
						string swhere = "ConsortiaID <> 0";
						if (!string.IsNullOrWhiteSpace(key))
						{
							swhere = string.Concat(new string[]
							{
								"ConsortiaID LIKE N'%",
								key,
								"%' OR ConsortiaName LIKE N'%",
								key,
								"%' OR ChairmanName LIKE N'%",
								key,
								"%'"
							});
						}
						IEnumerable<ConsortiaInfo> enumerable2 = playerBussiness.GetAllConsortia(swhere, num, num2, ref value);
						enumerable2 = enumerable2.ToPagedList(num, num2, new int?(value));
						return this.PartialView("_LoadConsortias", enumerable2);
					}
					if (a == "Sys_Users_Goods")
					{
						string swhere = "ItemID <> -1";
						if (!string.IsNullOrWhiteSpace(key))
						{
							swhere = string.Concat(new string[]
							{
								"ItemID LIKE N'%",
								key,
								"%' OR TemplateID LIKE N'%",
								key,
								"%' OR BagType LIKE N'%",
								key,
								"%' OR Place LIKE N'%",
								key,
								"%' OR UserID LIKE N'%",
								key,
								"%'"
							});
						}
						IEnumerable<ItemInfo> enumerable3 = playerBussiness.GetAllItem(swhere, num, num2, ref value);
						enumerable3 = enumerable3.ToPagedList(num, num2, new int?(value));
						return this.PartialView("_LoadItems", enumerable3);
					}

					if (a == "User_Messages")
					{
						string swhere = "UserID <> 0";
						if (!string.IsNullOrWhiteSpace(key))
						{
							swhere = string.Concat(new string[]
							{
								"UserID LIKE N'%",
								key,
								"%' OR UserName  LIKE N'%",
								key,
								"%' OR NickName  LIKE N'%",
								key,
								"%'"
							});
						}
						IEnumerable<PlayerInfo> enumerable = playerBussiness.GetAllPlayer(swhere, num, num2, ref value);
						enumerable = enumerable.ToPagedList(num, num2, new int?(value));
						return this.PartialView("_LoadUsers", enumerable);
					}
				}
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					table
				}));
			}
			return result;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00039998 File Offset: 0x00037B98
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadDetailUserData(int id, int zid, string type, string func, int? page)
		{
			int num = (page != null) ? (page.Value - 1) : 0;
			int value = 0;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				}));
			}
			else
			{
				base.ViewData["type"] = type;
				base.ViewData["zid"] = zid;
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					string text = " UserID = " + id;
					uint num2 = ComputeStringHash(type);
					if (num2 <= 1319579389U)
					{
						if (num2 <= 529077071U)
						{
							if (num2 != 307213825U)
							{
								if (num2 != 526680070U)
								{
									if (num2 != 529077071U)
									{
										goto IL_509;
									}
									if (!(type == "Active"))
									{
										goto IL_509;
									}
									ActiveSystemInfo sigleActiveSystem = playerBussiness.GetSigleActiveSystem(text);
									if (sigleActiveSystem == null)
									{
										return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.Empty"));
									}
									return this.PartialView("_LoadDetailActive", sigleActiveSystem);
								}
								else
								{
									if (!(type == "Item"))
									{
										goto IL_509;
									}
									text = "ItemID = " + id;
									ItemInfo sigleItem = playerBussiness.GetSigleItem(text);
									if (sigleItem == null)
									{
										return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.Empty"));
									}
									return this.PartialView("_LoadDetailItemEdit", sigleItem);
								}
							}
							else if (!(type == "BeadBag"))
							{
								goto IL_509;
							}
						}
						else if (num2 != 671059189U)
						{
							if (num2 != 1108620202U)
							{
								if (num2 != 1319579389U)
								{
									goto IL_509;
								}
								if (!(type == "Consortia"))
								{
									goto IL_509;
								}
							}
							else
							{
								if (!(type == "Texp"))
								{
									goto IL_509;
								}
								TexpInfo singleTexp = playerBussiness.GetSingleTexp(text);
								if (singleTexp == null)
								{
									return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.Empty"));
								}
								return this.PartialView("_LoadDetailTexp", singleTexp);
							}
						}
						else if (!(type == "MagicStoneBag"))
						{
							goto IL_509;
						}
					}
					else if (num2 <= 1909239365U)
					{
						if (num2 != 1703281302U)
						{
							if (num2 != 1828415798U)
							{
								if (num2 != 1909239365U)
								{
									goto IL_509;
								}
								if (!(type == "FarmBag"))
								{
									goto IL_509;
								}
							}
							else if (!(type == "DressBag"))
							{
								goto IL_509;
							}
						}
						else if (!(type == "MagicHouseBag"))
						{
							goto IL_509;
						}
					}
					else if (num2 <= 3380842920U)
					{
						if (num2 != 2097585289U)
						{
							if (num2 != 3380842920U)
							{
								goto IL_509;
							}
							if (!(type == "StoreBag"))
							{
								goto IL_509;
							}
						}
						else
						{
							if (!(type == "Extra"))
							{
								goto IL_509;
							}
							UsersExtraInfo sigleUsersExtra = playerBussiness.GetSigleUsersExtra(text);
							if (sigleUsersExtra == null)
							{
								return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.Empty"));
							}
							return this.PartialView("_LoadDetailExtra", sigleUsersExtra);
						}
					}
					else if (num2 != 3850664499U)
					{
						if (num2 != 4077038291U)
						{
							goto IL_509;
						}
						if (!(type == "EquipBag"))
						{
							goto IL_509;
						}
					}
					else
					{
						if (!(type == "Equip"))
						{
							goto IL_509;
						}
						text += " AND BagType = 0 AND Place < 31";
						IEnumerable<ItemInfo> enumerable = playerBussiness.GetAllItem(text, num, 5, ref value);
						enumerable = enumerable.ToPagedList(num, 5, new int?(value));
						return this.PartialView("_LoadDetailItemEquip", enumerable);
					}
					int num3 = 8;
					num2 = ComputeStringHash(type);
					if (num2 <= 1319579389U)
					{
						if (num2 != 307213825U)
						{
							if (num2 != 671059189U)
							{
								if (num2 == 1319579389U)
								{
									if (type == "Consortia")
									{
										text += " AND BagType = 11";
										goto IL_4CA;
									}
								}
							}
							else if (type == "MagicStoneBag")
							{
								text += " AND BagType = 41";
								goto IL_4CA;
							}
						}
						else if (type == "BeadBag")
						{
							text += " AND BagType = 21";
							goto IL_4CA;
						}
					}
					else if (num2 <= 1828415798U)
					{
						if (num2 != 1703281302U)
						{
							if (num2 == 1828415798U)
							{
								if (type == "DressBag")
								{
									text += " AND BagType = 0 AND Place > 80";
									goto IL_4CA;
								}
							}
						}
						else if (type == "MagicHouseBag")
						{
							text += " AND BagType = 51";
							goto IL_4CA;
						}
					}
					else if (num2 != 1909239365U)
					{
						if (num2 == 3380842920U)
						{
							if (type == "StoreBag")
							{
								text += " AND BagType = 1";
								goto IL_4CA;
							}
						}
					}
					else if (type == "FarmBag")
					{
						text += " AND BagType = 13";
						goto IL_4CA;
					}
					text += " AND BagType = 0 AND Place < 81";
				IL_4CA:
					IEnumerable<ItemInfo> enumerable2 = playerBussiness.GetAllItem(text, num, num3, ref value);
					enumerable2 = enumerable2.ToPagedList(num, num3, new int?(value));
					return this.PartialView("_LoadDetailBag", enumerable2);
				IL_509:;
				}
				result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					type
				}));
			}
			return result;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00039F3C File Offset: 0x0003813C
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult UpdateUsersData(int zid, string type, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					type
				});
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					string text = "ID = " + (string.IsNullOrWhiteSpace(collect["ID"]) ? 0 : Convert.ToInt32(collect["ID"]));
					if (!(type == "TexpInfo"))
					{
						if (!(type == "ActiveSystemInfo"))
						{
							if (!(type == "UsersExtraInfo"))
							{
								if (type == "ItemInfo")
								{
									text = "ItemID = " + (string.IsNullOrWhiteSpace(collect["ItemID"]) ? 0 : Convert.ToInt32(collect["ItemID"]));
									ItemInfo itemInfo = playerBussiness.GetSigleItem(text);
									if (itemInfo != null)
									{
										string text2 = (itemInfo.Template == null) ? LanguageMgr.GetTranslation("LoadData.Null", new object[0]) : itemInfo.Template.Name;
										requestResultModel.Message = StaticFunction.GetTranslation("User.UpdateUsersData.Success2", new object[]
										{
											itemInfo.ItemID,
											text2
										});
										itemInfo = DeserializeForm.InitItem(itemInfo, collect);
										if (playerBussiness.UpdateGoods(itemInfo))
										{
											requestResultModel.JSCallBack = func;
										}
									}
								}
							}
							else
							{
								UsersExtraInfo usersExtraInfo = playerBussiness.GetSigleUsersExtra(text);
								if (usersExtraInfo != null)
								{
									requestResultModel.Message = StaticFunction.GetTranslation("User.UpdateUsersData.Success1", new object[]
									{
										usersExtraInfo.ID
									});
									usersExtraInfo = DeserializeForm.InitUsersExtra(usersExtraInfo, collect);
									playerBussiness.UpdateUsersExtra(usersExtraInfo);
								}
							}
						}
						else
						{
							ActiveSystemInfo activeSystemInfo = playerBussiness.GetSigleActiveSystem(text);
							if (activeSystemInfo != null)
							{
								requestResultModel.Message = StaticFunction.GetTranslation("User.UpdateUsersData.Success1", new object[]
								{
									activeSystemInfo.ID
								});
								activeSystemInfo = DeserializeForm.InitActiveSystem(activeSystemInfo, collect);
								playerBussiness.UpdateActiveSystem(activeSystemInfo);
							}
						}
					}
					else
					{
						TexpInfo texpInfo = playerBussiness.GetSingleTexp(text);
						if (texpInfo != null)
						{
							requestResultModel.Message = StaticFunction.GetTranslation("User.UpdateUsersData.Success1", new object[]
							{
								texpInfo.ID
							});
							texpInfo = DeserializeForm.InitTexp(texpInfo, collect);
							playerBussiness.UpdateTexp(texpInfo);
						}
					}
				}
				if (!string.IsNullOrEmpty(requestResultModel.Message))
				{
					requestResultModel.InfoType = InfoType.Success;
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0003A22C File Offset: 0x0003842C
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteUsersData(string ids, int zid, string type, string func)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Title = "";
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				string[] array = ids.Split(new char[]
				{
					','
				});
				foreach (string text in array)
				{
					string where = "ID = " + text;
					if (type == "ItemInfo")
					{
						where = "ItemID = " + text;
						using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
						{
							ItemInfo sigleItem = playerBussiness.GetSigleItem(where);
							if (sigleItem != null)
							{
								string text2 = (sigleItem.Template == null) ? sigleItem.ItemID.ToString() : sigleItem.Template.Name;
								if (sigleItem.IsBead())
								{
									RuneTemplateInfo runeTemplateInfo = RuneTemplateMgr.FindRuneTemplate(sigleItem.TemplateID);
									if (runeTemplateInfo != null)
									{
										text2 = runeTemplateInfo.Name + " lv." + sigleItem.Hole1;
									}
								}
								RequestResultModel requestResultModel2 = requestResultModel;
								requestResultModel2.Message += StaticFunction.GetTranslation("Controllers.DeleteConfirm", new object[]
								{
									text2
								});
								requestResultModel2 = requestResultModel;
								requestResultModel2.Title = requestResultModel2.Title + text2 + ",";
							}
							else
							{
								RequestResultModel requestResultModel2 = requestResultModel;
								requestResultModel2.Message = requestResultModel2.Message + StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
								{
									text
								}) + "<br />";
							}
						}
					}
				}
			}
			if (string.IsNullOrEmpty(requestResultModel.Message))
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					type
				});
			}
			if (!string.IsNullOrEmpty(requestResultModel.Title) && requestResultModel.Title.LastIndexOf(",") > 0)
			{
				requestResultModel.Title = requestResultModel.Title.Substring(0, requestResultModel.Title.Length - 1);
			}
			return this.PartialView("_DeleteUsersDataConfirm", requestResultModel);
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0003A480 File Offset: 0x00038680
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteUsersData(string ids, int zid, string type, string func, FormCollection form)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					string[] array = ids.Split(new char[]
					{
						','
					});
					int num = 0;
					int num2 = 0;
					string[] array2 = string.IsNullOrWhiteSpace(form["info"]) ? new string[array.Length] : form["info"].Split(new char[]
					{
						','
					});
					foreach (string text in array)
					{
						//"ID = " + text;
						int num3;
						if (type == "ItemInfo")
						{
							string text2 = StaticFunction.GetTranslation("Controllers.Array.Error");
							if (num2 < array2.Length)
							{
								text2 = array2[num2];
							}
							if (playerBussiness.DeleteGoods(int.Parse(text)))
							{
								RequestResultModel requestResultModel2 = requestResultModel;
								requestResultModel2.Message += StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
								{
									text,
									text2
								});
								num3 = num;
								num = num3 + 1;
							}
							else
							{
								RequestResultModel requestResultModel2 = requestResultModel;
								requestResultModel2.Message += StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
								{
									text,
									text2
								});
							}
						}
						num3 = num2;
						num2 = num3 + 1;
					}
					if (num > 0)
					{
						requestResultModel.NotiteType = NotifyType.Dialog;
						requestResultModel.JSCallBack = func;
						requestResultModel.InfoType = InfoType.Success;
					}
				}
			}
			if (string.IsNullOrEmpty(requestResultModel.Message))
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
				{
					ids
				});
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0003A690 File Offset: 0x00038890
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Details(int id, int zId)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zId);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zId
				});
				result = this.PartialView("_RequestResultModel", requestResultModel);
			}
			else
			{
				PlayerInfo playerInfo = null;
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					playerInfo = playerBussiness.GetUserSingleByUserID(id);
				}
				if (playerInfo == null)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
					{
						id
					});
					result = this.PartialView("_RequestResultModel", requestResultModel);
				}
				else
				{
					result = base.View(playerInfo);
				}
			}
			return result;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0003A75C File Offset: 0x0003895C
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ReloadDetails(int id, int zId)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zId);
			ActionResult result;
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zId
				});
				result = this.PartialView("_RequestResultModel", requestResultModel);
			}
			else
			{
				PlayerInfo playerInfo = null;
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					playerInfo = playerBussiness.GetUserSingleByUserID(id);
				}
				if (playerInfo == null)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
					{
						id
					});
					result = this.PartialView("_RequestResultModel", requestResultModel);
				}
				else
				{
					result = this.PartialView("_Info", playerInfo);
				}
			}
			return result;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Create()
		{
			return base.View();
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002CE68 File Offset: 0x0002B068
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Create(FormCollection collection)
		{
			ActionResult result;
			try
			{
				result = base.RedirectToAction("Index");
			}
			catch
			{
				result = base.View();
			}
			return result;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Edit(int id)
		{
			return base.View();
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002CE68 File Offset: 0x0002B068
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Edit(int id, FormCollection collection)
		{
			ActionResult result;
			try
			{
				result = base.RedirectToAction("Index");
			}
			catch
			{
				result = base.View();
			}
			return result;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0003A82C File Offset: 0x00038A2C
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult UpdateEditable(int id, int zid, FormCollection collection)
		{
			string text = string.IsNullOrWhiteSpace(collection["value"]) ? "0" : collection["value"];
			string text2 = collection["name"];
			RequestResultModel requestResultModel = new RequestResultModel
			{
				NotiteType = NotifyType.Growl,
				InfoType = InfoType.Danger,
				Message = StaticFunction.GetTranslation("Users.UpdateEditable.Old.Fail", new object[]
				{
					text,
					text2
				})
			};
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			if (areaConfigInfo == null)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
			}
			else
			{
				PlayerInfo playerInfo = null;
				string text3 = "";
				if (StringHelper.IsValidNumber(text) && long.Parse(text) > 2147483647L)
				{
					text = int.MaxValue.ToString();
				}
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					playerInfo = playerBussiness.GetUserSingleByUserID(id);
				}
				if (playerInfo != null)
				{
					string text4 = text2;
					uint num = ComputeStringHash(text4);
					if (num <= 1656444429U)
					{
						if (num != 220373394U)
						{
							if (num != 1585810721U)
							{
								if (num == 1656444429U)
								{
									if (text4 == "NickName")
									{
										text3 = playerInfo.NickName;
									}
								}
							}
							else if (text4 == "DDTMoney")
							{
								text3 = playerInfo.DDTMoney.ToString();
								text2 = "GiftToken";
							}
						}
						else if (text4 == "PasswordTwo")
						{
							text3 = playerInfo.PasswordTwo;
						}
					}
					else if (num <= 2620727545U)
					{
						if (num != 1821685427U)
						{
							if (num == 2620727545U)
							{
								if (text4 == "UserName")
								{
									text3 = playerInfo.UserName;
								}
							}
						}
						else if (text4 == "Gold")
						{
							text3 = playerInfo.Gold.ToString();
						}
					}
					else if (num != 3008056303U)
					{
						if (num == 4021528224U)
						{
							if (text4 == "CardSoul")
							{
								text3 = playerInfo.CardSoul.ToString();
							}
						}
					}
					else if (text4 == "Money")
					{
						text3 = playerInfo.Money.ToString();
					}
					using (PlayerBussiness playerBussiness2 = new PlayerBussiness(areaConfigInfo))
					{
						if (playerBussiness2.UpdateEditable(text2, text.ToString(), id))
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Users.UpdateEditable.Old", new object[]
							{
								text2,
								text3
							});
							RequestResultModel requestResultModel2 = requestResultModel;
							requestResultModel2.Message += StaticFunction.GetTranslation("Users.UpdateEditable.Success", new object[]
							{
								text2,
								text,
								playerInfo.NickName
							});
							requestResultModel.InfoType = InfoType.Success;
						}
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Delete(int id)
		{
			return base.View();
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002CE68 File Offset: 0x0002B068
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult Delete(int id, FormCollection collection)
		{
			ActionResult result;
			try
			{
				result = base.RedirectToAction("Index");
			}
			catch
			{
				result = base.View();
			}
			return result;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0003AB40 File Offset: 0x00038D40
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult LoadNickName(int zid, int? page)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			string html = string.Empty;
			int num = (page != null) ? page.Value : 0;
			int num2 = 100;
			int num3 = 0;
			JsonResult result;
			if (areaConfigInfo == null)
			{
				html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
				result = base.Json(new
				{
					Result = false,
					Html = html
				}, JsonRequestBehavior.AllowGet);
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					MinorPlayerInfo[] allPlayer = playerBussiness.GetAllPlayer(num + 1, num2, "", ref num3);
					result = base.Json(new
					{
						Result = true,
						TotalItems = num3,
						TotalPage = num3 / num2,
						CurrentPage = num,
						From = num * num2,
						To = num * num2 + num2,
						Html = allPlayer
					}, JsonRequestBehavior.AllowGet);
				}
			}
			return result;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0003AC04 File Offset: 0x00038E04
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult LoadNickName2(int zid, string key)
		{
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
			string html = string.Empty;
			int pagesize = 50;
			int num = 0;
			JsonResult result;
			if (areaConfigInfo == null)
			{
				html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					zid
				});
				result = base.Json(new
				{
					Html = html
				}, JsonRequestBehavior.AllowGet);
			}
			else
			{
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					MinorPlayerInfo[] allPlayer = playerBussiness.GetAllPlayer(1, pagesize, key, ref num);
					result = base.Json(new
					{
						Html = allPlayer
					}, JsonRequestBehavior.AllowGet);
				}
			}
			return result;
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0000489A File Offset: 0x00002A9A
		public UsersController()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
