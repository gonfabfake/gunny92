using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace GM.Service
{
	// Token: 0x02000020 RID: 32
	public class RouteConfig
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x0000A91C File Offset: 0x00008B1C
		public static void RegisterRoutes(RouteCollection routes)
		{
			routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
			routes.MapRoute("Default", "{controller}/{action}/{id}", new
			{
				controller = "Home",
				action = "Index",
				id = UrlParameter.Optional
			}, new string[]
			{
				"GM.Service.Controllers"
			});
			routes.MapRoute("Handler", "{controller}/{action}/{serverid}/{session}/{handler}", new
			{
				controller = "Handler",
				action = "Index",
				serverid = UrlParameter.Optional,
				session = UrlParameter.Optional,
				handler = UrlParameter.Optional
			});
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002820 File Offset: 0x00000A20
		public RouteConfig()
		{
			Class3.y8CGEj4zl5aJ5();
		}
	}
}
