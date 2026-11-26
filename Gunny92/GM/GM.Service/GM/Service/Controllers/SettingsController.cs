// Decompiled with JetBrains decompiler
// Type: GM.Service.Controllers.SettingsController
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.Web.Mvc;

namespace GM.Service.Controllers
{
  public class SettingsController : Controller
  {
    public ActionResult Index() => (ActionResult) this.View();

    public ActionResult Details(int id) => (ActionResult) this.View();

    public ActionResult Create() => (ActionResult) this.View();

    [HttpPost]
    public ActionResult Create(FormCollection collection)
    {
      try
      {
        return (ActionResult) this.RedirectToAction("Index");
      }
      catch
      {
        return (ActionResult) this.View();
      }
    }

    public ActionResult Edit(int id) => (ActionResult) this.View();

    [HttpPost]
    public ActionResult Edit(int id, FormCollection collection)
    {
      try
      {
        return (ActionResult) this.RedirectToAction("Index");
      }
      catch
      {
        return (ActionResult) this.View();
      }
    }

    public ActionResult Delete(int id) => (ActionResult) this.View();

    [HttpPost]
    public ActionResult Delete(int id, FormCollection collection)
    {
      try
      {
        return (ActionResult) this.RedirectToAction("Index");
      }
      catch
      {
        return (ActionResult) this.View();
      }
    }

    public SettingsController()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
