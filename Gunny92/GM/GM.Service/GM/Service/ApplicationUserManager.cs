// Decompiled with JetBrains decompiler
// Type: GM.Service.ApplicationUserManager
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.DataProtection;
using System;
using System.Data.Entity;

namespace GM.Service
{
  public class ApplicationUserManager : UserManager<ApplicationUser>
  {
    public ApplicationUserManager(IUserStore<ApplicationUser> store) : base(store)
    {
      Class3.y8CGEj4zl5aJ5();
    }

    public static ApplicationUserManager Create(
      IdentityFactoryOptions<ApplicationUserManager> options,
      IOwinContext context)
    {
      ApplicationUserManager applicationUserManager1 = new ApplicationUserManager((IUserStore<ApplicationUser>) new UserStore<ApplicationUser>((DbContext) context.Get<ApplicationDbContext>()));
      ApplicationUserManager applicationUserManager2 = applicationUserManager1;
      UserValidator<ApplicationUser> userValidator1 = new UserValidator<ApplicationUser>((UserManager<ApplicationUser, string>) applicationUserManager1);
      userValidator1.AllowOnlyAlphanumericUserNames = false;
      userValidator1.RequireUniqueEmail = true;
      UserValidator<ApplicationUser> userValidator2 = userValidator1;
      applicationUserManager2.UserValidator = (IIdentityValidator<ApplicationUser>) userValidator2;
      applicationUserManager1.PasswordValidator = (IIdentityValidator<string>) new PasswordValidator()
      {
        RequiredLength = 6,
        RequireNonLetterOrDigit = false,
        RequireDigit = false,
        RequireLowercase = false,
        RequireUppercase = false
      };
      applicationUserManager1.UserLockoutEnabledByDefault = true;
      applicationUserManager1.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5.0);
      applicationUserManager1.MaxFailedAccessAttemptsBeforeLockout = 5;
      ApplicationUserManager applicationUserManager3 = applicationUserManager1;
      PhoneNumberTokenProvider<ApplicationUser> numberTokenProvider1 = new PhoneNumberTokenProvider<ApplicationUser>();
      numberTokenProvider1.MessageFormat = "Your security code is {0}";
      PhoneNumberTokenProvider<ApplicationUser> numberTokenProvider2 = numberTokenProvider1;
      applicationUserManager3.RegisterTwoFactorProvider("Phone Code", (IUserTokenProvider<ApplicationUser, string>) numberTokenProvider2);
      ApplicationUserManager applicationUserManager4 = applicationUserManager1;
      EmailTokenProvider<ApplicationUser> emailTokenProvider1 = new EmailTokenProvider<ApplicationUser>();
      emailTokenProvider1.Subject = "Security Code";
      emailTokenProvider1.BodyFormat = "Your security code is {0}";
      EmailTokenProvider<ApplicationUser> emailTokenProvider2 = emailTokenProvider1;
      applicationUserManager4.RegisterTwoFactorProvider("Email Code", (IUserTokenProvider<ApplicationUser, string>) emailTokenProvider2);
      applicationUserManager1.EmailService = (IIdentityMessageService) new EmailService();
      applicationUserManager1.SmsService = (IIdentityMessageService) new SmsService();
      IDataProtectionProvider protectionProvider = options.DataProtectionProvider;
      if (protectionProvider != null)
        applicationUserManager1.UserTokenProvider = (IUserTokenProvider<ApplicationUser, string>) new DataProtectorTokenProvider<ApplicationUser>(protectionProvider.Create("ASP.NET Identity"));
      return applicationUserManager1;
    }
  }
}
