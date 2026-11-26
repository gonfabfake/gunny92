// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LevelModelView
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
  public class LevelModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, LevelInfo> dictionary_0;
    private Dictionary<int, LevelInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<LevelInfo> Level => this.dictionary_0.Values.ToList<LevelInfo>();

    public List<LevelInfo> NewLevel => this.dictionary_1.Values.ToList<LevelInfo>();

    public void ResetLevel(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadLevel(List<LevelInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, LevelInfo> dictionary_2 = new Dictionary<int, LevelInfo>();
        Dictionary<int, LevelInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, LevelInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, LevelInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, LevelInfo> method_0(
      List<LevelInfo> C4L0yVX9ZF1EVQbyQx,
      ref Dictionary<int, LevelInfo> dictionary_2)
    {
      Dictionary<int, LevelInfo> dictionary = new Dictionary<int, LevelInfo>();
      using (new ProduceBussiness())
      {
        foreach (LevelInfo levelInfo in C4L0yVX9ZF1EVQbyQx)
        {
          if (!dictionary.ContainsKey(levelInfo.Grade))
          {
            if (LevelMgr.FindLevel(levelInfo.Grade) == null)
              dictionary_2.Add(levelInfo.Grade, levelInfo);
            dictionary.Add(levelInfo.Grade, levelInfo);
          }
        }
      }
      return dictionary;
    }

    public LevelInfo[] GetLevels(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<LevelInfo>() : this.dictionary_1.Values.ToArray<LevelInfo>();

    public LevelInfo FindLevel(int id) => !this.dictionary_0.ContainsKey(id) ? (LevelInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Level.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetLevel(url);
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
      LevelMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<LevelInfo> infos = new List<LevelInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        LevelInfo levelInfo = this.InitLevel(xNode);
        if (levelInfo != null)
          infos.Add(levelInfo);
      }
      this.LoadLevel(infos);
    }

    public LevelInfo InitLevel(XmlNode xNode) => XmlLinqConversion.Deserialize<LevelInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public LevelInfo[] Get(bool getNew) => !getNew ? this.Level.ToArray() : this.NewLevel.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      LevelInfo[] levels = this.GetLevels(isNew);
      foreach (LevelInfo levelInfo in levels)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (LevelMgr.FindLevel(levelInfo.Grade) == null)
            produceBussiness.AddLevel(levelInfo);
          else
            produceBussiness.UpdateLevel(levelInfo);
        }
      }
      if (levels.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) levels.Length));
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
            LevelInfo level = this.FindLevel(int.Parse(s));
            if (level != null)
            {
              if (LevelMgr.FindLevel(level.Grade) == null)
                produceBussiness.AddLevel(level);
              else
                produceBussiness.UpdateLevel(level);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) level.Grade));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) level.Grade));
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

    public LevelModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, LevelInfo>();
      this.dictionary_1 = new Dictionary<int, LevelInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
