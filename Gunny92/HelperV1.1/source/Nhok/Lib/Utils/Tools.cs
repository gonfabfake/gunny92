// Decompiled with JetBrains decompiler
// Type: Nhok.Lib.Utils.Tools
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Text;

namespace Nhok.Lib.Utils
{
  public static class Tools
  {
    public static string RandomString(int iWidth)
    {
      Random random = new Random();
      StringBuilder stringBuilder = new StringBuilder();
      for (int index = 0; index < iWidth; ++index)
        stringBuilder = stringBuilder.Append((char) random.Next(65, 90));
      return stringBuilder.ToString();
    }

    public static int ToInt(this object obj) => int.Parse(obj.ToString());
  }
}
