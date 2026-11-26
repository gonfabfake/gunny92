<%@ WebHandler Language="C#" Class="NoticeReload" %>

using System;
using System.Web;
using System.Collections.Generic;
using Bussiness.CenterService;

public class NoticeReload : IHttpHandler
{
    private const string NoticeKey = "reloadrulealpha";

    private static readonly HashSet<string> AllowedReloadTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ball", "consortia", "dailyaward", "fallitem", "fallprop", "fusion", "GP",
        "item", "language", "map", "mapserver", "prop", "quest", "questitem",
        "rate", "shop", "petmoeproperty", "accumulactivelogin", "newtitle", "subactive",
        "gmactivity", "eventlive", "communalactive", "notice"
    };

    private static bool IsLocalRequest(HttpContext context)
    {
        string ip = context.Request.UserHostAddress ?? string.Empty;
        return ip == "127.0.0.1" || ip == "::1" || ip == "localhost";
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        context.Response.AddHeader("Cache-Control", "no-store");

        try
        {
            if (!IsLocalRequest(context))
            {
                context.Response.Write("4"); // apenas localhost aceita
                return;
            }

            string key = context.Request["codetran"] ?? string.Empty;
            string type = context.Request["type"] ?? string.Empty;

            if (key != NoticeKey)
            {
                context.Response.Write("3"); // chave inválida
                return;
            }

            if (type == "notice")
            {
                string msg = context.Request["msg"] ?? string.Empty;
                msg = msg.Replace("\r", " ").Replace("\n", " ").Trim();
                // Limitar tamanho e remover caracteres de controle.
                var sb = new System.Text.StringBuilder();
                foreach (char c in msg)
                {
                    if (!char.IsControl(c)) sb.Append(c);
                }
                msg = sb.ToString();
                if (msg.Length > 120) msg = msg.Substring(0, 120);
                if (string.IsNullOrEmpty(msg))
                {
                    context.Response.Write("2");
                    return;
                }
                using (CenterServiceClient client = new CenterServiceClient())
                {
                    context.Response.Write(client.SystemNotice(msg) ? "0" : "1");
                }
                return;
            }

            if (!AllowedReloadTypes.Contains(type))
            {
                context.Response.Write("2"); // tipo não permitido
                return;
            }

            using (CenterServiceClient client = new CenterServiceClient())
            {
                context.Response.Write(client.Reload(type) ? "0" : "1");
            }
        }
        catch
        {
            context.Response.Write("1"); // erro de comunicação
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
