// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.CompressFilter
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.IO;
using System.IO.Compression;
using System.Web;
using System.Web.Mvc;

namespace GM.Service.Controllers
{
  public class CompressFilter : ActionFilterAttribute
  {
    public override void OnResultExecuting(ResultExecutingContext filterContext)
    {
      string header = filterContext.HttpContext.Request.Headers["Accept-Encoding"];
      if (string.IsNullOrEmpty(header))
        return;
      string upperInvariant = header.ToUpperInvariant();
      HttpResponseBase response = filterContext.HttpContext.Response;
      if (upperInvariant.Contains("GZIP"))
      {
        response.AppendHeader("Content-encoding", "gzip");
        response.Filter = (Stream) new GZipStream(response.Filter, CompressionMode.Compress);
      }
      else
      {
        if (!upperInvariant.Contains("DEFLATE"))
          return;
        response.AppendHeader("Content-encoding", "deflate");
        response.Filter = (Stream) new DeflateStream(response.Filter, CompressionMode.Compress);
      }
    }

    public CompressFilter()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
