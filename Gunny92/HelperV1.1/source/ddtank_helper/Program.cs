// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Program
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.LookAndFeel;
using DevExpress.Skins;
using System;
using System.Windows.Forms;

namespace ddtank_helper
{
  internal static class Program
  {
    [STAThread]
    private static void Main()
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      UserLookAndFeel.Default.SkinName = "DevExpress Dark Style";
      UserLookAndFeel.Default.UseWindowsXPTheme = false;
      SkinManager.EnableFormSkins();
      Application.Run((Form) new Form1());
    }
  }
}
