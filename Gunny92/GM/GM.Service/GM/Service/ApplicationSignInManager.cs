// Decompiled with JetBrains decompiler
// Type: GM.Service.ApplicationSignInManager
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GM.Service
{
  public class ApplicationSignInManager : SignInManager<ApplicationUser, string>
  {
    public ApplicationSignInManager(
      ApplicationUserManager userManager,
      IAuthenticationManager authenticationManager) : base((UserManager<ApplicationUser, string>)userManager, authenticationManager)
    {
      Class3.y8CGEj4zl5aJ5();
    }

    public override Task<ClaimsIdentity> CreateUserIdentityAsync(
      ApplicationUser user)
    {
      return user.GenerateUserIdentityAsync((UserManager<ApplicationUser>) this.UserManager);
    }

    public static ApplicationSignInManager Create(
      IdentityFactoryOptions<ApplicationSignInManager> options,
      IOwinContext context)
    {
      return new ApplicationSignInManager(context.GetUserManager<ApplicationUserManager>(), context.Authentication);
    }
  }
}
