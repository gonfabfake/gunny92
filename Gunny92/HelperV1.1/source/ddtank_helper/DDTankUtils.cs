// Decompiled with JetBrains decompiler
// Type: ddtank_helper.DDTankUtils
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace ddtank_helper
{
  public class DDTankUtils
  {
    private static string vResouce = ConfigurationSettings.AppSettings["resource"].ToString();

    public static string CreateMD5Hash(string input)
    {
      byte[] hash = MD5.Create().ComputeHash(Encoding.ASCII.GetBytes(input));
      StringBuilder stringBuilder = new StringBuilder();
      for (int index = 0; index < hash.Length; ++index)
        stringBuilder.Append(hash[index].ToString("X2"));
      return stringBuilder.ToString();
    }

    public static string ConvertPor7(string Loai) => !(Loai == "7") ? (!(Loai == "17") ? (!(Loai == "5") ? (!(Loai == "1") ? "Defesa:" : "Armadura") : "Armadura") : "Recuperar") : "Dano";

    public static string ConvertSex(string Sex)
    {
      string str = "Nam";
      if (Sex == "2")
        str = "Feminino";
      return str;
    }

    public static string convertSexImg_(string value)
    {
      string str;
      switch (value)
      {
        case "0":
          str = "f";
          break;
        case "1":
          str = "m";
          break;
        case "2":
          str = "f";
          break;
        default:
          str = "s";
          break;
      }
      return str;
    }

    public static string ConvertCategoryID(string CategoryID)
    {
      string str;
      switch (CategoryID)
      {
        case "1":
          str = "head";
          break;
        case "2":
          str = "glass";
          break;
        case "3":
          str = "hair";
          break;
        case "4":
          str = "eff";
          break;
        case "5":
          str = "cloth";
          break;
        case "6":
          str = "face";
          break;
        default:
          str = "";
          break;
      }
      return str;
    }

    public static string ConvertImages(int Category, string hdPic, string hdsex)
    {
      string str;
      switch (Category)
      {
        case 6:
          str = DDTankUtils.vResouce + "/image/equip/" + DDTankUtils.convertSexImg_(hdsex) + "/" + DDTankUtils.ConvertCategoryID(Category.ToString()) + "/" + hdPic + "/icon_1.png";
          break;
        case 7:
          str = DDTankUtils.vResouce + "/image/arm/" + hdPic + "/00.png";
          break;
        case 8:
          str = DDTankUtils.vResouce + "/image/equip/armlet/" + hdPic + "/icon.png";
          break;
        case 9:
          str = DDTankUtils.vResouce + "/image/equip/ring/" + hdPic + "/icon.png";
          break;
        case 11:
        case 34:
          str = DDTankUtils.vResouce + "/image/unfrightprop/" + hdPic + "/icon.png";
          break;
        case 12:
          str = DDTankUtils.vResouce + "/image/task/" + hdPic + "/icon.png";
          break;
        case 13:
          str = DDTankUtils.vResouce + "/image/equip/" + DDTankUtils.convertSexImg_(hdsex) + "/suits/" + hdPic + "/icon_1.png";
          break;
        case 14:
          str = DDTankUtils.vResouce + "/image/equip/necklace/" + hdPic + "/icon.png";
          break;
        case 15:
          str = DDTankUtils.vResouce + "/image/equip/wing/" + hdPic + "/icon.png";
          break;
        case 16:
          str = DDTankUtils.vResouce + "/image/specialprop/chatBall/" + hdPic + "/icon.png";
          break;
        case 17:
          str = DDTankUtils.vResouce + "/image/equip/offhand/" + hdPic + "/icon.png";
          break;
        case 18:
          str = DDTankUtils.vResouce + "/image/cardbox/" + hdPic + "/icon.png";
          break;
        case 19:
          str = DDTankUtils.vResouce + "/image/prop/" + hdPic + "/icon.png";
          break;
        case 20:
          str = DDTankUtils.vResouce + "/image/prop/" + hdPic + "/icon.png";
          break;
        case 23:
          str = DDTankUtils.vResouce + "/image/prop/" + hdPic + "/icon.png";
          break;
        case 35:
          str = DDTankUtils.vResouce + "/image/unfrightprop/" + hdPic + "/icon.png";
          break;
        case 40:
          str = DDTankUtils.vResouce + "/image/unfrightprop/" + hdPic + "/icon.png";
          break;
        case 50:
          str = DDTankUtils.vResouce + "/image/petequip/arm/" + hdPic + "/icon.png";
          break;
        case 51:
          str = DDTankUtils.vResouce + "/image/petequip/hat/" + hdPic + "/icon.png";
          break;
        case 52:
          str = DDTankUtils.vResouce + "/image/petequip/cloth/" + hdPic + "/icon.png";
          break;
        case 61:
          str = DDTankUtils.vResouce + "/image/unfrightprop/" + hdPic + "/icon.png";
          break;
        default:
          str = DDTankUtils.vResouce + "/image/equip/" + DDTankUtils.convertSexImg_(hdsex) + "/" + DDTankUtils.ConvertCategoryID(Category.ToString()) + "/" + hdPic + "/icon_1.png";
          break;
      }
      return str;
    }
  }
}
