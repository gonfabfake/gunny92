// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MaxLevelTemplateModelView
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
  public class MaxLevelTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MaxLevelTemplateInfo> dictionary_0;
    private Dictionary<int, MaxLevelTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MaxLevelTemplateInfo> MaxLevelTemplate => this.dictionary_0.Values.ToList<MaxLevelTemplateInfo>();

    public List<MaxLevelTemplateInfo> NewMaxLevelTemplate => this.dictionary_1.Values.ToList<MaxLevelTemplateInfo>();

    public void ResetMaxLevelTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMaxLevelTemplate(List<MaxLevelTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MaxLevelTemplateInfo> dictionary_2 = new Dictionary<int, MaxLevelTemplateInfo>();
        Dictionary<int, MaxLevelTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MaxLevelTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MaxLevelTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MaxLevelTemplateInfo> method_0(
      List<MaxLevelTemplateInfo> WJjmw2qEcSYSNM2bLi,
      ref Dictionary<int, MaxLevelTemplateInfo> dictionary_2)
    {
      Dictionary<int, MaxLevelTemplateInfo> dictionary = new Dictionary<int, MaxLevelTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MaxLevelTemplateInfo levelTemplateInfo in WJjmw2qEcSYSNM2bLi)
        {
          if (!dictionary.ContainsKey(levelTemplateInfo.Level))
          {
            if (MaxLevelTemplateMgr.FindMaxLevelTemplate(levelTemplateInfo.Level) == null)
              dictionary_2.Add(levelTemplateInfo.Level, levelTemplateInfo);
            dictionary.Add(levelTemplateInfo.Level, levelTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MaxLevelTemplateInfo[] GetMaxLevelTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MaxLevelTemplateInfo>() : this.dictionary_1.Values.ToArray<MaxLevelTemplateInfo>();

    public MaxLevelTemplateInfo FindMaxLevelTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (MaxLevelTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MaxLevelTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMaxLevelTemplate(url);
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
      MaxLevelTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MaxLevelTemplateInfo> infos = new List<MaxLevelTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MaxLevelTemplateInfo levelTemplateInfo = this.InitMaxLevelTemplate(xNode);
        if (levelTemplateInfo != null)
          infos.Add(levelTemplateInfo);
      }
      this.LoadMaxLevelTemplate(infos);
    }

    public MaxLevelTemplateInfo InitMaxLevelTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<MaxLevelTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MaxLevelTemplateInfo[] Get(bool getNew) => !getNew ? this.MaxLevelTemplate.ToArray() : this.NewMaxLevelTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MaxLevelTemplateInfo[] maxLevelTemplates = this.GetMaxLevelTemplates(isNew);
      foreach (MaxLevelTemplateInfo levelTemplateInfo in maxLevelTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MaxLevelTemplateMgr.FindMaxLevelTemplate(levelTemplateInfo.Level) == null)
            produceBussiness.AddMaxLevelTemplate(levelTemplateInfo);
          else
            produceBussiness.UpdateMaxLevelTemplate(levelTemplateInfo);
        }
      }
      if (maxLevelTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) maxLevelTemplates.Length));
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
            MaxLevelTemplateInfo maxLevelTemplate = this.FindMaxLevelTemplate(int.Parse(s));
            if (maxLevelTemplate != null)
            {
              if (MaxLevelTemplateMgr.FindMaxLevelTemplate(maxLevelTemplate.Level) == null)
                produceBussiness.AddMaxLevelTemplate(maxLevelTemplate);
              else
                produceBussiness.UpdateMaxLevelTemplate(maxLevelTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) maxLevelTemplate.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) maxLevelTemplate.Level));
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

    public MaxLevelTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MaxLevelTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MaxLevelTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
