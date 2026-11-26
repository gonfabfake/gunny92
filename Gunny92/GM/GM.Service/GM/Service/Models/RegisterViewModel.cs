// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.RegisterViewModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.ComponentModel.DataAnnotations;

namespace GM.Service.Models
{
  public class RegisterViewModel
  {
    [EmailAddress]
    [Display(Name = "Email")]
    [Required]
    public string Email { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; }

    [Display(Name = "Terms")]
    [Required]
    public string RegisterTerms { get; set; }

    [Display(Name = "Captcha")]
    [Required]
    public string Captcha { get; set; }

    public RegisterViewModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
