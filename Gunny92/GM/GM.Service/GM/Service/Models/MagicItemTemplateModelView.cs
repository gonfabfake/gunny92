// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MagicItemTemplateModelView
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
  public class MagicItemTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MagicItemTemplateInfo> dictionary_0;
    private Dictionary<int, MagicItemTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MagicItemTemplateInfo> MagicItemTemplate => this.dictionary_0.Values.ToList<MagicItemTemplateInfo>();

    public List<MagicItemTemplateInfo> NewMagicItemTemplate => this.dictionary_1.Values.ToList<MagicItemTemplateInfo>();

    public void ResetMagicItemTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMagicItemTemplate(List<MagicItemTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MagicItemTemplateInfo> dictionary_2 = new Dictionary<int, MagicItemTemplateInfo>();
        Dictionary<int, MagicItemTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MagicItemTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MagicItemTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MagicItemTemplateInfo> method_0(
      List<MagicItemTemplateInfo> Or2Pr6wDmtI7IFjQqL,
      ref Dictionary<int, MagicItemTemplateInfo> dictionary_2)
    {
      Dictionary<int, MagicItemTemplateInfo> dictionary = new Dictionary<int, MagicItemTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MagicItemTemplateInfo itemTemplateInfo in Or2Pr6wDmtI7IFjQqL)
        {
          if (!dictionary.ContainsKey(itemTemplateInfo.Lv))
          {
            if (MagicItemTemplateMgr.FindMagicItemTemplate(itemTemplateInfo.Lv) == null)
              dictionary_2.Add(itemTemplateInfo.Lv, itemTemplateInfo);
            dictionary.Add(itemTemplateInfo.Lv, itemTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MagicItemTemplateInfo[] GetMagicItemTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MagicItemTemplateInfo>() : this.dictionary_1.Values.ToArray<MagicItemTemplateInfo>();

    public MagicItemTemplateInfo FindMagicItemTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (MagicItemTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MagicItemTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMagicItemTemplate(url);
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
      MagicItemTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MagicItemTemplateInfo> infos = new List<MagicItemTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MagicItemTemplateInfo itemTemplateInfo = this.InitMagicItemTemplate(xNode);
        if (itemTemplateInfo != null)
          infos.Add(itemTemplateInfo);
      }
      this.LoadMagicItemTemplate(infos);
    }

    public MagicItemTemplateInfo InitMagicItemTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<MagicItemTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MagicItemTemplateInfo[] Get(bool getNew) => !getNew ? this.MagicItemTemplate.ToArray() : this.NewMagicItemTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MagicItemTemplateInfo[] magicItemTemplates = this.GetMagicItemTemplates(isNew);
      foreach (MagicItemTemplateInfo itemTemplateInfo in magicItemTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MagicItemTemplateMgr.FindMagicItemTemplate(itemTemplateInfo.Lv) == null)
            produceBussiness.AddMagicItemTemplate(itemTemplateInfo);
          else
            produceBussiness.UpdateMagicItemTemplate(itemTemplateInfo);
        }
      }
      if (magicItemTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) magicItemTemplates.Length));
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
            MagicItemTemplateInfo magicItemTemplate = this.FindMagicItemTemplate(int.Parse(s));
            if (magicItemTemplate != null)
            {
              if (MagicItemTemplateMgr.FindMagicItemTemplate(magicItemTemplate.Lv) == null)
                produceBussiness.AddMagicItemTemplate(magicItemTemplate);
              else
                produceBussiness.UpdateMagicItemTemplate(magicItemTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) magicItemTemplate.Lv));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) magicItemTemplate.Lv));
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

    public MagicItemTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MagicItemTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MagicItemTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
