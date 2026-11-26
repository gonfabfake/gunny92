// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.FairBattleRewardModelView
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
  public class FairBattleRewardModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, FairBattleRewardInfo> dictionary_0;
    private Dictionary<int, FairBattleRewardInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<FairBattleRewardInfo> FairBattleReward => this.dictionary_0.Values.ToList<FairBattleRewardInfo>();

    public List<FairBattleRewardInfo> NewFairBattleReward => this.dictionary_1.Values.ToList<FairBattleRewardInfo>();

    public void ResetFairBattleReward(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadFairBattleReward(List<FairBattleRewardInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, FairBattleRewardInfo> dictionary_2 = new Dictionary<int, FairBattleRewardInfo>();
        Dictionary<int, FairBattleRewardInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, FairBattleRewardInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, FairBattleRewardInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, FairBattleRewardInfo> method_0(
      List<FairBattleRewardInfo> X35M4At0ERbPJ5rjXK,
      ref Dictionary<int, FairBattleRewardInfo> dictionary_2)
    {
      Dictionary<int, FairBattleRewardInfo> dictionary = new Dictionary<int, FairBattleRewardInfo>();
      using (new ProduceBussiness())
      {
        foreach (FairBattleRewardInfo battleRewardInfo in X35M4At0ERbPJ5rjXK)
        {
          if (!dictionary.ContainsKey(battleRewardInfo.Level))
          {
            if (FairBattleRewardMgr.FindFairBattleReward(battleRewardInfo.Level) == null)
              dictionary_2.Add(battleRewardInfo.Level, battleRewardInfo);
            dictionary.Add(battleRewardInfo.Level, battleRewardInfo);
          }
        }
      }
      return dictionary;
    }

    public FairBattleRewardInfo[] GetFairBattleRewards(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<FairBattleRewardInfo>() : this.dictionary_1.Values.ToArray<FairBattleRewardInfo>();

    public FairBattleRewardInfo FindFairBattleReward(int id) => !this.dictionary_0.ContainsKey(id) ? (FairBattleRewardInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.FairBattleReward.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetFairBattleReward(url);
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
      FairBattleRewardMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<FairBattleRewardInfo> infos = new List<FairBattleRewardInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        FairBattleRewardInfo battleRewardInfo = this.InitFairBattleReward(xNode);
        if (battleRewardInfo != null)
          infos.Add(battleRewardInfo);
      }
      this.LoadFairBattleReward(infos);
    }

    public FairBattleRewardInfo InitFairBattleReward(XmlNode xNode) => XmlLinqConversion.Deserialize<FairBattleRewardInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public FairBattleRewardInfo[] Get(bool getNew) => !getNew ? this.FairBattleReward.ToArray() : this.NewFairBattleReward.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      FairBattleRewardInfo[] fairBattleRewards = this.GetFairBattleRewards(isNew);
      foreach (FairBattleRewardInfo battleRewardInfo in fairBattleRewards)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (FairBattleRewardMgr.FindFairBattleReward(battleRewardInfo.Level) == null)
            produceBussiness.AddFairBattleReward(battleRewardInfo);
          else
            produceBussiness.UpdateFairBattleReward(battleRewardInfo);
        }
      }
      if (fairBattleRewards.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) fairBattleRewards.Length));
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
            FairBattleRewardInfo fairBattleReward = this.FindFairBattleReward(int.Parse(s));
            if (fairBattleReward != null)
            {
              if (FairBattleRewardMgr.FindFairBattleReward(fairBattleReward.Level) == null)
                produceBussiness.AddFairBattleReward(fairBattleReward);
              else
                produceBussiness.UpdateFairBattleReward(fairBattleReward);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) fairBattleReward.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) fairBattleReward.Name));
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

    public FairBattleRewardModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, FairBattleRewardInfo>();
      this.dictionary_1 = new Dictionary<int, FairBattleRewardInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
