// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.PetFormDataModelView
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
  public class PetFormDataModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, PetFormDataInfo> dictionary_0;
    private Dictionary<int, PetFormDataInfo> rCnuVesRmC;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<PetFormDataInfo> PetFormData => this.dictionary_0.Values.ToList<PetFormDataInfo>();

    public List<PetFormDataInfo> NewPetFormData => this.rCnuVesRmC.Values.ToList<PetFormDataInfo>();

    public void ResetPetFormData(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.rCnuVesRmC.Clear();
    }

    public bool LoadPetFormData(List<PetFormDataInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, PetFormDataInfo> dictionary_1 = new Dictionary<int, PetFormDataInfo>();
        Dictionary<int, PetFormDataInfo> dictionary = this.method_0(infos, ref dictionary_1);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, PetFormDataInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, PetFormDataInfo>>(ref this.rCnuVesRmC, dictionary_1);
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

    private Dictionary<int, PetFormDataInfo> method_0(
      List<PetFormDataInfo> NduX5j782eZp0TSqJL,
      ref Dictionary<int, PetFormDataInfo> dictionary_1)
    {
      Dictionary<int, PetFormDataInfo> dictionary = new Dictionary<int, PetFormDataInfo>();
      using (new ProduceBussiness())
      {
        foreach (PetFormDataInfo petFormDataInfo in NduX5j782eZp0TSqJL)
        {
          if (!dictionary.ContainsKey(petFormDataInfo.TemplateID))
          {
            if (PetFormDataMgr.FindPetFormData(petFormDataInfo.TemplateID) == null)
              dictionary_1.Add(petFormDataInfo.TemplateID, petFormDataInfo);
            dictionary.Add(petFormDataInfo.TemplateID, petFormDataInfo);
          }
        }
      }
      return dictionary;
    }

    public PetFormDataInfo[] GetPetFormDatas(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PetFormDataInfo>() : this.rCnuVesRmC.Values.ToArray<PetFormDataInfo>();

    public PetFormDataInfo FindPetFormData(int id) => !this.dictionary_0.ContainsKey(id) ? (PetFormDataInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.PetFormData.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetPetFormData(url);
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
      PetFormDataMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<PetFormDataInfo> infos = new List<PetFormDataInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        PetFormDataInfo petFormDataInfo = this.InitPetFormData(xNode);
        if (petFormDataInfo != null)
          infos.Add(petFormDataInfo);
      }
      this.LoadPetFormData(infos);
    }

    public PetFormDataInfo InitPetFormData(XmlNode xNode) => XmlLinqConversion.Deserialize<PetFormDataInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public PetFormDataInfo[] Get(bool getNew) => !getNew ? this.PetFormData.ToArray() : this.NewPetFormData.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      PetFormDataInfo[] petFormDatas = this.GetPetFormDatas(isNew);
      foreach (PetFormDataInfo petFormDataInfo in petFormDatas)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (PetFormDataMgr.FindPetFormData(petFormDataInfo.TemplateID) == null)
            produceBussiness.AddPetFormData(petFormDataInfo);
          else
            produceBussiness.UpdatePetFormData(petFormDataInfo);
        }
      }
      if (petFormDatas.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) petFormDatas.Length));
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
            PetFormDataInfo petFormData = this.FindPetFormData(int.Parse(s));
            if (petFormData != null)
            {
              if (PetFormDataMgr.FindPetFormData(petFormData.TemplateID) == null)
                produceBussiness.AddPetFormData(petFormData);
              else
                produceBussiness.UpdatePetFormData(petFormData);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) petFormData.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) petFormData.Name));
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

    public PetFormDataModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, PetFormDataInfo>();
      this.rCnuVesRmC = new Dictionary<int, PetFormDataInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
