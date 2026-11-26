// Decompiled with JetBrains decompiler
// Type: GM.Service.StaticFunction
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models;
using Helpers;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using Tank.Data;

namespace GM.Service
{
  public class StaticFunction
  {
    public static string BasePath = AppDomain.CurrentDomain.BaseDirectory;

    public static string BaseHost => ConfigurationManager.AppSettings["BASE_HOST"];

    public static string AppData(string path) => StaticFunction.BasePath + "App_Data\\" + path;

    public static string Host(string src)
    {
      string str = AppSettings.Url_Authority();
      return !(StaticFunction.BaseHost != str) ? string.Format("{0}{1}", (object) StaticFunction.BaseHost, (object) src) : string.Format("{0}{1}", (object) str, (object) src);
    }

    public static string CryptoToken(string token) => CryptoEngine.md5(string.Format("{0}::{1}", (object) AppSettings.LoginKey, (object) token));

    public static string ItemType(int type)
    {
      string str = type.ToString();
      switch (type)
      {
        case 0:
        case 1:
          str = "1";
          break;
        case 2:
        case 3:
          str = "2";
          break;
        case 4:
        case 5:
          str = "3";
          break;
        case 6:
        case 7:
          str = "4";
          break;
      }
      return str;
    }

    public static List<string> QuestTitles(string ids)
    {
      List<string> stringList = new List<string>();
      string str = ids;
      char[] chArray = new char[1]{ ',' };
      foreach (string s in str.Split(chArray))
      {
        if (!string.IsNullOrEmpty(s))
        {
          QuestInfo singleQuest = QuestMgr.GetSingleQuest(int.Parse(s));
          if (singleQuest != null)
            stringList.Add(singleQuest.Title);
        }
      }
      return stringList;
    }

    public static string QuestTitle(string id)
    {
      QuestInfo singleQuest = QuestMgr.GetSingleQuest(int.Parse(id));
      return singleQuest == null ? "Null" : singleQuest.Title;
    }

    public static string ItemName(int templateID)
    {
      string str = templateID.ToString();
      ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(templateID);
      if (itemTemplate != null)
      {
        if (itemTemplate.BagType == eBageType.BeadBag)
        {
          RuneTemplateInfo runeTemplate = RuneTemplateMgr.FindRuneTemplate(itemTemplate.TemplateID);
          if (runeTemplate != null)
            str = runeTemplate.Name + " Lv" + (object) runeTemplate.BaseLevel;
        }
        else
          str = string.IsNullOrWhiteSpace(itemTemplate.Name) ? LanguageMgr.GetTranslation("LoadData.Null") : itemTemplate.Name;
      }
      return str;
    }

    public static string ItemName(int templateID, string name)
    {
      string str = name;
      ItemTemplateInfo itemTemplate = XmlManager.TemplateModel.FindItemTemplate(templateID);
      if (itemTemplate != null)
      {
        if (itemTemplate.BagType == eBageType.BeadBag)
        {
          RuneTemplateInfo runeTemplate = XmlManager.RuneTemplateModel.FindRuneTemplate(itemTemplate.TemplateID);
          if (runeTemplate != null)
            str = runeTemplate.Name + " Lv" + (object) runeTemplate.BaseLevel;
        }
        else
          str = string.IsNullOrWhiteSpace(itemTemplate.Name) ? LanguageMgr.GetTranslation("LoadData.Null") : itemTemplate.Name;
      }
      return str;
    }

    public static string GetTranslation(string translateId) => LanguageMgr.GetTranslation(translateId);

    public static string GetTranslation(string translateId, params object[] args) => LanguageMgr.GetTranslation(translateId, args);

    public static double getHertAddition(int param1, int param2) => Math.Round((double) param1 * Math.Pow(1.1, (double) param2) - (double) param1);

    public static List<int> GetShopType() => ShopGoodsShowListMgr.GetAllType();

    public static CategoryInfo[] GetCategory() => CategoryMgr.GetAllCategory().ToArray();

    public static UrlTankInfo[] GetUrls() => UrlTankMgr.GetAllUrlTank().ToArray();

    public static MissionInfo[] GetMissions() => MissionMgr.GetAllMission().ToArray();

    public static DropCondiction GetDropCondiction(int dropId) => DropCondictionMgr.FindDropCondiction(dropId);

    public StaticFunction()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }

    static StaticFunction()
    {
      Class3.y8CGEj4zl5aJ5();
      StaticFunction.BasePath = AppDomain.CurrentDomain.BaseDirectory;
    }
  }
}
