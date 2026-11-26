// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.StrengThenExpModelView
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
  public class StrengThenExpModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, StrengThenExpInfo> dictionary_0;
    private Dictionary<int, StrengThenExpInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<StrengThenExpInfo> StrengThenExp => this.dictionary_0.Values.ToList<StrengThenExpInfo>();

    public List<StrengThenExpInfo> NewStrengThenExp => this.dictionary_1.Values.ToList<StrengThenExpInfo>();

    public void ResetStrengThenExp(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadStrengThenExp(List<StrengThenExpInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, StrengThenExpInfo> dictionary_2 = new Dictionary<int, StrengThenExpInfo>();
        Dictionary<int, StrengThenExpInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, StrengThenExpInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, StrengThenExpInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, StrengThenExpInfo> method_0(
      List<StrengThenExpInfo> U1IchwkH2044rnkC0OB,
      ref Dictionary<int, StrengThenExpInfo> dictionary_2)
    {
      Dictionary<int, StrengThenExpInfo> dictionary = new Dictionary<int, StrengThenExpInfo>();
      using (new ProduceBussiness())
      {
        foreach (StrengThenExpInfo strengThenExpInfo in U1IchwkH2044rnkC0OB)
        {
          if (!dictionary.ContainsKey(strengThenExpInfo.Level))
          {
            if (StrengThenExpMgr.FindStrengThenExp(strengThenExpInfo.Level) == null)
              dictionary_2.Add(strengThenExpInfo.Level, strengThenExpInfo);
            dictionary.Add(strengThenExpInfo.Level, strengThenExpInfo);
          }
        }
      }
      return dictionary;
    }

    public StrengThenExpInfo[] GetStrengThenExps(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<StrengThenExpInfo>() : this.dictionary_1.Values.ToArray<StrengThenExpInfo>();

    public StrengThenExpInfo FindStrengThenExp(int id) => !this.dictionary_0.ContainsKey(id) ? (StrengThenExpInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.StrengThenExp.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetStrengThenExp(url);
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
      StrengThenExpMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<StrengThenExpInfo> infos = new List<StrengThenExpInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        StrengThenExpInfo strengThenExpInfo = this.InitStrengThenExp(xNode);
        if (strengThenExpInfo != null)
          infos.Add(strengThenExpInfo);
      }
      this.LoadStrengThenExp(infos);
    }

    public StrengThenExpInfo InitStrengThenExp(XmlNode xNode) => XmlLinqConversion.Deserialize<StrengThenExpInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public StrengThenExpInfo[] Get(bool getNew) => !getNew ? this.StrengThenExp.ToArray() : this.NewStrengThenExp.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      StrengThenExpInfo[] strengThenExps = this.GetStrengThenExps(isNew);
      foreach (StrengThenExpInfo strengThenExpInfo in strengThenExps)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (StrengThenExpMgr.FindStrengThenExp(strengThenExpInfo.Level) == null)
            produceBussiness.AddStrengThenExp(strengThenExpInfo);
          else
            produceBussiness.UpdateStrengThenExp(strengThenExpInfo);
        }
      }
      if (strengThenExps.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) strengThenExps.Length));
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
            StrengThenExpInfo strengThenExp = this.FindStrengThenExp(int.Parse(s));
            if (strengThenExp != null)
            {
              if (StrengThenExpMgr.FindStrengThenExp(strengThenExp.Level) == null)
                produceBussiness.AddStrengThenExp(strengThenExp);
              else
                produceBussiness.UpdateStrengThenExp(strengThenExp);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) strengThenExp.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) strengThenExp.Level));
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

    public StrengThenExpModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, StrengThenExpInfo>();
      this.dictionary_1 = new Dictionary<int, StrengThenExpInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
