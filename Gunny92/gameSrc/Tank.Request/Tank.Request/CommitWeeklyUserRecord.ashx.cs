using log4net;
using System;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;

namespace Tank.Request
{
    /// <summary>
    /// Recebe estatísticas semanais de uso enviadas pelo cliente Flash (TimesManager.sendStatistics).
    /// Endpoint fire-and-forget: o cliente não consome o corpo da resposta.
    /// Parâmetros esperados (query string, GET): selfid, key, rnd, Versions, Forum1..Forum5.
    /// IMPORTANTE: não há persistência de negócio (sem Bussiness/SqlDataProvider/Stored Procedure
    /// identificada para "weekly user record commit" neste codebase). O handler apenas valida,
    /// registra log e retorna sucesso de recebimento para compatibilidade.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CommitWeeklyUserRecord : IHttpHandler
    {
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public void ProcessRequest(HttpContext context)
        {
            bool flag = false;
            string message = "Fail!";

            XElement result = new XElement((XName)"Result");

            try
            {
                // Cliente envia "selfid" (RequestVairableCreater). Fallbacks defensivos: SelfID, UserID, userid.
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
                string versionsRaw = context.Request["Versions"];
                string forum1Raw = context.Request["Forum1"];
                string forum2Raw = context.Request["Forum2"];
                string forum3Raw = context.Request["Forum3"];
                string forum4Raw = context.Request["Forum4"];
                string forum5Raw = context.Request["Forum5"];

                int selfId;
                if (selfIdRaw == null)
                {
                    flag = false;
                    message = "Invalid selfid (missing)";
                    log.WarnFormat("CommitWeeklyUserRecord: invalid selfid (missing). param={0} ip={1}",
                        selfIdParam ?? "(none)", context.Request.UserHostAddress);
                }
                else if (!int.TryParse(selfIdRaw, out selfId))
                {
                    flag = false;
                    message = "Invalid selfid (format)";
                    log.WarnFormat("CommitWeeklyUserRecord: invalid selfid (format). param={0} ip={1}",
                        selfIdParam ?? "(unknown)", context.Request.UserHostAddress);
                }
                else if (selfId <= 0)
                {
                    flag = false;
                    message = "Invalid selfid (format)";
                    log.WarnFormat("CommitWeeklyUserRecord: invalid selfid (non-positive). param={0} value={1} ip={2}",
                        selfIdParam ?? "(unknown)", selfId, context.Request.UserHostAddress);
                }
                else
                {
                    int f1, f2, f3, f4, f5;
                    int.TryParse(forum1Raw, out f1);
                    int.TryParse(forum2Raw, out f2);
                    int.TryParse(forum3Raw, out f3);
                    int.TryParse(forum4Raw, out f4);
                    int.TryParse(forum5Raw, out f5);

                    // NÃO logar "key" em claro (derivada de credencial). Apenas presença/tamanho.
                    int keyLen = keyRaw != null ? keyRaw.Length : 0;
                    bool hasKey = !string.IsNullOrEmpty(keyRaw);

                    log.InfoFormat(
                        "CommitWeeklyUserRecord received: selfid={0} versions={1} forum=[{2},{3},{4},{5},{6}] rnd={7} keyPresent={8} keyLen={9} ip={10}",
                        selfId,
                        versionsRaw ?? string.Empty,
                        f1, f2, f3, f4, f5,
                        rndRaw ?? string.Empty,
                        hasKey,
                        keyLen,
                        context.Request.UserHostAddress);

                    // Validação de "key" não implementada: não há evidência de mecanismo idêntico
                    // em outros handlers Request para este fluxo; validar incorretamente quebraria o envio.
                    // Sem persistência: dados Forum1-5/Versions são registrados em log para diagnóstico.

                    flag = true;
                    message = "Success!";
                }
            }
            catch (Exception ex)
            {
                log.Error("CommitWeeklyUserRecord", ex);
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
