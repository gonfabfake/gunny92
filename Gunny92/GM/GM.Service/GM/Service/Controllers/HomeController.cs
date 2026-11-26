using System;
using System.Runtime.CompilerServices;
using System.Web.Mvc;
using GM.Service.Models;
using Helpers;
using Microsoft.CSharp.RuntimeBinder;
using Tank.Data;

namespace GM.Service.Controllers
{
	// Token: 0x020000D0 RID: 208
	public class HomeController : BaseController
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0002AFB0 File Offset: 0x000291B0
		public ActionResult Index()
		{
			return base.View();
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Notification()
		{
			return base.View();
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x000350EC File Offset: 0x000332EC
		public ActionResult About()
		{
			//if (HomeController.<> o__2.<> p__0 == null)
			//{
			//	HomeController.<> o__2.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "Message", typeof(HomeController), new CSharpArgumentInfo[]
			//	{
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			//	}));
			//}
			//HomeController.<> o__2.<> p__0.Target(HomeController.<> o__2.<> p__0, base.ViewBag, "Your application description page.");
			return base.View();
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00035164 File Offset: 0x00033364
		public ActionResult Contact()
		{
			//if (HomeController.<> o__3.<> p__0 == null)
			//{
			//	HomeController.<> o__3.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "Message", typeof(HomeController), new CSharpArgumentInfo[]
			//	{
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			//	}));
			//}
			//HomeController.<> o__3.<> p__0.Target(HomeController.<> o__3.<> p__0, base.ViewBag, "Your contact page.");
			return base.View();
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000351DC File Offset: 0x000333DC
		public ActionResult Avatar()
		{
			AvatarViewModel model = new AvatarViewModel();
			return this.PartialView("Avatar", model);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00035200 File Offset: 0x00033400
		[RolesModelAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ReloadData(string type)
		{
			if (!(type == "AreaCongfig"))
			{
				if (!(type == "Languages"))
				{
					if (!(type == "TableData"))
					{
						if (!(type == "WebData"))
						{
							if (type == "GameData")
							{
								ItemTemplateMgr.Init();
								MissionMgr.Init();
								DropCondictionMgr.Init();
								RuneTemplateMgr.Init();
								ShopItemMgr.Init();
								ShopGoodsShowListMgr.Init();
								ActiveMgr.Init();
								DailyLeagueMgr.Init();
								ItemBoxMgr.Init();
								MapMgr.Init();
								NpcMgr.Init();
								PveMgr.Init();
								BallMgr.Init();
								BallConfigMgr.Init();
								BattleBonusMgr.Init();
								QuestMgr.Init();
							}
						}
						else
						{
							TopMgr.Init();
							CategoryMgr.Init();
							UrlTankMgr.Init();
							LanguagesMgr.Init();
						}
					}
					else
					{
						TablesMgr.Init();
					}
				}
				else
				{
					LanguageMgr.Setup("");
				}
			}
			else
			{
				AreaConfigMgr.Init();
			}
			string translation = StaticFunction.GetTranslation("ReloadData.Success", new object[]
			{
				type
			});
			return this.PartialView("_ReloadData", translation);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult SearchResults()
		{
			return base.View();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0000489A File Offset: 0x00002A9A
		public HomeController()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
