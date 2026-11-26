// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Language.eng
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
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
  [DebuggerNonUserCode]
  internal class eng
  {
    private static ResourceManager resourceMan;
    private static CultureInfo resourceCulture;

    internal eng()
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static ResourceManager ResourceManager
    {
      get
      {
        if (object.ReferenceEquals((object) eng.resourceMan, (object) null))
          eng.resourceMan = new ResourceManager("ddtank_helper.Language.eng", typeof (eng).Assembly);
        return eng.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get => eng.resourceCulture;
      set => eng.resourceCulture = value;
    }
  }
}
