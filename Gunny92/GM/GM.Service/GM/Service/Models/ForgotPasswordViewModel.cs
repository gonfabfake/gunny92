// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ForgotPasswordViewModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.ComponentModel.DataAnnotations;

namespace GM.Service.Models
{
  public class ForgotPasswordViewModel
  {
    [Display(Name = "Email")]
    [EmailAddress]
    [Required]
    public string Email { get; set; }

    public ForgotPasswordViewModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
