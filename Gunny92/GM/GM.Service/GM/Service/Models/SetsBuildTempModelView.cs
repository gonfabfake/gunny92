// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.SetsBuildTempModelView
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
  public class SetsBuildTempModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, SetsBuildTempInfo> dictionary_0;
    private Dictionary<int, SetsBuildTempInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<SetsBuildTempInfo> SetsBuildTemp => this.dictionary_0.Values.ToList<SetsBuildTempInfo>();

    public List<SetsBuildTempInfo> NewSetsBuildTemp => this.dictionary_1.Values.ToList<SetsBuildTempInfo>();

    public void ResetSetsBuildTemp(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadSetsBuildTemp(List<SetsBuildTempInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, SetsBuildTempInfo> dictionary_2 = new Dictionary<int, SetsBuildTempInfo>();
        Dictionary<int, SetsBuildTempInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, SetsBuildTempInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, SetsBuildTempInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, SetsBuildTempInfo> method_0(
      List<SetsBuildTempInfo> WhpMM6zaSXJb8mKxpg,
      ref Dictionary<int, SetsBuildTempInfo> dictionary_2)
    {
      Dictionary<int, SetsBuildTempInfo> dictionary = new Dictionary<int, SetsBuildTempInfo>();
      using (new ProduceBussiness())
      {
        foreach (SetsBuildTempInfo setsBuildTempInfo in WhpMM6zaSXJb8mKxpg)
        {
          if (!dictionary.ContainsKey(setsBuildTempInfo.Level))
          {
            if (SetsBuildTempMgr.FindSetsBuildTemp(setsBuildTempInfo.Level) == null)
              dictionary_2.Add(setsBuildTempInfo.Level, setsBuildTempInfo);
            dictionary.Add(setsBuildTempInfo.Level, setsBuildTempInfo);
          }
        }
      }
      return dictionary;
    }

    public SetsBuildTempInfo[] GetSetsBuildTemps(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<SetsBuildTempInfo>() : this.dictionary_1.Values.ToArray<SetsBuildTempInfo>();

    public SetsBuildTempInfo FindSetsBuildTemp(int id) => !this.dictionary_0.ContainsKey(id) ? (SetsBuildTempInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.SetsBuildTemp.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetSetsBuildTemp(url);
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
      SetsBuildTempMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<SetsBuildTempInfo> infos = new List<SetsBuildTempInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        SetsBuildTempInfo setsBuildTempInfo = this.InitSetsBuildTemp(xNode);
        if (setsBuildTempInfo != null)
          infos.Add(setsBuildTempInfo);
      }
      this.LoadSetsBuildTemp(infos);
    }

    public SetsBuildTempInfo InitSetsBuildTemp(XmlNode xNode) => XmlLinqConversion.Deserialize<SetsBuildTempInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public SetsBuildTempInfo[] Get(bool getNew) => !getNew ? this.SetsBuildTemp.ToArray() : this.NewSetsBuildTemp.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      SetsBuildTempInfo[] setsBuildTemps = this.GetSetsBuildTemps(isNew);
      foreach (SetsBuildTempInfo setsBuildTempInfo in setsBuildTemps)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (SetsBuildTempMgr.FindSetsBuildTemp(setsBuildTempInfo.Level) == null)
            produceBussiness.AddSetsBuildTemp(setsBuildTempInfo);
          else
            produceBussiness.UpdateSetsBuildTemp(setsBuildTempInfo);
        }
      }
      if (setsBuildTemps.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) setsBuildTemps.Length));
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
            SetsBuildTempInfo setsBuildTemp = this.FindSetsBuildTemp(int.Parse(s));
            if (setsBuildTemp != null)
            {
              if (SetsBuildTempMgr.FindSetsBuildTemp(setsBuildTemp.Level) == null)
                produceBussiness.AddSetsBuildTemp(setsBuildTemp);
              else
                produceBussiness.UpdateSetsBuildTemp(setsBuildTemp);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) setsBuildTemp.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) setsBuildTemp.Level));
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

    public SetsBuildTempModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, SetsBuildTempInfo>();
      this.dictionary_1 = new Dictionary<int, SetsBuildTempInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
