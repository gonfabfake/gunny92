using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using GM.Service.Models;
using Helpers;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Owin.Security;

namespace GM.Service.Controllers
{
	// Token: 0x020000A6 RID: 166
	[Authorize]
	public class AccountController : BaseController
	{
		// Token: 0x060007DA RID: 2010 RVA: 0x0000489A File Offset: 0x00002A9A
		public AccountController()
		{
			Class3.y8CGEj4zl5aJ5();
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000048B4 File Offset: 0x00002AB4
		public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
		{
			Class3.y8CGEj4zl5aJ5();
			this.UserManager = userManager;
			this.SignInManager = signInManager;
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0002ADE0 File Offset: 0x00028FE0
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x000048CF File Offset: 0x00002ACF
		public ApplicationSignInManager SignInManager
		{
			get
			{
				return this.applicationSignInManager_0 ?? base.HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
			}
			private set
			{
				this.applicationSignInManager_0 = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0002AE0C File Offset: 0x0002900C
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x000048D8 File Offset: 0x00002AD8
		public ApplicationUserManager UserManager
		{
			get
			{
				return this.applicationUserManager_0 ?? base.HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
			}
			private set
			{
				this.applicationUserManager_0 = value;
			}
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0002AE38 File Offset: 0x00029038
		[AllowAnonymous]
		public ActionResult Login(string returnUrl)
		{
			//if (AccountController.<> o__10.<> p__0 == null)
			//{
			//	AccountController.<> o__10.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "ReturnUrl", typeof(AccountController), new CSharpArgumentInfo[]
			//	{
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
			//	}));
			//}
			//AccountController.<> o__10.<> p__0.Target(AccountController.<> o__10.<> p__0, base.ViewBag, returnUrl);
			return base.View();
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002AEAC File Offset: 0x000290AC
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		[HttpPost]
		public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
		{
			ActionResult result;
			if (!this.ModelState.IsValid)
			{
				result = this.View(model);
			}
			else
			{
				switch (await this.SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false))
				{
					case SignInStatus.Success:
						return this.method_2(returnUrl);
					case SignInStatus.LockedOut:
						return this.View("Lockout");
					case SignInStatus.RequiresVerification:
						return this.RedirectToAction("SendCode", new
						{
							ReturnUrl = returnUrl,
							RememberMe = model.RememberMe
						});
				}
				this.Error("Tài khoản hoặc mật khẩu không chính xác");
				result = this.View(model);
			}
			return result;
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002AF04 File Offset: 0x00029104
		[AllowAnonymous]
		public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
		{
			bool flag = await this.SignInManager.HasBeenVerifiedAsync();
			ActionResult result;
			if (!flag)
			{
				result = this.View("Error");
			}
			else
			{
				result = this.View(new VerifyCodeViewModel
				{
					Provider = provider,
					ReturnUrl = returnUrl,
					RememberMe = rememberMe
				});
			}
			return result;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002AF60 File Offset: 0x00029160
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		[HttpPost]
		public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
		{
			ActionResult result;
			if (!this.ModelState.IsValid)
			{
				result = this.View(model);
			}
			else
			{
				switch (await this.SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, model.RememberMe, model.RememberBrowser))
				{
					case SignInStatus.Success:
						return this.method_2(model.ReturnUrl);
					case SignInStatus.LockedOut:
						return this.View("Lockout");
				}
				this.ModelState.AddModelError("", "Invalid code.");
				result = this.View(model);
			}
			return result;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[AllowAnonymous]
		public ActionResult Register()
		{
			return base.View();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002AFC8 File Offset: 0x000291C8
		[AllowAnonymous]
		public ActionResult CaptchaValid(string captcha)
		{
			CaptchaValidViewModel captchaValidViewModel = new CaptchaValidViewModel();
			captchaValidViewModel.Result = "false";
			try
			{
				if (base.Session["captcha"].ToString() == captcha.ToLower())
				{
					captchaValidViewModel.Result = "true";
				}
			}
			catch
			{
				captchaValidViewModel.Result = "false";
			}
			return base.View("CaptchaValid", captchaValidViewModel);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002B044 File Offset: 0x00029244
		[AllowAnonymous]
		public ActionResult GenerateCaptcha()
		{
			FontFamily fontFamily = new FontFamily("Arial");
			CaptchaImage captchaImage = new CaptchaImage(250, 55, fontFamily);
			string text = captchaImage.CreateRandomText(4) + " " + captchaImage.CreateRandomText(3);
			captchaImage.SetText(text);
			captchaImage.GenerateImage();
			captchaImage.Image.Save(base.Server.MapPath("~") + "\\Scripts\\Captcha\\" + base.Session.SessionID.ToString() + ".png", ImageFormat.Png);
			base.Session["captcha"] = text.ToLower();
			return base.Json(string.Concat(new object[]
			{
				"../Scripts/Captcha/",
				base.Session.SessionID.ToString(),
				".png?t=",
				DateTime.Now.Ticks
			}), JsonRequestBehavior.AllowGet);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002B134 File Offset: 0x00029334
		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> Register(RegisterViewModel model)
		{
			if (this.ModelState.IsValid)
			{
				try
				{
					if (this.Session["captcha"].ToString() == model.Captcha.ToLower())
					{
						ApplicationUser user = new ApplicationUser
						{
							UserName = model.Email,
							Email = model.Email
						};
						IdentityResult result = await this.UserManager.CreateAsync(user, model.Password);
						if (result.Succeeded)
						{
							await this.SignInManager.SignInAsync(user, false, false);
							return this.RedirectToAction("Index", "Home");
						}
						foreach (string error in result.Errors)
						{
							if (error.Contains("already"))
							{
								this.Error(StaticFunction.GetTranslation("Account.Register.Exit", new object[]
								{
									model.Email
								}));
							}
							else
							{
								this.Error(StaticFunction.GetTranslation("Account.Register.PasswordFail"));
							}
							//error = null;
						}
						IEnumerator<string> enumerator = null;
						user = null;
						result = null;
					}
					else
					{
						this.Error(StaticFunction.GetTranslation("Account.Register.Capcha.Fail"));
					}
				}
				catch(Exception ex)
				{
					this.Error(StaticFunction.GetTranslation("Account.Register.Capcha.TimeOut") + ex.ToString());
					
				}
			}
			return this.View(model);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002B184 File Offset: 0x00029384
		[AllowAnonymous]
		public async Task<ActionResult> ConfirmEmail(string userId, string code)
		{
			ActionResult result2;
			if (userId == null || code == null)
			{
				result2 = this.View("Error");
			}
			else
			{
				IdentityResult identityResult = await this.UserManager.ConfirmEmailAsync(userId, code);
				IdentityResult result = identityResult;
				identityResult = null;
				result2 = this.View(result.Succeeded ? "ConfirmEmail" : "Error");
			}
			return result2;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[AllowAnonymous]
		public ActionResult ForgotPassword()
		{
			return base.View();
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002B1DC File Offset: 0x000293DC
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
		{
			if (this.ModelState.IsValid)
			{
				ApplicationUser user = await this.UserManager.FindByNameAsync(model.Email);

				bool flag = user == null;
				if (!flag)
				{
					bool flag2 = await this.UserManager.IsEmailConfirmedAsync(user.Id);
					flag = !flag2;
				}
				if (flag)
				{
					return this.View("ForgotPasswordConfirmation");
				}
				user = null;
			}
			return this.View(model);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[AllowAnonymous]
		public ActionResult ForgotPasswordConfirmation()
		{
			return base.View();
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0002B22C File Offset: 0x0002942C
		[AllowAnonymous]
		public ActionResult ResetPassword(string code)
		{
			return (code == null) ? base.View("Error") : base.View();
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0002B254 File Offset: 0x00029454
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		[HttpPost]
		public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
		{
			ActionResult result2;
			if (!this.ModelState.IsValid)
			{
				result2 = this.View(model);
			}
			else
			{
				ApplicationUser user = await this.UserManager.FindByNameAsync(model.Email);
				if (user == null)
				{
					result2 = this.RedirectToAction("ResetPasswordConfirmation", "Account");
				}
				else
				{
					IdentityResult result = await this.UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);

					if (result.Succeeded)
					{
						result2 = this.RedirectToAction("ResetPasswordConfirmation", "Account");
					}
					else
					{
						this.method_1(result);
						result2 = this.View();
					}
				}
			}
			return result2;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[AllowAnonymous]
		public ActionResult ResetPasswordConfirmation()
		{
			return base.View();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002B2A4 File Offset: 0x000294A4
		[ValidateAntiForgeryToken]
		[HttpPost]
		[AllowAnonymous]
		public ActionResult ExternalLogin(string provider, string returnUrl)
		{
			return new AccountController.Class1(provider, base.Url.Action("ExternalLoginCallback", "Account", new
			{
				ReturnUrl = returnUrl
			}));
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002B2D4 File Offset: 0x000294D4
		[AllowAnonymous]
		public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
		{
			string userId = await this.SignInManager.GetVerifiedUserIdAsync();

			ActionResult result2;
			if (userId == null)
			{
				result2 = this.View("Error");
			}
			else
			{
				IList<string> userFactors = await this.UserManager.GetValidTwoFactorProvidersAsync(userId);

				List<SelectListItem> factorOptions = (from purpose in userFactors
													  select new SelectListItem
													  {
														  Text = purpose,
														  Value = purpose
													  }).ToList<SelectListItem>();
				result2 = this.View(new SendCodeViewModel
				{
					Providers = factorOptions,
					ReturnUrl = returnUrl,
					RememberMe = rememberMe
				});
			}
			return result2;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002B32C File Offset: 0x0002952C
		[HttpPost]
		[AllowAnonymous]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> SendCode(SendCodeViewModel model)
		{
			ActionResult result;
			if (!this.ModelState.IsValid)
			{
				result = this.View();
			}
			else
			{
				bool flag = await this.SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider);
				if (!flag)
				{
					result = this.View("Error");
				}
				else
				{
					result = this.RedirectToAction("VerifyCode", new
					{
						Provider = model.SelectedProvider,
						ReturnUrl = model.ReturnUrl,
						RememberMe = model.RememberMe
					});
				}
			}
			return result;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002B37C File Offset: 0x0002957C
		[AllowAnonymous]
		public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
		{
			ExternalLoginInfo loginInfo = await this.method_0().GetExternalLoginInfoAsync();

			ActionResult result2;
			if (loginInfo == null)
			{
				result2 = this.RedirectToAction("Login");
			}
			else
			{
				SignInStatus result3 = await this.SignInManager.ExternalSignInAsync(loginInfo, false);

				switch (result3)
				{
					case SignInStatus.Success:
						return this.method_2(returnUrl);
					case SignInStatus.LockedOut:
						return this.View("Lockout");
					case SignInStatus.RequiresVerification:
						return this.RedirectToAction("SendCode", new
						{
							ReturnUrl = returnUrl,
							RememberMe = false
						});
				}
				//if (AccountController.<> o__28.<> p__0 == null)
				//{
				//	AccountController.<> o__28.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "ReturnUrl", typeof(AccountController), new CSharpArgumentInfo[]
				//	{
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				//	}));
				//}
				//AccountController.<> o__28.<> p__0.Target(AccountController.<> o__28.<> p__0, this.ViewBag, returnUrl);
				//if (AccountController.<> o__28.<> p__1 == null)
				//{
				//	AccountController.<> o__28.<> p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "LoginProvider", typeof(AccountController), new CSharpArgumentInfo[]
				//	{
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				//	}));
				//}
				//AccountController.<> o__28.<> p__1.Target(AccountController.<> o__28.<> p__1, this.ViewBag, loginInfo.Login.LoginProvider);
				result2 = this.View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel
				{
					Email = loginInfo.Email
				});
			}
			return result2;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002B3CC File Offset: 0x000295CC
		[AllowAnonymous]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
		{
			ActionResult result2;
			if (this.User.Identity.IsAuthenticated)
			{
				result2 = this.RedirectToAction("Index", "Manage");
			}
			else
			{
				if (this.ModelState.IsValid)
				{
					ExternalLoginInfo externalLoginInfo = await this.method_0().GetExternalLoginInfoAsync();
					ExternalLoginInfo info = externalLoginInfo;
					externalLoginInfo = null;
					if (info == null)
					{
						return this.View("ExternalLoginFailure");
					}
					ApplicationUser user = new ApplicationUser
					{
						UserName = model.Email,
						Email = model.Email
					};
					IdentityResult identityResult = await this.UserManager.CreateAsync(user);
					IdentityResult result = identityResult;
					identityResult = null;
					if (result.Succeeded)
					{
						IdentityResult identityResult2 = await this.UserManager.AddLoginAsync(user.Id, info.Login);
						result = identityResult2;
						identityResult2 = null;
						if (result.Succeeded)
						{
							await this.SignInManager.SignInAsync(user, false, false);
							return this.method_2(returnUrl);
						}
					}
					this.method_1(result);
					info = null;
					user = null;
					result = null;
				}
				//if (AccountController.<> o__29.<> p__0 == null)
				//{
				//	AccountController.<> o__29.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "ReturnUrl", typeof(AccountController), new CSharpArgumentInfo[]
				//	{
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				//	}));
				//}
				//AccountController.<> o__29.<> p__0.Target(AccountController.<> o__29.<> p__0, this.ViewBag, returnUrl);
				result2 = this.View(model);
			}
			return result2;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002B424 File Offset: 0x00029624
		[AllowAnonymous]
		public ActionResult LogOff()
		{
			this.method_0().SignOut(new string[]
			{
				"ApplicationCookie"
			});
			return base.RedirectToAction("Index", "Home");
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[AllowAnonymous]
		public ActionResult ExternalLoginFailure()
		{
			return base.View();
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002B45C File Offset: 0x0002965C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.applicationUserManager_0 != null)
				{
					this.applicationUserManager_0.Dispose();
					this.applicationUserManager_0 = null;
				}
				if (this.applicationSignInManager_0 != null)
				{
					this.applicationSignInManager_0.Dispose();
					this.applicationSignInManager_0 = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002B4B0 File Offset: 0x000296B0
		private IAuthenticationManager method_0()
		{
			return base.HttpContext.GetOwinContext().Authentication;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002B4D0 File Offset: 0x000296D0
		private void method_1(IdentityResult identityResult_0)
		{
			foreach (string errorMessage in identityResult_0.Errors)
			{
				base.ModelState.AddModelError("", errorMessage);
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002B528 File Offset: 0x00029728
		private ActionResult method_2(string string_0)
		{
			ActionResult result;
			if (base.Url.IsLocalUrl(string_0))
			{
				result = this.Redirect(string_0);
			}
			else
			{
				result = base.RedirectToAction("Index", "Home");
			}
			return result;
		}

		// Token: 0x04000235 RID: 565
		private ApplicationSignInManager applicationSignInManager_0;

		// Token: 0x04000236 RID: 566
		private ApplicationUserManager applicationUserManager_0;

		// Token: 0x020000A7 RID: 167
		internal class Class1 : HttpUnauthorizedResult
		{
			// Token: 0x060007FA RID: 2042 RVA: 0x000048E1 File Offset: 0x00002AE1
			public Class1(string string_3, string string_4) : this(string_3, string_4, null)
			{
				Class3.y8CGEj4zl5aJ5();
			}

			// Token: 0x060007FB RID: 2043 RVA: 0x000048F1 File Offset: 0x00002AF1
			public Class1(string string_3, string string_4, string string_5)
			{
				Class3.y8CGEj4zl5aJ5();
				this.LoginProvider = string_3;
				this.method_1(string_4);
				this.method_3(string_5);
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x060007FC RID: 2044 RVA: 0x00004913 File Offset: 0x00002B13
			// (set) Token: 0x060007FD RID: 2045 RVA: 0x0000491B File Offset: 0x00002B1B
			public string LoginProvider { get; set; }

			// Token: 0x060007FE RID: 2046 RVA: 0x00004924 File Offset: 0x00002B24
			[CompilerGenerated]
			public string method_0()
			{
				return this.string_1;
			}

			// Token: 0x060007FF RID: 2047 RVA: 0x0000492C File Offset: 0x00002B2C
			[CompilerGenerated]
			public void method_1(string string_3)
			{
				this.string_1 = string_3;
			}

			// Token: 0x06000800 RID: 2048 RVA: 0x00004935 File Offset: 0x00002B35
			[CompilerGenerated]
			public string method_2()
			{
				return this.string_2;
			}

			// Token: 0x06000801 RID: 2049 RVA: 0x0000493D File Offset: 0x00002B3D
			[CompilerGenerated]
			public void method_3(string string_3)
			{
				this.string_2 = string_3;
			}

			// Token: 0x06000802 RID: 2050 RVA: 0x0002B560 File Offset: 0x00029760
			public override void ExecuteResult(ControllerContext context)
			{
				AuthenticationProperties authenticationProperties = new AuthenticationProperties
				{
					RedirectUri = this.method_0()
				};
				if (this.method_2() != null)
				{
					authenticationProperties.Dictionary["XsrfId"] = this.method_2();
				}
				context.HttpContext.GetOwinContext().Authentication.Challenge(authenticationProperties, new string[]
				{
					this.LoginProvider
				});
			}

			// Token: 0x04000237 RID: 567
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			[CompilerGenerated]
			private string string_0;

			// Token: 0x04000238 RID: 568
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private string string_1;

			// Token: 0x04000239 RID: 569
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private string string_2;
		}
	}
}
