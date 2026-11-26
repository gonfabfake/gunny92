// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ApplicationUser
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GM.Service.Models
{
  public class ApplicationUser : IdentityUser
  {
    public async Task<ClaimsIdentity> GenerateUserIdentityAsync(
      UserManager<ApplicationUser> manager)
    {
      ClaimsIdentity userIdentity = await manager.CreateIdentityAsync(this, "ApplicationCookie");
      return userIdentity;
    }

    public ApplicationUser()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
