// Decompiled with JetBrains decompiler
// Type: Class2
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using System;
using System.Reflection;

internal class Class2
{
  internal static Module module_0;

  internal static void pkFGEj44qBUAP(int typemdt)
  {
    Type type = Class2.module_0.ResolveType(33554432 + typemdt);
    foreach (FieldInfo field in type.GetFields())
    {
      MethodInfo method = (MethodInfo) Class2.module_0.ResolveMethod(field.MetadataToken + 100663296);
      field.SetValue((object) null, (object) (MulticastDelegate) Delegate.CreateDelegate(type, method));
    }
  }

  public Class2()
  {
    Class3.y8CGEj4zl5aJ5();
    // ISSUE: explicit constructor call
    
  }

  static Class2()
  {
    Class3.y8CGEj4zl5aJ5();
    Class2.module_0 = typeof (Class2).Assembly.ManifestModule;
  }

  internal delegate void Delegate0(object o);
}
