// Decompiled with JetBrains decompiler
// Type: GM.Service.EmailService
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Microsoft.AspNet.Identity;
using System.Threading.Tasks;

namespace GM.Service
{
  public class EmailService : IIdentityMessageService
  {
    public Task SendAsync(IdentityMessage message) => (Task) Task.FromResult<int>(0);

    public EmailService()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
