// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.RolesModelAuthorizeAttribute
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace GM.Service.Controllers
{
  public class RolesModelAuthorizeAttribute : AuthorizeAttribute
  {
    protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
    {
      if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
      {
        AuthorizationContext authorizationContext = filterContext;
        ViewResult viewResult1 = new ViewResult();
        viewResult1.ViewName = "~/Views/Shared/_UnAuthorizeModel.cshtml";
        ViewResult viewResult2 = viewResult1;
        authorizationContext.Result = (ActionResult) viewResult2;
      }
      else if (!((IEnumerable<string>) this.Roles.Split(',')).Any<string>(new Func<string, bool>(filterContext.HttpContext.User.IsInRole)))
      {
        AuthorizationContext authorizationContext = filterContext;
        ViewResult viewResult3 = new ViewResult();
        viewResult3.ViewName = "~/Views/Shared/_RolesModelFail.cshtml";
        ViewResult viewResult4 = viewResult3;
        authorizationContext.Result = (ActionResult) viewResult4;
      }
      else
        base.HandleUnauthorizedRequest(filterContext);
    }

    public RolesModelAuthorizeAttribute()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
