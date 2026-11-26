using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Web;
using System.Web.Services;

namespace Tank.Request
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CreateAllXmlDashboard : IHttpHandler
    {
        private sealed class XmlTask
        {
            public string Group;
            public string Name;
            public string Files;
            public Func<string> Build;

            public XmlTask(string group, string name, string files, Func<string> build)
            {
                Group = group;
                Name = name;
                Files = files;
                Build = build;
            }
        }

        private sealed class XmlResult
        {
            public int Index;
            public XmlTask Task;
            public TimeSpan Elapsed;
            public string Raw;
            public Exception Error;
            public bool Success;
        }

        private sealed class XmlRun
        {
            public DateTime StartedAt;
            public DateTime FinishedAt;
            public TimeSpan Elapsed;
            public string Ip;
            public string Path;
            public readonly List<XmlResult> Results = new List<XmlResult>();

            public int SuccessCount
            {
                get
                {
                    int count = 0;
                    for (int i = 0; i < Results.Count; i++)
                    {
                        if (Results[i].Success)
                        {
                            count++;
                        }
                    }
                    return count;
                }
            }

            public int FailCount
            {
                get { return Results.Count - SuccessCount; }
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            bool text = IsText(context);
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.ContentType = text ? "text/plain" : "text/html";

            if (!csFunction.ValidAdminIP(context.Request.UserHostAddress))
            {
                string denied = "IP is not valid! " + context.Request.UserHostAddress;
                context.Response.Write(text ? denied : AccessDenied(denied));
                return;
            }

            XmlRun run = Execute(context);
            context.Response.Write(text ? TextReport(run) : HtmlReport(context, run));
        }

        private static bool IsText(HttpContext context)
        {
            string format = context.Request["format"];
            string plain = context.Request["plain"];
            return string.Equals(format, "text", StringComparison.OrdinalIgnoreCase)
                || string.Equals(format, "txt", StringComparison.OrdinalIgnoreCase)
                || plain == "1";
        }

        private static XmlRun Execute(HttpContext context)
        {
            XmlRun run = new XmlRun();
            List<XmlTask> tasks = Tasks(context);
            Stopwatch total = Stopwatch.StartNew();
            run.StartedAt = DateTime.Now;
            run.Ip = context.Request.UserHostAddress;
            run.Path = context.Server.MapPath("~");

            for (int i = 0; i < tasks.Count; i++)
            {
                XmlResult result = new XmlResult();
                result.Index = i + 1;
                result.Task = tasks[i];
                Stopwatch sw = Stopwatch.StartNew();

                try
                {
                    result.Raw = tasks[i].Build();
                    result.Success = IsSuccess(result.Raw);
                }
                catch (Exception ex)
                {
                    result.Error = ex;
                    result.Success = false;
                }
                finally
                {
                    sw.Stop();
                    result.Elapsed = sw.Elapsed;
                }

                run.Results.Add(result);
            }

            total.Stop();
            run.Elapsed = total.Elapsed;
            run.FinishedAt = DateTime.Now;
            return run;
        }

        private static List<XmlTask> Tasks(HttpContext context)
        {
            List<XmlTask> tasks = new List<XmlTask>();

            tasks.Add(new XmlTask("Request", "ActiveList", "ActiveList.xml", delegate { return ActiveList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "BallList", "BallList.xml", delegate { return BallList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "bombconfig", "bombconfig.xml", delegate { return bombconfig.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "LoadMapsItems", "LoadMapsItems.xml", delegate { return LoadMapsItems.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "LoadPVEItems", "LoadPVEItems.xml", delegate { return LoadPVEItems.Build(context); }));
            tasks.Add(new XmlTask("Request", "QuestList", "QuestList.xml", delegate { return QuestList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "TemplateAllList", "TemplateAlllist.xml", delegate { return TemplateAllList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "ShopItemList", "ShopItemList.xml", delegate { return ShopItemList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "ShopGoodsShowList", "ShopGoodsShowList.xml", delegate { return ShopGoodsShowList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "LoadItemsCategory", "LoadItemsCategory.xml", delegate { return LoadItemsCategory.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "MapServerList", "MapServerList.xml", delegate { return MapServerList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "ConsortiaLevelList", "ConsortiaLevelList.xml", delegate { return ConsortiaLevelList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "DailyAwardList", "DailyAwardList.xml", delegate { return DailyAwardList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "NPCInfoList", "NPCInfoList.xml", delegate { return NPCInfoList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "LevelList", "LevelList.xml", delegate { return LevelList.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "eventrewarditemlist", "eventrewarditemlist.xml", delegate { return eventrewarditemlist.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "godcardlist", "godcardlist.xml", delegate { return godcardlist.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "LoginAwardItemTemplate", "LoginAwardItemTemplate.xml", delegate { return LoginAwardItemTemplate.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "MiniGameShopTemplate", "MiniGameShopTemplate.xml", delegate { return MiniGameShopTemplate.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "ThreeCleanPointAward", "ThreeCleanPointAward.xml", delegate { return ThreeCleanPointAward.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "NewTitleInfo", "NewTitleInfo.xml", delegate { return NewTitleInfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "GmActivityInfo", "GMActivityInfo.xml", delegate { return GmActivityInfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "clothgrouptemplateinfo", "clothgrouptemplateinfo.xml", delegate { return clothgrouptemplateinfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "clothpropertytemplateinfo", "clothpropertytemplateinfo.xml", delegate { return clothpropertytemplateinfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "activitysystemitems", "activitysystemitems.xml", delegate { return activitysystemitems.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "toteminfo", "TotemInfo.xml", delegate { return toteminfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request", "DailyLeagueAwardList", "DailyLeagueAward.xml", delegate { return DailyLeagueAwardList.Build(context); }));
            tasks.Add(new XmlTask("Request", "DailyLeagueLevelList", "DailyLeagueLevel.xml", delegate { return DailyLeagueLevelList.Build(context); }));
            tasks.Add(new XmlTask("Request", "fightspirittemplatelist", "fightspirittemplatelist.xml", delegate { return fightspirittemplatelist.Bulid(context); }));

            tasks.Add(new XmlTask("Request extra", "CardUpdateCondition", "CardUpdateCondition.xml", delegate { return CardUpdateCondition.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "CardUpdateInfo", "CardUpdateInfo.xml", delegate { return CardUpdateInfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "ItemStrengthenList", "ItemStrengthenList.xml", delegate { return ItemStrengthenList.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "LoadBoxTemp", "LoadBoxTemp.xml", delegate { return LoadBoxTemp.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "LoadUserBox", "LoadUserBox.xml", delegate { return LoadUserBox.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "PetTemplateInfo", "pettemplateinfo.xml", delegate { return PetTemplateInfoFixed.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "petskillelementinfo", "petskillelementinfo.xml", delegate { return petskillelementinfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "petskillinfo", "petskillinfo.xml", delegate { return petskillinfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "petskilltemplateinfo", "petskilltemplateinfo.xml", delegate { return petskilltemplateinfo.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "runetemplatelist", "runetemplatelist.xml", delegate { return runetemplatelist.Bulid(context); }));
            tasks.Add(new XmlTask("Request extra", "elitematchplayerlist", "elitematchplayerlist.xml", delegate { return elitematchplayerlist.Build(context); }));
            tasks.Add(new XmlTask("Request extra", "loadpetmoeproperty", "loadpetmoeproperty.xml", delegate { return loadpetmoeproperty.Bulid(context); }));

            return tasks;
        }

        private static bool IsSuccess(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (value.IndexOf("Fail", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (value.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (value.IndexOf("Exception", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            return true;
        }

        private static string Status(XmlResult result)
        {
            if (result.Success)
            {
                return "OK";
            }

            return result.Error == null ? "FALHA" : "ERRO";
        }

        private static string Detail(XmlResult result)
        {
            if (result.Error != null)
            {
                string detail = result.Error.GetType().FullName + " - " + result.Error.Message;
                if (!string.IsNullOrEmpty(result.Error.StackTrace))
                {
                    detail += " | " + Normalize(result.Error.StackTrace);
                }
                return detail;
            }

            return Normalize(result.Raw);
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "<vazio>";
            }

            return value.Replace("\r\n", " | ").Replace("\n", " | ").Replace("\r", " | ");
        }

        private static string TextReport(XmlRun run)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("CreateAllXml - atualizacao em lista");
            sb.AppendLine("Inicio: " + run.StartedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Fim: " + run.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("Pasta: " + run.Path);
            sb.AppendLine("Total: " + run.Results.Count + " | OK: " + run.SuccessCount + " | Falha/Erro: " + run.FailCount + " | Tempo: " + run.Elapsed);
            sb.AppendLine(new string('-', 100));

            for (int i = 0; i < run.Results.Count; i++)
            {
                XmlResult item = run.Results[i];
                sb.AppendLine(string.Format("[{0:000}] {1} | {2} | {3}", item.Index, Status(item), item.Task.Name, item.Task.Files));
                sb.AppendLine("      Retorno: " + Detail(item));
            }

            return sb.ToString();
        }

        private static string HtmlReport(HttpContext context, XmlRun run)
        {
            string path = context.Request.Url.AbsolutePath;
            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html><html lang=\"pt-br\"><head><meta charset=\"utf-8\" />");
            html.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
            html.AppendLine("<title>CreateAllXml - Grade</title>");
            html.AppendLine("<style>");
            html.AppendLine("*{box-sizing:border-box}body{margin:0;background:#0f172a;color:#e2e8f0;font-family:Segoe UI,Arial,sans-serif}.wrap{width:min(1500px,calc(100% - 32px));margin:auto;padding:28px 0 42px}header{display:flex;justify-content:space-between;gap:16px;align-items:flex-start;margin-bottom:18px}h1{margin:0 0 6px;font-size:30px}.muted{color:#94a3b8}.actions{display:flex;gap:10px;flex-wrap:wrap}.btn{color:#e2e8f0;text-decoration:none;background:#1e293b;border:1px solid #334155;padding:10px 14px;border-radius:10px;font-weight:700}.btn:hover{background:#334155}.summary{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:14px;margin:18px 0}.card{background:linear-gradient(180deg,#182235,#111827);border:1px solid #263449;border-radius:16px;padding:16px;box-shadow:0 10px 28px rgba(0,0,0,.18)}.card small{display:block;color:#94a3b8;margin-bottom:8px}.card strong{font-size:28px}.ok{color:#86efac}.fail{color:#fca5a5}.warn{color:#fde68a}.info{color:#93c5fd}.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(290px,1fr));gap:12px;margin-bottom:16px}.tile{background:#111827;border:1px solid #263449;border-radius:14px;padding:12px}.tile b{display:block;margin-bottom:6px}.panel{background:#111827;border:1px solid #263449;border-radius:16px;overflow:hidden}.panel-title{padding:14px 16px;background:#172033;border-bottom:1px solid #263449;display:flex;justify-content:space-between;gap:12px}.panel-title h2{font-size:18px;margin:0}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;min-width:980px}th,td{border-bottom:1px solid #1f2937;padding:12px 14px;text-align:left;vertical-align:top}th{background:#111827;color:#cbd5e1;font-size:12px;text-transform:uppercase;letter-spacing:.06em}tbody tr:hover{background:#172033}.badge{display:inline-block;min-width:74px;text-align:center;border-radius:999px;padding:6px 10px;font-size:12px;font-weight:900}.badge-ok{background:#86efac;color:#052e16}.badge-fail{background:#fca5a5;color:#450a0a}.mono{font-family:Consolas,Menlo,monospace;font-size:12px;word-break:break-word}.files{color:#bfdbfe}.details{background:#0b1220;border:1px solid #1f2937;border-radius:10px;padding:8px 10px}.footer{color:#94a3b8;font-size:13px;margin-top:14px}@media(max-width:800px){.wrap{width:calc(100% - 20px);padding-top:18px}header{display:block}.actions{margin-top:12px}.summary{grid-template-columns:repeat(2,1fr)}}@media(max-width:520px){.summary{grid-template-columns:1fr}h1{font-size:24px}}");
            html.AppendLine("</style></head><body><main class=\"wrap\">");
            html.AppendLine("<header><div><h1>CreateAllXml</h1><div class=\"muted\">Atualizacao dos XMLs em lista e grade visual</div><div class=\"muted\">Destino: " + H(run.Path) + "</div></div>");
            html.AppendLine("<nav class=\"actions\"><a class=\"btn\" href=\"" + A(path) + "\">Atualizar agora</a><a class=\"btn\" href=\"" + A(path) + "?format=text\">Ver lista texto</a></nav></header>");
            html.AppendLine("<section class=\"summary\"><div class=\"card\"><small>Total</small><strong class=\"info\">" + run.Results.Count + "</strong></div><div class=\"card\"><small>Sucesso</small><strong class=\"ok\">" + run.SuccessCount + "</strong></div><div class=\"card\"><small>Falha/Erro</small><strong class=\"fail\">" + run.FailCount + "</strong></div><div class=\"card\"><small>Tempo</small><strong class=\"warn\">" + H(run.Elapsed.ToString()) + "</strong></div></section>");
            html.AppendLine("<section class=\"grid\"><div class=\"tile\"><b>Inicio</b>" + H(run.StartedAt.ToString("yyyy-MM-dd HH:mm:ss")) + "</div><div class=\"tile\"><b>Fim</b>" + H(run.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss")) + "</div><div class=\"tile\"><b>IP</b>" + H(run.Ip) + "</div><div class=\"tile\"><b>Status geral</b><span class=\"" + (run.FailCount == 0 ? "ok" : "fail") + "\">" + (run.FailCount == 0 ? "Tudo OK" : "Existem falhas") + "</span></div></section>");
            html.AppendLine("<section class=\"panel\"><div class=\"panel-title\"><h2>Grade de atualizacao</h2><span class=\"muted\">Cada linha mostra o que criou e o que falhou</span></div><div class=\"table-wrap\"><table><thead><tr><th>#</th><th>Status</th><th>Grupo</th><th>Item</th><th>Arquivo XML</th><th>Tempo</th><th>Retorno / Erro</th></tr></thead><tbody>");

            for (int i = 0; i < run.Results.Count; i++)
            {
                XmlResult item = run.Results[i];
                string badge = item.Success ? "badge badge-ok" : "badge badge-fail";
                html.AppendLine("<tr><td class=\"mono\">" + item.Index + "</td><td><span class=\"" + badge + "\">" + H(Status(item)) + "</span></td><td>" + H(item.Task.Group) + "</td><td><b>" + H(item.Task.Name) + "</b></td><td class=\"files\">" + H(item.Task.Files) + "</td><td class=\"mono\">" + H(item.Elapsed.ToString()) + "</td><td class=\"mono\"><div class=\"details\">" + H(Detail(item)) + "</div></td></tr>");
            }

            html.AppendLine("</tbody></table></div></section><p class=\"footer\">Se abrir com <span class=\"mono\">?format=text</span>, mostra a mesma atualizacao em lista de texto.</p></main></body></html>");
            return html.ToString();
        }

        private static string AccessDenied(string message)
        {
            return "<!DOCTYPE html><html><head><meta charset=\"utf-8\" /><title>Acesso negado</title><style>body{font-family:Segoe UI,Arial,sans-serif;background:#0f172a;color:#e2e8f0;padding:32px}.card{max-width:720px;margin:auto;background:#111827;border:1px solid #334155;border-radius:16px;padding:24px}.bad{display:inline-block;background:#7f1d1d;color:#fecaca;padding:10px 14px;border-radius:10px}</style></head><body><div class=\"card\"><h1>Acesso negado</h1><p class=\"bad\">" + H(message) + "</p></div></body></html>";
        }

        private static string H(string value)
        {
            return HttpUtility.HtmlEncode(value == null ? string.Empty : value);
        }

        private static string A(string value)
        {
            return HttpUtility.HtmlAttributeEncode(value == null ? string.Empty : value);
        }
    }
}
