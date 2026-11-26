// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.PetSkillTemplateModelView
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
  public class PetSkillTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, PetSkillTemplateInfo> dictionary_0;
    private Dictionary<int, PetSkillTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<PetSkillTemplateInfo> PetSkillTemplate => this.dictionary_0.Values.ToList<PetSkillTemplateInfo>();

    public List<PetSkillTemplateInfo> NewPetSkillTemplate => this.dictionary_1.Values.ToList<PetSkillTemplateInfo>();

    public void ResetPetSkillTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadPetSkillTemplate(List<PetSkillTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, PetSkillTemplateInfo> dictionary_2 = new Dictionary<int, PetSkillTemplateInfo>();
        Dictionary<int, PetSkillTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, PetSkillTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, PetSkillTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, PetSkillTemplateInfo> method_0(
      List<PetSkillTemplateInfo> fTQvXCEFR86uwvrWJd,
      ref Dictionary<int, PetSkillTemplateInfo> dictionary_2)
    {
      Dictionary<int, PetSkillTemplateInfo> dictionary = new Dictionary<int, PetSkillTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (PetSkillTemplateInfo skillTemplateInfo in fTQvXCEFR86uwvrWJd)
        {
          if (!dictionary.ContainsKey(skillTemplateInfo.SkillID))
          {
            if (PetSkillTemplateMgr.FindPetSkillTemplate(skillTemplateInfo.SkillID) == null)
              dictionary_2.Add(skillTemplateInfo.SkillID, skillTemplateInfo);
            dictionary.Add(skillTemplateInfo.SkillID, skillTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public PetSkillTemplateInfo[] GetPetSkillTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PetSkillTemplateInfo>() : this.dictionary_1.Values.ToArray<PetSkillTemplateInfo>();

    public PetSkillTemplateInfo FindPetSkillTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (PetSkillTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.PetSkillTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetPetSkillTemplate(url);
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
      PetSkillTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<PetSkillTemplateInfo> infos = new List<PetSkillTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        PetSkillTemplateInfo skillTemplateInfo = this.InitPetSkillTemplate(xNode);
        if (skillTemplateInfo != null)
          infos.Add(skillTemplateInfo);
      }
      this.LoadPetSkillTemplate(infos);
    }

    public PetSkillTemplateInfo InitPetSkillTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<PetSkillTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public PetSkillTemplateInfo[] Get(bool getNew) => !getNew ? this.PetSkillTemplate.ToArray() : this.NewPetSkillTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      PetSkillTemplateInfo[] petSkillTemplates = this.GetPetSkillTemplates(isNew);
      foreach (PetSkillTemplateInfo skillTemplateInfo in petSkillTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (PetSkillTemplateMgr.FindPetSkillTemplate(skillTemplateInfo.SkillID) == null)
            produceBussiness.AddPetSkillTemplate(skillTemplateInfo);
          else
            produceBussiness.UpdatePetSkillTemplate(skillTemplateInfo);
        }
      }
      if (petSkillTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) petSkillTemplates.Length));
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
            PetSkillTemplateInfo petSkillTemplate = this.FindPetSkillTemplate(int.Parse(s));
            if (petSkillTemplate != null)
            {
              if (PetSkillTemplateMgr.FindPetSkillTemplate(petSkillTemplate.SkillID) == null)
                produceBussiness.AddPetSkillTemplate(petSkillTemplate);
              else
                produceBussiness.UpdatePetSkillTemplate(petSkillTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) petSkillTemplate.SkillID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) petSkillTemplate.SkillID));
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

    public PetSkillTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, PetSkillTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, PetSkillTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
