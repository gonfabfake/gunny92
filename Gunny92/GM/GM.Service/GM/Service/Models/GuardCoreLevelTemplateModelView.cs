// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.GuardCoreLevelTemplateModelView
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
  public class GuardCoreLevelTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, GuardCoreLevelTemplateInfo> dictionary_0;
    private Dictionary<int, GuardCoreLevelTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<GuardCoreLevelTemplateInfo> GuardCoreLevelTemplate => this.dictionary_0.Values.ToList<GuardCoreLevelTemplateInfo>();

    public List<GuardCoreLevelTemplateInfo> NewGuardCoreLevelTemplate => this.dictionary_1.Values.ToList<GuardCoreLevelTemplateInfo>();

    public void ResetGuardCoreLevelTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadGuardCoreLevelTemplate(List<GuardCoreLevelTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, GuardCoreLevelTemplateInfo> dictionary_2 = new Dictionary<int, GuardCoreLevelTemplateInfo>();
        Dictionary<int, GuardCoreLevelTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, GuardCoreLevelTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, GuardCoreLevelTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, GuardCoreLevelTemplateInfo> method_0(
      List<GuardCoreLevelTemplateInfo> QrN5JdcC3mfIf9HHjC,
      ref Dictionary<int, GuardCoreLevelTemplateInfo> dictionary_2)
    {
      Dictionary<int, GuardCoreLevelTemplateInfo> dictionary = new Dictionary<int, GuardCoreLevelTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (GuardCoreLevelTemplateInfo levelTemplateInfo in QrN5JdcC3mfIf9HHjC)
        {
          if (!dictionary.ContainsKey(levelTemplateInfo.Grade))
          {
            if (GuardCoreLevelTemplateMgr.FindGuardCoreLevelTemplate(levelTemplateInfo.Grade) == null)
              dictionary_2.Add(levelTemplateInfo.Grade, levelTemplateInfo);
            dictionary.Add(levelTemplateInfo.Grade, levelTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public GuardCoreLevelTemplateInfo[] GetGuardCoreLevelTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<GuardCoreLevelTemplateInfo>() : this.dictionary_1.Values.ToArray<GuardCoreLevelTemplateInfo>();
    }

    public GuardCoreLevelTemplateInfo FindGuardCoreLevelTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (GuardCoreLevelTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.GuardCoreLevelTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetGuardCoreLevelTemplate(url);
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
      GuardCoreLevelTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<GuardCoreLevelTemplateInfo> infos = new List<GuardCoreLevelTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        GuardCoreLevelTemplateInfo levelTemplateInfo = this.InitGuardCoreLevelTemplate(xNode);
        if (levelTemplateInfo != null)
          infos.Add(levelTemplateInfo);
      }
      this.LoadGuardCoreLevelTemplate(infos);
    }

    public GuardCoreLevelTemplateInfo InitGuardCoreLevelTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<GuardCoreLevelTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public GuardCoreLevelTemplateInfo[] Get(bool getNew) => !getNew ? this.GuardCoreLevelTemplate.ToArray() : this.NewGuardCoreLevelTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      GuardCoreLevelTemplateInfo[] coreLevelTemplates = this.GetGuardCoreLevelTemplates(isNew);
      foreach (GuardCoreLevelTemplateInfo levelTemplateInfo in coreLevelTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (GuardCoreLevelTemplateMgr.FindGuardCoreLevelTemplate(levelTemplateInfo.Grade) == null)
            produceBussiness.AddGuardCoreLevelTemplate(levelTemplateInfo);
          else
            produceBussiness.UpdateGuardCoreLevelTemplate(levelTemplateInfo);
        }
      }
      if (coreLevelTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) coreLevelTemplates.Length));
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
            GuardCoreLevelTemplateInfo coreLevelTemplate = this.FindGuardCoreLevelTemplate(int.Parse(s));
            if (coreLevelTemplate != null)
            {
              if (GuardCoreLevelTemplateMgr.FindGuardCoreLevelTemplate(coreLevelTemplate.Grade) == null)
                produceBussiness.AddGuardCoreLevelTemplate(coreLevelTemplate);
              else
                produceBussiness.UpdateGuardCoreLevelTemplate(coreLevelTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) coreLevelTemplate.Grade));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) coreLevelTemplate.Grade));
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

    public GuardCoreLevelTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, GuardCoreLevelTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, GuardCoreLevelTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
