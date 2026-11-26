using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Bussiness;
using log4net;

namespace Tank.Request
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class PetTemplateInfoFixed : IHttpHandler
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            if (csFunction.ValidAdminIP(context.Request.UserHostAddress))
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write(Bulid(context));
            }
            else
            {
                context.Response.Write("IP is not valid!" + context.Request.UserHostAddress);
            }
        }

        public static string Bulid(HttpContext context)
        {
            bool value = false;
            string message = "Fail!";
            XElement result = new XElement("Result");

            try
            {
                using (ProduceBussiness db = new ProduceBussiness())
                {
                    SqlDataProvider.Data.PetTemplateInfo[] infos = db.GetAllPetTemplateInfo();
                    foreach (SqlDataProvider.Data.PetTemplateInfo info in infos)
                    {
                        result.Add(CreatePetTemplateNode(info));
                    }

                    value = true;
                    message = "Success!";
                }
            }
            catch (Exception ex)
            {
                log.Error("Load pettemplateinfo is fail!", ex);
            }

            result.Add(new XAttribute("value", value));
            result.Add(new XAttribute("message", message));
            return csFunction.CreateCompressXml(context, result, "pettemplateinfo", false);
        }

        private static XElement CreatePetTemplateNode(SqlDataProvider.Data.PetTemplateInfo info)
        {
            return new XElement("item",
                new XAttribute("TemplateID", info.TemplateID),
                new XAttribute("Name", info.Name),
                new XAttribute("KindID", info.KindID),
                new XAttribute("Description", info.Description),
                new XAttribute("Pic", info.Pic),
                new XAttribute("RareLevel", info.RareLevel),
                new XAttribute("MP", info.MP),
                new XAttribute("StarLevel", info.StarLevel),
                new XAttribute("GameAssetUrl", info.GameAssetUrl),
                new XAttribute("HighAgility", info.HighAgility),
                new XAttribute("HighAgilityGrow", info.HighAgilityGrow),
                new XAttribute("HighAttack", info.HighAttack),
                new XAttribute("HighAttackGrow", info.HighAttackGrow),
                new XAttribute("HighBlood", info.HighBlood),
                new XAttribute("HighBloodGrow", info.HighBloodGrow),
                new XAttribute("HighDamage", info.HighDamage),
                new XAttribute("HighDamageGrow", info.HighDamageGrow),
                new XAttribute("HighDefence", info.HighDefence),
                new XAttribute("HighDefenceGrow", info.HighDefenceGrow),
                new XAttribute("HighGuard", info.HighGuard),
                new XAttribute("HighGuardGrow", info.HighGuardGrow),
                new XAttribute("HighLuck", info.HighLuck),
                new XAttribute("HighLuckGrow", info.HighLuckGrow),
                new XAttribute("LowBloodGrow", info.LowBloodGrow),
                new XAttribute("LowAttackGrow", info.LowAttackGrow),
                new XAttribute("LowDefenceGrow", info.LowDefenceGrow),
                new XAttribute("LowAgilityGrow", info.LowAgilityGrow),
                new XAttribute("LowLuckGrow", info.LowLuckGrow),
                new XAttribute("WashGetCount", info.WashGetCount));
        }
    }
}
