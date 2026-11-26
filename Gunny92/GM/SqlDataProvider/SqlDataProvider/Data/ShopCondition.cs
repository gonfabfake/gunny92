// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ShopCondition
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ShopCondition
  {
    public static ShopType[] MALE_MONEY = new ShopType[15]
    {
      ShopType.MONEY_M_HOTSALE,
      ShopType.MONEY_M_RECOMMEND,
      ShopType.MONEY_M_CONCESSIONS,
      ShopType.MONEY_M_WEAPON,
      ShopType.MONEY_M_CLOTH,
      ShopType.MONEY_M_HAT,
      ShopType.MONEY_M_GLASS,
      ShopType.MONEY_M_SHIPIN,
      ShopType.MONEY_M_HAIR,
      ShopType.MONEY_M_EYES,
      ShopType.MONEY_M_LIANSHI,
      ShopType.MONEY_M_SUIT,
      ShopType.MONEY_M_WING,
      ShopType.MONEY_M_FUNCTIONPROP,
      ShopType.MONEY_M_PAOPAO
    };
    public static ShopType[] FEMALE_MONEY = new ShopType[15]
    {
      ShopType.MONEY_F_HOTSALE,
      ShopType.MONEY_F_RECOMMEND,
      ShopType.MONEY_F_CONCESSIONS,
      ShopType.MONEY_F_WEAPON,
      ShopType.MONEY_F_CLOTH,
      ShopType.MONEY_F_HAT,
      ShopType.MONEY_F_GLASS,
      ShopType.MONEY_F_SHIPIN,
      ShopType.MONEY_F_HAIR,
      ShopType.MONEY_F_EYES,
      ShopType.MONEY_F_LIANSHI,
      ShopType.MONEY_F_SUIT,
      ShopType.MONEY_F_WING,
      ShopType.MONEY_F_FUNCTIONPROP,
      ShopType.MONEY_F_PAOPAO
    };
    public static ShopType[] MALE_DDTMONEY = new ShopType[15]
    {
      ShopType.DDTMONEY_M_HOTSALE,
      ShopType.DDTMONEY_M_RECOMMEND,
      ShopType.DDTMONEY_M_CONCESSIONS,
      ShopType.DDTMONEY_M_WEAPON,
      ShopType.DDTMONEY_M_CLOTH,
      ShopType.DDTMONEY_M_HAT,
      ShopType.DDTMONEY_M_GLASS,
      ShopType.DDTMONEY_M_SHIPIN,
      ShopType.DDTMONEY_M_HAIR,
      ShopType.DDTMONEY_M_EYES,
      ShopType.DDTMONEY_M_LIANSHI,
      ShopType.DDTMONEY_M_SUIT,
      ShopType.DDTMONEY_M_WING,
      ShopType.DDTMONEY_M_FUNCTIONPROP,
      ShopType.DDTMONEY_M_PAOPAO
    };
    public static ShopType[] FEMALE_DDTMONEY = new ShopType[15]
    {
      ShopType.DDTMONEY_F_HOTSALE,
      ShopType.DDTMONEY_F_RECOMMEND,
      ShopType.DDTMONEY_F_CONCESSIONS,
      ShopType.DDTMONEY_F_WEAPON,
      ShopType.DDTMONEY_F_CLOTH,
      ShopType.DDTMONEY_F_HAT,
      ShopType.DDTMONEY_F_GLASS,
      ShopType.DDTMONEY_F_SHIPIN,
      ShopType.DDTMONEY_F_HAIR,
      ShopType.DDTMONEY_F_EYES,
      ShopType.DDTMONEY_F_LIANSHI,
      ShopType.DDTMONEY_F_SUIT,
      ShopType.DDTMONEY_F_WING,
      ShopType.DDTMONEY_F_FUNCTIONPROP,
      ShopType.DDTMONEY_F_PAOPAO
    };
    public static ShopType[] GIFT_MONEY = new ShopType[7]
    {
      ShopType.MONEY_HOT_GOODS,
      ShopType.MONEY_FLOWER,
      ShopType.MONEY_DESSERT,
      ShopType.MONEY_TOYS,
      ShopType.MONEY_RARE,
      ShopType.MONEY_FESTIVAL,
      ShopType.MONEY_WEDDING
    };
    public static ShopType[] GIFT_DDTMONEY = new ShopType[7]
    {
      ShopType.DDTMONEY_HOT_GOODS,
      ShopType.DDTMONEY_FLOWER,
      ShopType.DDTMONEY_DESSERT,
      ShopType.DDTMONEY_TOYS,
      ShopType.DDTMONEY_RARE,
      ShopType.DDTMONEY_FESTIVAL,
      ShopType.DDTMONEY_WEDDING
    };

    public static bool isFishScore(int type) => type == 87;

    public static bool isCatchInsect(int type) => type == 90;

    public static bool isSearchGoods(int type) => type == 99;

    public static bool isLabyrinth(int type) => type == 94;

    public static bool isLeague(int type) => type == 93;

    public static bool isPetScrore(int type) => type == 92;

    public static bool isWorldBoss(int type) => type == 91;

    public static bool isOffer(int type)
    {
      switch (type)
      {
        case 11:
        case 12:
        case 13:
        case 14:
        case 15:
          return true;
        default:
          return false;
      }
    }

    public static bool isMoney(int type)
    {
      switch (type)
      {
        case 1:
        case 3:
          return true;
        default:
          return false;
      }
    }

    public static bool isDDTMoney(int type) => type == 2;
  }
}
