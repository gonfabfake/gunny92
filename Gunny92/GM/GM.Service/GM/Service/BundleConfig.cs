// Decompiled with JetBrains decompiler
// Type: GM.Service.BundleConfig
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.Web.Optimization;

namespace GM.Service
{
  public class BundleConfig
  {
    public static void RegisterBundles(BundleCollection bundles)
    {
      bundles.Add(new ScriptBundle("~/bundles/jquery").Include("~/Backend/js/vendor/jquery-1.11.3.min.js"));
      bundles.Add(new ScriptBundle("~/bundles/modernizr").Include("~/Backend/js/vendor/modernizr-respond.min.js"));
      bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include("~/Backend/js/vendor/bootstrap.min.js", "~/Backend/js/plugins.js", "~/Backend/js/app.js"));
      bundles.Add(new StyleBundle("~/Content/css").Include("~/Backend/css/bootstrap.min.css", "~/Backend/css/plugins.css", "~/Backend/css/main.css", "~/Backend/css/themes.css"));
      bundles.Add(new ScriptBundle("~/bundles/unobtrusive").Include("~/Scripts/jquery.unobtrusive-ajax.min.js"));
      bundles.Add(new ScriptBundle("~/bundles/ajax").Include("~/Scripts/app.gm.service.js"));
      bundles.Add(new ScriptBundle("~/bundles/zero").Include("~/Scripts/zerocopy/ZeroClipboard.min.js"));
    }

    public BundleConfig()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
