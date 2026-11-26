// AllEventsController — pagina unica de eventos do GM (GmActivity + Active + ServerProperty).
//
// Padroes seguidos de GamesController (Events/EventList/CreateActive/EditActive/
// DeleteActive, RolesAuthorize/RolesAjaxAuthorize/RolesJsonAuthorize, PartialView
// "_ActiveList", RenderPartialView + Json { Html, Result }) e de ServiceController
// (GameService.Reload(cmd) via SendReloadToService).
//
// DEPENDENCIAS ASSUMIDAS EM ProduceBussiness (adicionadas em paralelo; o controller
// programa contra estas assinaturas — se ainda nao existirem, o build falha ate la):
//   GmActivityInfo[] GetAllGmActivity()
//   GmActivityInfo   GetSingleGmActivity(string activityId)
//   bool             UpdateGmActivity(GmActivityInfo item)
//   bool             UpdateGmActivityDates(string activityId, DateTime begin, DateTime end, int status)
//   bool             UpsertServerProperty(string name, string value)
//   + (ja existentes) ActiveInfo GetSingleActive(int id), bool UpdateActive(ActiveInfo),
//     ServerProperty[] GetAllServerProperty()
//
// ACTIONs:
//   Index()                        -> View() (Views/AllEvents/Index.cshtml)
//   ListGm(cid?, page?, key?)      -> PartialView "_GmList" (Model = IPagedList<GmActivityInfo>)
//   ListGmJson(cid?, page?, key?)  -> Json { Html, Result } (padrao Games EventList)
//   ListActive(cid?, page?, key?)  -> PartialView "_ActiveList" (Model = IPagedList<ActiveInfo>)
//   ListActiveJson(cid?, page?, key?)-> Json { Html, Result }
//   ListProperties(page?, key?)    -> PartialView "_Properties" (Model = IPagedList<ServerProperty>)
//   Populate()                     -> PartialView "_Properties" (alias inicial; sem filtro de pagina)
//   ToggleGm(activityId, ativo, inicio?, fim?) [POST] -> Json { success, message }
//   ToggleActive(activeId, ativo)  [POST] -> Json { success, message }
//   ToggleProperty(name, value)    [POST] -> Json { success, message }
//   Regenerate()                   [POST] -> Json { success, message }
//
// Filtros cid (Games EventList): 1 = ativo, 2 = expirado, 0/outro = todos.
//   GmActivity "ativo": beginShowTime <= DateTime.Now <= endShowTime (ver IsAvalibleShow);
//   Active "ativo": EndDate >= DateTime.Now (filtrado sobre ActiveMgr.GetAllActive()).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MvcPaging;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Controllers
{
	[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
	public class AllEventsController : BaseController
	{
		private const int GmPageSize = 10;
		private const int ActivePageSize = 6; // mesmo tamanho de GamesController.EventList
		private const int PropertiesPageSize = 10;

		// Prefixos de ServerProperty considerados "de evento" (complementar conforme o
		// Server_Config real do servidor — os nomes exatos sao extensiveis aqui).
		private static readonly string[] EventPropertyPrefixes = new string[]
		{
			"SanXiao", "Christmas", "HappyRecharge", "DailyAward", "DailyLogin",
			"Recharge", "NewPlayer", "Event", "Active", "Jump", "OpenLimit"
		};

		// Nomes exatos de ServerProperty de evento (complementar conforme o banco).
		private static readonly string[] EventPropertyNames = new string[]
		{
			"DailyAwardState", "DailyAwardOpen", "SanXiaoOpen", "ChristmasOpen",
			"HappyRechargeOpen", "HappyRechargeState", "RechargeOpen", "EventOpen",
			"OpenNewPlayer", "NewPlayerState", "DailyAwardTime", "DailyAwardBegin",
			"DailyAwardEnd", "SanXiaoBegin", "SanXiaoEnd", "ChristmasBegin",
			"ChristmasEnd", "HappyRechargeBegin", "HappyRechargeEnd"
		};

		// Substrings de ServerProperty de evento (complementar conforme o banco).
		private static readonly string[] EventPropertyContains = new string[]
		{
			"SanXiao", "Christmas", "HappyRecharge", "DailyAward", "DailyLogin",
			"RechargeState", "RechargeOpen"
		};

		/// <summary>Atividade GM visivel/agendada agora (janela de exibicao).</summary>
		public static bool IsAvalibleShow(GmActivityInfo activity)
		{
			if (activity == null)
			{
				return false;
			}
			DateTime now = DateTime.Now;
			return activity.beginShowTime <= now && now <= activity.endShowTime;
		}

		// Token: Index
		[RolesAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Index()
		{
			return base.View();
		}

		// ---------------------------------------------------------------- GmActivity

		// Token: ListGm (PartialView — as views em Views\AllEvents\_GmList.cshtml listam o Model)
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ListGm(int? cid, int? page, string key)
		{
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int category = (cid != null) ? cid.Value : 0;

			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				IEnumerable<GmActivityInfo> source = produceBussiness.GetAllGmActivity();
				if (category == 1)
				{
					source = from p in source
							 where IsAvalibleShow(p)
							 select p;
				}
				else if (category == 2)
				{
					source = from p in source
							 where !IsAvalibleShow(p)
							 select p;
				}
				else if (!string.IsNullOrWhiteSpace(key))
				{
					string lowerKey = key.ToLower();
					source = from p in source
							 where (!string.IsNullOrEmpty(p.activityId) && p.activityId.ToLower().IndexOf(lowerKey) != -1)
									|| (!string.IsNullOrEmpty(p.activityName) && p.activityName.ToLower().IndexOf(lowerKey) != -1)
							 select p;
				}
				List<GmActivityInfo> list = source
					.OrderBy(p => p.activityId)
					.ToList<GmActivityInfo>();
				return this.PartialView("_GmList", list.ToPagedList(pageIndex, GmPageSize, null));
			}
		}

		// Token: ListGmJson (mesmo padrao Json { Html, Result } de GamesController.EventList)
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ListGmJson(int? cid, int? page, string key)
		{
			string html = string.Empty;
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				base.ViewData["key"] = key;
				base.ViewData["cid"] = cid;
				int pageIndex = (page != null) ? (page.Value - 1) : 0;
				int category = (cid != null) ? cid.Value : 0;

				IEnumerable<GmActivityInfo> source = produceBussiness.GetAllGmActivity();
				if (category == 1)
				{
					source = from p in source
							 where IsAvalibleShow(p)
							 select p;
				}
				else if (category == 2)
				{
					source = from p in source
							 where !IsAvalibleShow(p)
							 select p;
				}
				else if (!string.IsNullOrWhiteSpace(key))
				{
					string lowerKey = key.ToLower();
					source = from p in source
							 where (!string.IsNullOrEmpty(p.activityId) && p.activityId.ToLower().IndexOf(lowerKey) != -1)
									|| (!string.IsNullOrEmpty(p.activityName) && p.activityName.ToLower().IndexOf(lowerKey) != -1)
							 select p;
				}
				List<GmActivityInfo> list = source
					.OrderBy(p => p.activityId)
					.ToList<GmActivityInfo>();
				html = base.RenderPartialView("_GmList", list.ToPagedList(pageIndex, GmPageSize, null));
			}
			return base.Json(new
			{
				Html = html,
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// ---------------------------------------------------------------- Active

		// Token: ListActive (PartialView — reaproveita ActiveMgr.GetAllActive() e o filtro
		// por EndDate de GamesController.EventList; view "_ActiveList" espera IPagedList<ActiveInfo>)
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ListActive(int? cid, int? page, string key)
		{
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int category = (cid != null) ? cid.Value : 0;

			IEnumerable<ActiveInfo> source = ActiveMgr.GetAllActive();
			if (category == 1)
			{
				source = from p in source
						 where p.EndDate >= DateTime.Now
						 select p;
			}
			else if (category == 2)
			{
				source = from p in source
						 where p.EndDate < DateTime.Now
						 select p;
			}
			else if (!string.IsNullOrWhiteSpace(key))
			{
				string lowerKey = key.ToLower();
				source = from p in source
						 where p.ActiveID.ToString().IndexOf(lowerKey) != -1
								|| (!string.IsNullOrEmpty(p.Title) && p.Title.ToLower().IndexOf(lowerKey) != -1)
						 select p;
			}
			List<ActiveInfo> list = source
				.OrderBy(p => p.ActiveID)
				.ToList<ActiveInfo>();
			return this.PartialView("_ActiveList", list.ToPagedList(pageIndex, ActivePageSize, null));
		}

		// Token: ListActiveJson (mesmo padrao Json { Html, Result } de GamesController.EventList)
		[CompressFilter]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ListActiveJson(int? cid, int? page, string key)
		{
			string html = string.Empty;
			base.ViewData["key"] = key;
			base.ViewData["cid"] = cid;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			int category = (cid != null) ? cid.Value : 0;

			IEnumerable<ActiveInfo> source = ActiveMgr.GetAllActive();
			if (category == 1)
			{
				source = from p in source
						 where p.EndDate >= DateTime.Now
						 select p;
			}
			else if (category == 2)
			{
				source = from p in source
						 where p.EndDate < DateTime.Now
						 select p;
			}
			else if (!string.IsNullOrWhiteSpace(key))
			{
				string lowerKey = key.ToLower();
				source = from p in source
						 where p.ActiveID.ToString().IndexOf(lowerKey) != -1
								|| (!string.IsNullOrEmpty(p.Title) && p.Title.ToLower().IndexOf(lowerKey) != -1)
						 select p;
			}
			List<ActiveInfo> list = source
				.OrderBy(p => p.ActiveID)
				.ToList<ActiveInfo>();
			html = base.RenderPartialView("_ActiveList", list.ToPagedList(pageIndex, ActivePageSize, null));
			return base.Json(new
			{
				Html = html,
				Result = true
			}, JsonRequestBehavior.AllowGet);
		}

		// ---------------------------------------------------------------- ServerProperty

		private static bool IsEventProperty(ServerProperty property)
		{
			if (property == null || string.IsNullOrEmpty(property.Name))
			{
				return false;
			}
			foreach (string name in EventPropertyNames)
			{
				if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			foreach (string prefix in EventPropertyPrefixes)
			{
				if (property.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			foreach (string fragment in EventPropertyContains)
			{
				if (property.Name.ToLower().IndexOf(fragment.ToLower()) != -1)
				{
					return true;
				}
			}
			return false;
		}

		private static List<ServerProperty> FilterEventProperties(string key)
		{
			List<ServerProperty> filtered = new List<ServerProperty>();
			using (ProduceBussiness produceBussiness = new ProduceBussiness())
			{
				IEnumerable<ServerProperty> source = produceBussiness.GetAllServerProperty();
				source = from p in source
						 where IsEventProperty(p)
						 select p;
				if (!string.IsNullOrWhiteSpace(key))
				{
					string lowerKey = key.ToLower();
					source = from p in source
							 where p.Name.ToLower().IndexOf(lowerKey) != -1
							 select p;
				}
				filtered = source
					.OrderBy(p => p.Name)
					.ToList<ServerProperty>();
			}
			return filtered;
		}

		// Token: ListProperties (PartialView "_Properties" com ServerProperty de eventos filtradas)
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult ListProperties(int? page, string key)
		{
			base.ViewData["key"] = key;
			int pageIndex = (page != null) ? (page.Value - 1) : 0;
			List<ServerProperty> list = FilterEventProperties(key);
			return this.PartialView("_Properties", list.ToPagedList(pageIndex, PropertiesPageSize, null));
		}

		// Token: Populate (alias inicial da lista de propriedades, sem paginacao)
		[RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
		public ActionResult Populate()
		{
			List<ServerProperty> list = FilterEventProperties(null);
			return this.PartialView("_Properties", list.ToPagedList(0, PropertiesPageSize, null));
		}

		// ---------------------------------------------------------------- Toggles / Regenerate

		// Token: ToggleGm — liga/desliga GmActivity (datas + status) e tenta reload "active".
		//   ativo=true  -> begin = inicio?.Date ?? hoje 00:00, end = fim?.Date ?? 2050-12-31, status = 1
		//   ativo=false -> end = ontem, status = 0, begin preservado do registro atual
		//                  (ou hoje-30d quando nao ha registro/não há beginTime válido)
		[HttpPost]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ToggleGm(string activityId, bool ativo, DateTime? inicio, DateTime? fim)
		{
			bool success = false;
			string message = string.Empty;
			if (string.IsNullOrWhiteSpace(activityId))
			{
				message = "ActivityId obrigatorio.";
				return base.Json(new { success = false, Success = false, Result = false, message = message });
			}

			try
			{
				DateTime begin;
				DateTime end;
				int status;
				if (ativo)
				{
					begin = (inicio != null) ? inicio.Value.Date : DateTime.Today;
					end = (fim != null) ? fim.Value.Date : new DateTime(2050, 12, 31);
					status = 1;
				}
				else
				{
					GmActivityInfo current = null;
					try
					{
						using (ProduceBussiness produceBussiness = new ProduceBussiness())
						{
							current = produceBussiness.GetSingleGmActivity(activityId);
						}
					}
					catch
					{
						// Mantem begin padrao mesmo se a leitura do registro falhar.
						current = null;
					}
					begin = DateTime.Today.AddDays(-30.0);
					if (current != null && current.beginTime > DateTime.MinValue)
					{
						begin = current.beginTime;
					}
					else if (current != null && current.beginShowTime > DateTime.MinValue)
					{
						begin = current.beginShowTime;
					}
					end = DateTime.Today.AddDays(-1.0);
					status = 0;
				}

				using (ProduceBussiness produceBussiness = new ProduceBussiness())
				{
					success = produceBussiness.UpdateGmActivityDates(activityId, begin, end, status);
				}
				message = success
					? ("GmActivity " + activityId + (ativo ? " ativada." : " desativada."))
					: ("Falha ao atualizar GmActivity " + activityId + ".");

				if (success)
				{
					try
					{
						GameService.Reload("active");
					}
					catch (Exception ex)
					{
						// Reload do servico de jogo e best-effort (Regenerate faz o reload manual).
						message += " Reload adiado: " + ex.Message;
					}
				}
			}
			catch (Exception ex)
			{
				success = false;
				message = ex.Message;
			}
			return base.Json(new { success = success, Success = success, Result = success, message = message });
		}

		// Token: ToggleActive — liga/desliga Active alterando EndDate (2027-12-31 / 2000-01-01)
		// via ProduceBussiness.UpdateActive (parametrizado) + ActiveMgr.Init() + reload "active".
		[HttpPost]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ToggleActive(int activeId, bool ativo)
		{
			bool success = false;
			string message = string.Empty;
			try
			{
				using (ProduceBussiness produceBussiness = new ProduceBussiness())
				{
					ActiveInfo activeInfo = produceBussiness.GetSingleActive(activeId);
					if (activeInfo == null)
					{
						message = "Active " + activeId + " nao encontrado.";
						return base.Json(new { success = false, Success = false, Result = false, message = message });
					}
					activeInfo.EndDate = ativo ? new DateTime(2027, 12, 31) : new DateTime(2000, 1, 1);
					success = produceBussiness.UpdateActive(activeInfo);
				}
				message = success
					? ("Active " + activeId + " atualizado.")
					: ("Falha ao atualizar Active " + activeId + ".");
				if (success)
				{
					try
					{
						ActiveMgr.Init();
					}
					catch (Exception ex)
					{
						message += " ActiveMgr adiado: " + ex.Message;
					}
					try
					{
						GameService.Reload("active");
					}
					catch (Exception ex)
					{
						message += " Reload adiado: " + ex.Message;
					}
				}
			}
			catch (Exception ex)
			{
				success = false;
				message = ex.Message;
			}
			return base.Json(new { success = success, Success = success, Result = success, message = message });
		}

		// Token: ToggleProperty — UpsertServerProperty parametrizado (name/value).
		[HttpPost]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult ToggleProperty(string name, string value)
		{
			bool success = false;
			string message = string.Empty;
			if (string.IsNullOrWhiteSpace(name))
			{
				message = "Nome da propriedade obrigatorio.";
				return base.Json(new { success = false, Success = false, Result = false, message = message });
			}
			try
			{
				using (ProduceBussiness produceBussiness = new ProduceBussiness())
				{
					success = produceBussiness.UpsertServerProperty(name, value ?? string.Empty);
				}
				message = success
					? ("Property " + name + " atualizada.")
					: ("Falha ao atualizar property " + name + ".");
			}
			catch (Exception ex)
			{
				success = false;
				message = ex.Message;
			}
			return base.Json(new { success = success, Success = success, Result = success, message = message });
		}

		// Token: Regenerate — solicita reload "active" ao servico de jogo (best-effort try/catch).
		[HttpPost]
		[RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
		public JsonResult Regenerate()
		{
			bool success = false;
			string message = string.Empty;
			try
			{
				success = GameService.Reload("active");
				message = success ? "Reload 'active' enviado." : "Reload 'active' falhou (servico de jogo indisponivel?).";
			}
			catch (Exception ex)
			{
				success = false;
				message = ex.Message;
			}
			return base.Json(new { success = success, Success = success, Result = success, message = message });
		}
	}
}
