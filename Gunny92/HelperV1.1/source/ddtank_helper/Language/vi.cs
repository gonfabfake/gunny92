// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Language.vi
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace ddtank_helper.Language
{
  [CompilerGenerated]
  [DebuggerNonUserCode]
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
  internal class vi
  {
    private static ResourceManager resourceMan;
    private static CultureInfo resourceCulture;

    internal vi()
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static ResourceManager ResourceManager
    {
      get
      {
        if (object.ReferenceEquals((object) vi.resourceMan, (object) null))
          vi.resourceMan = new ResourceManager("ddtank_helper.Language.vi", typeof (vi).Assembly);
        return vi.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get => vi.resourceCulture;
      set => vi.resourceCulture = value;
    }
  }
}
