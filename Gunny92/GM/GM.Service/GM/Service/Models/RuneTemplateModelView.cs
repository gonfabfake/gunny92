// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.RuneTemplateModelView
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
  public class RuneTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, RuneTemplateInfo> dictionary_0;
    private Dictionary<int, RuneTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<RuneTemplateInfo> RuneTemplate => this.dictionary_0.Values.ToList<RuneTemplateInfo>();

    public List<RuneTemplateInfo> NewRuneTemplate => this.dictionary_1.Values.ToList<RuneTemplateInfo>();

    public void ResetRuneTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadRuneTemplate(List<RuneTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, RuneTemplateInfo> dictionary_2 = new Dictionary<int, RuneTemplateInfo>();
        Dictionary<int, RuneTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, RuneTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, RuneTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, RuneTemplateInfo> method_0(
      List<RuneTemplateInfo> QWjChYk4yJd2EVZHILR,
      ref Dictionary<int, RuneTemplateInfo> dictionary_2)
    {
      Dictionary<int, RuneTemplateInfo> dictionary = new Dictionary<int, RuneTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (RuneTemplateInfo runeTemplateInfo in QWjChYk4yJd2EVZHILR)
        {
          if (!dictionary.ContainsKey(runeTemplateInfo.TemplateID))
          {
            if (RuneTemplateMgr.FindRuneTemplate(runeTemplateInfo.TemplateID) == null)
              dictionary_2.Add(runeTemplateInfo.TemplateID, runeTemplateInfo);
            dictionary.Add(runeTemplateInfo.TemplateID, runeTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public RuneTemplateInfo[] GetRuneTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<RuneTemplateInfo>() : this.dictionary_1.Values.ToArray<RuneTemplateInfo>();

    public RuneTemplateInfo FindRuneTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (RuneTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.RuneTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetRuneTemplate(url);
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
      RuneTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<RuneTemplateInfo> infos = new List<RuneTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList[0])
      {
        RuneTemplateInfo runeTemplateInfo = this.InitRuneTemplate(xNode);
        if (runeTemplateInfo != null)
          infos.Add(runeTemplateInfo);
      }
      this.LoadRuneTemplate(infos);
    }

    public RuneTemplateInfo InitRuneTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<RuneTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public RuneTemplateInfo[] Get(bool getNew) => !getNew ? this.RuneTemplate.ToArray() : this.NewRuneTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      RuneTemplateInfo[] runeTemplates = this.GetRuneTemplates(isNew);
      foreach (RuneTemplateInfo runeTemplateInfo in runeTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (RuneTemplateMgr.FindRuneTemplate(runeTemplateInfo.TemplateID) == null)
            produceBussiness.AddRuneTemplate(runeTemplateInfo);
          else
            produceBussiness.UpdateRuneTemplate(runeTemplateInfo);
        }
      }
      if (runeTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) runeTemplates.Length));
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
            RuneTemplateInfo runeTemplate = this.FindRuneTemplate(int.Parse(s));
            if (runeTemplate != null)
            {
              if (RuneTemplateMgr.FindRuneTemplate(runeTemplate.TemplateID) == null)
                produceBussiness.AddRuneTemplate(runeTemplate);
              else
                produceBussiness.UpdateRuneTemplate(runeTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) runeTemplate.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) runeTemplate.Name));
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

    public RuneTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, RuneTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, RuneTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
