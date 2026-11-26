using log4net;
using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;

namespace Tank.Request
{
    /// <summary>
    /// Consulta números de WealthDivine (lottery) para o cliente Flash.
    /// Cliente: lottery.LotteryContorller.QueryWealthDivineNum() → GET QueryWealthDivineNum.ashx
    /// Params: selfid, key, rnd (RequestVairableCreater.creatWidthKey). key NÃO é logada em claro.
    /// Parser: LotteryResultAnalyzer espera XML com @value="true"; opcionalmente WealthDivine/@num e page[index]/PlayerDivineNum/@num.
    /// Stub seguro: sem dados; retorna Result vazio com value="true" (lista vazia no cliente).
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class QueryWealthDivineNum : IHttpHandler
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public void ProcessRequest(HttpContext context)
        {
            bool flag = false;
            string message = "Fail!";

            XElement result = new XElement((XName)"Result");

            try
            {
                string selfIdRaw = null;
                string selfIdParam = null;
                string[] selfIdKeys = new string[] { "selfid", "SelfID", "UserID", "userid" };
                foreach (string k in selfIdKeys)
                {
                    string v = context.Request[k];
                    if (v != null)
                    {
                        string t = v.Trim();
                        if (t.Length > 0)
                        {
                            selfIdRaw = t;
                            selfIdParam = k;
                            break;
                        }
                    }
                }

                string keyRaw = context.Request["key"];
                string rndRaw = context.Request["rnd"];
                bool hasKey = !string.IsNullOrEmpty(keyRaw);
                int keyLen = keyRaw != null ? keyRaw.Length : 0;

                int selfId;
                if (selfIdRaw == null)
                {
                    flag = false;
                    message = "Invalid selfid (missing)";
                    log.WarnFormat("QueryWealthDivineNum: invalid selfid (missing). param={0} ip={1}",
                        selfIdParam ?? "(none)", context.Request.UserHostAddress);
                }
                else if (!int.TryParse(selfIdRaw, out selfId))
                {
                    flag = false;
                    message = "Invalid selfid (format)";
                    log.WarnFormat("QueryWealthDivineNum: invalid selfid (format). param={0} ip={1}",
                        selfIdParam ?? "(unknown)", context.Request.UserHostAddress);
                }
                else if (selfId <= 0)
                {
                    flag = false;
                    message = "Invalid selfid (format)";
                    log.WarnFormat("QueryWealthDivineNum: invalid selfid (non-positive). param={0} value={1} ip={2}",
                        selfIdParam ?? "(unknown)", selfId, context.Request.UserHostAddress);
                }
                else
                {
                    log.InfoFormat("QueryWealthDivineNum: selfid={0} rnd={1} keyPresent={2} keyLen={3} ip={4} (stub empty)",
                        selfId, rndRaw ?? string.Empty, hasKey, keyLen, context.Request.UserHostAddress);
                    flag = true;
                    message = "Success!";
                }
            }
            catch (Exception ex)
            {
                log.Error("QueryWealthDivineNum", ex);
                flag = false;
                message = "Fail!";
            }
            finally
            {
                result.Add((object)new XAttribute((XName)"value", (object)flag));
                result.Add((object)new XAttribute((XName)"message", (object)message));
                context.Response.ContentType = "text/plain";
                context.Response.Write(result.ToString(SaveOptions.DisableFormatting));
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
