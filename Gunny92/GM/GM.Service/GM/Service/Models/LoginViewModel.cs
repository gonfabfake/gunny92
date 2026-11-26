// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LoginViewModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.ComponentModel.DataAnnotations;

namespace GM.Service.Models
{
  public class LoginViewModel
  {
    [EmailAddress]
    [Display(Name = "Email")]
    [Required]
    public string Email { get; set; }

    [Display(Name = "Password")]
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Remember me?")]
    public bool RememberMe { get; set; }

    public LoginViewModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
