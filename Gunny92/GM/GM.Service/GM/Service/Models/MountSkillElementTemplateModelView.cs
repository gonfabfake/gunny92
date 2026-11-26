// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MountSkillElementTemplateModelView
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
  public class MountSkillElementTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MountSkillElementTemplateInfo> dictionary_0;
    private Dictionary<int, MountSkillElementTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MountSkillElementTemplateInfo> MountSkillElementTemplate => this.dictionary_0.Values.ToList<MountSkillElementTemplateInfo>();

    public List<MountSkillElementTemplateInfo> NewMountSkillElementTemplate => this.dictionary_1.Values.ToList<MountSkillElementTemplateInfo>();

    public void ResetMountSkillElementTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMountSkillElementTemplate(List<MountSkillElementTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MountSkillElementTemplateInfo> dictionary_2 = new Dictionary<int, MountSkillElementTemplateInfo>();
        Dictionary<int, MountSkillElementTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MountSkillElementTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MountSkillElementTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MountSkillElementTemplateInfo> method_0(
      List<MountSkillElementTemplateInfo> OHwWcwuplfgYGdAE1F,
      ref Dictionary<int, MountSkillElementTemplateInfo> dictionary_2)
    {
      Dictionary<int, MountSkillElementTemplateInfo> dictionary = new Dictionary<int, MountSkillElementTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MountSkillElementTemplateInfo elementTemplateInfo in OHwWcwuplfgYGdAE1F)
        {
          if (!dictionary.ContainsKey(elementTemplateInfo.ID))
          {
            if (MountSkillElementTemplateMgr.FindMountSkillElementTemplate(elementTemplateInfo.ID) == null)
              dictionary_2.Add(elementTemplateInfo.ID, elementTemplateInfo);
            dictionary.Add(elementTemplateInfo.ID, elementTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MountSkillElementTemplateInfo[] GetMountSkillElementTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<MountSkillElementTemplateInfo>() : this.dictionary_1.Values.ToArray<MountSkillElementTemplateInfo>();
    }

    public MountSkillElementTemplateInfo FindMountSkillElementTemplate(
      int id)
    {
      return !this.dictionary_0.ContainsKey(id) ? (MountSkillElementTemplateInfo) null : this.dictionary_0[id];
    }

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MountSkillElementTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMountSkillElementTemplate(url);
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
      MountSkillElementTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MountSkillElementTemplateInfo> infos = new List<MountSkillElementTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MountSkillElementTemplateInfo elementTemplateInfo = this.InitMountSkillElementTemplate(xNode);
        if (elementTemplateInfo != null)
          infos.Add(elementTemplateInfo);
      }
      this.LoadMountSkillElementTemplate(infos);
    }

    public MountSkillElementTemplateInfo InitMountSkillElementTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<MountSkillElementTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public MountSkillElementTemplateInfo[] Get(bool getNew) => !getNew ? this.MountSkillElementTemplate.ToArray() : this.NewMountSkillElementTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MountSkillElementTemplateInfo[] elementTemplates = this.GetMountSkillElementTemplates(isNew);
      foreach (MountSkillElementTemplateInfo elementTemplateInfo in elementTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MountSkillElementTemplateMgr.FindMountSkillElementTemplate(elementTemplateInfo.ID) == null)
            produceBussiness.AddMountSkillElementTemplate(elementTemplateInfo);
          else
            produceBussiness.UpdateMountSkillElementTemplate(elementTemplateInfo);
        }
      }
      if (elementTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) elementTemplates.Length));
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
            MountSkillElementTemplateInfo skillElementTemplate = this.FindMountSkillElementTemplate(int.Parse(s));
            if (skillElementTemplate != null)
            {
              if (MountSkillElementTemplateMgr.FindMountSkillElementTemplate(skillElementTemplate.ID) == null)
                produceBussiness.AddMountSkillElementTemplate(skillElementTemplate);
              else
                produceBussiness.UpdateMountSkillElementTemplate(skillElementTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) skillElementTemplate.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) skillElementTemplate.Name));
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

    public MountSkillElementTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MountSkillElementTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MountSkillElementTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
