using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;

namespace GM.Service.Controllers
{
	// Token: 0x020000E5 RID: 229
	public class RolesAuthorizeAttribute : AuthorizeAttribute
	{
		// Token: 0x06000943 RID: 2371 RVA: 0x0003788C File Offset: 0x00035A8C
		protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
		{
			if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
			{
				filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
				{
					Area = string.Empty,
					controller = "Account",
					action = "Login"
				}));
			}
			else if (!base.Roles.Split(new char[]
			{
				','
			}).Any(new Func<string, bool>(filterContext.HttpContext.User.IsInRole)))
			{
				filterContext.Result = new ViewResult
				{
					ViewName = "~/Views/Shared/_RolesFail.cshtml"
				};
			}
			else
			{
				base.HandleUnauthorizedRequest(filterContext);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00004C23 File Offset: 0x00002E23
		public RolesAuthorizeAttribute()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
