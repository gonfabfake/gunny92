// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ApplicationDbContext
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Microsoft.AspNet.Identity.EntityFramework;

namespace GM.Service.Models
{
  public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
  {
    public ApplicationDbContext() : base("DefaultConnection", false)
    {
      Class3.y8CGEj4zl5aJ5();
    }

    public static ApplicationDbContext Create() => new ApplicationDbContext();
  }
}
