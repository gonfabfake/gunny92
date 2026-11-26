// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.BaseController
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.IO;
using System.Web.Mvc;

namespace GM.Service.Controllers
{
  public class BaseController : Controller
  {
    public const int defaultPageSize = 5;

    public void Warning(string message) => this.AddAlert("warning", message);

    public void Success(string message) => this.AddAlert("success", message);

    public void Information(string message) => this.AddAlert("info", message);

    public void Error(string message) => this.AddAlert("danger", message);

    public void AddAlert(string alertStyle, string message)
    {
      if (this.TempData.ContainsKey(alertStyle))
        this.TempData[alertStyle] = (object) message;
      else
        this.TempData.Add(alertStyle, (object) message);
    }

    public string RenderPartialView(string viewName, object model)
    {
      if (string.IsNullOrEmpty(viewName))
        viewName = this.ControllerContext.RouteData.GetRequiredString("action");
      this.ViewData.Model = model;
      using (StringWriter stringWriter = new StringWriter())
      {
        ViewEngineResult partialView = ViewEngines.Engines.FindPartialView(this.ControllerContext, viewName);
        ViewContext viewContext = new ViewContext(this.ControllerContext, partialView.View, this.ViewData, this.TempData, (TextWriter) stringWriter);
        partialView.View.Render(viewContext, (TextWriter) stringWriter);
        return stringWriter.GetStringBuilder().ToString();
      }
    }

    public BaseController()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
