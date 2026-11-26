// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.SuitTemplateModelView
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
  public class SuitTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, SuitTemplateInfo> dictionary_0;
    private Dictionary<int, SuitTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<SuitTemplateInfo> SuitTemplate => this.dictionary_0.Values.ToList<SuitTemplateInfo>();

    public List<SuitTemplateInfo> NewSuitTemplate => this.dictionary_1.Values.ToList<SuitTemplateInfo>();

    public void ResetSuitTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadSuitTemplate(List<SuitTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, SuitTemplateInfo> dictionary_2 = new Dictionary<int, SuitTemplateInfo>();
        Dictionary<int, SuitTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, SuitTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, SuitTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, SuitTemplateInfo> method_0(
      List<SuitTemplateInfo> QUwrMWk927AXMH3Fcc6,
      ref Dictionary<int, SuitTemplateInfo> dictionary_2)
    {
      Dictionary<int, SuitTemplateInfo> dictionary = new Dictionary<int, SuitTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (SuitTemplateInfo suitTemplateInfo in QUwrMWk927AXMH3Fcc6)
        {
          if (!dictionary.ContainsKey(suitTemplateInfo.SuitId))
          {
            if (SuitTemplateMgr.FindSuitTemplate(suitTemplateInfo.SuitId) == null)
              dictionary_2.Add(suitTemplateInfo.SuitId, suitTemplateInfo);
            dictionary.Add(suitTemplateInfo.SuitId, suitTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public SuitTemplateInfo[] GetSuitTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<SuitTemplateInfo>() : this.dictionary_1.Values.ToArray<SuitTemplateInfo>();

    public SuitTemplateInfo FindSuitTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (SuitTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.SuitTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetSuitTemplate(url);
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
      SuitTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<SuitTemplateInfo> infos = new List<SuitTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        SuitTemplateInfo suitTemplateInfo = this.InitSuitTemplate(xNode);
        if (suitTemplateInfo != null)
          infos.Add(suitTemplateInfo);
      }
      this.LoadSuitTemplate(infos);
    }

    public SuitTemplateInfo InitSuitTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<SuitTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public SuitTemplateInfo[] Get(bool getNew) => !getNew ? this.SuitTemplate.ToArray() : this.NewSuitTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      SuitTemplateInfo[] suitTemplates = this.GetSuitTemplates(isNew);
      foreach (SuitTemplateInfo suitTemplateInfo in suitTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (SuitTemplateMgr.FindSuitTemplate(suitTemplateInfo.SuitId) == null)
            produceBussiness.AddSuitTemplate(suitTemplateInfo);
          else
            produceBussiness.UpdateSuitTemplate(suitTemplateInfo);
        }
      }
      if (suitTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) suitTemplates.Length));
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
            SuitTemplateInfo suitTemplate = this.FindSuitTemplate(int.Parse(s));
            if (suitTemplate != null)
            {
              if (SuitTemplateMgr.FindSuitTemplate(suitTemplate.SuitId) == null)
                produceBussiness.AddSuitTemplate(suitTemplate);
              else
                produceBussiness.UpdateSuitTemplate(suitTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) suitTemplate.SuitName));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) suitTemplate.SuitName));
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

    public SuitTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, SuitTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, SuitTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
