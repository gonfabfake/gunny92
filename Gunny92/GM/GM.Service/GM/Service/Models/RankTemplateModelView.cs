// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.RankTemplateModelView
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
  public class RankTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, RankTemplateInfo> dictionary_0;
    private Dictionary<int, RankTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<RankTemplateInfo> RankTemplate => this.dictionary_0.Values.ToList<RankTemplateInfo>();

    public List<RankTemplateInfo> NewRankTemplate => this.dictionary_1.Values.ToList<RankTemplateInfo>();

    public void ResetRankTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadRankTemplate(List<RankTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, RankTemplateInfo> dictionary_2 = new Dictionary<int, RankTemplateInfo>();
        Dictionary<int, RankTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, RankTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, RankTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, RankTemplateInfo> method_0(
      List<RankTemplateInfo> J3kxgIlN5C54s0Tfj1,
      ref Dictionary<int, RankTemplateInfo> dictionary_2)
    {
      Dictionary<int, RankTemplateInfo> dictionary = new Dictionary<int, RankTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (RankTemplateInfo rankTemplateInfo in J3kxgIlN5C54s0Tfj1)
        {
          if (!dictionary.ContainsKey(rankTemplateInfo.ID))
          {
            if (RankTemplateMgr.FindRankTemplate(rankTemplateInfo.ID) == null)
              dictionary_2.Add(rankTemplateInfo.ID, rankTemplateInfo);
            dictionary.Add(rankTemplateInfo.ID, rankTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public RankTemplateInfo[] GetRankTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<RankTemplateInfo>() : this.dictionary_1.Values.ToArray<RankTemplateInfo>();

    public RankTemplateInfo FindRankTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (RankTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.RankTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetRankTemplate(url);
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
      RankTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<RankTemplateInfo> infos = new List<RankTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        RankTemplateInfo rankTemplateInfo = this.InitRankTemplate(xNode);
        if (rankTemplateInfo != null)
          infos.Add(rankTemplateInfo);
      }
      this.LoadRankTemplate(infos);
    }

    public RankTemplateInfo InitRankTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<RankTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public RankTemplateInfo[] Get(bool getNew) => !getNew ? this.RankTemplate.ToArray() : this.NewRankTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      RankTemplateInfo[] rankTemplates = this.GetRankTemplates(isNew);
      foreach (RankTemplateInfo rankTemplateInfo in rankTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (RankTemplateMgr.FindRankTemplate(rankTemplateInfo.Rank) == null)
            produceBussiness.AddRankTemplate(rankTemplateInfo);
          else
            produceBussiness.UpdateRankTemplate(rankTemplateInfo);
        }
      }
      if (rankTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) rankTemplates.Length));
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
            RankTemplateInfo rankTemplate = this.FindRankTemplate(int.Parse(s));
            if (rankTemplate != null)
            {
              if (RankTemplateMgr.FindRankTemplate(rankTemplate.Rank) == null)
                produceBussiness.AddRankTemplate(rankTemplate);
              else
                produceBussiness.UpdateRankTemplate(rankTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) rankTemplate.Rank));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) rankTemplate.Rank));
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

    public RankTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, RankTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, RankTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
