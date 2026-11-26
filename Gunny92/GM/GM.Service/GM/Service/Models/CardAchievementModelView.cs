// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.CardAchievementModelView
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using Tank.Data;

namespace GM.Service.Models
{
  public class CardAchievementModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, CardAchievementInfo> dictionary_0;
    private Dictionary<int, CardAchievementInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<CardAchievementInfo> CardAchievement => this.dictionary_0.Values.ToList<CardAchievementInfo>();

    public List<CardAchievementInfo> NewCardAchievement => this.dictionary_1.Values.ToList<CardAchievementInfo>();

    public void ResetCardAchievement(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadCardAchievement(List<CardAchievementInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, CardAchievementInfo> dictionary_2 = new Dictionary<int, CardAchievementInfo>();
        Dictionary<int, CardAchievementInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, CardAchievementInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, CardAchievementInfo>>(ref this.dictionary_1, dictionary_2);
          flag = true;
          goto label_5;
        }
      }
      catch (Exception ex)
      {
        Logger.Error("LoaderMgr  reLoad template error:" + ex.ToString());
      }
      flag = false;
label_5:
      return flag;
    }

    private Dictionary<int, CardAchievementInfo> method_0(
      List<CardAchievementInfo> lkApUtbgOqMi6Sths7,
      ref Dictionary<int, CardAchievementInfo> dictionary_2)
    {
      Dictionary<int, CardAchievementInfo> dictionary = new Dictionary<int, CardAchievementInfo>();
      using (new ProduceBussiness())
      {
        foreach (CardAchievementInfo cardAchievementInfo in lkApUtbgOqMi6Sths7)
        {
          if (!dictionary.ContainsKey(cardAchievementInfo.AchievementID))
          {
            if (CardAchievementMgr.FindCardAchievement(cardAchievementInfo.AchievementID) == null)
              dictionary_2.Add(cardAchievementInfo.AchievementID, cardAchievementInfo);
            dictionary.Add(cardAchievementInfo.AchievementID, cardAchievementInfo);
          }
        }
      }
      return dictionary;
    }

    public CardAchievementInfo[] GetCardAchievements(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<CardAchievementInfo>() : this.dictionary_1.Values.ToArray<CardAchievementInfo>();

    public CardAchievementInfo FindCardAchievement(int id) => !this.dictionary_0.ContainsKey(id) ? (CardAchievementInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.CardAchievement.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetCardAchievement(url);
      url = xml.IndexOf("ashx") <= 0 ? url + xml + ".xml" : url + xml;
      if (Functions.IsUrlAvailable(url))
      {
        try
        {
          Stream inStream = (Stream) new MemoryStream(XMLHepler.UncompressByUrl(url));
          this.xmlDocument_0 = new XmlDocument();
          this.xmlDocument_0.Load(inStream);
          this.Load();
        }
        catch
        {
          msg = StaticFunction.GetTranslation("TemplateAllListModelView.LoadFail", (object) url);
        }
      }
      else
        msg = StaticFunction.GetTranslation("TemplateAllListModelView.NotFound", (object) url);
    }

    public void Load()
    {
      if (this.XmlDocument == null)
        return;
      CardAchievementMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<CardAchievementInfo> infos = new List<CardAchievementInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        CardAchievementInfo cardAchievementInfo = this.InitCardAchievement(xNode);
        if (cardAchievementInfo != null)
          infos.Add(cardAchievementInfo);
      }
      this.LoadCardAchievement(infos);
    }

    public CardAchievementInfo InitCardAchievement(XmlNode xNode) => XmlLinqConversion.Deserialize<CardAchievementInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public CardAchievementInfo[] Get(bool getNew) => !getNew ? this.CardAchievement.ToArray() : this.NewCardAchievement.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      CardAchievementInfo[] cardAchievements = this.GetCardAchievements(isNew);
      foreach (CardAchievementInfo cardAchievementInfo in cardAchievements)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (CardAchievementMgr.FindCardAchievement(cardAchievementInfo.AchievementID) == null)
            produceBussiness.AddCardAchievement(cardAchievementInfo);
          else
            produceBussiness.UpdateCardAchievement(cardAchievementInfo);
        }
      }
      if (cardAchievements.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) cardAchievements.Length));
      this.Load();
      return true;
    }

    public bool ImportSelected(string ids, ref StringBuilder sb)
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        string str = ids;
        char[] chArray = new char[1]{ ',' };
        foreach (string s in str.Split(chArray))
        {
          try
          {
            CardAchievementInfo cardAchievement = this.FindCardAchievement(int.Parse(s));
            if (cardAchievement != null)
            {
              if (CardAchievementMgr.FindCardAchievement(cardAchievement.AchievementID) == null)
                produceBussiness.AddCardAchievement(cardAchievement);
              else
                produceBussiness.UpdateCardAchievement(cardAchievement);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) cardAchievement.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) cardAchievement.Name));
          }
          catch (Exception ex)
          {
            sb.Append(ex.ToString());
          }
        }
        this.Load();
      }
      return true;
    }

    public bool SaveToXml(string name, ref StringBuilder sb)
    {
      bool flag;
      if (this.XmlDocument != null)
      {
        string compressXml1 = Functions.CreateCompressXml(this.XmlDocument, name, true);
        string compressXml2 = Functions.CreateCompressXml(this.XmlDocument, name + "_out", false);
        sb.Append(StaticFunction.GetTranslation("XMLController.SaveToXml.Success", (object) compressXml1, (object) compressXml2, (object) AppSettings.SaveFilePatch));
        flag = true;
      }
      else
      {
        sb.Append(StaticFunction.GetTranslation("XMLController.SaveToXml.Fail", (object) name));
        flag = false;
      }
      return flag;
    }

    public CardAchievementModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, CardAchievementInfo>();
      this.dictionary_1 = new Dictionary<int, CardAchievementInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
