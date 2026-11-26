// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ConsortiaBufferTempModelView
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
  public class ConsortiaBufferTempModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ConsortiaBufferTempInfo> dictionary_0;
    private Dictionary<int, ConsortiaBufferTempInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ConsortiaBufferTempInfo> ConsortiaBufferTemp => this.dictionary_0.Values.ToList<ConsortiaBufferTempInfo>();

    public List<ConsortiaBufferTempInfo> NewConsortiaBufferTemp => this.dictionary_1.Values.ToList<ConsortiaBufferTempInfo>();

    public void ResetConsortiaBufferTemp(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadConsortiaBufferTemp(List<ConsortiaBufferTempInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ConsortiaBufferTempInfo> dictionary_2 = new Dictionary<int, ConsortiaBufferTempInfo>();
        Dictionary<int, ConsortiaBufferTempInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ConsortiaBufferTempInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ConsortiaBufferTempInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ConsortiaBufferTempInfo> method_0(
      List<ConsortiaBufferTempInfo> dhyDoajdRgDmGKsvdk,
      ref Dictionary<int, ConsortiaBufferTempInfo> dictionary_2)
    {
      Dictionary<int, ConsortiaBufferTempInfo> dictionary = new Dictionary<int, ConsortiaBufferTempInfo>();
      using (new ProduceBussiness())
      {
        foreach (ConsortiaBufferTempInfo consortiaBufferTempInfo in dhyDoajdRgDmGKsvdk)
        {
          if (!dictionary.ContainsKey(consortiaBufferTempInfo.id))
          {
            if (ConsortiaBufferTempMgr.FindConsortiaBufferTemp(consortiaBufferTempInfo.id) == null)
              dictionary_2.Add(consortiaBufferTempInfo.id, consortiaBufferTempInfo);
            dictionary.Add(consortiaBufferTempInfo.id, consortiaBufferTempInfo);
          }
        }
      }
      return dictionary;
    }

    public ConsortiaBufferTempInfo[] GetConsortiaBufferTemps(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ConsortiaBufferTempInfo>() : this.dictionary_1.Values.ToArray<ConsortiaBufferTempInfo>();

    public ConsortiaBufferTempInfo FindConsortiaBufferTemp(int id) => !this.dictionary_0.ContainsKey(id) ? (ConsortiaBufferTempInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ConsortiaBufferTemp.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetConsortiaBufferTemp(url);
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
      ConsortiaBufferTempMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ConsortiaBufferTempInfo> infos = new List<ConsortiaBufferTempInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ConsortiaBufferTempInfo consortiaBufferTempInfo = this.InitConsortiaBufferTemp(xNode);
        if (consortiaBufferTempInfo != null)
          infos.Add(consortiaBufferTempInfo);
      }
      this.LoadConsortiaBufferTemp(infos);
    }

    public ConsortiaBufferTempInfo InitConsortiaBufferTemp(XmlNode xNode) => XmlLinqConversion.Deserialize<ConsortiaBufferTempInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ConsortiaBufferTempInfo[] Get(bool getNew) => !getNew ? this.ConsortiaBufferTemp.ToArray() : this.NewConsortiaBufferTemp.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ConsortiaBufferTempInfo[] consortiaBufferTemps = this.GetConsortiaBufferTemps(isNew);
      foreach (ConsortiaBufferTempInfo consortiaBufferTempInfo in consortiaBufferTemps)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ConsortiaBufferTempMgr.FindConsortiaBufferTemp(consortiaBufferTempInfo.id) == null)
            produceBussiness.AddConsortiaBufferTemp(consortiaBufferTempInfo);
          else
            produceBussiness.UpdateConsortiaBufferTemp(consortiaBufferTempInfo);
        }
      }
      if (consortiaBufferTemps.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) consortiaBufferTemps.Length));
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
            ConsortiaBufferTempInfo consortiaBufferTemp = this.FindConsortiaBufferTemp(int.Parse(s));
            if (consortiaBufferTemp != null)
            {
              if (ConsortiaBufferTempMgr.FindConsortiaBufferTemp(consortiaBufferTemp.id) == null)
                produceBussiness.AddConsortiaBufferTemp(consortiaBufferTemp);
              else
                produceBussiness.UpdateConsortiaBufferTemp(consortiaBufferTemp);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) consortiaBufferTemp.name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) consortiaBufferTemp.name));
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

    public ConsortiaBufferTempModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ConsortiaBufferTempInfo>();
      this.dictionary_1 = new Dictionary<int, ConsortiaBufferTempInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
