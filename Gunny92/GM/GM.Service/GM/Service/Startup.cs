// Decompiled with JetBrains decompiler
// Type: GM.Service.Startup
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Microsoft.Owin.Cors;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using Owin.Security.Providers.Yahoo;
using System;
using System.Configuration;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GM.Service
{
  public class Startup
  {
    public void ConfigureAuth(IAppBuilder app)
    {
      app.CreatePerOwinContext<ApplicationDbContext>(new Func<ApplicationDbContext>(ApplicationDbContext.Create));
      app.CreatePerOwinContext<ApplicationUserManager>(new Func<IdentityFactoryOptions<ApplicationUserManager>, IOwinContext, ApplicationUserManager>(ApplicationUserManager.Create));
      app.CreatePerOwinContext<ApplicationSignInManager>(new Func<IdentityFactoryOptions<ApplicationSignInManager>, IOwinContext, ApplicationSignInManager>(ApplicationSignInManager.Create));
      IAppBuilder app1 = app;
      CookieAuthenticationOptions authenticationOptions = new CookieAuthenticationOptions();
      authenticationOptions.AuthenticationType = "ApplicationCookie";
      authenticationOptions.LoginPath = new PathString("/Account/Login");
      authenticationOptions.Provider = (ICookieAuthenticationProvider) new CookieAuthenticationProvider()
      {
        OnValidateIdentity = SecurityStampValidator.OnValidateIdentity<ApplicationUserManager, ApplicationUser>(TimeSpan.FromMinutes(30.0), (Func<ApplicationUserManager, ApplicationUser, Task<ClaimsIdentity>>) ((manager, user) => user.GenerateUserIdentityAsync((UserManager<ApplicationUser>) manager)))
      };
      CookieAuthenticationOptions options = authenticationOptions;
      app1.UseCookieAuthentication(options);
      app.UseExternalSignInCookie("ExternalCookie");
      app.UseTwoFactorSignInCookie("TwoFactorCookie", TimeSpan.FromMinutes(5.0));
      app.UseTwoFactorRememberBrowserCookie("TwoFactorRememberBrowser");
      app.UseFacebookAuthentication(ConfigurationManager.AppSettings["Facebook_Id"], ConfigurationManager.AppSettings["Facebook_Secret"]);
      app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions()
      {
        ClientId = ConfigurationManager.AppSettings["Google_Id"],
        ClientSecret = ConfigurationManager.AppSettings["Google_Secret"]
      });
      app.UseYahooAuthentication(ConfigurationManager.AppSettings["Yahoo_Key"], ConfigurationManager.AppSettings["Yahoo_Secret"]);
    }

    public void Configuration(IAppBuilder app)
    {
      this.ConfigureAuth(app);
      app.Map("/signalr", (Action<IAppBuilder>) (map =>
      {
        map.UseCors(CorsOptions.AllowAll);
        HubConfiguration configuration = new HubConfiguration();
        map.RunSignalR(configuration);
      }));
    }

    public Startup()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
