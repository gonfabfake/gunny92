// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.EveryDayActiveRewardTemplateModelView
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
  public class EveryDayActiveRewardTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary_0;
    private Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<EveryDayActiveRewardTemplateInfo> EveryDayActiveRewardTemplate => this.dictionary_0.Values.ToList<EveryDayActiveRewardTemplateInfo>();

    public List<EveryDayActiveRewardTemplateInfo> NewEveryDayActiveRewardTemplate => this.dictionary_1.Values.ToList<EveryDayActiveRewardTemplateInfo>();

    public void ResetEveryDayActiveRewardTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadEveryDayActiveRewardTemplate(List<EveryDayActiveRewardTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary_2 = new Dictionary<int, EveryDayActiveRewardTemplateInfo>();
        Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, EveryDayActiveRewardTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, EveryDayActiveRewardTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, EveryDayActiveRewardTemplateInfo> method_0(
      List<EveryDayActiveRewardTemplateInfo> jeTlemofhewDhnYilX,
      ref Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary_2)
    {
      Dictionary<int, EveryDayActiveRewardTemplateInfo> dictionary = new Dictionary<int, EveryDayActiveRewardTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (EveryDayActiveRewardTemplateInfo rewardTemplateInfo in jeTlemofhewDhnYilX)
        {
          if (!dictionary.ContainsKey(rewardTemplateInfo.ID))
          {
            if (EveryDayActiveRewardTemplateMgr.FindEveryDayActiveRewardTemplate(rewardTemplateInfo.ID) == null)
              dictionary_2.Add(rewardTemplateInfo.ID, rewardTemplateInfo);
            dictionary.Add(rewardTemplateInfo.ID, rewardTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public EveryDayActiveRewardTemplateInfo[] GetEveryDayActiveRewardTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<EveryDayActiveRewardTemplateInfo>() : this.dictionary_1.Values.ToArray<EveryDayActiveRewardTemplateInfo>();
    }

    public EveryDayActiveRewardTemplateInfo FindEveryDayActiveRewardTemplate(
      int id)
    {
      return !this.dictionary_0.ContainsKey(id) ? (EveryDayActiveRewardTemplateInfo) null : this.dictionary_0[id];
    }

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.EveryDayActiveRewardTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetEveryDayActiveRewardTemplate(url);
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
      EveryDayActiveRewardTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<EveryDayActiveRewardTemplateInfo> infos = new List<EveryDayActiveRewardTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        EveryDayActiveRewardTemplateInfo rewardTemplateInfo = this.InitEveryDayActiveRewardTemplate(xNode);
        if (rewardTemplateInfo != null)
          infos.Add(rewardTemplateInfo);
      }
      this.LoadEveryDayActiveRewardTemplate(infos);
    }

    public EveryDayActiveRewardTemplateInfo InitEveryDayActiveRewardTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<EveryDayActiveRewardTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public EveryDayActiveRewardTemplateInfo[] Get(bool getNew) => !getNew ? this.EveryDayActiveRewardTemplate.ToArray() : this.NewEveryDayActiveRewardTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      EveryDayActiveRewardTemplateInfo[] activeRewardTemplates = this.GetEveryDayActiveRewardTemplates(isNew);
      foreach (EveryDayActiveRewardTemplateInfo rewardTemplateInfo in activeRewardTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (EveryDayActiveRewardTemplateMgr.FindEveryDayActiveRewardTemplate(rewardTemplateInfo.ID) == null)
            produceBussiness.AddEveryDayActiveRewardTemplate(rewardTemplateInfo);
          else
            produceBussiness.UpdateEveryDayActiveRewardTemplate(rewardTemplateInfo);
        }
      }
      if (activeRewardTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) activeRewardTemplates.Length));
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
            EveryDayActiveRewardTemplateInfo activeRewardTemplate = this.FindEveryDayActiveRewardTemplate(int.Parse(s));
            if (activeRewardTemplate != null)
            {
              if (EveryDayActiveRewardTemplateMgr.FindEveryDayActiveRewardTemplate(activeRewardTemplate.ID) == null)
                produceBussiness.AddEveryDayActiveRewardTemplate(activeRewardTemplate);
              else
                produceBussiness.UpdateEveryDayActiveRewardTemplate(activeRewardTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) activeRewardTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) activeRewardTemplate.ID));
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

    public EveryDayActiveRewardTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, EveryDayActiveRewardTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, EveryDayActiveRewardTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
