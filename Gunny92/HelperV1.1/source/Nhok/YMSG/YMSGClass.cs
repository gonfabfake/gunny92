// Decompiled with JetBrains decompiler
// Type: Nhok.YMSG.YMSGClass
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Nhok.YMSG
{
  public class YMSGClass
  {
    private string AE = 'À'.ToString() + (object) '\x0080';

    private string Assemble(int Length) => "YMSG" + (object) char.MinValue + (object) '\x0011' + new string(char.MinValue, 2) + (object) (char) (Length / 256) + (object) (char) (Length % 256) + (object) char.MinValue;

    public string GetPacketLogin(string Username) => this.Assemble(Username.Length + 5) + 'W'.ToString() + new string(char.MinValue, 8) + "1" + this.AE + Username + this.AE;

    public string GetChallenge(string _strResultAfterSendLogin) => Utils.parseString(_strResultAfterSendLogin, "À€94À€", 'À');

    public string GetTocken(string _strChallenge, string _strUser, string _strPass) => Utils.parseString(("https://login.yahoo.com/config/pwtoken_get?src=ymsgr&ts=&login=" + _strUser + "&passwd=" + _strPass + "&chal=" + _strChallenge).DownloadData(), "ymsgr=", '\n');

    public string[] GetYTCrumb(string _strTocken)
    {
      string src = ("https://login.yahoo.com/config/pwtoken_login?src=ymsgr&ts=&token=" + _strTocken).DownloadData();
      return new string[3]
      {
        Utils.parseString(src, "Y=", '\r'),
        Utils.parseString(src, "T=", '\r'),
        Utils.parseString(src, "crumb=", '\r')
      };
    }

    public string GetLoginPacket(
      string Username,
      string Seed,
      string Y,
      string T,
      string Crumb,
      bool Invisible)
    {
      string str = "1" + this.AE + Username + this.AE + "0" + this.AE + Username + this.AE + "277" + this.AE + Y + this.AE + "278" + this.AE + T + this.AE + "307" + this.AE + this.MAC64(this.MD5(Crumb + Seed)) + this.AE + "244" + this.AE + "4194239" + this.AE + "2" + this.AE + Username + this.AE + "2" + this.AE + "1" + this.AE + "98" + this.AE + "vn" + this.AE + "135" + this.AE + "9.0.0.1389" + this.AE;
      return this.Assemble(str.Length) + nameof (T) + (Invisible ? new string(char.MinValue, 3) + '\f'.ToString() + new string(char.MinValue, 4) : "ZU" + 'ª'.ToString() + "U" + new string(char.MinValue, 4)) + str;
    }

    public string GetSendMessPacket(string UserName, string UserTagert, string Mess)
    {
      byte[] bytes = Encoding.UTF8.GetBytes(Mess);
      Mess = "";
      for (int index = 0; index < bytes.Length; ++index)
        Mess += (string) (object) (char) bytes[index];
      string str1 = 'Z'.ToString() + (object) 'U' + (object) 'ª' + (object) 'V' + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue;
      string str2 = "0" + this.AE + UserName + this.AE + "1" + this.AE + UserName + this.AE + "5" + this.AE + UserTagert + this.AE + "97" + this.AE + "1" + this.AE + "14" + this.AE + Mess + this.AE + "1002" + this.AE + "1" + this.AE;
      return this.Assemble(str2.Length) + (object) '\x0006' + str1 + str2;
    }

    public string GetUpdateStatusPacket(string strStatus)
    {
      string str1 = char.MinValue.ToString() + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue + (object) 'J' + (object) 'ï' + (object) 'Ø';
      string str2 = "10" + this.AE + "99" + this.AE + "19" + this.AE + strStatus + this.AE + "97" + this.AE + "1" + this.AE + "47" + this.AE + "0" + this.AE + "187" + this.AE + "0" + this.AE;
      return this.Assemble(str2.Length) + (object) 'Æ' + str1 + str2;
    }

    public string GetKeepAlivePacket(string strUserName)
    {
      string str1 = char.MinValue.ToString() + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue + (object) char.MinValue + (object) 'J' + (object) 'ï' + (object) 'Ø';
      string str2 = "0" + this.AE + strUserName + this.AE;
      Encoding.Unicode.GetBytes(string.Concat((object) '\x008A'));
      return this.Assemble(str2.Length) + (object) '\x008A' + str1 + str2;
    }

    public string GetBestIP()
    {
      string str1;
      do
      {
        string str2 = Regex.Split("http://vcs2.msg.yahoo.com/capacity".DownloadData(), "CS_IP_ADDRESS=")[1];
        str1 = str2.Substring(0, str2.Length - 2);
      }
      while (str1 == "");
      return str1;
    }

    private string MD5(string inputStr)
    {
      string str1 = (string) null;
      string str2 = BitConverter.ToString(((HashAlgorithm) CryptoConfig.CreateFromName(nameof (MD5))).ComputeHash(Encoding.Default.GetBytes(inputStr))).Replace("-", (string) null);
      try
      {
        for (int index = 1; index <= str2.Length; index += 2)
        {
          byte[] bytes = new byte[1]
          {
            (byte) int.Parse(str2.Substring(index - 1, 2), NumberStyles.HexNumber)
          };
          str1 += Encoding.GetEncoding(1252).GetString(bytes);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("Exception MD5 :" + ex.Message);
      }
      return str1;
    }

    private string MAC64(string inputStr) => Convert.ToBase64String(Encoding.Default.GetBytes(inputStr)).Replace("+", ".").Replace("/", "_").Replace("=", "-");
  }
}
