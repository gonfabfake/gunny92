using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using Helpers;

namespace GM.Service.Controllers
{
	// Token: 0x020000CE RID: 206
	public class HandlerController : Controller
	{
		// Token: 0x060008EA RID: 2282 RVA: 0x00034D24 File Offset: 0x00032F24
		public ActionResult Index()
		{
			XDocument document = new XDocument(new object[]
			{
				new XElement("Result", new object[]
				{
					new XAttribute("value", "false"),
					new XAttribute("message", "Handler"),
					new XElement("Error", "Proccess Fail!")
				})
			});
			return new XmlActionResult(document);
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00034DA4 File Offset: 0x00032FA4
		public ActionResult Proccess(int serverid, string session, string handler)
		{
			XDocument xdocument;
			if (!(handler == "config.xml"))
			{
				xdocument = new XDocument(new object[]
				{
					new XElement("Result", new object[]
					{
						new XAttribute("value", "true"),
						new XAttribute("message", "Not found " + handler),
						new XElement("serverid", serverid),
						new XElement("section", session),
						new XElement("handler", handler)
					})
				});
			}
			else
			{
				xdocument = XDocument.Load(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/config.xml"));
				IEnumerable<XElement> source = xdocument.Descendants("config");
				(from e in source
				 select e.Element("FLASHSITE")).FirstOrDefault<XElement>().SetAttributeValue("value", "http://127.0.0.1/s2/flash/");
				(from e in source
				 select e.Element("USE_MD5")).FirstOrDefault<XElement>().SetAttributeValue("value", "false");
				(from e in source
				 select e.Element("SITE")).FirstOrDefault<XElement>().SetAttributeValue("value", "http://res.trminhpc.com/");
				(from e in source
				 select e.Element("FIRSTPAGE")).FirstOrDefault<XElement>().SetAttributeValue("value", "http://127.0.0.1/s2");
				(from e in source
				 select e.Element("REGISTER")).FirstOrDefault<XElement>().SetAttributeValue("value", "http://127.0.0.1/s2/reg.aspx");
				(from e in source
				 select e.Element("REQUEST_PATH")).FirstOrDefault<XElement>().SetAttributeValue("value", "http://127.0.0.1/quest2/");
				XElement xelement = (from e in source
									 select e.Element("LOGIN_PATH")).FirstOrDefault<XElement>();
				xelement.SetAttributeValue("value", "http://127.0.0.1/s2/login.htm");
				xelement.SetAttributeValue("siteName", "DDTank Private");
				(from e in source
				 select e.Element("POLICY_FILES")).FirstOrDefault<XElement>().Element("file").SetAttributeValue("value", "http://res.trminhpc.com/crossdomain.xml");
				(from e in source
				 select e.Element("LANGUAGE")).FirstOrDefault<XElement>().SetAttributeValue("value", "vietnam");
			}
			return new XmlActionResult(xdocument);
		}
	}
}
