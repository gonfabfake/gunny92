// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.CacheFilterAttribute
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System;
using System.Web;
using System.Web.Mvc;

namespace GM.Service.Controllers
{
  public class CacheFilterAttribute : ActionFilterAttribute
  {
    public int Duration { get; set; }

    public CacheFilterAttribute()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
      this.Duration = 10;
    }

    public override void OnResultExecuted(ResultExecutedContext filterContext)
    {
      if (this.Duration <= 0)
        return;
      HttpCachePolicyBase cache = filterContext.HttpContext.Response.Cache;
      TimeSpan delta = TimeSpan.FromSeconds((double) this.Duration);
      cache.SetCacheability(HttpCacheability.Public);
      cache.SetExpires(DateTime.Now.Add(delta));
      cache.SetMaxAge(delta);
      cache.AppendCacheExtension("must-revalidate, proxy-revalidate");
    }
  }
}
