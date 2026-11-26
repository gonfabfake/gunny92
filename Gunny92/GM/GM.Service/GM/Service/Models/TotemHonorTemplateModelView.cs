// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.TotemHonorTemplateModelView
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
  public class TotemHonorTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, TotemHonorTemplateInfo> dictionary_0;
    private Dictionary<int, TotemHonorTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<TotemHonorTemplateInfo> TotemHonorTemplate => this.dictionary_0.Values.ToList<TotemHonorTemplateInfo>();

    public List<TotemHonorTemplateInfo> NewTotemHonorTemplate => this.dictionary_1.Values.ToList<TotemHonorTemplateInfo>();

    public void ResetTotemHonorTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadTotemHonorTemplate(List<TotemHonorTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, TotemHonorTemplateInfo> dictionary_2 = new Dictionary<int, TotemHonorTemplateInfo>();
        Dictionary<int, TotemHonorTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, TotemHonorTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, TotemHonorTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, TotemHonorTemplateInfo> method_0(
      List<TotemHonorTemplateInfo> gU6cugkskrUcjsNdVmx,
      ref Dictionary<int, TotemHonorTemplateInfo> dictionary_2)
    {
      Dictionary<int, TotemHonorTemplateInfo> dictionary = new Dictionary<int, TotemHonorTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (TotemHonorTemplateInfo honorTemplateInfo in gU6cugkskrUcjsNdVmx)
        {
          if (!dictionary.ContainsKey(honorTemplateInfo.ID))
          {
            if (TotemHonorTemplateMgr.FindTotemHonorTemplate(honorTemplateInfo.ID) == null)
              dictionary_2.Add(honorTemplateInfo.ID, honorTemplateInfo);
            dictionary.Add(honorTemplateInfo.ID, honorTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public TotemHonorTemplateInfo[] GetTotemHonorTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<TotemHonorTemplateInfo>() : this.dictionary_1.Values.ToArray<TotemHonorTemplateInfo>();

    public TotemHonorTemplateInfo FindTotemHonorTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (TotemHonorTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.TotemHonorTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetTotemHonorTemplate(url);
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
      TotemHonorTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<TotemHonorTemplateInfo> infos = new List<TotemHonorTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        TotemHonorTemplateInfo honorTemplateInfo = this.InitTotemHonorTemplate(xNode);
        if (honorTemplateInfo != null)
          infos.Add(honorTemplateInfo);
      }
      this.LoadTotemHonorTemplate(infos);
    }

    public TotemHonorTemplateInfo InitTotemHonorTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<TotemHonorTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public TotemHonorTemplateInfo[] Get(bool getNew) => !getNew ? this.TotemHonorTemplate.ToArray() : this.NewTotemHonorTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      TotemHonorTemplateInfo[] totemHonorTemplates = this.GetTotemHonorTemplates(isNew);
      foreach (TotemHonorTemplateInfo honorTemplateInfo in totemHonorTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (TotemHonorTemplateMgr.FindTotemHonorTemplate(honorTemplateInfo.ID) == null)
            produceBussiness.AddTotemHonorTemplate(honorTemplateInfo);
          else
            produceBussiness.UpdateTotemHonorTemplate(honorTemplateInfo);
        }
      }
      if (totemHonorTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) totemHonorTemplates.Length));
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
            TotemHonorTemplateInfo totemHonorTemplate = this.FindTotemHonorTemplate(int.Parse(s));
            if (totemHonorTemplate != null)
            {
              if (TotemHonorTemplateMgr.FindTotemHonorTemplate(totemHonorTemplate.ID) == null)
                produceBussiness.AddTotemHonorTemplate(totemHonorTemplate);
              else
                produceBussiness.UpdateTotemHonorTemplate(totemHonorTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) totemHonorTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) totemHonorTemplate.ID));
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

    public TotemHonorTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, TotemHonorTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, TotemHonorTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
