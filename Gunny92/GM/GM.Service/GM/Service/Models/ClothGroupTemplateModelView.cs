// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ClothGroupTemplateModelView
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
  public class ClothGroupTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ClothGroupTemplateInfo> dictionary_0;
    private Dictionary<int, ClothGroupTemplateInfo> kuaMowBtZW;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ClothGroupTemplateInfo> ClothGroupTemplate => this.dictionary_0.Values.ToList<ClothGroupTemplateInfo>();

    public List<ClothGroupTemplateInfo> NewClothGroupTemplate => this.kuaMowBtZW.Values.ToList<ClothGroupTemplateInfo>();

    public void ResetClothGroupTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.kuaMowBtZW.Clear();
    }

    public bool LoadClothGroupTemplate(List<ClothGroupTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ClothGroupTemplateInfo> dictionary_1 = new Dictionary<int, ClothGroupTemplateInfo>();
        Dictionary<int, ClothGroupTemplateInfo> dictionary = this.method_0(infos, ref dictionary_1);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ClothGroupTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ClothGroupTemplateInfo>>(ref this.kuaMowBtZW, dictionary_1);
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

    private Dictionary<int, ClothGroupTemplateInfo> method_0(
      List<ClothGroupTemplateInfo> edIwkDIYCVWSHqDiW2,
      ref Dictionary<int, ClothGroupTemplateInfo> dictionary_1)
    {
      Dictionary<int, ClothGroupTemplateInfo> dictionary = new Dictionary<int, ClothGroupTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (ClothGroupTemplateInfo groupTemplateInfo in edIwkDIYCVWSHqDiW2)
        {
          if (!dictionary.ContainsKey(groupTemplateInfo.TemplateID))
          {
            if (ClothGroupTemplateMgr.FindClothGroupTemplate(groupTemplateInfo.TemplateID) == null)
              dictionary_1.Add(groupTemplateInfo.TemplateID, groupTemplateInfo);
            dictionary.Add(groupTemplateInfo.TemplateID, groupTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public ClothGroupTemplateInfo[] GetClothGroupTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ClothGroupTemplateInfo>() : this.kuaMowBtZW.Values.ToArray<ClothGroupTemplateInfo>();

    public ClothGroupTemplateInfo FindClothGroupTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (ClothGroupTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ClothGroupTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetClothGroupTemplate(url);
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
      ClothGroupTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ClothGroupTemplateInfo> infos = new List<ClothGroupTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ClothGroupTemplateInfo groupTemplateInfo = this.InitClothGroupTemplate(xNode);
        if (groupTemplateInfo != null)
          infos.Add(groupTemplateInfo);
      }
      this.LoadClothGroupTemplate(infos);
    }

    public ClothGroupTemplateInfo InitClothGroupTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<ClothGroupTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ClothGroupTemplateInfo[] Get(bool getNew) => !getNew ? this.ClothGroupTemplate.ToArray() : this.NewClothGroupTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ClothGroupTemplateInfo[] clothGroupTemplates = this.GetClothGroupTemplates(isNew);
      foreach (ClothGroupTemplateInfo groupTemplateInfo in clothGroupTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ClothGroupTemplateMgr.FindClothGroupTemplate(groupTemplateInfo.TemplateID) == null)
            produceBussiness.AddClothGroupTemplate(groupTemplateInfo);
          else
            produceBussiness.UpdateClothGroupTemplate(groupTemplateInfo);
        }
      }
      if (clothGroupTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) clothGroupTemplates.Length));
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
            ClothGroupTemplateInfo clothGroupTemplate = this.FindClothGroupTemplate(int.Parse(s));
            if (clothGroupTemplate != null)
            {
              if (ClothGroupTemplateMgr.FindClothGroupTemplate(clothGroupTemplate.TemplateID) == null)
                produceBussiness.AddClothGroupTemplate(clothGroupTemplate);
              else
                produceBussiness.UpdateClothGroupTemplate(clothGroupTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) clothGroupTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) clothGroupTemplate.ID));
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

    public ClothGroupTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ClothGroupTemplateInfo>();
      this.kuaMowBtZW = new Dictionary<int, ClothGroupTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
