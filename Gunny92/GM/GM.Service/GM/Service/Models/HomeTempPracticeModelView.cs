// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.HomeTempPracticeModelView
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
  public class HomeTempPracticeModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, HomeTempPracticeInfo> dictionary_0;
    private Dictionary<int, HomeTempPracticeInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<HomeTempPracticeInfo> HomeTempPractice => this.dictionary_0.Values.ToList<HomeTempPracticeInfo>();

    public List<HomeTempPracticeInfo> NewHomeTempPractice => this.dictionary_1.Values.ToList<HomeTempPracticeInfo>();

    public void ResetHomeTempPractice(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadHomeTempPractice(List<HomeTempPracticeInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, HomeTempPracticeInfo> dictionary_2 = new Dictionary<int, HomeTempPracticeInfo>();
        Dictionary<int, HomeTempPracticeInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, HomeTempPracticeInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, HomeTempPracticeInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, HomeTempPracticeInfo> method_0(
      List<HomeTempPracticeInfo> ElWKBF6RGBNxrKt1BU,
      ref Dictionary<int, HomeTempPracticeInfo> dictionary_2)
    {
      Dictionary<int, HomeTempPracticeInfo> dictionary = new Dictionary<int, HomeTempPracticeInfo>();
      using (new ProduceBussiness())
      {
        foreach (HomeTempPracticeInfo tempPracticeInfo in ElWKBF6RGBNxrKt1BU)
        {
          if (!dictionary.ContainsKey(tempPracticeInfo.Level))
          {
            if (HomeTempPracticeMgr.FindHomeTempPractice(tempPracticeInfo.Level) == null)
              dictionary_2.Add(tempPracticeInfo.Level, tempPracticeInfo);
            dictionary.Add(tempPracticeInfo.Level, tempPracticeInfo);
          }
        }
      }
      return dictionary;
    }

    public HomeTempPracticeInfo[] GetHomeTempPractices(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<HomeTempPracticeInfo>() : this.dictionary_1.Values.ToArray<HomeTempPracticeInfo>();

    public HomeTempPracticeInfo FindHomeTempPractice(int id) => !this.dictionary_0.ContainsKey(id) ? (HomeTempPracticeInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.HomeTempPractice.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetHomeTempPractice(url);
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
      HomeTempPracticeMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<HomeTempPracticeInfo> infos = new List<HomeTempPracticeInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        HomeTempPracticeInfo tempPracticeInfo = this.InitHomeTempPractice(xNode);
        if (tempPracticeInfo != null)
          infos.Add(tempPracticeInfo);
      }
      this.LoadHomeTempPractice(infos);
    }

    public HomeTempPracticeInfo InitHomeTempPractice(XmlNode xNode) => XmlLinqConversion.Deserialize<HomeTempPracticeInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public HomeTempPracticeInfo[] Get(bool getNew) => !getNew ? this.HomeTempPractice.ToArray() : this.NewHomeTempPractice.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      HomeTempPracticeInfo[] homeTempPractices = this.GetHomeTempPractices(isNew);
      foreach (HomeTempPracticeInfo tempPracticeInfo in homeTempPractices)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (HomeTempPracticeMgr.FindHomeTempPractice(tempPracticeInfo.Level) == null)
            produceBussiness.AddHomeTempPractice(tempPracticeInfo);
          else
            produceBussiness.UpdateHomeTempPractice(tempPracticeInfo);
        }
      }
      if (homeTempPractices.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) homeTempPractices.Length));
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
            HomeTempPracticeInfo homeTempPractice = this.FindHomeTempPractice(int.Parse(s));
            if (homeTempPractice != null)
            {
              if (HomeTempPracticeMgr.FindHomeTempPractice(homeTempPractice.Level) == null)
                produceBussiness.AddHomeTempPractice(homeTempPractice);
              else
                produceBussiness.UpdateHomeTempPractice(homeTempPractice);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) homeTempPractice.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) homeTempPractice.Level));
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

    public HomeTempPracticeModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, HomeTempPracticeInfo>();
      this.dictionary_1 = new Dictionary<int, HomeTempPracticeInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
