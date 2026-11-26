// Decompiled with JetBrains decompiler
// Type: Nhok.Lib.Utils.Crypt
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Security.Cryptography;
using System.Text;

namespace Nhok.Lib.Utils
{
  public static class Crypt
  {
    public static string Encrypt(string toEncrypt, string key = "Conket", bool useHashing = true)
    {
      byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
      byte[] numArray = !useHashing ? Encoding.UTF8.GetBytes(key) : new MD5CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(key));
      TripleDESCryptoServiceProvider cryptoServiceProvider = new TripleDESCryptoServiceProvider();
      cryptoServiceProvider.Key = numArray;
      cryptoServiceProvider.Mode = CipherMode.ECB;
      cryptoServiceProvider.Padding = PaddingMode.PKCS7;
      byte[] inArray = cryptoServiceProvider.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
      return Convert.ToBase64String(inArray, 0, inArray.Length);
    }

    public static string Decrypt(string toDecrypt, string key = "Conket", bool useHashing = true)
    {
      string str;
      if (string.IsNullOrEmpty(toDecrypt))
      {
        str = toDecrypt;
      }
      else
      {
        byte[] inputBuffer = Convert.FromBase64String(toDecrypt);
        byte[] numArray = !useHashing ? Encoding.UTF8.GetBytes(key) : new MD5CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(key));
        TripleDESCryptoServiceProvider cryptoServiceProvider = new TripleDESCryptoServiceProvider();
        cryptoServiceProvider.Key = numArray;
        cryptoServiceProvider.Mode = CipherMode.ECB;
        cryptoServiceProvider.Padding = PaddingMode.PKCS7;
        str = Encoding.UTF8.GetString(cryptoServiceProvider.CreateDecryptor().TransformFinalBlock(inputBuffer, 0, inputBuffer.Length));
      }
      return str;
    }
  }
}
