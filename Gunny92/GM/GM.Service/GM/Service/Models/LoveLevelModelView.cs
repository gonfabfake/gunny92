// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LoveLevelModelView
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
  public class LoveLevelModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, LoveLevelInfo> dictionary_0;
    private Dictionary<int, LoveLevelInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<LoveLevelInfo> LoveLevel => this.dictionary_0.Values.ToList<LoveLevelInfo>();

    public List<LoveLevelInfo> NewLoveLevel => this.dictionary_1.Values.ToList<LoveLevelInfo>();

    public void ResetLoveLevel(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadLoveLevel(List<LoveLevelInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, LoveLevelInfo> dictionary_2 = new Dictionary<int, LoveLevelInfo>();
        Dictionary<int, LoveLevelInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, LoveLevelInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, LoveLevelInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, LoveLevelInfo> method_0(
      List<LoveLevelInfo> fOlFvQNa9kSP6LCmBD,
      ref Dictionary<int, LoveLevelInfo> dictionary_2)
    {
      Dictionary<int, LoveLevelInfo> dictionary = new Dictionary<int, LoveLevelInfo>();
      using (new ProduceBussiness())
      {
        foreach (LoveLevelInfo loveLevelInfo in fOlFvQNa9kSP6LCmBD)
        {
          if (!dictionary.ContainsKey(loveLevelInfo.Level))
          {
            if (LoveLevelMgr.FindLoveLevel(loveLevelInfo.Level) == null)
              dictionary_2.Add(loveLevelInfo.Level, loveLevelInfo);
            dictionary.Add(loveLevelInfo.Level, loveLevelInfo);
          }
        }
      }
      return dictionary;
    }

    public LoveLevelInfo[] GetLoveLevels(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<LoveLevelInfo>() : this.dictionary_1.Values.ToArray<LoveLevelInfo>();

    public LoveLevelInfo FindLoveLevel(int id) => !this.dictionary_0.ContainsKey(id) ? (LoveLevelInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.LoveLevel.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetLoveLevel(url);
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
      LoveLevelMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<LoveLevelInfo> infos = new List<LoveLevelInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        LoveLevelInfo loveLevelInfo = this.InitLoveLevel(xNode);
        if (loveLevelInfo != null)
          infos.Add(loveLevelInfo);
      }
      this.LoadLoveLevel(infos);
    }

    public LoveLevelInfo InitLoveLevel(XmlNode xNode) => XmlLinqConversion.Deserialize<LoveLevelInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public LoveLevelInfo[] Get(bool getNew) => !getNew ? this.LoveLevel.ToArray() : this.NewLoveLevel.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      LoveLevelInfo[] loveLevels = this.GetLoveLevels(isNew);
      foreach (LoveLevelInfo loveLevelInfo in loveLevels)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (LoveLevelMgr.FindLoveLevel(loveLevelInfo.Level) == null)
            produceBussiness.AddLoveLevel(loveLevelInfo);
          else
            produceBussiness.UpdateLoveLevel(loveLevelInfo);
        }
      }
      if (loveLevels.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) loveLevels.Length));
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
            LoveLevelInfo loveLevel = this.FindLoveLevel(int.Parse(s));
            if (loveLevel != null)
            {
              if (LoveLevelMgr.FindLoveLevel(loveLevel.Level) == null)
                produceBussiness.AddLoveLevel(loveLevel);
              else
                produceBussiness.UpdateLoveLevel(loveLevel);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) loveLevel.Level));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) loveLevel.Level));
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

    public LoveLevelModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, LoveLevelInfo>();
      this.dictionary_1 = new Dictionary<int, LoveLevelInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
