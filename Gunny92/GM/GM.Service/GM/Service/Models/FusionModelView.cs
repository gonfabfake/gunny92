// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.FusionModelView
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
  public class FusionModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, FusionInfo> dictionary_0;
    private Dictionary<int, FusionInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<FusionInfo> Fusion => this.dictionary_0.Values.ToList<FusionInfo>();

    public List<FusionInfo> NewFusion => this.dictionary_1.Values.ToList<FusionInfo>();

    public void ResetFusion(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadFusion(List<FusionInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, FusionInfo> dictionary_2 = new Dictionary<int, FusionInfo>();
        Dictionary<int, FusionInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, FusionInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, FusionInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, FusionInfo> method_0(
      List<FusionInfo> HDFIs9dFIrdV1d5J6E,
      ref Dictionary<int, FusionInfo> dictionary_2)
    {
      Dictionary<int, FusionInfo> dictionary = new Dictionary<int, FusionInfo>();
      using (new ProduceBussiness())
      {
        foreach (FusionInfo fusionInfo in HDFIs9dFIrdV1d5J6E)
        {
          if (!dictionary.ContainsKey(fusionInfo.FusionID))
          {
            if (FusionMgr.FindFusion(fusionInfo.FusionID) == null)
              dictionary_2.Add(fusionInfo.FusionID, fusionInfo);
            dictionary.Add(fusionInfo.FusionID, fusionInfo);
          }
        }
      }
      return dictionary;
    }

    public FusionInfo[] GetFusions(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<FusionInfo>() : this.dictionary_1.Values.ToArray<FusionInfo>();

    public FusionInfo FindFusion(int id) => !this.dictionary_0.ContainsKey(id) ? (FusionInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Fusion.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetFusion(url);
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
      FusionMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<FusionInfo> infos = new List<FusionInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        FusionInfo fusionInfo = this.InitFusion(xNode);
        if (fusionInfo != null)
          infos.Add(fusionInfo);
      }
      this.LoadFusion(infos);
    }

    public FusionInfo InitFusion(XmlNode xNode) => XmlLinqConversion.Deserialize<FusionInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public FusionInfo[] Get(bool getNew) => !getNew ? this.Fusion.ToArray() : this.NewFusion.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      FusionInfo[] fusions = this.GetFusions(isNew);
      foreach (FusionInfo fusionInfo in fusions)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (FusionMgr.FindFusion(fusionInfo.FusionID) == null)
            produceBussiness.AddFusion(fusionInfo);
          else
            produceBussiness.UpdateFusion(fusionInfo);
        }
      }
      if (fusions.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) fusions.Length));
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
            FusionInfo fusion = this.FindFusion(int.Parse(s));
            if (fusion != null)
            {
              if (FusionMgr.FindFusion(fusion.FusionID) == null)
                produceBussiness.AddFusion(fusion);
              else
                produceBussiness.UpdateFusion(fusion);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) fusion.FusionID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) fusion.FusionID));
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

    public FusionModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, FusionInfo>();
      this.dictionary_1 = new Dictionary<int, FusionInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
