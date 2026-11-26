// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.PetMoePropertyModelView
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
  public class PetMoePropertyModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, PetMoePropertyInfo> dictionary_0;
    private Dictionary<int, PetMoePropertyInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<PetMoePropertyInfo> PetMoeProperty => this.dictionary_0.Values.ToList<PetMoePropertyInfo>();

    public List<PetMoePropertyInfo> NewPetMoeProperty => this.dictionary_1.Values.ToList<PetMoePropertyInfo>();

    public void ResetPetMoeProperty(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadPetMoeProperty(List<PetMoePropertyInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, PetMoePropertyInfo> dictionary_2 = new Dictionary<int, PetMoePropertyInfo>();
        Dictionary<int, PetMoePropertyInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, PetMoePropertyInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, PetMoePropertyInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, PetMoePropertyInfo> method_0(
      List<PetMoePropertyInfo> wmAYjafH1Z8MFnM6HJ,
      ref Dictionary<int, PetMoePropertyInfo> dictionary_2)
    {
      Dictionary<int, PetMoePropertyInfo> dictionary = new Dictionary<int, PetMoePropertyInfo>();
      using (new ProduceBussiness())
      {
        foreach (PetMoePropertyInfo petMoePropertyInfo in wmAYjafH1Z8MFnM6HJ)
        {
          if (!dictionary.ContainsKey(petMoePropertyInfo.Level))
          {
            if (PetMoePropertyMgr.FindPetMoeProperty(petMoePropertyInfo.Level) == null)
              dictionary_2.Add(petMoePropertyInfo.Level, petMoePropertyInfo);
            dictionary.Add(petMoePropertyInfo.Level, petMoePropertyInfo);
          }
        }
      }
      return dictionary;
    }

    public PetMoePropertyInfo[] GetPetMoePropertys(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PetMoePropertyInfo>() : this.dictionary_1.Values.ToArray<PetMoePropertyInfo>();

    public PetMoePropertyInfo FindPetMoeProperty(int id) => !this.dictionary_0.ContainsKey(id) ? (PetMoePropertyInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.PetMoeProperty.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetPetMoeProperty(url);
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
      PetMoePropertyMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<PetMoePropertyInfo> infos = new List<PetMoePropertyInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        PetMoePropertyInfo petMoePropertyInfo = this.InitPetMoeProperty(xNode);
        if (petMoePropertyInfo != null)
          infos.Add(petMoePropertyInfo);
      }
      this.LoadPetMoeProperty(infos);
    }

    public PetMoePropertyInfo InitPetMoeProperty(XmlNode xNode) => XmlLinqConversion.Deserialize<PetMoePropertyInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public PetMoePropertyInfo[] Get(bool getNew) => !getNew ? this.PetMoeProperty.ToArray() : this.NewPetMoeProperty.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      PetMoePropertyInfo[] petMoePropertys = this.GetPetMoePropertys(isNew);
      foreach (PetMoePropertyInfo petMoePropertyInfo in petMoePropertys)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (PetMoePropertyMgr.FindPetMoeProperty(petMoePropertyInfo.Level) == null)
            produceBussiness.AddPetMoeProperty(petMoePropertyInfo);
          else
            produceBussiness.UpdatePetMoeProperty(petMoePropertyInfo);
        }
      }
      if (petMoePropertys.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) petMoePropertys.Length));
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
            PetMoePropertyInfo petMoeProperty = this.FindPetMoeProperty(int.Parse(s));
            if (petMoeProperty != null)
            {
              if (PetMoePropertyMgr.FindPetMoeProperty(petMoeProperty.Level) == null)
                produceBussiness.AddPetMoeProperty(petMoeProperty);
              else
                produceBussiness.UpdatePetMoeProperty(petMoeProperty);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) petMoeProperty.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) petMoeProperty.Level));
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

    public PetMoePropertyModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, PetMoePropertyInfo>();
      this.dictionary_1 = new Dictionary<int, PetMoePropertyInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
