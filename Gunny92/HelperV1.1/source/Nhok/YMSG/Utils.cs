// Decompiled with JetBrains decompiler
// Type: Nhok.YMSG.Utils
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Text.RegularExpressions;

namespace Nhok.YMSG
{
  public static class Utils
  {
    public static string parseString(string src, string strBegin, char strEnd) => Regex.Split(Regex.Split(src, strBegin)[1], strEnd.ToString())[0];

    public static byte[] GetBytes(string str)
    {
      byte[] numArray = new byte[str.Length * 2];
      Buffer.BlockCopy((Array) str.ToCharArray(), 0, (Array) numArray, 0, numArray.Length);
      return numArray;
    }
  }
}
