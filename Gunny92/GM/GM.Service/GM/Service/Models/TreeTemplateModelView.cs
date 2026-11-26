// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.TreeTemplateModelView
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
  public class TreeTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, TreeTemplateInfo> dictionary_0;
    private Dictionary<int, TreeTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<TreeTemplateInfo> TreeTemplate => this.dictionary_0.Values.ToList<TreeTemplateInfo>();

    public List<TreeTemplateInfo> NewTreeTemplate => this.dictionary_1.Values.ToList<TreeTemplateInfo>();

    public void ResetTreeTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadTreeTemplate(List<TreeTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, TreeTemplateInfo> dictionary_2 = new Dictionary<int, TreeTemplateInfo>();
        Dictionary<int, TreeTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, TreeTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, TreeTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, TreeTemplateInfo> method_0(
      List<TreeTemplateInfo> oQ3hAPkbAG7sP4HoqcY,
      ref Dictionary<int, TreeTemplateInfo> dictionary_2)
    {
      Dictionary<int, TreeTemplateInfo> dictionary = new Dictionary<int, TreeTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (TreeTemplateInfo treeTemplateInfo in oQ3hAPkbAG7sP4HoqcY)
        {
          if (!dictionary.ContainsKey(treeTemplateInfo.Level))
          {
            if (TreeTemplateMgr.FindTreeTemplate(treeTemplateInfo.Level) == null)
              dictionary_2.Add(treeTemplateInfo.Level, treeTemplateInfo);
            dictionary.Add(treeTemplateInfo.Level, treeTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public TreeTemplateInfo[] GetTreeTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<TreeTemplateInfo>() : this.dictionary_1.Values.ToArray<TreeTemplateInfo>();

    public TreeTemplateInfo FindTreeTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (TreeTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.TreeTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetTreeTemplate(url);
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
      TreeTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<TreeTemplateInfo> infos = new List<TreeTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        TreeTemplateInfo treeTemplateInfo = this.InitTreeTemplate(xNode);
        if (treeTemplateInfo != null)
          infos.Add(treeTemplateInfo);
      }
      this.LoadTreeTemplate(infos);
    }

    public TreeTemplateInfo InitTreeTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<TreeTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public TreeTemplateInfo[] Get(bool getNew) => !getNew ? this.TreeTemplate.ToArray() : this.NewTreeTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      TreeTemplateInfo[] treeTemplates = this.GetTreeTemplates(isNew);
      foreach (TreeTemplateInfo treeTemplateInfo in treeTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (TreeTemplateMgr.FindTreeTemplate(treeTemplateInfo.Level) == null)
            produceBussiness.AddTreeTemplate(treeTemplateInfo);
          else
            produceBussiness.UpdateTreeTemplate(treeTemplateInfo);
        }
      }
      if (treeTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) treeTemplates.Length));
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
            TreeTemplateInfo treeTemplate = this.FindTreeTemplate(int.Parse(s));
            if (treeTemplate != null)
            {
              if (TreeTemplateMgr.FindTreeTemplate(treeTemplate.Level) == null)
                produceBussiness.AddTreeTemplate(treeTemplate);
              else
                produceBussiness.UpdateTreeTemplate(treeTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) treeTemplate.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) treeTemplate.Level));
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

    public TreeTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, TreeTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, TreeTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
