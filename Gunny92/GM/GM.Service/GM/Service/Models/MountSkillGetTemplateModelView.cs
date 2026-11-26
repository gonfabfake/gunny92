// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MountSkillGetTemplateModelView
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
  public class MountSkillGetTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MountSkillGetTemplateInfo> dictionary_0;
    private Dictionary<int, MountSkillGetTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MountSkillGetTemplateInfo> MountSkillGetTemplate => this.dictionary_0.Values.ToList<MountSkillGetTemplateInfo>();

    public List<MountSkillGetTemplateInfo> NewMountSkillGetTemplate => this.dictionary_1.Values.ToList<MountSkillGetTemplateInfo>();

    public void ResetMountSkillGetTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMountSkillGetTemplate(List<MountSkillGetTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MountSkillGetTemplateInfo> dictionary_2 = new Dictionary<int, MountSkillGetTemplateInfo>();
        Dictionary<int, MountSkillGetTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MountSkillGetTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MountSkillGetTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MountSkillGetTemplateInfo> method_0(
      List<MountSkillGetTemplateInfo> M6Ve8Exji2IHhEKHlW,
      ref Dictionary<int, MountSkillGetTemplateInfo> dictionary_2)
    {
      Dictionary<int, MountSkillGetTemplateInfo> dictionary = new Dictionary<int, MountSkillGetTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MountSkillGetTemplateInfo skillGetTemplateInfo in M6Ve8Exji2IHhEKHlW)
        {
          if (!dictionary.ContainsKey(skillGetTemplateInfo.ID))
          {
            if (MountSkillGetTemplateMgr.FindMountSkillGetTemplate(skillGetTemplateInfo.ID) == null)
              dictionary_2.Add(skillGetTemplateInfo.ID, skillGetTemplateInfo);
            dictionary.Add(skillGetTemplateInfo.ID, skillGetTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MountSkillGetTemplateInfo[] GetMountSkillGetTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<MountSkillGetTemplateInfo>() : this.dictionary_1.Values.ToArray<MountSkillGetTemplateInfo>();
    }

    public MountSkillGetTemplateInfo FindMountSkillGetTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (MountSkillGetTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MountSkillGetTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMountSkillGetTemplate(url);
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
      MountSkillGetTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MountSkillGetTemplateInfo> infos = new List<MountSkillGetTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MountSkillGetTemplateInfo template = this.InitMountSkillGetTemplate(xNode);
        if (template != null)
          infos.Add(template);
      }
      this.LoadMountSkillGetTemplate(infos);
    }

    public MountSkillGetTemplateInfo InitMountSkillGetTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<MountSkillGetTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public MountSkillGetTemplateInfo[] Get(bool getNew) => !getNew ? this.MountSkillGetTemplate.ToArray() : this.NewMountSkillGetTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MountSkillGetTemplateInfo[] skillGetTemplates = this.GetMountSkillGetTemplates(isNew);
      foreach (MountSkillGetTemplateInfo skillGetTemplateInfo in skillGetTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MountSkillGetTemplateMgr.FindMountSkillGetTemplate(skillGetTemplateInfo.ID) == null)
            produceBussiness.AddMountSkillGetTemplate(skillGetTemplateInfo);
          else
            produceBussiness.UpdateMountSkillGetTemplate(skillGetTemplateInfo);
        }
      }
      if (skillGetTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) skillGetTemplates.Length));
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
            MountSkillGetTemplateInfo skillGetTemplate = this.FindMountSkillGetTemplate(int.Parse(s));
            if (skillGetTemplate != null)
            {
              if (MountSkillGetTemplateMgr.FindMountSkillGetTemplate(skillGetTemplate.ID) == null)
                produceBussiness.AddMountSkillGetTemplate(skillGetTemplate);
              else
                produceBussiness.UpdateMountSkillGetTemplate(skillGetTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) skillGetTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) skillGetTemplate.ID));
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

    public MountSkillGetTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MountSkillGetTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MountSkillGetTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
