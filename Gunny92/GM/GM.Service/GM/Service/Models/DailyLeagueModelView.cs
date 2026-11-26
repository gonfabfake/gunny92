// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.DailyLeagueModelView
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models.GroupModels;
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
  public class DailyLeagueModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, DailyLeagueGroupModel> dictionary_0;
    private Dictionary<int, DailyLeagueGroupModel> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<DailyLeagueGroupModel> DailyLeagueRewardItem => this.dictionary_0.Values.ToList<DailyLeagueGroupModel>();

    public List<DailyLeagueGroupModel> NewDailyLeagueRewardItem => this.dictionary_1.Values.ToList<DailyLeagueGroupModel>();

    public void ResetDailyLeagueRewardItem(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadDailyLeagueRewardItem(List<DailyLeagueGroupModel> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, DailyLeagueGroupModel> dictionary_2 = new Dictionary<int, DailyLeagueGroupModel>();
        Dictionary<int, DailyLeagueGroupModel> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, DailyLeagueGroupModel>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, DailyLeagueGroupModel>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, DailyLeagueGroupModel> method_0(
      List<DailyLeagueGroupModel> uyxOGhhhXWO1QmZOWy,
      ref Dictionary<int, DailyLeagueGroupModel> dictionary_2)
    {
      Dictionary<int, DailyLeagueGroupModel> dictionary = new Dictionary<int, DailyLeagueGroupModel>();
      using (new ProduceBussiness())
      {
        foreach (DailyLeagueGroupModel leagueGroupModel in uyxOGhhhXWO1QmZOWy)
        {
          if (!dictionary.ContainsKey(leagueGroupModel.League.Class))
          {
            if (DailyLeagueMgr.FindDailyLeague(leagueGroupModel.League.Class) == null)
              dictionary_2.Add(leagueGroupModel.League.Class, leagueGroupModel);
            dictionary.Add(leagueGroupModel.League.Class, leagueGroupModel);
          }
        }
      }
      return dictionary;
    }

    public DailyLeagueGroupModel[] GetDailyLeagueRewardItems(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<DailyLeagueGroupModel>() : this.dictionary_1.Values.ToArray<DailyLeagueGroupModel>();

    public DailyLeagueGroupModel FindDailyLeagueRewardItem(int id) => !this.dictionary_0.ContainsKey(id) ? (DailyLeagueGroupModel) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.DailyLeagueRewardItem.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetDailyLeagueRewardItem(url);
      url = xml.IndexOf("ashx", StringComparison.Ordinal) <= 0 ? url + xml + ".xml" : url + xml;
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
      DailyLeagueMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<DailyLeagueGroupModel> infos = new List<DailyLeagueGroupModel>();
      int num1 = 0;
      int num2 = 0;
      foreach (XmlNode xNode in xmlNodeList)
      {
        DailyLeagueGroupModel leagueGroupModel = new DailyLeagueGroupModel()
        {
          League = this.InitDailyLeagueRewardGroup(xNode),
          Awards = new List<DailyLeagueRewardItemInfo>()
        };
        if (num1 < leagueGroupModel.League.Grade)
        {
          num1 = leagueGroupModel.League.Grade;
          num2 = 0;
        }
        ++num2;
        leagueGroupModel.League.Rank = num2;
        foreach (XmlNode childNode in xNode.ChildNodes)
        {
          DailyLeagueRewardItemInfo leagueRewardItemInfo = this.InitDailyLeagueRewardItem(childNode);
          leagueRewardItemInfo.GroupId = leagueGroupModel.League.Class;
          leagueGroupModel.Awards.Add(leagueRewardItemInfo);
        }
        infos.Add(leagueGroupModel);
      }
      this.LoadDailyLeagueRewardItem(infos);
    }

    public DailyLeagueRewardGroupInfo InitDailyLeagueRewardGroup(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<DailyLeagueRewardGroupInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public DailyLeagueRewardItemInfo InitDailyLeagueRewardItem(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<DailyLeagueRewardItemInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public DailyLeagueGroupModel[] Get(bool getNew) => !getNew ? this.DailyLeagueRewardItem.ToArray() : this.NewDailyLeagueRewardItem.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      DailyLeagueGroupModel[] leagueRewardItems = this.GetDailyLeagueRewardItems(isNew);
      foreach (DailyLeagueGroupModel leagueGroupModel in leagueRewardItems)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (DailyLeagueMgr.FindDailyLeague(leagueGroupModel.League.Class) == null)
          {
            produceBussiness.AddDailyLeagueRewardGroup(leagueGroupModel.League);
            foreach (DailyLeagueRewardItemInfo award in leagueGroupModel.Awards)
              produceBussiness.AddDailyLeagueRewardItem(award);
          }
          else
          {
            produceBussiness.UpdateDailyLeagueRewardGroup(leagueGroupModel.League);
            foreach (DailyLeagueRewardItemInfo award in leagueGroupModel.Awards)
              produceBussiness.UpdateDailyLeagueRewardItem(award);
          }
        }
      }
      if (leagueRewardItems.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) leagueRewardItems.Length));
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
            DailyLeagueGroupModel leagueRewardItem = this.FindDailyLeagueRewardItem(int.Parse(s));
            if (leagueRewardItem != null)
            {
              if (DailyLeagueMgr.FindDailyLeague(leagueRewardItem.League.Class) == null)
              {
                produceBussiness.AddDailyLeagueRewardGroup(leagueRewardItem.League);
                foreach (DailyLeagueRewardItemInfo award in leagueRewardItem.Awards)
                  produceBussiness.AddDailyLeagueRewardItem(award);
              }
              else
              {
                produceBussiness.UpdateDailyLeagueRewardGroup(leagueRewardItem.League);
                foreach (DailyLeagueRewardItemInfo award in leagueRewardItem.Awards)
                  produceBussiness.UpdateDailyLeagueRewardItem(award);
              }
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) leagueRewardItem.League.Class));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) s));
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

    public DailyLeagueModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, DailyLeagueGroupModel>();
      this.dictionary_1 = new Dictionary<int, DailyLeagueGroupModel>();
      // ISSUE: explicit constructor call
      
    }
  }
}
