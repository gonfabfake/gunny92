// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.GuardCoreTemplateModelView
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
  public class GuardCoreTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, GuardCoreTemplateInfo> dictionary_0;
    private Dictionary<int, GuardCoreTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<GuardCoreTemplateInfo> GuardCoreTemplate => this.dictionary_0.Values.ToList<GuardCoreTemplateInfo>();

    public List<GuardCoreTemplateInfo> NewGuardCoreTemplate => this.dictionary_1.Values.ToList<GuardCoreTemplateInfo>();

    public void ResetGuardCoreTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadGuardCoreTemplate(List<GuardCoreTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, GuardCoreTemplateInfo> dictionary_2 = new Dictionary<int, GuardCoreTemplateInfo>();
        Dictionary<int, GuardCoreTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, GuardCoreTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, GuardCoreTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, GuardCoreTemplateInfo> method_0(
      List<GuardCoreTemplateInfo> gw8PsbWnKQIaDDZZ8G,
      ref Dictionary<int, GuardCoreTemplateInfo> dictionary_2)
    {
      Dictionary<int, GuardCoreTemplateInfo> dictionary = new Dictionary<int, GuardCoreTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (GuardCoreTemplateInfo coreTemplateInfo in gw8PsbWnKQIaDDZZ8G)
        {
          if (!dictionary.ContainsKey(coreTemplateInfo.ID))
          {
            if (GuardCoreTemplateMgr.FindGuardCoreTemplate(coreTemplateInfo.ID) == null)
              dictionary_2.Add(coreTemplateInfo.ID, coreTemplateInfo);
            dictionary.Add(coreTemplateInfo.ID, coreTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public GuardCoreTemplateInfo[] GetGuardCoreTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<GuardCoreTemplateInfo>() : this.dictionary_1.Values.ToArray<GuardCoreTemplateInfo>();

    public GuardCoreTemplateInfo FindGuardCoreTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (GuardCoreTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.GuardCoreTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetGuardCoreTemplate(url);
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
      GuardCoreTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<GuardCoreTemplateInfo> infos = new List<GuardCoreTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        GuardCoreTemplateInfo coreTemplateInfo = this.InitGuardCoreTemplate(xNode);
        if (coreTemplateInfo != null)
          infos.Add(coreTemplateInfo);
      }
      this.LoadGuardCoreTemplate(infos);
    }

    public GuardCoreTemplateInfo InitGuardCoreTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<GuardCoreTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public GuardCoreTemplateInfo[] Get(bool getNew) => !getNew ? this.GuardCoreTemplate.ToArray() : this.NewGuardCoreTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      GuardCoreTemplateInfo[] guardCoreTemplates = this.GetGuardCoreTemplates(isNew);
      foreach (GuardCoreTemplateInfo coreTemplateInfo in guardCoreTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (GuardCoreTemplateMgr.FindGuardCoreTemplate(coreTemplateInfo.ID) == null)
            produceBussiness.AddGuardCoreTemplate(coreTemplateInfo);
          else
            produceBussiness.UpdateGuardCoreTemplate(coreTemplateInfo);
        }
      }
      if (guardCoreTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) guardCoreTemplates.Length));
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
            GuardCoreTemplateInfo guardCoreTemplate = this.FindGuardCoreTemplate(int.Parse(s));
            if (guardCoreTemplate != null)
            {
              if (GuardCoreTemplateMgr.FindGuardCoreTemplate(guardCoreTemplate.ID) == null)
                produceBussiness.AddGuardCoreTemplate(guardCoreTemplate);
              else
                produceBussiness.UpdateGuardCoreTemplate(guardCoreTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) guardCoreTemplate.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) guardCoreTemplate.Name));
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

    public GuardCoreTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, GuardCoreTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, GuardCoreTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
