<%@ WebHandler Language="C#" Class="NoticeMail" %>

using System;
using System.Web;
using Bussiness.CenterService;

public class NoticeMail : IHttpHandler
{
    private const string NoticeKey = "bre4gresvfbbffbthht3433sssb";

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";

        try
        {
            string key = context.Request["codetran"] ?? string.Empty;
            string user = context.Request["uname"] ?? context.Request["userid"] ?? context.Request["selfid"] ?? string.Empty;

            int userId;
            if (key != NoticeKey)
            {
                context.Response.Write("3");
                return;
            }

            if (!int.TryParse(user, out userId) || userId <= 0)
            {
                context.Response.Write("2");
                return;
            }

            using (CenterServiceClient client = new CenterServiceClient())
            {
                context.Response.Write(client.MailNotice(userId) ? "0" : "1");
            }
        }
        catch
        {
            context.Response.Write("1");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
