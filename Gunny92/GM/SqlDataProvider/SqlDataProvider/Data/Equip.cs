// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.Equip
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class Equip
  {
    public static bool isAvatar(ItemTemplateInfo info)
    {
      switch (info.TemplateID)
      {
        case 1:
        case 2:
        case 3:
        case 4:
        case 5:
        case 6:
        case 13:
        case 15:
          return true;
        default:
          return false;
      }
    }

    public static bool isShowImp(ItemTemplateInfo info)
    {
      switch (info.CategoryID)
      {
        case 1:
        case 5:
        case 7:
          return true;
        default:
          return false;
      }
    }

    public static bool isWeddingRing(ItemTemplateInfo info)
    {
      switch (info.TemplateID)
      {
        case 9022:
        case 9122:
        case 9222:
        case 9322:
        case 9422:
        case 9522:
          return true;
        default:
          return false;
      }
    }

    public static bool isMagicStone(int CategoryID) => CategoryID == 61;
  }
}
