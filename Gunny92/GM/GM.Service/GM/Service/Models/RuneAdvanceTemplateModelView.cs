// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.RuneAdvanceTemplateModelView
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
  public class RuneAdvanceTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, RuneAdvanceTemplateInfo> dictionary_0;
    private Dictionary<int, RuneAdvanceTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<RuneAdvanceTemplateInfo> RuneAdvanceTemplate => this.dictionary_0.Values.ToList<RuneAdvanceTemplateInfo>();

    public List<RuneAdvanceTemplateInfo> NewRuneAdvanceTemplate => this.dictionary_1.Values.ToList<RuneAdvanceTemplateInfo>();

    public void ResetRuneAdvanceTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadRuneAdvanceTemplate(List<RuneAdvanceTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, RuneAdvanceTemplateInfo> dictionary_2 = new Dictionary<int, RuneAdvanceTemplateInfo>();
        Dictionary<int, RuneAdvanceTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, RuneAdvanceTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, RuneAdvanceTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, RuneAdvanceTemplateInfo> method_0(
      List<RuneAdvanceTemplateInfo> LQa00YT1pNY4RN7rWk,
      ref Dictionary<int, RuneAdvanceTemplateInfo> dictionary_2)
    {
      Dictionary<int, RuneAdvanceTemplateInfo> dictionary = new Dictionary<int, RuneAdvanceTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (RuneAdvanceTemplateInfo advanceTemplateInfo in LQa00YT1pNY4RN7rWk)
        {
          if (!dictionary.ContainsKey(advanceTemplateInfo.AdvancedTempId))
          {
            if (RuneAdvanceTemplateMgr.FindRuneAdvanceTemplate(advanceTemplateInfo.AdvancedTempId) == null)
              dictionary_2.Add(advanceTemplateInfo.AdvancedTempId, advanceTemplateInfo);
            dictionary.Add(advanceTemplateInfo.AdvancedTempId, advanceTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public RuneAdvanceTemplateInfo[] GetRuneAdvanceTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<RuneAdvanceTemplateInfo>() : this.dictionary_1.Values.ToArray<RuneAdvanceTemplateInfo>();

    public RuneAdvanceTemplateInfo FindRuneAdvanceTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (RuneAdvanceTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.RuneAdvanceTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetRuneAdvanceTemplate(url);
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
        catch (Exception ex)
        {
          msg = StaticFunction.GetTranslation("TemplateAllListModelView.LoadFail", (object) url);
          msg = msg + "<br />" + ex.ToString();
        }
      }
      else
        msg = StaticFunction.GetTranslation("TemplateAllListModelView.NotFound", (object) url);
    }

    public void Load()
    {
      if (this.XmlDocument == null)
        return;
      RuneAdvanceTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<RuneAdvanceTemplateInfo> infos = new List<RuneAdvanceTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList[0])
      {
        RuneAdvanceTemplateInfo advanceTemplateInfo = this.InitRuneAdvanceTemplate(xNode);
        if (advanceTemplateInfo != null)
          infos.Add(advanceTemplateInfo);
      }
      this.LoadRuneAdvanceTemplate(infos);
    }

    public RuneAdvanceTemplateInfo InitRuneAdvanceTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<RuneAdvanceTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public RuneAdvanceTemplateInfo[] Get(bool getNew) => !getNew ? this.RuneAdvanceTemplate.ToArray() : this.NewRuneAdvanceTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      RuneAdvanceTemplateInfo[] advanceTemplates = this.GetRuneAdvanceTemplates(isNew);
      foreach (RuneAdvanceTemplateInfo advanceTemplateInfo in advanceTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (RuneAdvanceTemplateMgr.FindRuneAdvanceTemplate(advanceTemplateInfo.AdvancedTempId) == null)
            produceBussiness.AddRuneAdvanceTemplate(advanceTemplateInfo);
          else
            produceBussiness.UpdateRuneAdvanceTemplate(advanceTemplateInfo);
        }
      }
      if (advanceTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) advanceTemplates.Length));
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
            RuneAdvanceTemplateInfo runeAdvanceTemplate = this.FindRuneAdvanceTemplate(int.Parse(s));
            if (runeAdvanceTemplate != null)
            {
              if (RuneAdvanceTemplateMgr.FindRuneAdvanceTemplate(runeAdvanceTemplate.AdvancedTempId) == null)
                produceBussiness.AddRuneAdvanceTemplate(runeAdvanceTemplate);
              else
                produceBussiness.UpdateRuneAdvanceTemplate(runeAdvanceTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) runeAdvanceTemplate.RuneName));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) runeAdvanceTemplate.RuneName));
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

    public RuneAdvanceTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, RuneAdvanceTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, RuneAdvanceTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
