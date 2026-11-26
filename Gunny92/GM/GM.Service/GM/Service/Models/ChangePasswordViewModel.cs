// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ChangePasswordViewModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System.ComponentModel.DataAnnotations;

namespace GM.Service.Models
{
  public class ChangePasswordViewModel
  {
    [Display(Name = "Notifications")]
    public bool Notifications { get; set; }

    [Required]
    [Display(Name = "Current password")]
    [DataType(DataType.Password)]
    public string OldPassword { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [Required]
    [Display(Name = "New password")]
    public string NewPassword { get; set; }

    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    [Display(Name = "Confirm new password")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; }

    public ChangePasswordViewModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
