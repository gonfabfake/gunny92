using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml.Linq;
using System.Text;

namespace Tank.Request
{
    /// <summary>
    /// Summary description for $codebehindclassname$
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class CreateAllXml : IHttpHandler
    {
        private sealed class XmlBuildTask
        {
            public readonly string Group;
            public readonly string Name;
            public readonly string Files;
            public readonly Func<string> Build;

            public XmlBuildTask(string group, string name, string files, Func<string> build)
            {
                Group = group;
                Name = name;
                Files = files;
                Build = build;
            }
        }

        private sealed class XmlBuildResult
        {
            public int Index;
            public XmlBuildTask Task;
            public TimeSpan Elapsed;
            public string RawResult;
            public Exception Exception;
            public bool Success;
        }

        private sealed class XmlBuildRun
        {
            public DateTime StartedAt;
            public DateTime FinishedAt;
            public TimeSpan TotalElapsed;
            public string Ip;
            public string TargetPath;
            public List<XmlBuildResult> Results = new List<XmlBuildResult>();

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

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentEncoding = Encoding.UTF8;
            bool plainText = IsPlainText(context);
            context.Response.ContentType = plainText ? "text/plain" : "text/html";

            if (csFunction.ValidAdminIP(context.Request.UserHostAddress))
            {
                XmlBuildRun run = RunBuilds(context);
                context.Response.Write(plainText ? RenderTextReport(run) : RenderHtmlReport(context, run));
            }
            else
            {
                string message = "IP is not valid! " + context.Request.UserHostAddress;
                context.Response.Write(plainText ? message : RenderAccessDenied(message));
            }
        }

        private static bool IsPlainText(HttpContext context)
        {
            string format = context.Request["format"];
            string plain = context.Request["plain"];
            return string.Equals(format, "text", StringComparison.OrdinalIgnoreCase)
                || string.Equals(format, "txt", StringComparison.OrdinalIgnoreCase)
                || plain == "1";
        }

        private static XmlBuildRun RunBuilds(HttpContext context)
        {
            XmlBuildRun run = new XmlBuildRun();
            List<XmlBuildTask> tasks = GetBuildTasks(context);
            Stopwatch totalWatch = Stopwatch.StartNew();
            run.StartedAt = DateTime.Now;
            run.Ip = context.Request.UserHostAddress;
            run.TargetPath = context.Server.MapPath("~");

            for (int i = 0; i < tasks.Count; i++)
            {
                XmlBuildTask task = tasks[i];
                XmlBuildResult item = new XmlBuildResult();
                item.Index = i + 1;
                item.Task = task;
                Stopwatch watch = Stopwatch.StartNew();

                try
                {
                    item.RawResult = task.Build();
                    watch.Stop();
                    item.Elapsed = watch.Elapsed;
                    item.Success = IsBuildSuccess(item.RawResult);
                }
                catch (Exception ex)
                {
                    watch.Stop();
                    item.Elapsed = watch.Elapsed;
                    item.Exception = ex;
                    item.Success = false;
                }

                run.Results.Add(item);
            }

            totalWatch.Stop();
            run.FinishedAt = DateTime.Now;
            run.TotalElapsed = totalWatch.Elapsed;
            return run;
        }

        private static string RenderTextReport(XmlBuildRun run)
        {
            List<string> failedTasks = new List<string>();
            StringBuilder report = new StringBuilder();

            report.AppendLine("CreateAllXml - relatorio de criacao dos XMLs");
            report.AppendLine("Inicio: " + run.StartedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            report.AppendLine("Fim: " + run.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            report.AppendLine("IP: " + run.Ip);
            report.AppendLine("Pasta destino: " + run.TargetPath);
            report.AppendLine("Total programado: " + run.Results.Count);
            report.AppendLine(new string('-', 90));

            for (int i = 0; i < run.Results.Count; i++)
            {
                XmlBuildResult item = run.Results[i];
                AppendTaskReport(report, item);
                if (!item.Success)
                {
                    failedTasks.Add(item.Task.Group + "/" + item.Task.Name);
                }
            }

            report.AppendLine(new string('-', 90));
            report.AppendLine("Resumo:");
            report.AppendLine("  Total: " + run.Results.Count);
            report.AppendLine("  Sucesso: " + run.SuccessCount);
            report.AppendLine("  Falha/Erro: " + run.FailCount);
            report.AppendLine("  Tempo total: " + run.TotalElapsed);

            if (failedTasks.Count > 0)
            {
                report.AppendLine("Itens com falha:");
                for (int i = 0; i < failedTasks.Count; i++)
                {
                    report.AppendLine("  - " + failedTasks[i]);
                }
            }
            else
            {
                report.AppendLine("Todos os XMLs programados foram criados sem falha retornada.");
            }

            return report.ToString();
        }

        private static void AppendTaskReport(StringBuilder report, XmlBuildResult item)
        {
            report.AppendLine(string.Format("[{0:000}] {1} - {2}/{3}", item.Index, GetStatusText(item), item.Task.Group, item.Task.Name));
            report.AppendLine("      Arquivo(s): " + item.Task.Files);
            report.AppendLine("      Tempo: " + item.Elapsed);

            if (item.Exception != null)
            {
                report.AppendLine("      Erro: " + item.Exception.GetType().FullName + " - " + item.Exception.Message);
                if (!string.IsNullOrEmpty(item.Exception.StackTrace))
                {
                    report.AppendLine("      StackTrace: " + NormalizeResult(item.Exception.StackTrace));
                }
            }
            else
            {
                report.AppendLine("      Retorno: " + NormalizeResult(item.RawResult));
            }
        }

        private static string RenderAccessDenied(string message)
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html><head><meta charset=\"utf-8\" /><title>Acesso negado</title>");
            html.AppendLine("<style>body{font-family:Segoe UI,Arial,sans-serif;background:#0f172a;color:#e2e8f0;margin:0;padding:32px}.card{max-width:720px;margin:auto;background:#111827;border:1px solid #334155;border-radius:16px;padding:24px}.bad{color:#fecaca;background:#7f1d1d;padding:10px 14px;border-radius:10px;display:inline-block}</style>");
            html.AppendLine("</head><body><div class=\"card\"><h1>Acesso negado</h1><p class=\"bad\">" + H(message) + "</p></div></body></html>");
            return html.ToString();
        }

        private static string RenderHtmlReport(HttpContext context, XmlBuildRun run)
        {
            string path = context.Request.Url.AbsolutePath;
            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang=\"pt-br\">");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset=\"utf-8\" />");
            html.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
            html.AppendLine("<title>CreateAllXml - Atualizacao de XMLs</title>");
            html.AppendLine("<style>");
            html.AppendLine("*{box-sizing:border-box}body{margin:0;font-family:Segoe UI,Arial,sans-serif;background:#0f172a;color:#e2e8f0}.wrap{width:min(1400px,calc(100% - 32px));margin:0 auto;padding:28px 0 40px}header{display:flex;gap:16px;align-items:flex-start;justify-content:space-between;margin-bottom:18px}.title h1{margin:0 0 6px;font-size:28px}.title p{margin:4px 0;color:#94a3b8}.actions{display:flex;flex-wrap:wrap;gap:10px}.btn{border:1px solid #334155;background:#1e293b;color:#e2e8f0;text-decoration:none;padding:10px 14px;border-radius:10px;font-weight:600}.btn:hover,.btn:focus{background:#334155}.summary{display:grid;grid-template-columns:repeat(4,minmax(160px,1fr));gap:14px;margin:18px 0}.card{background:linear-gradient(180deg,#182235,#111827);border:1px solid #263449;border-radius:16px;padding:16px;box-shadow:0 10px 30px rgba(0,0,0,.18)}.card small{display:block;color:#94a3b8;margin-bottom:8px}.card strong{display:block;font-size:28px}.ok{color:#86efac}.fail{color:#fca5a5}.warn{color:#fde68a}.info{color:#93c5fd}.panel{background:#111827;border:1px solid #263449;border-radius:16px;overflow:hidden}.panel-title{display:flex;align-items:center;justify-content:space-between;gap:12px;padding:14px 16px;border-bottom:1px solid #263449;background:#172033}.panel-title h2{margin:0;font-size:18px}.table-wrap{overflow:auto}table{width:100%;border-collapse:collapse;min-width:980px}th,td{padding:12px 14px;text-align:left;border-bottom:1px solid #1f2937;vertical-align:top}th{font-size:12px;text-transform:uppercase;letter-spacing:.06em;color:#cbd5e1;background:#111827;position:sticky;top:0}tbody tr:hover{background:#172033}.badge{display:inline-flex;align-items:center;justify-content:center;min-width:74px;border-radius:999px;padding:6px 10px;font-size:12px;font-weight:800}.badge-ok{color:#052e16;background:#86efac}.badge-fail{color:#450a0a;background:#fca5a5}.mono{font-family:Consolas,Menlo,monospace;font-size:12px;color:#cbd5e1;white-space:normal;word-break:break-word}.files{color:#bfdbfe}.muted{color:#94a3b8}.details{margin-top:6px;padding:8px 10px;border-radius:10px;background:#0b1220;border:1px solid #1f2937}.list{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:10px;margin:14px 0}.list-item{border:1px solid #263449;background:#111827;border-radius:12px;padding:12px}.list-item strong{display:block}.list-item span{display:block;margin-top:6px}.footer{margin-top:16px;color:#94a3b8;font-size:13px}@media(max-width:800px){.wrap{width:min(100% - 20px,1400px);padding-top:18px}header{display:block}.actions{margin-top:14px}.summary{grid-template-columns:repeat(2,minmax(0,1fr))}.title h1{font-size:23px}}@media(max-width:520px){.summary{grid-template-columns:1fr}.card strong{font-size:24px}}");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<main class=\"wrap\">");
            html.AppendLine("<header>");
            html.AppendLine("<div class=\"title\"><h1>CreateAllXml</h1><p>Atualizacao dos XMLs em lista e grade visual.</p><p class=\"muted\">Destino: " + H(run.TargetPath) + "</p></div>");
            html.AppendLine("<nav class=\"actions\"><a class=\"btn\" href=\"" + A(path) + "\">Atualizar agora</a><a class=\"btn\" href=\"" + A(path) + "?format=text\">Ver em texto</a></nav>");
            html.AppendLine("</header>");
            html.AppendLine("<section class=\"summary\" aria-label=\"Resumo\">");
            html.AppendLine("<div class=\"card\"><small>Total programado</small><strong class=\"info\">" + run.Results.Count + "</strong></div>");
            html.AppendLine("<div class=\"card\"><small>Sucesso</small><strong class=\"ok\">" + run.SuccessCount + "</strong></div>");
            html.AppendLine("<div class=\"card\"><small>Falha/Erro</small><strong class=\"fail\">" + run.FailCount + "</strong></div>");
            html.AppendLine("<div class=\"card\"><small>Tempo total</small><strong class=\"warn\">" + H(run.TotalElapsed.ToString()) + "</strong></div>");
            html.AppendLine("</section>");
            html.AppendLine("<section class=\"card\"><div class=\"list\">");
            html.AppendLine("<div class=\"list-item\"><strong>Inicio</strong><span>" + H(run.StartedAt.ToString("yyyy-MM-dd HH:mm:ss")) + "</span></div>");
            html.AppendLine("<div class=\"list-item\"><strong>Fim</strong><span>" + H(run.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss")) + "</span></div>");
            html.AppendLine("<div class=\"list-item\"><strong>IP</strong><span>" + H(run.Ip) + "</span></div>");
            html.AppendLine("<div class=\"list-item\"><strong>Status geral</strong><span class=\"" + (run.FailCount == 0 ? "ok" : "fail") + "\">" + (run.FailCount == 0 ? "Tudo OK" : "Existem falhas") + "</span></div>");
            html.AppendLine("</div></section>");
            html.AppendLine("<section class=\"panel\" aria-label=\"Lista de XMLs criados\">");
            html.AppendLine("<div class=\"panel-title\"><h2>Grade de atualizacao</h2><span class=\"muted\">Verifique cada linha para saber o que criou e o que falhou</span></div>");
            html.AppendLine("<div class=\"table-wrap\"><table>");
            html.AppendLine("<thead><tr><th>#</th><th>Status</th><th>Grupo</th><th>Item</th><th>Arquivo(s)</th><th>Tempo</th><th>Retorno / Erro</th></tr></thead>");
            html.AppendLine("<tbody>");

            for (int i = 0; i < run.Results.Count; i++)
            {
                XmlBuildResult item = run.Results[i];
                string status = GetStatusText(item);
                string badgeClass = item.Success ? "badge badge-ok" : "badge badge-fail";
                html.AppendLine("<tr>");
                html.AppendLine("<td class=\"mono\">" + item.Index + "</td>");
                html.AppendLine("<td><span class=\"" + badgeClass + "\">" + H(status) + "</span></td>");
                html.AppendLine("<td>" + H(item.Task.Group) + "</td>");
                html.AppendLine("<td><strong>" + H(item.Task.Name) + "</strong></td>");
                html.AppendLine("<td class=\"files\">" + H(item.Task.Files) + "</td>");
                html.AppendLine("<td class=\"mono\">" + H(item.Elapsed.ToString()) + "</td>");
                html.AppendLine("<td class=\"mono\"><div class=\"details\">" + H(GetDetailText(item)) + "</div></td>");
                html.AppendLine("</tr>");
            }

            html.AppendLine("</tbody></table></div>");
            html.AppendLine("</section>");
            html.AppendLine("<p class=\"footer\">Dica: use <span class=\"mono\">?format=text</span> para retorno simples em texto.</p>");
            html.AppendLine("</main>");
            html.AppendLine("</body></html>");
            return html.ToString();
        }

        private static string GetStatusText(XmlBuildResult item)
        {
            if (item.Success)
            {
                return "OK";
            }

            if (item.Exception != null)
            {
                return "ERRO";
            }

            return "FALHA";
        }

        private static string GetDetailText(XmlBuildResult item)
        {
            if (item.Exception != null)
            {
                string detail = item.Exception.GetType().FullName + " - " + item.Exception.Message;
                if (!string.IsNullOrEmpty(item.Exception.StackTrace))
                {
                    detail += " | StackTrace: " + NormalizeResult(item.Exception.StackTrace);
                }
                return detail;
            }

            return NormalizeResult(item.RawResult);
        }

        private static string H(string value)
        {
            return HttpUtility.HtmlEncode(value == null ? string.Empty : value);
        }

        private static string A(string value)
        {
            return HttpUtility.HtmlAttributeEncode(value == null ? string.Empty : value);
        }

        private static bool IsBuildSuccess(string result)
        {
            if (string.IsNullOrEmpty(result))
            {
                return false;
            }

            if (result.IndexOf("Fail", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (result.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            if (result.IndexOf("Exception", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            return true;
        }

        private static string NormalizeResult(string result)
        {
            if (string.IsNullOrEmpty(result))
            {
                return "<vazio>";
            }

            return result.Replace("\r\n", " | ").Replace("\n", " | ").Replace("\r", " | ");
        }

        private static List<XmlBuildTask> GetBuildTasks(HttpContext context)
        {
            List<XmlBuildTask> tasks = new List<XmlBuildTask>();

            tasks.Add(new XmlBuildTask("Request", "ActiveList", "ActiveList.xml", delegate { return ActiveList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "BallList", "BallList.xml", delegate { return BallList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "LoadMapsItems", "LoadMapsItems.xml", delegate { return LoadMapsItems.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "LoadPVEItems", "LoadPVEItems.xml", delegate { return LoadPVEItems.Build(context); }));
            tasks.Add(new XmlBuildTask("Request", "QuestList", "QuestList.xml", delegate { return QuestList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "TemplateAllList", "TemplateAlllist.xml", delegate { return TemplateAllList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "ShopItemList", "ShopItemList.xml", delegate { return ShopItemList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "LoadItemsCategory", "LoadItemsCategory.xml", delegate { return LoadItemsCategory.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "ItemStrengthenList", "ItemStrengthenList.xml", delegate { return ItemStrengthenList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "MapServerList", "MapServerList.xml", delegate { return MapServerList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "ConsortiaLevelList", "ConsortiaLevelList.xml", delegate { return ConsortiaLevelList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "DailyAwardList", "DailyAwardList.xml", delegate { return DailyAwardList.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "NPCInfoList", "NPCInfoList.xml", delegate { return NPCInfoList.Bulid(context); }));

            tasks.Add(new XmlBuildTask("Request", "bombconfig", "bombconfig.xml", delegate { return bombconfig.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "CardUpdateCondition", "CardUpdateCondition.xml", delegate { return CardUpdateCondition.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "CardUpdateInfo", "CardUpdateInfo.xml", delegate { return CardUpdateInfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "elitematchplayerlist", "elitematchplayerlist.xml", delegate { return elitematchplayerlist.Build(context); }));
            tasks.Add(new XmlBuildTask("Request", "eventrewarditemlist", "eventrewarditemlist.xml", delegate { return eventrewarditemlist.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "LoadBoxTemp", "LoadBoxTemp.xml", delegate { return LoadBoxTemp.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "LoadUserBox", "LoadUserBox.xml", delegate { return LoadUserBox.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "NewTitleInfo", "NewTitleInfo.xml", delegate { return NewTitleInfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "pettemplateinfo", "pettemplateinfo.xml", delegate { return pettemplateinfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "petskillelementinfo", "petskillelementinfo.xml", delegate { return petskillelementinfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "petskillinfo", "petskillinfo.xml", delegate { return petskillinfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "petskilltemplateinfo", "petskilltemplateinfo.xml", delegate { return petskilltemplateinfo.Bulid(context); }));
            tasks.Add(new XmlBuildTask("Request", "ShopGoodsShowList", "ShopGoodsShowList.xml", delegate { return ShopGoodsShowList.Bulid(context); }));

            tasks.Add(new XmlBuildTask("CelebList", "CelebByGpList", "CelebForUsers.xml, CelebByGpList.xml", delegate { return Tank.Request.CelebList.CelebByGpList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByDayGPList", "CelebForUsersByDay.xml, CelebByDayGPList.xml", delegate { return Tank.Request.CelebList.CelebByDayGPList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByWeekGPList", "CelebByWeekGPList_Out.xml, CelebByWeekGPList.xml", delegate { return Tank.Request.CelebList.CelebByWeekGPList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByOfferList", "CelebByOfferList_Out.xml, CelebByOfferList.xml", delegate { return Tank.Request.CelebList.CelebByOfferList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByDayOfferList", "CelebByDayOfferList_Out.xml, CelebByDayOfferList.xml", delegate { return Tank.Request.CelebList.CelebByDayOfferList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByWeekOfferList", "CelebByWeekOfferList_Out.xml, CelebByWeekOfferList.xml", delegate { return Tank.Request.CelebList.CelebByWeekOfferList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByDayFightPowerList", "CelebByDayFightPowerList_Out.xml, CelebByDayFightPowerList.xml", delegate { return Tank.Request.CelebList.CelebByDayFightPowerList.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaRiches", "CelebByConsortiaRiches_Out.xml, CelebByConsortiaRiches.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaRiches.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaDayRiches", "CelebByConsortiaDayRiches_Out.xml, CelebByConsortiaDayRiches.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaDayRiches.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaWeekRiches", "CelebByConsortiaWeekRiches_Out.xml, CelebByConsortiaWeekRiches.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaWeekRiches.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaHonor", "CelebByConsortiaHonor_Out.xml, CelebByConsortiaHonor.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaHonor.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaDayHonor", "CelebByConsortiaDayHonor_Out.xml, CelebByConsortiaDayHonor.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaDayHonor.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaWeekHonor", "CelebByConsortiaWeekHonor_Out.xml, CelebByConsortiaWeekHonor.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaWeekHonor.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByConsortiaLevel", "CelebForConsortia.xml, CelebByConsortiaLevel.xml", delegate { return Tank.Request.CelebList.CelebByConsortiaLevel.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "CelebByDayBestEquip", "CelebForBestEquip.xml", delegate { return Tank.Request.CelebList.CelebByDayBestEquip.Build(); }));
            tasks.Add(new XmlBuildTask("CelebList", "celebbyconsortiafightpower", "celebbyconsortiafightpower_Out.xml, celebbyconsortiafightpower.xml", delegate { return Tank.Request.CelebList.celebbyconsortiafightpower.Build(); }));

            return tasks;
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
