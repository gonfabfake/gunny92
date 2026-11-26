<%@ WebHandler Language="C#" Class="NoticeCharge" %>

using System;
using System.Web;
using Bussiness.CenterService;

public class NoticeCharge : IHttpHandler
{
    private const string NoticeKey = "bre4gresvfbbffbthht3433sssb";

    private static bool IsLocalRequest(HttpContext context)
    {
        string ip = context.Request.UserHostAddress ?? string.Empty;
        return ip == "127.0.0.1" || ip == "::1" || ip == "localhost";
    }

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";

        try
        {
            if (!IsLocalRequest(context))
            {
                context.Response.Write("4");
                return;
            }

            string key = context.Request["codetran"] ?? string.Empty;
            string user = context.Request["uname"] ?? context.Request["userid"] ?? context.Request["selfid"] ?? string.Empty;
            string chargeId = context.Request["chargeid"] ?? context.Request["chargeID"] ?? context.Request["cid"] ?? string.Empty;

            int userId;
            if (key != NoticeKey)
            {
                context.Response.Write("3");
                return;
            }

            if (!int.TryParse(user, out userId) || userId <= 0 || string.IsNullOrEmpty(chargeId))
            {
                context.Response.Write("2");
                return;
            }

            using (CenterServiceClient client = new CenterServiceClient())
            {
                context.Response.Write(client.ChargeMoney(userId, chargeId) ? "0" : "1");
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
