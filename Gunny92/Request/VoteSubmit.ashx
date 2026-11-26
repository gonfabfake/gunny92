<%@ WebHandler Language="C#" Class="VoteSubmit" %>

using System;
using System.Web;
using System.Text;

public class VoteSubmit : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentEncoding = Encoding.UTF8;
        context.Response.CacheControl = "no-cache";
        context.Response.Expires = 0;
        context.Response.AddHeader("X-Robots-Tag", "noindex");

        string userId = context.Request.QueryString["userId"] ?? string.Empty;
        string status = "no_vote";
        int parsed;
        if (!int.TryParse(userId, out parsed) || parsed <= 0)
        {
            status = "invalid_user";
        }

        // The client only fetches vote.xml if the response contains "vote.xml".
        // Returning "no_vote" silences requests without offering a vote UI.
        context.Response.Write(status);
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
