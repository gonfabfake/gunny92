// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MountSkillTemplateModelView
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
  public class MountSkillTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MountSkillTemplateInfo> dictionary_0;
    private Dictionary<int, MountSkillTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MountSkillTemplateInfo> MountSkillTemplate => this.dictionary_0.Values.ToList<MountSkillTemplateInfo>();

    public List<MountSkillTemplateInfo> NewMountSkillTemplate => this.dictionary_1.Values.ToList<MountSkillTemplateInfo>();

    public void ResetMountSkillTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMountSkillTemplate(List<MountSkillTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MountSkillTemplateInfo> dictionary_2 = new Dictionary<int, MountSkillTemplateInfo>();
        Dictionary<int, MountSkillTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MountSkillTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MountSkillTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MountSkillTemplateInfo> method_0(
      List<MountSkillTemplateInfo> HL8JTPYXFSDCpgrJkQ,
      ref Dictionary<int, MountSkillTemplateInfo> dictionary_2)
    {
      Dictionary<int, MountSkillTemplateInfo> dictionary = new Dictionary<int, MountSkillTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (MountSkillTemplateInfo skillTemplateInfo in HL8JTPYXFSDCpgrJkQ)
        {
          if (!dictionary.ContainsKey(skillTemplateInfo.ID))
          {
            if (MountSkillTemplateMgr.FindMountSkillTemplate(skillTemplateInfo.ID) == null)
              dictionary_2.Add(skillTemplateInfo.ID, skillTemplateInfo);
            dictionary.Add(skillTemplateInfo.ID, skillTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public MountSkillTemplateInfo[] GetMountSkillTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MountSkillTemplateInfo>() : this.dictionary_1.Values.ToArray<MountSkillTemplateInfo>();

    public MountSkillTemplateInfo FindMountSkillTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (MountSkillTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MountSkillTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMountSkillTemplate(url);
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
      MountSkillTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MountSkillTemplateInfo> infos = new List<MountSkillTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MountSkillTemplateInfo skillTemplateInfo = this.InitMountSkillTemplate(xNode);
        if (skillTemplateInfo != null)
          infos.Add(skillTemplateInfo);
      }
      this.LoadMountSkillTemplate(infos);
    }

    public MountSkillTemplateInfo InitMountSkillTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<MountSkillTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MountSkillTemplateInfo[] Get(bool getNew) => !getNew ? this.MountSkillTemplate.ToArray() : this.NewMountSkillTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MountSkillTemplateInfo[] mountSkillTemplates = this.GetMountSkillTemplates(isNew);
      foreach (MountSkillTemplateInfo skillTemplateInfo in mountSkillTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MountSkillTemplateMgr.FindMountSkillTemplate(skillTemplateInfo.ID) == null)
            produceBussiness.AddMountSkillTemplate(skillTemplateInfo);
          else
            produceBussiness.UpdateMountSkillTemplate(skillTemplateInfo);
        }
      }
      if (mountSkillTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) mountSkillTemplates.Length));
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
            MountSkillTemplateInfo mountSkillTemplate = this.FindMountSkillTemplate(int.Parse(s));
            if (mountSkillTemplate != null)
            {
              if (MountSkillTemplateMgr.FindMountSkillTemplate(mountSkillTemplate.ID) == null)
                produceBussiness.AddMountSkillTemplate(mountSkillTemplate);
              else
                produceBussiness.UpdateMountSkillTemplate(mountSkillTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) mountSkillTemplate.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) mountSkillTemplate.Name));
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

    public MountSkillTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MountSkillTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, MountSkillTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
