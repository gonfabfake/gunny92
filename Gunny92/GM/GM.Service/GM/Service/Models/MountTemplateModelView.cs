// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MountTemplateModelView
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
  public class MountTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MountTemplateInfo> dictionary_0;
    private Dictionary<int, MountTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MountTemplateInfo> MountTemplate => this.dictionary_0.Values.ToList<MountTemplateInfo>();

    public List<MountTemplateInfo> NewMountTemplate => this.dictionary_1.Values.ToList<MountTemplateInfo>();

    public void ResetMountTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMountTemplate(List<MountTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MountTemplateInfo> dictionary_2 = new Dictionary<int, MountTemplateInfo>();
        Dictionary<int, MountTemplateInfo> dictionary = this.tpCuLpquFy(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MountTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MountTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MountTemplateInfo> tpCuLpquFy(
      List<MountTemplateInfo> tB2SFyQp7E0VvAxl17,
      ref Dictionary<int, MountTemplateInfo> dictionary_2)
    {
      Dictionary<int, MountTemplateInfo> dictionary = new Dictionary<int, MountTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MountTemplateInfo mountTemplateInfo in tB2SFyQp7E0VvAxl17)
        {
          if (!dictionary.ContainsKey(mountTemplateInfo.Grade))
          {
            if (MountTemplateMgr.FindMountTemplate(mountTemplateInfo.Grade) == null)
              dictionary_2.Add(mountTemplateInfo.Grade, mountTemplateInfo);
            dictionary.Add(mountTemplateInfo.Grade, mountTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MountTemplateInfo[] GetMountTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MountTemplateInfo>() : this.dictionary_1.Values.ToArray<MountTemplateInfo>();

    public MountTemplateInfo FindMountTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (MountTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MountTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMountTemplate(url);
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
      MountTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MountTemplateInfo> infos = new List<MountTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MountTemplateInfo mountTemplateInfo = this.InitMountTemplate(xNode);
        if (mountTemplateInfo != null)
          infos.Add(mountTemplateInfo);
      }
      this.LoadMountTemplate(infos);
    }

    public MountTemplateInfo InitMountTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<MountTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MountTemplateInfo[] Get(bool getNew) => !getNew ? this.MountTemplate.ToArray() : this.NewMountTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MountTemplateInfo[] mountTemplates = this.GetMountTemplates(isNew);
      foreach (MountTemplateInfo mountTemplateInfo in mountTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MountTemplateMgr.FindMountTemplate(mountTemplateInfo.Grade) == null)
            produceBussiness.AddMountTemplate(mountTemplateInfo);
          else
            produceBussiness.UpdateMountTemplate(mountTemplateInfo);
        }
      }
      if (mountTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) mountTemplates.Length));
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
            MountTemplateInfo mountTemplate = this.FindMountTemplate(int.Parse(s));
            if (mountTemplate != null)
            {
              if (MountTemplateMgr.FindMountTemplate(mountTemplate.Grade) == null)
                produceBussiness.AddMountTemplate(mountTemplate);
              else
                produceBussiness.UpdateMountTemplate(mountTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) mountTemplate.Grade));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) mountTemplate.Grade));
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

    public MountTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MountTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MountTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
