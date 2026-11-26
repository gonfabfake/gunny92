// Decompiled with JetBrains decompiler
// Type: Nhok.YMSG.Web
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System.Net;
using System.Text;

namespace Nhok.YMSG
{
  public static class Web
  {
    private static WebClient webClient;

    public static string DownloadData(this string url)
    {
      Web.webClient = new WebClient();
      return Encoding.ASCII.GetString(Web.webClient.DownloadData(url));
    }

    public static string DownloadString(this string url)
    {
      Web.webClient = new WebClient();
      return Web.webClient.DownloadString(url);
    }
  }
}
