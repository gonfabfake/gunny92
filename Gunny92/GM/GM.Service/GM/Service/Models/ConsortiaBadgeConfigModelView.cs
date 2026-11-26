// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ConsortiaBadgeConfigModelView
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
  public class ConsortiaBadgeConfigModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ConsortiaBadgeConfigInfo> dictionary_0;
    private Dictionary<int, ConsortiaBadgeConfigInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ConsortiaBadgeConfigInfo> ConsortiaBadgeConfig => this.dictionary_0.Values.ToList<ConsortiaBadgeConfigInfo>();

    public List<ConsortiaBadgeConfigInfo> NewConsortiaBadgeConfig => this.dictionary_1.Values.ToList<ConsortiaBadgeConfigInfo>();

    public void ResetConsortiaBadgeConfig(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadConsortiaBadgeConfig(List<ConsortiaBadgeConfigInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ConsortiaBadgeConfigInfo> dictionary_2 = new Dictionary<int, ConsortiaBadgeConfigInfo>();
        Dictionary<int, ConsortiaBadgeConfigInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ConsortiaBadgeConfigInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ConsortiaBadgeConfigInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ConsortiaBadgeConfigInfo> method_0(
      List<ConsortiaBadgeConfigInfo> LCxVkfCgjX60tLEEbQ,
      ref Dictionary<int, ConsortiaBadgeConfigInfo> dictionary_2)
    {
      Dictionary<int, ConsortiaBadgeConfigInfo> dictionary = new Dictionary<int, ConsortiaBadgeConfigInfo>();
      using (new ProduceBussiness())
      {
        foreach (ConsortiaBadgeConfigInfo consortiaBadgeConfigInfo in LCxVkfCgjX60tLEEbQ)
        {
          if (!dictionary.ContainsKey(consortiaBadgeConfigInfo.BadgeID))
          {
            if (ConsortiaBadgeConfigMgr.FindConsortiaBadgeConfig(consortiaBadgeConfigInfo.BadgeID) == null)
              dictionary_2.Add(consortiaBadgeConfigInfo.BadgeID, consortiaBadgeConfigInfo);
            dictionary.Add(consortiaBadgeConfigInfo.BadgeID, consortiaBadgeConfigInfo);
          }
        }
      }
      return dictionary;
    }

    public ConsortiaBadgeConfigInfo[] GetConsortiaBadgeConfigs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ConsortiaBadgeConfigInfo>() : this.dictionary_1.Values.ToArray<ConsortiaBadgeConfigInfo>();

    public ConsortiaBadgeConfigInfo FindConsortiaBadgeConfig(int id) => !this.dictionary_0.ContainsKey(id) ? (ConsortiaBadgeConfigInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ConsortiaBadgeConfig.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetConsortiaBadgeConfig(url);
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
      ConsortiaBadgeConfigMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ConsortiaBadgeConfigInfo> infos = new List<ConsortiaBadgeConfigInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ConsortiaBadgeConfigInfo consortiaBadgeConfigInfo = this.InitConsortiaBadgeConfig(xNode);
        if (consortiaBadgeConfigInfo != null)
          infos.Add(consortiaBadgeConfigInfo);
      }
      this.LoadConsortiaBadgeConfig(infos);
    }

    public ConsortiaBadgeConfigInfo InitConsortiaBadgeConfig(XmlNode xNode) => XmlLinqConversion.Deserialize<ConsortiaBadgeConfigInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ConsortiaBadgeConfigInfo[] Get(bool getNew) => !getNew ? this.ConsortiaBadgeConfig.ToArray() : this.NewConsortiaBadgeConfig.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ConsortiaBadgeConfigInfo[] consortiaBadgeConfigs = this.GetConsortiaBadgeConfigs(isNew);
      foreach (ConsortiaBadgeConfigInfo consortiaBadgeConfigInfo in consortiaBadgeConfigs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ConsortiaBadgeConfigMgr.FindConsortiaBadgeConfig(consortiaBadgeConfigInfo.BadgeID) == null)
            produceBussiness.AddConsortiaBadgeConfig(consortiaBadgeConfigInfo);
          else
            produceBussiness.UpdateConsortiaBadgeConfig(consortiaBadgeConfigInfo);
        }
      }
      if (consortiaBadgeConfigs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) consortiaBadgeConfigs.Length));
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
            ConsortiaBadgeConfigInfo consortiaBadgeConfig = this.FindConsortiaBadgeConfig(int.Parse(s));
            if (consortiaBadgeConfig != null)
            {
              if (ConsortiaBadgeConfigMgr.FindConsortiaBadgeConfig(consortiaBadgeConfig.BadgeID) == null)
                produceBussiness.AddConsortiaBadgeConfig(consortiaBadgeConfig);
              else
                produceBussiness.UpdateConsortiaBadgeConfig(consortiaBadgeConfig);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) consortiaBadgeConfig.BadgeName));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) consortiaBadgeConfig.BadgeName));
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

    public ConsortiaBadgeConfigModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ConsortiaBadgeConfigInfo>();
      this.dictionary_1 = new Dictionary<int, ConsortiaBadgeConfigInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
