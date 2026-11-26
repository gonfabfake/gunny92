// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ConsortiaBossConfigModelView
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
  public class ConsortiaBossConfigModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ConsortiaBossConfigInfo> dictionary_0;
    private Dictionary<int, ConsortiaBossConfigInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ConsortiaBossConfigInfo> ConsortiaBossConfig => this.dictionary_0.Values.ToList<ConsortiaBossConfigInfo>();

    public List<ConsortiaBossConfigInfo> NewConsortiaBossConfig => this.dictionary_1.Values.ToList<ConsortiaBossConfigInfo>();

    public void ResetConsortiaBossConfig(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadConsortiaBossConfig(List<ConsortiaBossConfigInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ConsortiaBossConfigInfo> dictionary_2 = new Dictionary<int, ConsortiaBossConfigInfo>();
        Dictionary<int, ConsortiaBossConfigInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ConsortiaBossConfigInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ConsortiaBossConfigInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ConsortiaBossConfigInfo> method_0(
      List<ConsortiaBossConfigInfo> qymfgaBrRh1HuG0LbR,
      ref Dictionary<int, ConsortiaBossConfigInfo> dictionary_2)
    {
      Dictionary<int, ConsortiaBossConfigInfo> dictionary = new Dictionary<int, ConsortiaBossConfigInfo>();
      using (new ProduceBussiness())
      {
        foreach (ConsortiaBossConfigInfo consortiaBossConfigInfo in qymfgaBrRh1HuG0LbR)
        {
          if (!dictionary.ContainsKey(consortiaBossConfigInfo.NpcID))
          {
            if (ConsortiaBossConfigMgr.FindConsortiaBossConfig(consortiaBossConfigInfo.NpcID) == null)
              dictionary_2.Add(consortiaBossConfigInfo.NpcID, consortiaBossConfigInfo);
            dictionary.Add(consortiaBossConfigInfo.NpcID, consortiaBossConfigInfo);
          }
        }
      }
      return dictionary;
    }

    public ConsortiaBossConfigInfo[] GetConsortiaBossConfigs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ConsortiaBossConfigInfo>() : this.dictionary_1.Values.ToArray<ConsortiaBossConfigInfo>();

    public ConsortiaBossConfigInfo FindConsortiaBossConfig(int id) => !this.dictionary_0.ContainsKey(id) ? (ConsortiaBossConfigInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ConsortiaBossConfig.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetConsortiaBossConfig(url);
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
      ConsortiaBossConfigMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ConsortiaBossConfigInfo> infos = new List<ConsortiaBossConfigInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ConsortiaBossConfigInfo consortiaBossConfigInfo = this.InitConsortiaBossConfig(xNode);
        if (consortiaBossConfigInfo != null)
          infos.Add(consortiaBossConfigInfo);
      }
      this.LoadConsortiaBossConfig(infos);
    }

    public ConsortiaBossConfigInfo InitConsortiaBossConfig(XmlNode xNode) => XmlLinqConversion.Deserialize<ConsortiaBossConfigInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ConsortiaBossConfigInfo[] Get(bool getNew) => !getNew ? this.ConsortiaBossConfig.ToArray() : this.NewConsortiaBossConfig.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ConsortiaBossConfigInfo[] consortiaBossConfigs = this.GetConsortiaBossConfigs(isNew);
      foreach (ConsortiaBossConfigInfo consortiaBossConfigInfo in consortiaBossConfigs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ConsortiaBossConfigMgr.FindConsortiaBossConfig(consortiaBossConfigInfo.NpcID) == null)
            produceBussiness.AddConsortiaBossConfig(consortiaBossConfigInfo);
          else
            produceBussiness.UpdateConsortiaBossConfig(consortiaBossConfigInfo);
        }
      }
      if (consortiaBossConfigs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) consortiaBossConfigs.Length));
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
            ConsortiaBossConfigInfo consortiaBossConfig = this.FindConsortiaBossConfig(int.Parse(s));
            if (consortiaBossConfig != null)
            {
              if (ConsortiaBossConfigMgr.FindConsortiaBossConfig(consortiaBossConfig.NpcID) == null)
                produceBussiness.AddConsortiaBossConfig(consortiaBossConfig);
              else
                produceBussiness.UpdateConsortiaBossConfig(consortiaBossConfig);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) consortiaBossConfig.NpcID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) consortiaBossConfig.NpcID));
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

    public ConsortiaBossConfigModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ConsortiaBossConfigInfo>();
      this.dictionary_1 = new Dictionary<int, ConsortiaBossConfigInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
