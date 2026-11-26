using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using GM.Service.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.CSharp.RuntimeBinder;
using Microsoft.Owin.Security;

namespace GM.Service.Controllers
{
	// Token: 0x020000D3 RID: 211
	[Authorize]
	public class ManageController : BaseController
	{
		public ManageController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
		{
			Class3.y8CGEj4zl5aJ5();
			this.UserManager = userManager;
			this.SignInManager = signInManager;
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x00035318 File Offset: 0x00033518
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x00004BCD File Offset: 0x00002DCD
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

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00035344 File Offset: 0x00033544
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00004BD6 File Offset: 0x00002DD6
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

		// Token: 0x06000906 RID: 2310 RVA: 0x00035370 File Offset: 0x00033570
		public async Task<ActionResult> Index(ManageController.ManageMessageId? message)
		{
			//if (ManageController.<> o__10.<> p__0 == null)
			//{
			//	ManageController.<> o__10.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "StatusMessage", typeof(ManageController), new CSharpArgumentInfo[]
			//	{
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
			//	}));
			//}
			//ManageController.<> o__10.<> p__0.Target(ManageController.<> o__10.<> p__0, this.ViewBag, (message == ManageController.ManageMessageId.ChangePasswordSuccess) ? "Your password has been changed." : ((message == ManageController.ManageMessageId.SetPasswordSuccess) ? "Your password has been set." : ((message == ManageController.ManageMessageId.SetTwoFactorSuccess) ? "Your two-factor authentication provider has been set." : ((message == ManageController.ManageMessageId.Error) ? "An error has occurred." : ((message == ManageController.ManageMessageId.AddPhoneSuccess) ? "Your phone number was added." : ((message == ManageController.ManageMessageId.RemovePhoneSuccess) ? "Your phone number was removed." : ""))))));
			string userId = this.User.Identity.GetUserId();
			IndexViewModel indexViewModel = new IndexViewModel();
			indexViewModel.HasPassword = this.method_2();
			IndexViewModel indexViewModel2 = indexViewModel;
			string phoneNumber = await this.UserManager.GetPhoneNumberAsync(userId);
			indexViewModel2.PhoneNumber = phoneNumber;
			IndexViewModel indexViewModel3 = indexViewModel;
			bool twoFactor = await this.UserManager.GetTwoFactorEnabledAsync(userId);
			indexViewModel3.TwoFactor = twoFactor;
			IndexViewModel indexViewModel4 = indexViewModel;
			IList<UserLoginInfo> logins = await this.UserManager.GetLoginsAsync(userId);
			indexViewModel4.Logins = logins;
			IndexViewModel indexViewModel5 = indexViewModel;
			bool browserRemembered = await this.method_0().TwoFactorBrowserRememberedAsync(userId);
			indexViewModel5.BrowserRemembered = browserRemembered;
			IndexViewModel model = indexViewModel;
			indexViewModel2 = null;
			phoneNumber = null;
			indexViewModel3 = null;
			indexViewModel4 = null;
			logins = null;
			indexViewModel5 = null;
			indexViewModel = null;
			return this.View(model);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x000353C0 File Offset: 0x000335C0
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> RemoveLogin(string loginProvider, string providerKey)
		{
			IdentityResult identityResult = await this.UserManager.RemoveLoginAsync(this.User.Identity.GetUserId(), new UserLoginInfo(loginProvider, providerKey));
			IdentityResult result = identityResult;
			identityResult = null;
			ManageController.ManageMessageId? message;
			if (result.Succeeded)
			{
				ApplicationUser user = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());

				if (user != null)
				{
					await this.SignInManager.SignInAsync(user, false, false);
				}
				message = new ManageController.ManageMessageId?(ManageController.ManageMessageId.RemoveLoginSuccess);
				user = null;
			}
			else
			{
				message = new ManageController.ManageMessageId?(ManageController.ManageMessageId.Error);
			}
			return this.RedirectToAction("ManageLogins", new
			{
				Message = message
			});
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002AFB0 File Offset: 0x000291B0
		public ActionResult AddPhoneNumber()
		{
			return base.View();
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00035418 File Offset: 0x00033618
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> AddPhoneNumber(AddPhoneNumberViewModel model)
		{
			ActionResult result;
			if (!this.ModelState.IsValid)
			{
				result = this.View(model);
			}
			else
			{
				string code = await this.UserManager.GenerateChangePhoneNumberTokenAsync(this.User.Identity.GetUserId(), model.Number);

				if (this.UserManager.SmsService != null)
				{
					IdentityMessage message = new IdentityMessage
					{
						Destination = model.Number,
						Body = "Your security code is: " + code
					};
					await this.UserManager.SmsService.SendAsync(message);

					message = null;
				}
				result = this.RedirectToAction("VerifyPhoneNumber", new
				{
					PhoneNumber = model.Number
				});
			}
			return result;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00035468 File Offset: 0x00033668
		[ValidateAntiForgeryToken]
		[HttpPost]
		public async Task<ActionResult> EnableTwoFactorAuthentication()
		{
			await this.UserManager.SetTwoFactorEnabledAsync(this.User.Identity.GetUserId(), true);
			ApplicationUser applicationUser = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());
			ApplicationUser user = applicationUser;
			applicationUser = null;
			if (user != null)
			{
				await this.SignInManager.SignInAsync(user, false, false);
			}
			return this.RedirectToAction("Index", "Manage");
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000354B0 File Offset: 0x000336B0
		[ValidateAntiForgeryToken]
		[HttpPost]
		public async Task<ActionResult> DisableTwoFactorAuthentication()
		{
			await this.UserManager.SetTwoFactorEnabledAsync(this.User.Identity.GetUserId(), false);
			ApplicationUser applicationUser = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());
			ApplicationUser user = applicationUser;
			applicationUser = null;
			if (user != null)
			{
				await this.SignInManager.SignInAsync(user, false, false);
			}
			return this.RedirectToAction("Index", "Manage");
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000354F8 File Offset: 0x000336F8
		public async Task<ActionResult> VerifyPhoneNumber(string phoneNumber)
		{
			string text = await this.UserManager.GenerateChangePhoneNumberTokenAsync(this.User.Identity.GetUserId(), phoneNumber);
			return (phoneNumber == null) ? this.View("Error") : this.View(new VerifyPhoneNumberViewModel
			{
				PhoneNumber = phoneNumber
			});
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00035548 File Offset: 0x00033748
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> VerifyPhoneNumber(VerifyPhoneNumberViewModel model)
		{
			ActionResult result2;
			if (!this.ModelState.IsValid)
			{
				result2 = this.View(model);
			}
			else
			{
				IdentityResult identityResult = await this.UserManager.ChangePhoneNumberAsync(this.User.Identity.GetUserId(), model.PhoneNumber, model.Code);
				IdentityResult result = identityResult;
				identityResult = null;
				if (result.Succeeded)
				{
					ApplicationUser user = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());

					if (user != null)
					{
						await this.SignInManager.SignInAsync(user, false, false);
					}
					result2 = this.RedirectToAction("Index", new
					{
						Message = ManageController.ManageMessageId.AddPhoneSuccess
					});
				}
				else
				{
					this.ModelState.AddModelError("", "Failed to verify phone");
					result2 = this.View(model);
				}
			}
			return result2;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00035598 File Offset: 0x00033798
		public async Task<ActionResult> RemovePhoneNumber()
		{
			IdentityResult identityResult = await this.UserManager.SetPhoneNumberAsync(this.User.Identity.GetUserId(), null);
			IdentityResult result = identityResult;
			identityResult = null;
			ActionResult result2;
			if (!result.Succeeded)
			{
				result2 = this.RedirectToAction("Index", new
				{
					Message = ManageController.ManageMessageId.Error
				});
			}
			else
			{
				ApplicationUser applicationUser = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());
				ApplicationUser user = applicationUser;
				applicationUser = null;
				if (user != null)
				{
					await this.SignInManager.SignInAsync(user, false, false);
				}
				result2 = this.RedirectToAction("Index", new
				{
					Message = ManageController.ManageMessageId.RemovePhoneSuccess
				});
			}
			return result2;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0002AFB0 File Offset: 0x000291B0
		[ModelAuthorize]
		public ActionResult ChangePassword()
		{
			return base.View();
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000355E0 File Offset: 0x000337E0
		[ModelAuthorize]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
		{
			ActionResult result2;
			if (!this.ModelState.IsValid)
			{
				result2 = this.View(model);
			}
			else
			{
				IdentityResult identityResult = await this.UserManager.ChangePasswordAsync(this.User.Identity.GetUserId(), model.OldPassword, model.NewPassword);
				IdentityResult result = identityResult;
				identityResult = null;
				if (result.Succeeded)
				{
					ApplicationUser user = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());

					if (user != null)
					{
						await this.SignInManager.SignInAsync(user, false, false);
					}
					result2 = this.PartialView("_ChangePasswordResult", StaticFunction.GetTranslation("Manage.ChangePassworld.Success"));
				}
				else
				{
					foreach (string error in result.Errors)
					{
						if (error.Contains("Incorrect"))
						{
							this.Error(StaticFunction.GetTranslation("Manage.ChangePassworld.WrongPass"));
						}
						else
						{
							this.Error(StaticFunction.GetTranslation("Manage.ChangePassworld.Error"));
						}
						//error = null;
					}
					IEnumerator<string> enumerator = null;
					result2 = this.View(model);
				}
			}
			return result2;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002AFB0 File Offset: 0x000291B0
		public ActionResult SetPassword()
		{
			return base.View();
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00035630 File Offset: 0x00033830
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<ActionResult> SetPassword(SetPasswordViewModel model)
		{
			if (this.ModelState.IsValid)
			{
				IdentityResult identityResult = await this.UserManager.AddPasswordAsync(this.User.Identity.GetUserId(), model.NewPassword);
				IdentityResult result = identityResult;
				identityResult = null;
				if (result.Succeeded)
				{
					ApplicationUser user = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());

					if (user != null)
					{
						await this.SignInManager.SignInAsync(user, false, false);
					}
					return this.RedirectToAction("Index", new
					{
						Message = ManageController.ManageMessageId.SetPasswordSuccess
					});
				}
				this.method_1(result);
				result = null;
			}
			return this.View(model);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00035680 File Offset: 0x00033880
		public async Task<ActionResult> ManageLogins(ManageController.ManageMessageId? message)
		{
			//ManageController.<> c__DisplayClass23_0 CS$<> 8__locals1 = new ManageController.<> c__DisplayClass23_0();
			//if (ManageController.<> o__23.<> p__0 == null)
			//{
			//	ManageController.<> o__23.<> p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "StatusMessage", typeof(ManageController), new CSharpArgumentInfo[]
			//	{
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
			//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
			//	}));
			//}
			//ManageController.<> o__23.<> p__0.Target(ManageController.<> o__23.<> p__0, this.ViewBag, (message == ManageController.ManageMessageId.RemoveLoginSuccess) ? "The external login was removed." : ((message == ManageController.ManageMessageId.Error) ? "An error has occurred." : ""));
			ApplicationUser user = await this.UserManager.FindByIdAsync(this.User.Identity.GetUserId());

			ActionResult result2;
			if (user == null)
			{
				result2 = this.View("Error");
			}
			else
			{
				//ManageController.<> c__DisplayClass23_0 CS$<> 8__locals2 = CS$<> 8__locals1;
				IList<UserLoginInfo> userLogins = await this.UserManager.GetLoginsAsync(this.User.Identity.GetUserId());

				//CS$<> 8__locals2.userLogins = userLogins;
				//CS$<> 8__locals2 = null;
				//userLogins = null;
				List<AuthenticationDescription> otherLogins = (from auth in this.method_0().GetExternalAuthenticationTypes()
															   where userLogins.All((UserLoginInfo ul) => auth.AuthenticationType != ul.LoginProvider)
				select auth).ToList<AuthenticationDescription>();
				//if (ManageController.<> o__23.<> p__1 == null)
				//{
				//	ManageController.<> o__23.<> p__1 = CallSite<Func<CallSite, object, bool, object>>.Create(Binder.SetMember(CSharpBinderFlags.None, "ShowRemoveButton", typeof(ManageController), new CSharpArgumentInfo[]
				//	{
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				//		CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				//	}));
				//}
				//ManageController.<> o__23.<> p__1.Target(ManageController.<> o__23.<> p__1, this.ViewBag, user.PasswordHash != null || CS$<> 8__locals1.userLogins.Count > 1);
				result2 = this.View(new ManageLoginsViewModel
				{
					CurrentLogins = userLogins,
					OtherLogins = otherLogins
				});
			}
			return result2;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000356D0 File Offset: 0x000338D0
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult LinkLogin(string provider)
		{
			return new AccountController.Class1(provider, base.Url.Action("LinkLoginCallback", "Manage"), base.User.Identity.GetUserId());
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0003570C File Offset: 0x0003390C
		public async Task<ActionResult> LinkLoginCallback()
		{
			ExternalLoginInfo loginInfo = await this.method_0().GetExternalLoginInfoAsync("XsrfId", this.User.Identity.GetUserId());

			ActionResult result3;
			if (loginInfo == null)
			{
				result3 = this.RedirectToAction("ManageLogins", new
				{
					Message = ManageController.ManageMessageId.Error
				});
			}
			else
			{
				IdentityResult result = await this.UserManager.AddLoginAsync(this.User.Identity.GetUserId(), loginInfo.Login);

				result3 = (result.Succeeded ? this.RedirectToAction("ManageLogins") : this.RedirectToAction("ManageLogins", new
				{
					Message = ManageController.ManageMessageId.Error
				}));
			}
			return result3;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00004BDF File Offset: 0x00002DDF
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.applicationUserManager_0 != null)
			{
				this.applicationUserManager_0.Dispose();
				this.applicationUserManager_0 = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002B4B0 File Offset: 0x000296B0
		private IAuthenticationManager method_0()
		{
			return base.HttpContext.GetOwinContext().Authentication;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0002B4D0 File Offset: 0x000296D0
		private void method_1(IdentityResult identityResult_0)
		{
			foreach (string errorMessage in identityResult_0.Errors)
			{
				base.ModelState.AddModelError("", errorMessage);
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00035754 File Offset: 0x00033954
		private bool method_2()
		{
			ApplicationUser applicationUser = this.UserManager.FindById(base.User.Identity.GetUserId());
			return applicationUser != null && applicationUser.PasswordHash != null;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00035794 File Offset: 0x00033994
		private bool method_3()
		{
			ApplicationUser applicationUser = this.UserManager.FindById(base.User.Identity.GetUserId());
			return applicationUser != null && applicationUser.PhoneNumber != null;
		}

		// Token: 0x040002D0 RID: 720
		private ApplicationSignInManager applicationSignInManager_0;

		// Token: 0x040002D1 RID: 721
		private ApplicationUserManager applicationUserManager_0;

		// Token: 0x020000D4 RID: 212
		public enum ManageMessageId
		{
			// Token: 0x040002D3 RID: 723
			AddPhoneSuccess,
			// Token: 0x040002D4 RID: 724
			ChangePasswordSuccess,
			// Token: 0x040002D5 RID: 725
			SetTwoFactorSuccess,
			// Token: 0x040002D6 RID: 726
			SetPasswordSuccess,
			// Token: 0x040002D7 RID: 727
			RemoveLoginSuccess,
			// Token: 0x040002D8 RID: 728
			RemovePhoneSuccess,
			// Token: 0x040002D9 RID: 729
			Error
		}
	}
}
