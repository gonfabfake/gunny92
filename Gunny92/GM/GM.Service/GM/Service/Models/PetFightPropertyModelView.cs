// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.PetFightPropertyModelView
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
  public class PetFightPropertyModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, PetFightPropertyInfo> dictionary_0;
    private Dictionary<int, PetFightPropertyInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<PetFightPropertyInfo> PetFightProperty => this.dictionary_0.Values.ToList<PetFightPropertyInfo>();

    public List<PetFightPropertyInfo> NewPetFightProperty => this.dictionary_1.Values.ToList<PetFightPropertyInfo>();

    public void ResetPetFightProperty(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadPetFightProperty(List<PetFightPropertyInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, PetFightPropertyInfo> dictionary_2 = new Dictionary<int, PetFightPropertyInfo>();
        Dictionary<int, PetFightPropertyInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, PetFightPropertyInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, PetFightPropertyInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, PetFightPropertyInfo> method_0(
      List<PetFightPropertyInfo> A13ewagistiEpnorWo,
      ref Dictionary<int, PetFightPropertyInfo> dictionary_2)
    {
      Dictionary<int, PetFightPropertyInfo> dictionary = new Dictionary<int, PetFightPropertyInfo>();
      using (new ProduceBussiness())
      {
        foreach (PetFightPropertyInfo fightPropertyInfo in A13ewagistiEpnorWo)
        {
          if (!dictionary.ContainsKey(fightPropertyInfo.ID))
          {
            if (PetFightPropertyMgr.FindPetFightProperty(fightPropertyInfo.ID) == null)
              dictionary_2.Add(fightPropertyInfo.ID, fightPropertyInfo);
            dictionary.Add(fightPropertyInfo.ID, fightPropertyInfo);
          }
        }
      }
      return dictionary;
    }

    public PetFightPropertyInfo[] GetPetFightPropertys(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PetFightPropertyInfo>() : this.dictionary_1.Values.ToArray<PetFightPropertyInfo>();

    public PetFightPropertyInfo FindPetFightProperty(int id) => !this.dictionary_0.ContainsKey(id) ? (PetFightPropertyInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.PetFightProperty.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetPetFightProperty(url);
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
      PetFightPropertyMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<PetFightPropertyInfo> infos = new List<PetFightPropertyInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        PetFightPropertyInfo fightPropertyInfo = this.InitPetFightProperty(xNode);
        if (fightPropertyInfo != null)
          infos.Add(fightPropertyInfo);
      }
      this.LoadPetFightProperty(infos);
    }

    public PetFightPropertyInfo InitPetFightProperty(XmlNode xNode) => XmlLinqConversion.Deserialize<PetFightPropertyInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public PetFightPropertyInfo[] Get(bool getNew) => !getNew ? this.PetFightProperty.ToArray() : this.NewPetFightProperty.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      PetFightPropertyInfo[] petFightPropertys = this.GetPetFightPropertys(isNew);
      foreach (PetFightPropertyInfo fightPropertyInfo in petFightPropertys)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (PetFightPropertyMgr.FindPetFightProperty(fightPropertyInfo.ID) == null)
            produceBussiness.AddPetFightProperty(fightPropertyInfo);
          else
            produceBussiness.UpdatePetFightProperty(fightPropertyInfo);
        }
      }
      if (petFightPropertys.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) petFightPropertys.Length));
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
            PetFightPropertyInfo petFightProperty = this.FindPetFightProperty(int.Parse(s));
            if (petFightProperty != null)
            {
              if (PetFightPropertyMgr.FindPetFightProperty(petFightProperty.ID) == null)
                produceBussiness.AddPetFightProperty(petFightProperty);
              else
                produceBussiness.UpdatePetFightProperty(petFightProperty);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) petFightProperty.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) petFightProperty.ID));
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

    public PetFightPropertyModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, PetFightPropertyInfo>();
      this.dictionary_1 = new Dictionary<int, PetFightPropertyInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
