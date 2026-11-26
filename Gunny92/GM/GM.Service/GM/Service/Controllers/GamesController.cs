using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using GM.Service.Models;
using GM.Service.Models.GroupModels;
using Helpers;
using Microsoft.AspNet.Identity;
using MvcPaging;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Controllers
{
	// Token: 0x020000C1 RID: 193
	public class GamesController : BaseController
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x0002E7AC File Offset: 0x0002C9AC
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Index()
		{
			GameViewModel gameViewModel = new GameViewModel();
			gameViewModel.TableInfo = (from tb in TablesMgr.GetAllTableGames()
									   where tb.Type == 2
									   select tb).ToList<TableInfo>();
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			gameViewModel.CartCount = singleClient.Cache.CartCount();
			return base.View(gameViewModel);
		}
		private uint ComputeStringHash(string s)
		{
			uint numUint = 2166136261U;
			if (s != null)
			{
				numUint = 2166136261U;
				for (int i = 0; i < s.Length; i++)
				{
					numUint = ((uint)s[i] ^ numUint) * 16777619U;
				}
			}
			return numUint;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002E824 File Offset: 0x0002CA24
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult LoadData(int? cid, int? page, string key, string table)
		{
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 10;
			int category = (cid != null) ? cid.Value : 0;
			if (string.IsNullOrWhiteSpace(table))
			{
				table = "Shop_Goods";
			}
			base.ViewData["table"] = table;
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			using (new ProduceBussiness())
			{
				string text = table;
				uint num = ComputeStringHash(text);
				if (num <= 1815779780U)
				{
					if (num <= 1601849058U)
					{
						if (num != 1226709182U)
						{
							if (num != 1601849058U)
							{
								goto IL_3FC;
							}
							if (text == "Shop_Goods_Box")
							{
								Dictionary<int, List<ItemBoxInfo>> allBox = ItemBoxMgr.GetAllBox();
								List<ItemBoxModel> list = new List<ItemBoxModel>();
								foreach (int id in allBox.Keys)
								{
									ItemBoxModel item = new ItemBoxModel
									{
										ID = id,
										Template = ItemTemplateMgr.FindItemTemplate(id)
									};
									list.Add(item);
								}
								if (!string.IsNullOrWhiteSpace(key))
								{
									key = key.ToLower();
									IEnumerable<ItemBoxModel> source = from p in list
																	   where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
																	   select p;
									list = source.ToList<ItemBoxModel>();
								}
								return this.PartialView("_LoadItemBoxs", list.ToPagedList(pageIndex, pageSize, null));
							}
							goto IL_3FC;
						}
						else
						{
							if (text == "Game_Map")
							{
								IEnumerable<ItemTemplateInfo> allItemTemplate = ItemTemplateMgr.GetAllItemTemplate();
								return this.PartialView("_LoadGameMap", (List<ItemTemplateInfo>)allItemTemplate);
							}
							goto IL_3FC;
						}
					}
					else if (num != 1678087808U)
					{
						if (num != 1815779780U)
						{
							goto IL_3FC;
						}
						if (!(text == "Quest_Rate"))
						{
							goto IL_3FC;
						}
					}
					else if (!(text == "Quest_Condiction"))
					{
						goto IL_3FC;
					}
				}
				else if (num <= 2945204445U)
				{
					if (num != 2483683268U)
					{
						if (num != 2945204445U)
						{
							goto IL_3FC;
						}
						if (!(text == "Quest"))
						{
							goto IL_3FC;
						}
					}
					else if (!(text == "Quest_Goods"))
					{
						goto IL_3FC;
					}
				}
				else if (num != 3265876520U)
				{
					if (num != 3892776671U)
					{
						goto IL_3FC;
					}
					if (text == "Battle_Bonus")
					{
						IEnumerable<BattleBonusInfo> source2 = BattleBonusMgr.GetAllBattleBonus();
						if (!string.IsNullOrWhiteSpace(key))
						{
							key = key.ToLower();
							source2 = from p in source2
									  where p.Detail.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
									  select p;
						}
						return this.PartialView("_LoadBattleBonus", source2.ToPagedList(pageIndex, pageSize, null));
					}
					goto IL_3FC;
				}
				else
				{
					if (!(text == "Shop_Goods"))
					{
						goto IL_3FC;
					}
					IEnumerable<ItemTemplateInfo> source3 = ItemTemplateMgr.GetAllItemTemplate();
					if (category > 0)
					{
						source3 = from p in source3
								  where p.CategoryID == category
								  select p;
					}
					else if (!string.IsNullOrWhiteSpace(key))
					{
						key = key.ToLower();
						source3 = from p in source3
								  where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
								  select p;
					}
					return this.PartialView("_LoadShopGoods", source3.ToPagedList(pageIndex, pageSize, null));
				}
				IEnumerable<QuestInfo> enumerable = QuestMgr.GetAllQuest();
				if (category > 0)
				{
					enumerable = from p in enumerable
								 where p.QuestID == category
								 select p;
				}
				else if (!string.IsNullOrWhiteSpace(key))
				{
					key = key.ToLower();
					enumerable = from p in enumerable
								 where p.Title.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
								 select p;
				}
				List<QuestGroupModel> list2 = new List<QuestGroupModel>();
				foreach (QuestInfo questInfo in enumerable)
				{
					list2.Add(new QuestGroupModel
					{
						Quest = questInfo,
						Conditions = QuestMgr.GetQuestConditions(questInfo.ID),
						Awards = QuestMgr.GetQuestGoods(questInfo.ID),
						Rate = QuestMgr.GetAllQuestRate()
					});
				}
				return this.PartialView("_LoadQuests", list2.ToPagedList(pageIndex, pageSize, null));
			IL_3FC:;
			}
			return this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				table
			}));
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002ED30 File Offset: 0x0002CF30
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditData(string id1, string id2, string table)
		{
			using (new ProduceBussiness())
			{
				if (!(table == "Shop_Goods_Box"))
				{
					if (!(table == "Quest"))
					{
						if (!(table == "Quest_Condiction"))
						{
							if (table == "Quest_Goods")
							{
								QuestAwardInfo singleQuestGood = QuestMgr.GetSingleQuestGood(int.Parse(id1), int.Parse(id2));
								if (singleQuestGood != null)
								{
									return this.PartialView("_EditQuestGood", singleQuestGood);
								}
							}
						}
						else
						{
							QuestConditionInfo singleQuestCondition = QuestMgr.GetSingleQuestCondition(int.Parse(id1), int.Parse(id2));
							if (singleQuestCondition != null)
							{
								return this.PartialView("_EditQuestCondiction", singleQuestCondition);
							}
						}
					}
					else
					{
						QuestInfo singleQuest = QuestMgr.GetSingleQuest(int.Parse(id1));
						if (singleQuest != null)
						{
							return this.PartialView("_EditQuest", singleQuest);
						}
					}
				}
				else
				{
					ItemBoxInfo itemBox = ItemBoxMgr.GetItemBox(int.Parse(id1), int.Parse(id2));
					if (itemBox != null)
					{
						return this.PartialView("_EditShopGoodsBox", itemBox);
					}
				}
			}
			return this.PartialView("_ErrorLoadDataModel", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				table
			}));
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002EE64 File Offset: 0x0002D064
		[HttpPost]
		[ValidateInput(false)]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditData(string id1, string id2, string table, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id1
			});
			ActionResult result;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (!(table == "Shop_Goods_Box"))
				{
					if (!(table == "Quest"))
					{
						if (!(table == "Quest_Condiction"))
						{
							if (table == "Quest_Goods")
							{
								QuestAwardInfo questAwardInfo = QuestMgr.GetSingleQuestGood(int.Parse(id1), int.Parse(id2));
								if (questAwardInfo != null)
								{
									questAwardInfo = DeserializeForm.InitQuestAward(questAwardInfo, collect);
									if (produceBussiness.UpdateQuestAward(questAwardInfo))
									{
										requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.QuestAward.OK", new object[]
										{
											StaticFunction.ItemName(questAwardInfo.RewardItemID),
											StaticFunction.QuestTitle(questAwardInfo.QuestID.ToString())
										});
										requestResultModel.InfoType = InfoType.Success;
										QuestMgr.ReLoad();
									}
									else
									{
										requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
									}
								}
							}
						}
						else
						{
							QuestConditionInfo questConditionInfo = QuestMgr.GetSingleQuestCondition(int.Parse(id1), int.Parse(id2));
							if (questConditionInfo != null)
							{
								questConditionInfo = DeserializeForm.InitQuestCondition(questConditionInfo, collect);
								if (produceBussiness.UpdateQuestCondiction(questConditionInfo))
								{
									requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.QuestCondition.OK", new object[]
									{
										questConditionInfo.CondictionTitle,
										StaticFunction.QuestTitle(questConditionInfo.QuestID.ToString())
									});
									requestResultModel.InfoType = InfoType.Success;
									QuestMgr.ReLoad();
								}
								else
								{
									requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
								}
							}
						}
					}
					else
					{
						QuestInfo questInfo = QuestMgr.GetSingleQuest(int.Parse(id1));
						if (questInfo != null)
						{
							questInfo = DeserializeForm.InitQuest(questInfo, collect);
							if (produceBussiness.UpdateQuest(questInfo))
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
								{
									questInfo.ID,
									questInfo.Title
								});
								requestResultModel.InfoType = InfoType.Success;
								QuestMgr.ReLoad();
							}
							else
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
							}
						}
					}
				}
				else
				{
					ItemBoxInfo itemBoxInfo = ItemBoxMgr.GetItemBox(int.Parse(id1), int.Parse(id2));
					if (itemBoxInfo != null)
					{
						itemBoxInfo = DeserializeForm.InitItemBox(itemBoxInfo, collect);
						if (produceBussiness.UpdateItemBox(itemBoxInfo))
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK2", new object[]
							{
								StaticFunction.ItemName(itemBoxInfo.TemplateId),
								StaticFunction.ItemName(itemBoxInfo.ID)
							});
							requestResultModel.InfoType = InfoType.Success;
							ItemBoxMgr.ReLoad();
							requestResultModel.JSCallBack = "reloadBoxAward()";
						}
						else
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
						}
					}
				}
				result = this.PartialView("_RequestResultModel", requestResultModel);
			}
			return result;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002F150 File Offset: 0x0002D350
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteData(string id, string ids, string table)
		{
			string[] array = ids.Split(new char[]
			{
				','
			});
			using (new ProduceBussiness())
			{
				if (table == "Quest")
				{
					List<QuestInfo> list = new List<QuestInfo>();
					foreach (string s in array)
					{
						QuestInfo singleQuest = QuestMgr.GetSingleQuest(int.Parse(s));
						if (singleQuest != null)
						{
							list.Add(singleQuest);
						}
					}
					return this.PartialView("_DeleteQuests", list);
				}
				if (table == "Quest_Condiction")
				{
					List<QuestConditionInfo> list2 = new List<QuestConditionInfo>();
					foreach (string s2 in array)
					{
						QuestConditionInfo singleQuestCondition = QuestMgr.GetSingleQuestCondition(int.Parse(id), int.Parse(s2));
						if (singleQuestCondition != null)
						{
							list2.Add(singleQuestCondition);
						}
					}
					return this.PartialView("_DeleteQuestConditions", list2);
				}
				if (table == "Quest_Goods")
				{
					List<QuestAwardInfo> list3 = new List<QuestAwardInfo>();
					foreach (string s3 in array)
					{
						QuestAwardInfo singleQuestGood = QuestMgr.GetSingleQuestGood(int.Parse(id), int.Parse(s3));
						if (singleQuestGood != null)
						{
							list3.Add(singleQuestGood);
						}
					}
					return this.PartialView("_DeleteQuestAwards", list3);
				}
				if (table == "Battle_Bonus")
				{
					List<BattleBonusInfo> list4 = new List<BattleBonusInfo>();
					foreach (string s4 in array)
					{
						BattleBonusInfo battleBonusInfo = BattleBonusMgr.FindBattleBonus(int.Parse(s4));
						if (battleBonusInfo != null)
						{
							list4.Add(battleBonusInfo);
						}
					}
					return this.PartialView("_DeleteBattleBonus", list4);
				}
				if (!(table == "Shop_Goods_Box"))
				{
					if (table == "Shop_Goods")
					{
						List<ItemTemplateInfo> list5 = new List<ItemTemplateInfo>();
						foreach (string s5 in array)
						{
							ItemTemplateInfo itemTemplateInfo = ItemTemplateMgr.FindItemTemplate(int.Parse(s5));
							if (itemTemplateInfo != null)
							{
								list5.Add(itemTemplateInfo);
							}
						}
						return this.PartialView("_DeleteShopGoods", list5);
					}
				}
				else
				{
					if (!(ids == "-1"))
					{
						List<ItemBoxInfo> list6 = new List<ItemBoxInfo>();
						foreach (string s6 in array)
						{
							ItemBoxInfo itemBox = ItemBoxMgr.GetItemBox(int.Parse(id), int.Parse(s6));
							if (itemBox != null)
							{
								list6.Add(itemBox);
							}
						}
						return this.PartialView("_DeleteShopGoodsBox", list6);
					}
					List<ItemBoxInfo> list7 = ItemBoxMgr.FindItemBoxs(int.Parse(id));
					if (list7 != null)
					{
						return this.PartialView("_DeleteItemBox", list7);
					}
					return this.PartialView("_ErrorLoadDataModel", StaticFunction.GetTranslation("DeleteData.ShopGoodsBox.Fail", new object[]
					{
						id
					}));
				}
			}
			return this.PartialView("_ErrorLoadDataModel", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				table
			}));
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0002F480 File Offset: 0x0002D680
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteData(string id, string ids, string table, string func)
		{
			string[] array = ids.Split(new char[]
			{
				','
			});
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
			{
				ids
			});
			StringBuilder stringBuilder = new StringBuilder();
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (!(table == "Quest"))
				{
					if (!(table == "Quest_Condiction"))
					{
						if (!(table == "Quest_Goods"))
						{
							if (!(table == "Battle_Bonus"))
							{
								if (!(table == "Shop_Goods_Box"))
								{
									if (table == "Shop_Goods")
									{
										foreach (string text in array)
										{
											if (produceBussiness.DeleteItemTemplate(int.Parse(text)))
											{
												stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
												{
													text,
													StaticFunction.ItemName(int.Parse(text))
												}));
											}
											else
											{
												stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
												{
													text
												}));
											}
										}
										requestResultModel.JSCallBack = func;
										requestResultModel.InfoType = InfoType.Success;
										ItemTemplateMgr.ReLoad();
									}
								}
								else
								{
									if (ids == "-1")
									{
										if (produceBussiness.DeleteItemBox(int.Parse(id)))
										{
											stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
											{
												id,
												StaticFunction.ItemName(int.Parse(id))
											}));
										}
										else
										{
											stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
											{
												id
											}));
										}
									}
									else
									{
										foreach (string s in array)
										{
											if (produceBussiness.DeleteItemBox(int.Parse(id), int.Parse(s)))
											{
												stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
												{
													id,
													StaticFunction.ItemName(int.Parse(s))
												}));
											}
											else
											{
												stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
												{
													id
												}));
											}
										}
									}
									requestResultModel.JSCallBack = func;
									requestResultModel.InfoType = InfoType.Success;
									ItemBoxMgr.ReLoad();
								}
							}
							else
							{
								foreach (string text2 in array)
								{
									if (produceBussiness.DeleteBattleBonus(int.Parse(text2)))
									{
										BattleBonusInfo battleBonusInfo = BattleBonusMgr.FindBattleBonus(int.Parse(text2));
										stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
										{
											text2,
											(battleBonusInfo == null) ? text2 : battleBonusInfo.Detail
										}));
									}
									else
									{
										stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
										{
											text2
										}));
									}
								}
								requestResultModel.JSCallBack = func;
								requestResultModel.InfoType = InfoType.Success;
								BattleBonusMgr.ReLoad();
							}
						}
						else
						{
							foreach (string text3 in array)
							{
								int num = int.Parse(text3);
								if (produceBussiness.DeleteQuestAward(int.Parse(id), num))
								{
									stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
									{
										text3,
										StaticFunction.ItemName(num)
									}));
								}
								else
								{
									stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
									{
										text3
									}));
								}
							}
							requestResultModel.JSCallBack = func;
							requestResultModel.InfoType = InfoType.Success;
							QuestMgr.ReLoad();
						}
					}
					else
					{
						foreach (string text4 in array)
						{
							int conditionId = int.Parse(text4);
							if (produceBussiness.DeleteQuestCondiction(int.Parse(id), conditionId))
							{
								QuestConditionInfo singleQuestCondition = QuestMgr.GetSingleQuestCondition(int.Parse(id), conditionId);
								stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
								{
									text4,
									(singleQuestCondition == null) ? text4 : singleQuestCondition.CondictionTitle
								}));
							}
							else
							{
								stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
								{
									text4
								}));
							}
						}
						requestResultModel.JSCallBack = func;
						requestResultModel.InfoType = InfoType.Success;
						QuestMgr.ReLoad();
					}
				}
				else
				{
					foreach (string text5 in array)
					{
						int num2 = int.Parse(text5);
						if (produceBussiness.DeleteQuest(num2))
						{
							produceBussiness.DeleteQuestCondiction(num2);
							produceBussiness.DeleteQuestAward(num2);
							QuestInfo singleQuest = QuestMgr.GetSingleQuest(num2);
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
							{
								text5,
								(singleQuest == null) ? text5 : singleQuest.Title
							}));
						}
						else
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
							{
								text5
							}));
						}
					}
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					QuestMgr.ReLoad();
				}
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				requestResultModel.Message = stringBuilder.ToString();
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002F9B0 File Offset: 0x0002DBB0
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SendSeletedItem(string ids)
		{
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			SeletedItemModel seletedItemModel = new SeletedItemModel();
			singleClient.Clear();
			string[] array = ids.Split(new char[]
			{
				','
			});
			List<ItemInfo> list = new List<ItemInfo>();
			foreach (string s in array)
			{
				ItemTemplateInfo itemTemplateInfo = ItemTemplateMgr.FindItemTemplate(int.Parse(s));
				if (itemTemplateInfo != null)
				{
					list.Add(ItemInfo.CreateFromTemplate(itemTemplateInfo, 1, 103));
				}
			}
			singleClient.AddItems(list);
			seletedItemModel.Areas = AreaConfigMgr.GetAllAreaConfig();
			seletedItemModel.Items = list;
			return base.View(seletedItemModel);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0002FA60 File Offset: 0x0002DC60
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SendSeletedItem(string ids, FormCollection collect)
		{
			string text = (collect["UserID"] == null) ? "null" : collect["UserID"].ToString();
			int id = Convert.ToInt32(collect["ZoneID"]);
			ids.Split(new char[]
			{
				','
			});
			string[] array = text.Split(new char[]
			{
				','
			});
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.NotiteType = NotifyType.Growl;
			using (new ProduceBussiness())
			{
				AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(id);
				string translation = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Sender");
				StringBuilder stringBuilder = new StringBuilder();
				using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
				{
					ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
					if (singleClient.Items.Count == 0)
					{
						requestResultModel.NotiteType = NotifyType.PageInline;
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Session.TimeOut.Msg1");
						return this.PartialView("_RequestResultModel", requestResultModel);
					}
					try
					{
						foreach (string text2 in array)
						{
							PlayerInfo userSingleByUserID = playerBussiness.GetUserSingleByUserID(int.Parse(text2));
							if (userSingleByUserID != null)
							{
								List<ItemInfo> allItem = singleClient.GetAllItem();
								string translation2 = StaticFunction.GetTranslation("GameController.SendSeletedItem.Title");
								if (SendToGames.SendItemsToMail(allItem, userSingleByUserID.ID, userSingleByUserID.NickName, areaConfigInfo, translation2, 83, translation))
								{
									stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.Completed", new object[]
									{
										userSingleByUserID.NickName
									}));
								}
								else
								{
									stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.SendFail"));
								}
							}
							else
							{
								stringBuilder.Append(StaticFunction.GetTranslation("GameController.SendSeletedItem.Fail", new object[]
								{
									text2
								}));
							}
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
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0002FCC0 File Offset: 0x0002DEC0
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ReadDetail(string table, int id)
		{
			base.ViewData["table"] = table;
			string text;
			if (!(table == "Shop_Goods") && !(table == "Shop_Goods_Box"))
			{
				text = base.RenderPartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					table
				}));
			}
			else
			{
				ItemTemplateInfo itemTemplateInfo = ItemTemplateMgr.FindItemTemplate(id);
				if (itemTemplateInfo != null)
				{
					text = base.RenderPartialView("_DetailShopGood", itemTemplateInfo);
				}
				else
				{
					text = base.RenderPartialView("_ErrorLoadDataModel", StaticFunction.GetTranslation("Views.LoadTable.Fail2"));
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = base.RenderPartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
				{
					id
				}));
			}
			return base.Json(new
			{
				Result = true,
				Html = text
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0002FD94 File Offset: 0x0002DF94
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateQuestCondition(int id)
		{
			List<QuestConditionInfo> questConditions = QuestMgr.GetQuestConditions(id);
			ActionResult result;
			if (questConditions.Count > 0)
			{
				QuestConditionInfo model = questConditions[questConditions.Count - 1];
				result = base.View(model);
			}
			else
			{
				result = base.View();
			}
			return result;
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0002FDD4 File Offset: 0x0002DFD4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult CreateQuestCondition(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["QuestID"]);
			int conditionId = Convert.ToInt32(collect["CondictionID"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				num
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				QuestConditionInfo questConditionInfo = QuestMgr.GetSingleQuestCondition(num, conditionId);
				if (questConditionInfo == null)
				{
					questConditionInfo = DeserializeForm.InitQuestCondition(new QuestConditionInfo
					{
						QuestID = num
					}, collect);
					if (produceBussiness.AddQuestCondiction(questConditionInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							questConditionInfo.CondictionID,
							questConditionInfo.CondictionType
						});
						requestResultModel.InfoType = InfoType.Success;
						QuestMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0002FEF0 File Offset: 0x0002E0F0
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateBattleBonus()
		{
			List<BattleBonusInfo> allBattleBonus = BattleBonusMgr.GetAllBattleBonus();
			BattleBonusInfo battleBonusInfo = (allBattleBonus.Count > 0) ? allBattleBonus[0] : new BattleBonusInfo();
			battleBonusInfo.BeginTime = DateTime.Now;
			battleBonusInfo.EndTime = DateTime.Now.AddDays(7.0);
			return base.View(battleBonusInfo);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0002FF4C File Offset: 0x0002E14C
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateBattleBonus(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["ID"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				num
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				BattleBonusInfo battleBonusInfo = produceBussiness.GetSingleBattleBonus(num);
				if (battleBonusInfo == null)
				{
					battleBonusInfo = DeserializeForm.InitBattleBonus(new BattleBonusInfo
					{
						ID = num
					}, collect);
					if (produceBussiness.AddBattleBonus(battleBonusInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							battleBonusInfo.ID,
							battleBonusInfo.Detail
						});
						requestResultModel.InfoType = InfoType.Success;
						BattleBonusMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00030048 File Offset: 0x0002E248
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CheckBattleBonusId(FormCollection collect)
		{
			int id = Convert.ToInt32(collect["ID"]);
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				BattleBonusInfo singleBattleBonus = produceBussiness.GetSingleBattleBonus(id);
				if (singleBattleBonus != null)
				{
					return base.Content("false");
				}
			}
			return base.Content("true");
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Events()
		{
			return base.View();
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000300B4 File Offset: 0x0002E2B4
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult EventList(int? cid, int? page, string key)
		{
			string html = string.Empty;
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int num = (cid != null) ? cid.Value : 0;
			int pageSize = 6;
			IEnumerable<ActiveInfo> source = ActiveMgr.GetAllActive();
			if (num == 1)
			{
				source = from p in source
						 where p.EndDate >= DateTime.Now
						 select p;
			}
			else if (num == 2)
			{
				source = from p in source
						 where p.EndDate < DateTime.Now
						 select p;
			}
			else if (!string.IsNullOrWhiteSpace(key))
			{
				key = key.ToLower();
				source = from p in source
						 where p.ActiveID.ToString().IndexOf(key) != -1 || p.Title.ToLower().IndexOf(key) != -1
						 select p;
			}
			html = base.RenderPartialView("_ActiveList", source.ToPagedList(pageIndex, pageSize, null));
			return base.Json(new
			{
				Html = html,
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000301FC File Offset: 0x0002E3FC
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult GetActiveTemplate(int hasKey)
		{
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				IEnumerable<ActiveInfo> activeTemplate = produceBussiness.GetActiveTemplate();
				foreach (ActiveInfo activeInfo in activeTemplate)
				{
					if (activeInfo.HasKey == hasKey)
					{
						return base.Json(new
						{
							Result = true,
							Template = activeInfo
						}, JsonRequestBehavior.AllowGet);
					}
				}
			}
			return base.Json(new
			{
				Result = false,
				Error = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					hasKey
				})
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000302AC File Offset: 0x0002E4AC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult CreateActive()
		{
			ActionResult result;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				IEnumerable<ActiveInfo> activeTemplate = produceBussiness.GetActiveTemplate();
				result = base.View(activeTemplate);
			}
			return result;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000302EC File Offset: 0x0002E4EC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult CreateActive(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["ActiveID"]);
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				num
			});
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveInfo activeInfo = produceBussiness.GetSingleActive(num);
				if (activeInfo == null)
				{
					activeInfo = DeserializeForm.InitActive(new ActiveInfo
					{
						ActiveID = num
					}, collect);
					if (produceBussiness.AddActive(activeInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							activeInfo.ActiveID,
							activeInfo.Title
						});
						requestResultModel.InfoType = InfoType.Success;
						ActiveMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000303E8 File Offset: 0x0002E5E8
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditActive(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveInfo singleActive = produceBussiness.GetSingleActive(id);
				if (singleActive != null)
				{
					return this.PartialView("_EditActive", singleActive);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00030478 File Offset: 0x0002E678
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditActive(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveInfo activeInfo = produceBussiness.GetSingleActive(id);
				if (activeInfo != null)
				{
					activeInfo = DeserializeForm.InitActive(activeInfo, collect);
					if (produceBussiness.UpdateActive(activeInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							activeInfo.ActiveID,
							activeInfo.Title
						});
						requestResultModel.InfoType = InfoType.Success;
						ActiveMgr.Init();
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

		// Token: 0x0600088E RID: 2190 RVA: 0x00030564 File Offset: 0x0002E764
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteActive(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveInfo singleActive = produceBussiness.GetSingleActive(id);
				if (singleActive != null)
				{
					return this.PartialView("_DeleteActiveConfirm", singleActive);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000305F4 File Offset: 0x0002E7F4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult DeleteActive(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteActive(id))
				{
					produceBussiness.DeleteAllActiveAward(id);
					produceBussiness.DeleteAllActiveConvertItem(id);
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					ActiveMgr.Init();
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

		// Token: 0x06000890 RID: 2192 RVA: 0x000306C0 File Offset: 0x0002E8C0
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult EventAwardList(int id, int type, int? page)
		{
			string html = string.Empty;
			base.ViewData["id"] = id;
			base.ViewData["type"] = type;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 6;
			if (type != 2)
			{
				IEnumerable<ActiveAwardInfo> activeGoods = ActiveMgr.GetActiveGoods(id);
				html = base.RenderPartialView("_ActiveAwardList", activeGoods.ToPagedList(pageIndex, pageSize, null));
			}
			else
			{
				List<ActiveConvertItemInfo> activeConvertItems = ActiveMgr.GetActiveConvertItems(id);
				html = base.RenderPartialView("_ActiveConvertItemList", activeConvertItems);
			}
			return base.Json(new
			{
				Html = html,
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00030770 File Offset: 0x0002E970
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditActiveAward(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveAwardInfo singleActiveAward = produceBussiness.GetSingleActiveAward(id);
				if (singleActiveAward != null)
				{
					return this.PartialView("_EditActiveAward", singleActiveAward);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00030800 File Offset: 0x0002EA00
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult EditActiveAward(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveAwardInfo activeAwardInfo = produceBussiness.GetSingleActiveAward(id);
				if (activeAwardInfo != null)
				{
					activeAwardInfo = DeserializeForm.InitActiveAward(activeAwardInfo, collect);
					if (produceBussiness.UpdateActiveAward(activeAwardInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							activeAwardInfo.ID,
							StaticFunction.ItemName(activeAwardInfo.ItemID)
						});
						requestResultModel.InfoType = InfoType.Success;
						ActiveMgr.Init();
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

		// Token: 0x06000893 RID: 2195 RVA: 0x000308F0 File Offset: 0x0002EAF0
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteActiveAward(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveAwardInfo singleActiveAward = produceBussiness.GetSingleActiveAward(id);
				if (singleActiveAward != null)
				{
					return this.PartialView("_DeleteActiveAwardConfirm", singleActiveAward);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00030980 File Offset: 0x0002EB80
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		[HttpPost]
		public ActionResult DeleteActiveAward(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteActiveAward(id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					ActiveMgr.Init();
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

		// Token: 0x06000895 RID: 2197 RVA: 0x00030A3C File Offset: 0x0002EC3C
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditActiveConvertItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveConvertItemInfo singleActiveConvertItem = produceBussiness.GetSingleActiveConvertItem(id);
				if (singleActiveConvertItem != null)
				{
					return this.PartialView("_EditActiveConvertItem", singleActiveConvertItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00030ACC File Offset: 0x0002ECCC
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditActiveConvertItem(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveConvertItemInfo activeConvertItemInfo = produceBussiness.GetSingleActiveConvertItem(id);
				if (activeConvertItemInfo != null)
				{
					activeConvertItemInfo = DeserializeForm.InitActiveConvertItem(activeConvertItemInfo, collect);
					if (produceBussiness.UpdateActiveConvertItem(activeConvertItemInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							activeConvertItemInfo.ID,
							StaticFunction.ItemName(activeConvertItemInfo.TemplateID)
						});
						requestResultModel.InfoType = InfoType.Success;
						ActiveMgr.Init();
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

		// Token: 0x06000897 RID: 2199 RVA: 0x00030BBC File Offset: 0x0002EDBC
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteActiveConvertItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ActiveConvertItemInfo singleActiveConvertItem = produceBussiness.GetSingleActiveConvertItem(id);
				if (singleActiveConvertItem != null)
				{
					return this.PartialView("_DeleteActiveConvertItemConfirm", singleActiveConvertItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00030C4C File Offset: 0x0002EE4C
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteActiveConvertItem(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteActiveConvertItem(id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					ActiveMgr.Init();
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

		// Token: 0x06000899 RID: 2201 RVA: 0x0002D430 File Offset: 0x0002B630
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ActiveNumber()
		{
			List<AreaConfigInfo> allAreaConfig = AreaConfigMgr.GetAllAreaConfig();
			return base.View(allAreaConfig);
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00030D08 File Offset: 0x0002EF08
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult LoadActiveNumber(int zid, int id, int? cid, int? opt, int? page, string key)
		{
			string html = string.Empty;
			bool result = false;
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int num = (opt != null) ? opt.Value : 0;
			int num2 = (cid != null) ? cid.Value : 0;
			int pageSize = 10;
			AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(zid);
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
					if (num != 0)
					{
						int num3;
						for (int i = 0; i < num; i = num3 + 1)
						{
							playerBussiness.AddActiveNumber(new ActiveNumberInfo
							{
								AwardID = KeyGenerator.GetUniqueKey(15),
								ActiveID = id,
								GetDate = DateTime.Now
							});
							num3 = i;
						}
					}
					IEnumerable<ActiveNumberInfo> source = playerBussiness.GetAllActiveNumberBy(id);
					if (num2 > 0)
					{
						bool selected = num2 == 1;
						source = from p in source
								 where p.PullDown == selected
								 select p;
					}
					else if (!string.IsNullOrWhiteSpace(key))
					{
						key = key.ToLower();
						source = from p in source
								 where p.AwardID.ToLower().IndexOf(key) != -1 || p.UserID.ToString().IndexOf(key) != -1
								 select p;
					}
					html = base.RenderPartialView("_ActiveNumberList", source.ToPagedList(pageIndex, pageSize, null));
					result = true;
				}
			}
			return base.Json(new
			{
				Result = result,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00030EE8 File Offset: 0x0002F0E8
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteActiveNumber(int zid, int aid, string ids)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Session.TimeOut.Msg1");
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
					StringBuilder stringBuilder = new StringBuilder();
					new List<ShopItemInfo>();
					foreach (string text in array)
					{
						if (playerBussiness.DeleteActiveNumber(aid, text))
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteActiveNumber.OK", new object[]
							{
								text
							}));
						}
						else
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
							{
								text
							}));
						}
					}
					requestResultModel.Message = stringBuilder.ToString();
					requestResultModel.InfoType = InfoType.Success;
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00031014 File Offset: 0x0002F214
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditShopGood(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel
			{
				ThemedType = ThemeType.Fire,
				InfoType = InfoType.Danger
			};
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ItemTemplateInfo singleItemTemplate = produceBussiness.GetSingleItemTemplate(id);
				if (singleItemTemplate != null)
				{
					return this.PartialView("_EditShopGood", singleItemTemplate);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000310A8 File Offset: 0x0002F2A8
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditShopGood(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel
			{
				NotiteType = NotifyType.Growl,
				InfoType = InfoType.Danger,
				Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					id
				})
			};
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ItemTemplateInfo itemTemplateInfo = produceBussiness.GetSingleItemTemplate(id);
				if (itemTemplateInfo != null)
				{
					itemTemplateInfo = DeserializeForm.InitItemTemplate(itemTemplateInfo, collect);
					if (produceBussiness.UpdateItemTemplate(itemTemplateInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							itemTemplateInfo.TemplateID,
							itemTemplateInfo.Name
						});
						requestResultModel.InfoType = InfoType.Success;
						ItemTemplateMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00031188 File Offset: 0x0002F388
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DetailShopItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ShopItemInfo singleShopItem = produceBussiness.GetSingleShopItem(id);
				if (singleShopItem != null)
				{
					return this.PartialView("_DetailShopItem", singleShopItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00031218 File Offset: 0x0002F418
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditShopItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel
			{
				ThemedType = ThemeType.Fire,
				InfoType = InfoType.Danger
			};
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ShopItemInfo singleShopItem = produceBussiness.GetSingleShopItem(id);
				if (singleShopItem != null)
				{
					return this.PartialView("_EditShopItem", singleShopItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000312AC File Offset: 0x0002F4AC
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditShopItem(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel
			{
				NotiteType = NotifyType.Growl,
				InfoType = InfoType.Danger,
				Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
				{
					id
				})
			};
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ShopItemInfo shopItemInfo = produceBussiness.GetSingleShopItem(id);
				if (shopItemInfo != null)
				{
					shopItemInfo = DeserializeForm.InitShopItem(shopItemInfo, collect);
					if (produceBussiness.UpdateShopItem(shopItemInfo))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							shopItemInfo.ID,
							shopItemInfo.Name
						});
						requestResultModel.InfoType = InfoType.Success;
						ShopItemMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.RunSqlQuery.Fail");
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ShopSale()
		{
			return base.View();
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0003138C File Offset: 0x0002F58C
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ShopSaleList(int? cid, int? page, string key)
		{
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int num = (cid != null) ? cid.Value : 0;
			int pageSize = 6;
			IEnumerable<ShopItemInfo> source = ShopItemMgr.GetAllShopCheapItem();
			if (num == 1)
			{
				source = from p in source
						 where p.EndDate >= DateTime.Now
						 select p;
			}
			else if (num == 2)
			{
				source = from p in source
						 where p.EndDate < DateTime.Now
						 select p;
			}
			else if (!string.IsNullOrWhiteSpace(key))
			{
				key = key.ToLower();
				source = from p in source
						 where p.TemplateID.ToString().IndexOf(key) != -1 || p.Name.ToLower().IndexOf(key) != -1
						 select p;
			}
			string html = base.RenderPartialView("_ShopSaleList", source.ToPagedList(pageIndex, pageSize, null));
			return base.Json(new
			{
				Result = true,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ShopGame()
		{
			return base.View();
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000314D4 File Offset: 0x0002F6D4
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult ShopShowList(int type, int? page, string key)
		{
			base.ViewData["type"] = type;
			base.ViewData["key"] = key;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 10;
			IEnumerable<ShopItemInfo> source = ShopGoodsShowListMgr.GetShopItems(type);
			if (!string.IsNullOrWhiteSpace(key))
			{
				key = key.ToLower();
				source = from p in source
						 where p.TemplateID.ToString().IndexOf(key) != -1 || p.Name.ToLower().IndexOf(key) != -1
						 select p;
			}
			string html = base.RenderPartialView("_ShopShowList", source.ToPagedList(pageIndex, pageSize, null));
			return base.Json(new
			{
				Result = true,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x000315A8 File Offset: 0x0002F7A8
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteShopGoodsShowList(int id, int type)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				ShopItemInfo singleShopItem = produceBussiness.GetSingleShopItem(id);
				if (singleShopItem != null)
				{
					return this.PartialView("_DeleteShopGoodsShowListConfirm", singleShopItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00031638 File Offset: 0x0002F838
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteShopGoodsShowList(int id, int type, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteShopGoodsShowList(type, id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["ID"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					ShopGoodsShowListMgr.Init();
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

		// Token: 0x060008A7 RID: 2215 RVA: 0x000316F8 File Offset: 0x0002F8F8
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteMultiShopGoodsShowList(string ids, int type)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				string[] array = ids.Split(new char[]
				{
					','
				});
				List<ShopItemInfo> list = new List<ShopItemInfo>();
				foreach (string text in array)
				{
					if (StringHelper.IsValidNumber(text))
					{
						ShopItemInfo singleShopItem = produceBussiness.GetSingleShopItem(int.Parse(text));
						if (singleShopItem != null)
						{
							list.Add(singleShopItem);
						}
					}
				}
				if (list.Count > 0)
				{
					return this.PartialView("_DeleteMultiShopGoodsShowListConfirm", list);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				ids
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000317DC File Offset: 0x0002F9DC
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteMultiShopGoodsShowList(string ids, int type, string func)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				string[] array = ids.Split(new char[]
				{
					','
				});
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in array)
				{
					if (StringHelper.IsValidNumber(text))
					{
						if (produceBussiness.DeleteShopGoodsShowList(type, int.Parse(text)))
						{
							ShopItemInfo shopItemInfo = ShopItemMgr.FindShopItem(int.Parse(text));
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
							{
								text,
								(shopItemInfo == null) ? StaticFunction.GetTranslation("LoadData.Null") : shopItemInfo.Name
							}));
							requestResultModel.JSCallBack = func;
							requestResultModel.InfoType = InfoType.Success;
						}
						else
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.DeleteConfirm.Fail", new object[]
							{
								text
							}));
						}
					}
				}
				ShopGoodsShowListMgr.Init();
				requestResultModel.Message = stringBuilder.ToString();
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00031904 File Offset: 0x0002FB04
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult BuildAvatar(int type, int? random, string ids)
		{
			AvatarViewModel avatarViewModel = new AvatarViewModel();
			if (random == null)
			{
			}
			avatarViewModel.Style = ids;
			avatarViewModel.Sex = (ShopCondition.MALE_MONEY.Contains((ShopType)type) || ShopCondition.MALE_DDTMONEY.Contains((ShopType)type));
			return base.Json(new
			{
				Html = "<div style=\"margin-left:-20px\">" + base.RenderPartialView("Avatar", avatarViewModel) + "</div>",
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00031974 File Offset: 0x0002FB74
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin")]
		public JsonResult InvertPlaceShopGoodsShow(int type)
		{
			List<ShopGoodsShowListInfo> list = ShopGoodsShowListMgr.FindShopGoodsShowLists(type);
			bool result;
			if (result = (list.Count > 0))
			{
				using (ProduceBussiness produceBussiness = new ProduceBussiness())
				{
					produceBussiness.DeleteShopGoodsShowList(type);
					int num;
					for (int i = list.Count - 1; i >= 0; i = num - 1)
					{
						produceBussiness.AddShopGoodsShowList(list[i]);
						num = i;
					}
					ShopGoodsShowListMgr.Init();
				}
			}
			return base.Json(new
			{
				Result = result
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DropItems()
		{
			return base.View();
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00031A00 File Offset: 0x0002FC00
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult LoadDrop(int? page, string key)
		{
			base.ViewData["key"] = key;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 5;
			IEnumerable<DropCondiction> enumerable = DropCondictionMgr.GetAllDropCondiction();
			if (!string.IsNullOrWhiteSpace(key))
			{
				key = key.ToLower();
				enumerable = from p in enumerable
							 where p.Name.ToLower().IndexOf(key) >= 0 || p.Para1.ToLower().IndexOf(key) >= 0 || p.DropId.ToString().IndexOf(key) >= 0
							 select p;
			}
			enumerable = enumerable.ToPagedList(pageIndex, pageSize, null);
			string html = base.RenderPartialView("_LoadDrop", enumerable);
			return base.Json(new
			{
				Result = true,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00031AC0 File Offset: 0x0002FCC0
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		[CompressFilter]
		public JsonResult LoadDropTemplate(int para)
		{
			MissionInfo missionInfo = MissionMgr.FindMission(para);
			JsonResult result;
			if (missionInfo != null)
			{
				result = base.Json(new
				{
					Result = true,
					DropId = missionInfo.Id + "01",
					CondictionType = "5",
					Para2 = ",1,",
					Name = missionInfo.Name,
					Detail = missionInfo.Description
				}, JsonRequestBehavior.AllowGet);
			}
			else
			{
				para = ((para == 0) ? 1 : para);
				result = base.Json(new
				{
					Result = false,
					DropId = para + "01",
					CondictionType = "1",
					Para2 = ",0,",
					Detail = StaticFunction.GetTranslation("Controllers.Array.Detail")
				}, JsonRequestBehavior.AllowGet);
			}
			return result;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00031B54 File Offset: 0x0002FD54
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult CreateDropCondiction()
		{
			return base.PartialView("_CreateDropCondiction");
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00031B70 File Offset: 0x0002FD70
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		[HttpPost]
		public ActionResult CreateDropCondiction(FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			int num = Convert.ToInt32(collect["DropId"]);
			string text = (collect["Name"] == null) ? "" : collect["Name"];
			string a = (collect["Option"] == null) ? "" : collect["Option"];
			string text2 = (collect["Para1"] == null) ? "" : collect["Para1"];
			string text3 = (collect["Para2"] == null) ? "" : collect["Para2"];
			int num2 = Convert.ToInt32(collect["CondictionType"]);
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			dictionary.Add(num, text3);
			if (a == "24" && num2 == 5)
			{
				dictionary.Add(num + 1, ",2,");
				dictionary.Add(num + 2, ",3,");
				dictionary.Add(num + 3, ",4,");
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.Fail", new object[]
			{
				num
			});
			requestResultModel.IsSeftModel = false;
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			string text4 = "";
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				List<DropCondiction> list = new List<DropCondiction>();
				foreach (int num3 in dictionary.Keys)
				{
					DropCondiction dropCondiction = produceBussiness.GetSingleDropCondiction(num3);
					if (dropCondiction == null)
					{
						text3 = dictionary[num3];
						dropCondiction = DropCondictionMgr.FindDropCondiction(num2, text2, text3);
						if (dropCondiction == null)
						{
							dropCondiction = DeserializeForm.InitDropCondiction(new DropCondiction
							{
								DropId = num3
							}, collect);
							dropCondiction.Para2 = text3;
							string para = dropCondiction.Para2;
							if (!(para == ",2,"))
							{
								if (!(para == ",3,"))
								{
									if (!(para == ",4,"))
									{
										dropCondiction.Detail = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Detail1", new object[]
										{
											dropCondiction.Name
										});
									}
									else
									{
										dropCondiction.Name = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Name4", new object[]
										{
											dropCondiction.Name
										});
										dropCondiction.Detail = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Detail2", new object[]
										{
											dropCondiction.Name
										});
									}
								}
								else
								{
									dropCondiction.Name = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Name3", new object[]
									{
										dropCondiction.Name
									});
									dropCondiction.Detail = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Detail2", new object[]
									{
										dropCondiction.Name
									});
								}
							}
							else
							{
								dropCondiction.Name = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Name2", new object[]
								{
									dropCondiction.Name
								});
								dropCondiction.Detail = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Detail2", new object[]
								{
									dropCondiction.Name
								});
							}
							list.Add(dropCondiction);
							stringBuilder2.Append(StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Ok", new object[]
							{
								num3
							}));
						}
						else
						{
							stringBuilder2.Append(StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Para2.Exist", new object[]
							{
								dropCondiction.DropId,
								text2,
								text3
							}));
						}
					}
					else
					{
						stringBuilder2.Append(StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Fail", new object[]
						{
							num3
						}));
						text4 = (num3 + 1).ToString();
					}
				}
				if (list.Count == dictionary.Count)
				{
					foreach (DropCondiction dropCondiction2 in list)
					{
						string text5 = string.Format("{0} - {1}", dropCondiction2.DropId, dropCondiction2.Name);
						if (produceBussiness.AddDropCondiction(dropCondiction2))
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Ok", new object[]
							{
								text5
							}));
						}
						else
						{
							stringBuilder.Append(StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Fail", new object[]
							{
								text5
							}));
						}
					}
					if (list.Count == 1)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.AddRecord.OK", new object[]
						{
							num,
							text
						});
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.Success", new object[]
						{
							stringBuilder.ToString()
						});
					}
					requestResultModel.InfoType = InfoType.Success;
					requestResultModel.ThemedType = ThemeType.Spring;
					DropCondictionMgr.Init();
				}
				else if (!string.IsNullOrEmpty(text4))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.CheckFail1", new object[]
					{
						stringBuilder2.ToString(),
						text4.ToString()
					});
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.CreateDropCondiction.CheckFail2", new object[]
					{
						stringBuilder2.ToString()
					});
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x000320EC File Offset: 0x000302EC
		[RolesAjaxAuthorize(Roles = "Develop, Admin")]
		public ActionResult EditDropCondiction(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.ThemedType = ThemeType.Fire;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropCondiction singleDropCondiction = produceBussiness.GetSingleDropCondiction(id);
				if (singleDropCondiction != null)
				{
					return this.PartialView("_EditDropCondiction", singleDropCondiction);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0003217C File Offset: 0x0003037C
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin")]
		public ActionResult EditDropCondiction(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropCondiction dropCondiction = produceBussiness.GetSingleDropCondiction(id);
				if (dropCondiction != null)
				{
					dropCondiction = DeserializeForm.InitDropCondiction(dropCondiction, collect);
					if (produceBussiness.UpdateDropCondiction(dropCondiction))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							dropCondiction.DropId,
							dropCondiction.Name
						});
						requestResultModel.InfoType = InfoType.Success;
						DropCondictionMgr.Init();
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
						{
							id
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00032248 File Offset: 0x00030448
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteDropCondiction(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropCondiction singleDropCondiction = produceBussiness.GetSingleDropCondiction(id);
				if (singleDropCondiction != null)
				{
					return this.PartialView("_DeleteDropCondictionConfirm", singleDropCondiction);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000322D8 File Offset: 0x000304D8
		[HttpPost]
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteDropCondiction(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteDropCondiction(id) && produceBussiness.DeleteDropItemBy(id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["DropId"],
						collect["Name"]
					});
					requestResultModel.JSCallBack = func;
					requestResultModel.InfoType = InfoType.Success;
					DropCondictionMgr.Init();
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

		// Token: 0x060008B4 RID: 2228 RVA: 0x000323A0 File Offset: 0x000305A0
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin")]
		public JsonResult LoadDropItems(int id, int? page, string key)
		{
			string html = "";
			base.ViewData["key"] = key;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 6;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				IEnumerable<DropItem> enumerable = produceBussiness.GetAllDropItemBy(id);
				if (!string.IsNullOrWhiteSpace(key))
				{
					key = key.ToLower();
					enumerable = from p in enumerable
								 where p.ItemId.ToString().IndexOf(key) >= 0
								 select p;
				}
				enumerable = enumerable.ToPagedList(pageIndex, pageSize, null);
				html = base.RenderPartialView("_LoadDropItems", enumerable);
			}
			return base.Json(new
			{
				Result = true,
				Html = html
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00032488 File Offset: 0x00030688
		[RolesAjaxAuthorize(Roles = "Develop, Admin")]
		public ActionResult EditDropItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.ThemedType = ThemeType.Fire;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropItem singleDropItem = produceBussiness.GetSingleDropItem(id);
				if (singleDropItem != null)
				{
					return this.PartialView("_EditDropItem", singleDropItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00032518 File Offset: 0x00030718
		[RolesAjaxAuthorize(Roles = "Develop, Admin")]
		[HttpPost]
		public ActionResult EditDropItem(int id, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropItem dropItem = produceBussiness.GetSingleDropItem(id);
				if (dropItem != null)
				{
					dropItem = DeserializeForm.InitDropItem(dropItem, collect);
					if (produceBussiness.UpdateDropItem(dropItem))
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							dropItem.ItemId,
							StaticFunction.ItemName(dropItem.ItemId)
						});
						requestResultModel.InfoType = InfoType.Success;
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
						{
							id
						});
					}
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x000325E4 File Offset: 0x000307E4
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		public ActionResult DeleteDropItem(int id)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				DropItem singleDropItem = produceBussiness.GetSingleDropItem(id);
				if (singleDropItem != null)
				{
					return this.PartialView("_DeleteDropItemConfirm", singleDropItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00032674 File Offset: 0x00030874
		[RolesModelAuthorize(Roles = "Develop, Admin")]
		[HttpPost]
		public ActionResult DeleteDropItem(int id, string func, FormCollection collect)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				if (produceBussiness.DeleteDropItem(id))
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						collect["Id"],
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

		// Token: 0x060008B9 RID: 2233 RVA: 0x00032728 File Offset: 0x00030928
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin")]
		public JsonResult SendAwardToGame(int id, string type)
		{
			string html = string.Empty;
			string title = string.Empty;
			bool flag = false;
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.ThemedType = ThemeType.Fire;

			if (type == "topaward")
			{
				TopMgr.Init();
				TopInfo singleTop = TopMgr.GetSingleTop(id);
				if (singleTop == null)
				{
					html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
					{
						id
					});
				}
				else
				{
					AreaConfigInfo areaConfigInfo = AreaConfigMgr.FindAreaConfig(singleTop.ZoneID);
					if (areaConfigInfo == null)
					{
						html = StaticFunction.GetTranslation("Views.LoadArea.Fail", new object[]
						{
							singleTop.ZoneID
						});
					}
					else
					{
						List<TopAwardInfo> topGoods = TopMgr.GetTopGoods(singleTop.ID);
						Dictionary<int, List<TopAwardInfo>> dictionary = new Dictionary<int, List<TopAwardInfo>>();
						using (List<TopAwardInfo>.Enumerator enumerator = topGoods.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								TopAwardInfo top = enumerator.Current;
								if (!dictionary.ContainsKey(top.Rank))
								{
									IEnumerable<TopAwardInfo> source = from s in topGoods
																	   where s.Rank == top.Rank
																	   select s;
									dictionary.Add(top.Rank, source.ToList<TopAwardInfo>());
								}
							}
						}
						string getTable = singleTop.GetTable;
						int num = 10;
						int num2 = 0;
						int num3 = 1;
						string text = string.Format("{0} DESC, {1} DESC", singleTop.Condition1, singleTop.Condition2);
						string translation = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Sender");
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("<ol class=\"text-warning\">");
						using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfigInfo))
						{
							string a = getTable;
							if (!(a == "V_Sys_Users_Detail"))
							{
								if (!(a == "V_Consortia"))
								{
									if (!(a == "V_Sys_Users_Pet"))
									{
										goto IL_611;
									}
									text += ", ID ";
									DataTable page = playerBussiness.GetPage(getTable, "IsExit = 1", 1, num, "*", text, " ID ", ref num2);
									IEnumerator enumerator2 = page.Rows.GetEnumerator();
									
										while (enumerator2.MoveNext())
										{
											object obj = enumerator2.Current;
											DataRow reader = (DataRow)obj;
											UsersPetInfo usersPetInfo = playerBussiness.InitDataRow<UsersPetInfo>(reader);
											if (usersPetInfo != null && dictionary.ContainsKey(num3))
											{
												List<ItemInfo> goods = TopMgr.GetGoods(dictionary[num3]);
												string translation2 = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Title", new object[]
												{
													singleTop.Name,
													num3
												});
												if (SendToGames.SendItemsToMail(goods, usersPetInfo.ID, usersPetInfo.NickName, areaConfigInfo, translation2, 83, translation))
												{
													stringBuilder.AppendFormat("<li>{0}</li>", usersPetInfo.NickName);
												}
											}
											int num4 = num3;
											num3 = num4 + 1;
										}
										goto IL_611;
									
								}
								text += ", ConsortiaID ";
								DataTable page2 = playerBussiness.GetPage(getTable, "IsExist = 1", 1, num, "*", text, " ConsortiaID ", ref num2);
								IEnumerator enumerator3 = page2.Rows.GetEnumerator();
								
									while (enumerator3.MoveNext())
									{
										object obj2 = enumerator3.Current;
										DataRow reader2 = (DataRow)obj2;
										ConsortiaInfo consortiaInfo = playerBussiness.InitDataRow<ConsortiaInfo>(reader2);
										if (consortiaInfo != null && dictionary.ContainsKey(num3))
										{
											List<ItemInfo> goods2 = TopMgr.GetGoods(dictionary[num3]);
											string translation3 = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Title", new object[]
											{
												singleTop.Name,
												num3
											});
											using (ConsortiaBussiness consortiaBussiness = new ConsortiaBussiness(areaConfigInfo))
											{
												ConsortiaUserInfo[] consortiaUsersByconsortiaID = consortiaBussiness.GetConsortiaUsersByconsortiaID(consortiaInfo.ConsortiaID);
												foreach (ConsortiaUserInfo consortiaUserInfo in consortiaUsersByconsortiaID)
												{
													if (SendToGames.SendItemsToMail(goods2, consortiaUserInfo.UserID, consortiaUserInfo.UserName, areaConfigInfo, translation3, 83, translation))
													{
														stringBuilder.AppendFormat("<li>{0}</li>", consortiaUserInfo.UserName);
													}
												}
											}
										}
										int num4 = num3;
										num3 = num4 + 1;
									}
									goto IL_611;
								
							}
							text += ", UserID ";
							if (singleTop.Type == 99)
							{
								DataTable page3 = playerBussiness.GetPage(getTable, "IsExist = 1 AND State > 0", 1, num * 100, "*", text, " UserID ", ref num2);
								foreach (object obj3 in page3.Rows)
								{
									DataRow reader3 = (DataRow)obj3;
									PlayerInfo playerInfo = playerBussiness.InitDataRow<PlayerInfo>(reader3);
									if (playerInfo != null)
									{
										List<ItemInfo> goods3 = TopMgr.GetGoods(topGoods);
										string name = singleTop.Name;
										if (SendToGames.SendItemsToMail(goods3, playerInfo.ID, playerInfo.NickName, areaConfigInfo, name, 83, translation))
										{
											int num4 = num3;
											num3 = num4 + 1;
										}
									}
								}
								stringBuilder.AppendFormat(StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Online", new object[]
								{
									num3 - 1
								}), new object[0]);
							}
							else
							{
								DataTable page4 = playerBussiness.GetPage(getTable, "IsExist = 1", 1, num, "*", text, " UserID ", ref num2);
								foreach (object obj4 in page4.Rows)
								{
									DataRow reader4 = (DataRow)obj4;
									PlayerInfo playerInfo2 = playerBussiness.InitDataRow<PlayerInfo>(reader4);
									if (playerInfo2 != null && dictionary.ContainsKey(num3))
									{
										List<ItemInfo> goods4 = TopMgr.GetGoods(dictionary[num3]);
										string translation4 = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Email.Title", new object[]
										{
											singleTop.Name,
											num3
										});
										if (SendToGames.SendItemsToMail(goods4, playerInfo2.ID, playerInfo2.NickName, areaConfigInfo, translation4, 83, translation))
										{
											stringBuilder.AppendFormat("<li>{0}</li>", playerInfo2.NickName);
										}
									}
									int num4 = num3;
									num3 = num4 + 1;
								}
							}
						IL_611:;
						}
						stringBuilder.Append("</ol>");
						title = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Top.Title", new object[]
						{
							singleTop.Name
						});
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Top.OK", new object[]
						{
							singleTop.Name,
							singleTop.ZoneID,
							stringBuilder.ToString()
						});
						flag = stringBuilder.ToString().Contains("li");
					}
				}
			}
			if (flag)
			{
				requestResultModel.ThemedType = ThemeType.Spring;
				requestResultModel.InfoType = InfoType.Success;
				html = base.RenderPartialView("_RequestResultModel", requestResultModel);
			}
			else
			{
				html = StaticFunction.GetTranslation("Controllers.SendAwardToGame.Fail");
			}
			return base.Json(new
			{
				Title = title,
				Html = html,
				Result = flag
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00032EB4 File Offset: 0x000310B4
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult GetItemsFromBag(string type, int? page)
		{
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int pageSize = 5;
			ActionResult result;
			if (!(type == "questitems"))
			{
				if (!(type == "topaward"))
				{
					if (!(type == "dropitems"))
					{
						if (!(type == "shopshow"))
						{
							if (!(type == "active"))
							{
								if (!(type == "boxitem"))
								{
									result = this.PartialView("_ErrorLoadData", StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
									{
										type
									}));
								}
								else
								{
									IEnumerable<ItemBoxInfo> boxItems = singleClient.BoxItems;
									result = this.PartialView("_GetItemsFromBagBoxAward", boxItems.ToPagedList(pageIndex, pageSize, null));
								}
							}
							else if (singleClient.ActiveAwards.Count > 0)
							{
								IEnumerable<ActiveAwardInfo> activeAwards = singleClient.ActiveAwards;
								result = this.PartialView("_GetItemsFromBagActiveAward", activeAwards.ToPagedList(pageIndex, pageSize, null));
							}
							else
							{
								IEnumerable<ActiveConvertItemInfo> activeConvertItems = singleClient.ActiveConvertItems;
								result = this.PartialView("_GetItemsFromBagConvertItem", activeConvertItems.ToPagedList(pageIndex, pageSize, null));
							}
						}
						else
						{
							IEnumerable<ShopItemInfo> shopShowList = singleClient.GetShopShowList();
							result = this.PartialView("_GetItemsFromBagShopGoodsShow", shopShowList.ToPagedList(pageIndex, pageSize, null));
						}
					}
					else
					{
						IEnumerable<DropItem> dropItems = singleClient.DropItems;
						result = this.PartialView("_GetItemsFromBagDropItem", dropItems.ToPagedList(pageIndex, pageSize, null));
					}
				}
				else
				{
					IEnumerable<TopAwardInfo> topAwards = singleClient.TopAwards;
					result = this.PartialView("_GetItemsFromBagTopAward", topAwards.ToPagedList(pageIndex, pageSize, null));
				}
			}
			else
			{
				IEnumerable<QuestAwardInfo> questAwards = singleClient.QuestAwards;
				result = this.PartialView("_GetItemsFromBagQuestAward", questAwards.ToPagedList(pageIndex, pageSize, null));
			}
			return result;
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x000330B0 File Offset: 0x000312B0
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult EditItemInBag(int id, string type)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Dialog;
			requestResultModel.InfoType = InfoType.Danger;
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			uint num = ComputeStringHash(type);
			if (num <= 2522082875U)
			{
				if (num != 1024282199U)
				{
					if (num != 2518237708U)
					{
						if (num == 2522082875U)
						{
							if (type == "usergood")
							{
								requestResultModel.NotiteType = NotifyType.PageInline;
								ItemInfo item = singleClient.GetItem(id);
								if (item != null)
								{
									return this.PartialView("_EditInBagUserGood", item);
								}
							}
						}
					}
					else if (type == "activeaward")
					{
						ActiveAwardInfo activeAward = singleClient.GetActiveAward(id);
						if (activeAward != null)
						{
							return this.PartialView("_EditInBagActiveAward", activeAward);
						}
					}
				}
				else if (type == "questitems")
				{
					QuestAwardInfo questAward = singleClient.GetQuestAward(id);
					if (questAward != null)
					{
						return this.PartialView("_EditInBagQuestAward", questAward);
					}
				}
			}
			else if (num <= 2822728816U)
			{
				if (num != 2703243049U)
				{
					if (num == 2822728816U)
					{
						if (type == "dropitems")
						{
							DropItem dropItem = singleClient.GetDropItem(id);
							if (dropItem != null)
							{
								return this.PartialView("_EditInBagDropItem", dropItem);
							}
						}
					}
				}
				else if (type == "boxitem")
				{
					ItemBoxInfo itemBox = singleClient.GetItemBox(id);
					if (itemBox != null)
					{
						return this.PartialView("_EditInBagItemBox", itemBox);
					}
				}
			}
			else if (num != 3236180042U)
			{
				if (num == 4083440645U)
				{
					if (type == "topaward")
					{
						TopAwardInfo topAward = singleClient.GetTopAward(id);
						if (topAward != null)
						{
							return this.PartialView("_EditInBagTopAward", topAward);
						}
					}
				}
			}
			else if (type == "activeconvert")
			{
				ActiveConvertItemInfo activeConvertItem = singleClient.GetActiveConvertItem(id);
				if (activeConvertItem != null)
				{
					return this.PartialView("_EditInBagActiveConvertItem", activeConvertItem);
				}
			}
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Session.TimeOut.Msg1");
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000332E4 File Offset: 0x000314E4
		[HttpPost]
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult UpdateItemInBag(int id, string type, FormCollection collection)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				id
			});
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.NotiteType = NotifyType.Growl;
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			uint num = ComputeStringHash(type);
			if (num <= 2522082875U)
			{
				if (num != 1024282199U)
				{
					if (num != 2518237708U)
					{
						if (num == 2522082875U)
						{
							if (type == "usergood")
							{
								ItemInfo item = singleClient.GetItem(id);
								if (item != null)
								{
									requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
									{
										item.TemplateID,
										item.Template.Name
									});
									singleClient.DeserializeItem(item, collection);
									requestResultModel.InfoType = InfoType.Success;
								}
							}
						}
					}
					else if (type == "activeaward")
					{
						ActiveAwardInfo activeAward = singleClient.GetActiveAward(id);
						if (activeAward != null)
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
							{
								activeAward.ItemID,
								StaticFunction.ItemName(activeAward.ItemID)
							});
							singleClient.DeserializeActiveAward(activeAward, collection);
							requestResultModel.InfoType = InfoType.Success;
						}
					}
				}
				else if (type == "questitems")
				{
					QuestAwardInfo questAward = singleClient.GetQuestAward(id);
					if (questAward != null)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							questAward.RewardItemID,
							StaticFunction.ItemName(questAward.RewardItemID)
						});
						singleClient.DeserializeQuestAward(questAward, collection);
						requestResultModel.InfoType = InfoType.Success;
					}
				}
			}
			else if (num <= 2822728816U)
			{
				if (num != 2703243049U)
				{
					if (num == 2822728816U)
					{
						if (type == "dropitems")
						{
							DropItem dropItem = singleClient.GetDropItem(id);
							if (dropItem != null)
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
								{
									dropItem.ItemId,
									StaticFunction.ItemName(dropItem.ItemId)
								});
								singleClient.DeserializeDropItems(dropItem, collection);
								requestResultModel.InfoType = InfoType.Success;
							}
						}
					}
				}
				else if (type == "boxitem")
				{
					ItemBoxInfo itemBox = singleClient.GetItemBox(id);
					if (itemBox != null)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
						{
							itemBox.TemplateId,
							StaticFunction.ItemName(itemBox.TemplateId)
						});
						singleClient.DeserializeItemBox(itemBox, collection);
						requestResultModel.InfoType = InfoType.Success;
					}
				}
			}
			else if (num != 3236180042U)
			{
				if (num == 4083440645U)
				{
					if (type == "topaward")
					{
						TopAwardInfo topAward = singleClient.GetTopAward(id);
						if (topAward != null)
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
							{
								topAward.TemplateID,
								topAward.Name
							});
							singleClient.DeserializeTopAward(topAward, collection);
							requestResultModel.InfoType = InfoType.Success;
						}
					}
				}
			}
			else if (type == "activeconvert")
			{
				ActiveConvertItemInfo activeConvertItem = singleClient.GetActiveConvertItem(id);
				if (activeConvertItem != null)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Update.OK", new object[]
					{
						activeConvertItem.TemplateID,
						StaticFunction.ItemName(activeConvertItem.TemplateID)
					});
					singleClient.DeserializeActiveConvertItem(activeConvertItem, collection);
					requestResultModel.InfoType = InfoType.Success;
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00033694 File Offset: 0x00031894
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult DeleteItemInBag(int id, string type)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Session.TimeOut.Msg1");
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			uint num = ComputeStringHash(type);
			if (num <= 2518237708U)
			{
				if (num != 1024282199U)
				{
					if (num != 2476632624U)
					{
						if (num == 2518237708U)
						{
							if (type == "activeaward")
							{
								ActiveAwardInfo activeAward = singleClient.GetActiveAward(id);
								if (activeAward != null)
								{
									requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
									{
										activeAward.ItemID,
										StaticFunction.ItemName(activeAward.ItemID)
									});
									requestResultModel.InfoType = InfoType.Success;
									singleClient.RemoveActiveAward(activeAward.ItemID);
								}
							}
						}
					}
					else if (type == "shopshow")
					{
						ShopGoodsShowListInfo shopGoodsShowList = singleClient.GetShopGoodsShowList(id);
						if (shopGoodsShowList != null)
						{
							ShopItemInfo shopItemInfo = ShopItemMgr.FindShopItem(shopGoodsShowList.ShopId);
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
							{
								shopGoodsShowList.ShopId,
								(shopItemInfo == null) ? StaticFunction.GetTranslation("LoadData.Null") : shopItemInfo.Name
							});
							requestResultModel.InfoType = InfoType.Success;
							singleClient.RemoveShopGoodsShowList(shopGoodsShowList.ShopId);
						}
					}
				}
				else if (type == "questitems")
				{
					QuestAwardInfo questAward = singleClient.GetQuestAward(id);
					if (questAward != null)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
						{
							questAward.RewardItemID,
							StaticFunction.ItemName(questAward.RewardItemID)
						});
						requestResultModel.InfoType = InfoType.Success;
						singleClient.RemoveQuestAward(questAward.RewardItemID);
					}
				}
			}
			else if (num <= 2822728816U)
			{
				if (num != 2703243049U)
				{
					if (num == 2822728816U)
					{
						if (type == "dropitems")
						{
							DropItem dropItem = singleClient.GetDropItem(id);
							if (dropItem != null)
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
								{
									dropItem.ItemId,
									StaticFunction.ItemName(dropItem.ItemId)
								});
								requestResultModel.InfoType = InfoType.Success;
								singleClient.RemoveDropItem(dropItem.Id);
							}
						}
					}
				}
				else if (type == "boxitem")
				{
					ItemBoxInfo itemBox = singleClient.GetItemBox(id);
					if (itemBox != null)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
						{
							itemBox.TemplateId,
							StaticFunction.ItemName(itemBox.TemplateId)
						});
						requestResultModel.InfoType = InfoType.Success;
						singleClient.RemoveItemBox(itemBox.TemplateId);
					}
				}
			}
			else if (num != 3236180042U)
			{
				if (num == 4083440645U)
				{
					if (type == "topaward")
					{
						TopAwardInfo topAward = singleClient.GetTopAward(id);
						if (topAward != null)
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
							{
								topAward.TemplateID,
								topAward.Name
							});
							requestResultModel.InfoType = InfoType.Success;
							singleClient.RemoveTopAward(topAward.TemplateID);
						}
					}
				}
			}
			else if (type == "activeconvert")
			{
				ActiveConvertItemInfo activeConvertItem = singleClient.GetActiveConvertItem(id);
				if (activeConvertItem != null)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.DeleteConfirm.OK", new object[]
					{
						activeConvertItem.TemplateID,
						StaticFunction.ItemName(activeConvertItem.TemplateID)
					});
					requestResultModel.InfoType = InfoType.Success;
					singleClient.RemoveActiveConvertItem(activeConvertItem.TemplateID);
				}
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00033A6C File Offset: 0x00031C6C
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult AddItemsToBag(string type, int tid, string ids)
		{
			string[] array = ids.Split(new char[]
			{
				','
			});
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.ThemedType = ThemeType.Fire;
			requestResultModel.InfoType = InfoType.Danger;
			ActionResult result;
			if (!(type == "topaward"))
			{
				if (!(type == "dropitems"))
				{
					if (!(type == "shopshow"))
					{
						if (!(type == "active"))
						{
							if (type == "boxitem")
							{
								List<ItemBoxInfo> list = new List<ItemBoxInfo>();
								foreach (string s in array)
								{
									try
									{
										ItemTemplateInfo itemTemplateInfo = ItemTemplateMgr.FindItemTemplate(int.Parse(s));
										if (itemTemplateInfo != null)
										{
											ItemBoxInfo itemBoxInfo = new ItemBoxInfo
											{
												ID = tid,
												TemplateId = itemTemplateInfo.TemplateID,
												IsSelect = false,
												IsBind = !itemTemplateInfo.CanEquip,
												ItemValid = (itemTemplateInfo.CanEquip ? 7 : 0),
												ItemCount = 1,
												StrengthenLevel = 0,
												AttackCompose = 0,
												DefendCompose = 0,
												AgilityCompose = 0,
												LuckCompose = 0,
												Random = 100000,
												IsTips = 0,
												IsLogs = false
											};
											if (singleClient.GetItemBox(itemBoxInfo.TemplateId) != null)
											{
												itemBoxInfo.IsExits = true;
											}
											list.Add(itemBoxInfo);
										}
									}
									catch
									{
									}
								}
								if (list.Count > 0)
								{
									singleClient.AddItemBoxs(list);
								}
								return this.PartialView("_EditOptionBoxItems", list);
							}
							if (type == "questitems")
							{
								List<QuestAwardInfo> list2 = new List<QuestAwardInfo>();
								foreach (string s2 in array)
								{
									try
									{
										ItemTemplateInfo itemTemplateInfo2 = ItemTemplateMgr.FindItemTemplate(int.Parse(s2));
										if (itemTemplateInfo2 != null)
										{
											QuestAwardInfo questAwardInfo = new QuestAwardInfo
											{
												QuestID = tid,
												RewardItemID = itemTemplateInfo2.TemplateID,
												RewardItemValid = (itemTemplateInfo2.CanEquip ? 7 : 0),
												RewardItemCount1 = 1,
												RewardItemCount2 = 1,
												RewardItemCount3 = 1,
												RewardItemCount4 = 1,
												RewardItemCount5 = 1,
												StrengthenLevel = 0,
												AttackCompose = 0,
												DefendCompose = 0,
												AgilityCompose = 0,
												LuckCompose = 0,
												MagicAttack = 0,
												MagicDefence = 0,
												IsCount = false,
												IsSelect = false,
												IsBind = !itemTemplateInfo2.CanEquip,
												Type = AppSettings.GetItemsType(itemTemplateInfo2.CategoryID)
											};
											if (singleClient.GetQuestAward(questAwardInfo.RewardItemID) != null)
											{
												questAwardInfo.IsExits = true;
											}
											list2.Add(questAwardInfo);
										}
									}
									catch
									{
									}
								}
								if (list2.Count > 0)
								{
									singleClient.AddQuestAwards(list2);
								}
								return this.PartialView("_EditOptionQuestAwards", list2);
							}
						}
						else
						{
							ActiveInfo singleActive = ActiveMgr.GetSingleActive(tid);
							if (singleActive != null)
							{
								if (singleActive.HasKey == 2)
								{
									List<ActiveConvertItemInfo> list3 = new List<ActiveConvertItemInfo>();
									foreach (string s3 in array)
									{
										try
										{
											ItemTemplateInfo itemTemplateInfo3 = ItemTemplateMgr.FindItemTemplate(int.Parse(s3));
											if (itemTemplateInfo3 != null)
											{
												ActiveConvertItemInfo activeConvertItemInfo = new ActiveConvertItemInfo();
												activeConvertItemInfo.ID = singleClient.NextId();
												activeConvertItemInfo.ActiveID = singleActive.ActiveID;
												activeConvertItemInfo.TemplateID = itemTemplateInfo3.TemplateID;
												activeConvertItemInfo.ValidDate = (itemTemplateInfo3.CanEquip ? 7 : 0);
												activeConvertItemInfo.LimitValue = -1;
												activeConvertItemInfo.ItemCount = 1;
												activeConvertItemInfo.ItemType = 0;
												activeConvertItemInfo.IsBind = !itemTemplateInfo3.CanEquip;
												if (singleClient.GetActiveConvertItem(activeConvertItemInfo.TemplateID) != null)
												{
													activeConvertItemInfo.IsExits = true;
												}
												list3.Add(activeConvertItemInfo);
											}
										}
										catch
										{
										}
									}
									if (list3.Count > 0)
									{
										singleClient.AddActiveConvertItems(list3);
									}
									return this.PartialView("_EditOptionActiveConvertItems", list3);
								}
								List<ActiveAwardInfo> list4 = new List<ActiveAwardInfo>();
								foreach (string s4 in array)
								{
									try
									{
										ItemTemplateInfo itemTemplateInfo4 = ItemTemplateMgr.FindItemTemplate(int.Parse(s4));
										if (itemTemplateInfo4 != null)
										{
											ActiveAwardInfo activeAwardInfo = new ActiveAwardInfo();
											activeAwardInfo.ID = singleClient.NextId();
											activeAwardInfo.ActiveID = singleActive.ActiveID;
											int templateID = itemTemplateInfo4.TemplateID;
											if (templateID != -200)
											{
												if (templateID != -100)
												{
													activeAwardInfo.Count = 1;
												}
												else
												{
													activeAwardInfo.Gold = 10000;
												}
											}
											else
											{
												activeAwardInfo.Money = 1000;
											}
											activeAwardInfo.ItemID = itemTemplateInfo4.TemplateID;
											activeAwardInfo.ValidDate = (itemTemplateInfo4.CanEquip ? 7 : 0);
											activeAwardInfo.Sex = itemTemplateInfo4.NeedSex;
											if (singleClient.GetActiveAward(itemTemplateInfo4.TemplateID) != null || ActiveMgr.GetActiveAward(singleActive.ActiveID, itemTemplateInfo4.TemplateID) != null)
											{
												activeAwardInfo.IsExits = true;
											}
											list4.Add(activeAwardInfo);
										}
									}
									catch
									{
									}
								}
								if (list4.Count > 0)
								{
									singleClient.AddActiveAwards(list4);
								}
								return this.PartialView("_EditOptionActiveAwards", list4);
							}
						}
						requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
						{
							type
						});
						result = this.PartialView("_RequestResultModel", requestResultModel);
					}
					else
					{
						List<ShopGoodsShowListInfo> list5 = new List<ShopGoodsShowListInfo>();
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(StaticFunction.GetTranslation("Controllers.ShopGame.NoticeBegin"));
						foreach (string s5 in array)
						{
							try
							{
								ShopItemInfo shopItemInfo = ShopItemMgr.FindShopItem(int.Parse(s5));
								if (shopItemInfo != null)
								{
									ShopGoodsShowListInfo shopGoodsShowListInfo = new ShopGoodsShowListInfo();
									shopGoodsShowListInfo.ShopId = shopItemInfo.ID;
									shopGoodsShowListInfo.Type = tid;
									if (singleClient.GetShopGoodsShowList(shopItemInfo.ID) != null || ShopGoodsShowListMgr.GetShopGoodsShow(tid, shopItemInfo.ID) != null)
									{
										shopGoodsShowListInfo.IsExits = true;
										stringBuilder.Append(StaticFunction.GetTranslation("Controllers.ShopGame.Fail", new object[]
										{
											shopItemInfo.Name
										}));
									}
									else
									{
										stringBuilder.Append(StaticFunction.GetTranslation("Controllers.ShopGame.Ok", new object[]
										{
											shopItemInfo.Name
										}));
									}
									list5.Add(shopGoodsShowListInfo);
								}
							}
							catch
							{
							}
						}
						if (list5.Count > 0)
						{
							singleClient.AddShopGoodsShowLists(list5);
						}
						stringBuilder.Append("</ul>");
						stringBuilder.Append(StaticFunction.GetTranslation("Controllers.ShopGame.NoticeEnd"));
						requestResultModel.ThemedType = ThemeType.Spring;
						requestResultModel.InfoType = InfoType.Success;
						requestResultModel.Message = stringBuilder.ToString();
						requestResultModel.JSCallBack = "LoadStoreBag();";
						result = this.PartialView("_RequestResultModel", requestResultModel);
					}
				}
				else
				{
					List<DropItem> list6 = new List<DropItem>();
					foreach (string s6 in array)
					{
						try
						{
							ItemTemplateInfo itemTemplateInfo5 = ItemTemplateMgr.FindItemTemplate(int.Parse(s6));
							if (itemTemplateInfo5 != null)
							{
								list6.Add(new DropItem
								{
									Id = singleClient.NextId(),
									DropId = tid,
									ItemId = itemTemplateInfo5.TemplateID,
									ValueDate = (itemTemplateInfo5.CanEquip ? 7 : 0),
									BeginData = 1,
									EndData = 1,
									IsBind = !itemTemplateInfo5.CanEquip,
									Random = 68250
								});
							}
						}
						catch
						{
						}
					}
					if (list6.Count > 0)
					{
						singleClient.AddDropItems(list6);
					}
					result = this.PartialView("_EditOptionDropItems", list6);
				}
			}
			else
			{
				List<TopAwardInfo> list7 = new List<TopAwardInfo>();
				foreach (string s7 in array)
				{
					try
					{
						ItemTemplateInfo itemTemplateInfo6 = ItemTemplateMgr.FindItemTemplate(int.Parse(s7));
						if (itemTemplateInfo6 != null)
						{
							TopAwardInfo topAwardInfo = new TopAwardInfo();
							topAwardInfo.TopID = tid;
							topAwardInfo.TemplateID = itemTemplateInfo6.TemplateID;
							topAwardInfo.Name = itemTemplateInfo6.Name;
							topAwardInfo.ValidDate = (itemTemplateInfo6.CanEquip ? 7 : 0);
							topAwardInfo.Count = 1;
							topAwardInfo.IsBinds = !itemTemplateInfo6.CanEquip;
							topAwardInfo.Type = AppSettings.GetItemsType(itemTemplateInfo6.CategoryID);
							if (singleClient.GetTopAward(itemTemplateInfo6.TemplateID) != null)
							{
								topAwardInfo.IsExits = true;
							}
							list7.Add(topAwardInfo);
						}
					}
					catch
					{
					}
				}
				if (list7.Count > 0)
				{
					singleClient.AddTopAwards(list7);
				}
				result = this.PartialView("_EditOptionTopAward", list7);
			}
			return result;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00034410 File Offset: 0x00032610
		[RolesAjaxAuthorize(Roles = "Develop, Admin")]
		public ActionResult AddItemsTo(string type, string msg)
		{
			RequestResultModel requestResultModel = new RequestResultModel();
			requestResultModel.NotiteType = NotifyType.Growl;
			requestResultModel.InfoType = InfoType.Danger;
			requestResultModel.Message = StaticFunction.GetTranslation("Views.LoadTable.Fail", new object[]
			{
				type
			});
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			if (!(type == "questitems"))
			{
				if (!(type == "topaward"))
				{
					if (!(type == "dropitems"))
					{
						if (!(type == "shopshow"))
						{
							if (!(type == "active"))
							{
								if (type == "boxitem")
								{
									if (singleClient.ActiveAwards.Count == 0 && singleClient.BoxItems.Count == 0)
									{
										requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
									}
									else
									{
										requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
										{
											msg
										});
										requestResultModel.InfoType = InfoType.Success;
										singleClient.SaveItemBox();
										ItemBoxMgr.ReLoad();
									}
								}
							}
							else if (singleClient.ActiveAwards.Count == 0 && singleClient.ActiveConvertItems.Count == 0)
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
							}
							else
							{
								requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
								{
									msg
								});
								requestResultModel.InfoType = InfoType.Success;
								singleClient.SaveActiveAward();
								singleClient.SaveActiveConvertItem();
								ActiveMgr.Init();
							}
						}
						else if (singleClient.ShopGoodsShowLists.Count == 0)
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
						}
						else
						{
							requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
							{
								msg
							});
							requestResultModel.InfoType = InfoType.Success;
							singleClient.SaveShopGoodsShowList();
							ShopGoodsShowListMgr.Init();
						}
					}
					else if (singleClient.DropItems.Count == 0)
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
					}
					else
					{
						requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
						{
							msg
						});
						requestResultModel.InfoType = InfoType.Success;
						singleClient.SaveDropItem();
					}
				}
				else if (singleClient.TopAwards.Count == 0)
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
				}
				else
				{
					requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
					{
						msg
					});
					requestResultModel.InfoType = InfoType.Success;
					singleClient.SaveTopAward();
				}
			}
			else if (singleClient.QuestAwards.Count == 0)
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.Empty");
			}
			else
			{
				requestResultModel.Message = StaticFunction.GetTranslation("Controllers.Save.OK", new object[]
				{
					msg
				});
				requestResultModel.InfoType = InfoType.Success;
				singleClient.SaveQuestAward();
				QuestMgr.ReLoad();
			}
			return this.PartialView("_RequestResultModel", requestResultModel);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000346E4 File Offset: 0x000328E4
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult AddItemsModel(string type)
		{
			ClientModel singleClient = ClientMgr.GetSingleClient(base.User.Identity.GetUserId());
			singleClient.Clear();
			return base.View();
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00034718 File Offset: 0x00032918
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ListItemsModel(string type, int? cid, string key, int? page)
		{
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int category = (cid != null) ? cid.Value : 0;
			int pageSize = 7;
			base.ViewData["type"] = type;
			base.ViewData["key"] = key;
			base.ViewData["cid"] = category;
			ActionResult result;
			if (!(type == "shopshow") && !(type == "shopcheap"))
			{
				IEnumerable<ItemTemplateInfo> source = ItemTemplateMgr.GetAllItemTemplate();
				if (category > 0)
				{
					source = from p in source
							 where p.CategoryID == category
							 select p;
				}
				else if (!string.IsNullOrWhiteSpace(key))
				{
					key = key.ToLower();
					source = from p in source
							 where p.Name.ToLower().IndexOf(key) >= 0 || p.TemplateID.ToString().IndexOf(key) >= 0
							 select p;
				}
				result = this.PartialView("_AddItemListModel", source.ToPagedList(pageIndex, pageSize, null));
			}
			else
			{
				IEnumerable<ShopItemInfo> source2 = ShopItemMgr.GetAllShopItem();
				if (category > 0)
				{
					source2 = from p in source2
							  where p.CategoryID == category
							  select p;
				}
				else if (!string.IsNullOrWhiteSpace(key))
				{
					key = key.ToLower();
					source2 = from p in source2
							  where p.Name.ToLower().IndexOf(key) >= 0 || p.TemplateID.ToString().IndexOf(key) >= 0
							  select p;
				}
				result = this.PartialView("_AddShopListModel", source2.ToPagedList(pageIndex, pageSize, null));
			}
			return result;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000348CC File Offset: 0x00032ACC
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult SearchItems(string key)
		{
			IEnumerable<ItemTemplateInfo> source = ItemTemplateMgr.GetAllItemTemplate();
			int num = source.Count<ItemTemplateInfo>();
			if (!string.IsNullOrWhiteSpace(key))
			{
				key = key.ToLower();
				source = from p in source
						 where p.Name.ToLower().IndexOf(key) >= 0 || p.TemplateID.ToString().IndexOf(key) >= 0
						 select p;
			}
			else
			{
				source = (from p in source
						  select p).Take(100);
			}
			return base.Json(new
			{
				total_count = num,
				result = (num > 0),
				items = source.ToArray<ItemTemplateInfo>()
			}, JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0000489A File Offset: 0x00002A9A
		public GamesController()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
