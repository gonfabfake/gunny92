// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.BallConfigModelView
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
  public class BallConfigModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, BallConfigInfo> dictionary_0;
    private Dictionary<int, BallConfigInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<BallConfigInfo> BallConfig => this.dictionary_0.Values.ToList<BallConfigInfo>();

    public List<BallConfigInfo> NewBallConfig => this.dictionary_1.Values.ToList<BallConfigInfo>();

    public void ResetBallConfig(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadBallConfig(List<BallConfigInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, BallConfigInfo> dictionary_2 = new Dictionary<int, BallConfigInfo>();
        Dictionary<int, BallConfigInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, BallConfigInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, BallConfigInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, BallConfigInfo> method_0(
      List<BallConfigInfo> BAY3bb3oJQc0T35kgx,
      ref Dictionary<int, BallConfigInfo> dictionary_2)
    {
      Dictionary<int, BallConfigInfo> dictionary = new Dictionary<int, BallConfigInfo>();
      using (new ProduceBussiness())
      {
        foreach (BallConfigInfo ballConfigInfo in BAY3bb3oJQc0T35kgx)
        {
          if (!dictionary.ContainsKey(ballConfigInfo.TemplateID))
          {
            if (BallConfigMgr.FindBallConfig(ballConfigInfo.TemplateID) == null)
              dictionary_2.Add(ballConfigInfo.TemplateID, ballConfigInfo);
            dictionary.Add(ballConfigInfo.TemplateID, ballConfigInfo);
          }
        }
      }
      return dictionary;
    }

    public BallConfigInfo[] GetBallConfigs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<BallConfigInfo>() : this.dictionary_1.Values.ToArray<BallConfigInfo>();

    public BallConfigInfo FindBallConfig(int id) => !this.dictionary_0.ContainsKey(id) ? (BallConfigInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.BallConfig.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetBallConfig(url);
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
      BallConfigMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<BallConfigInfo> infos = new List<BallConfigInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        BallConfigInfo ballConfigInfo = this.InitBallConfig(xNode);
        if (ballConfigInfo != null)
          infos.Add(ballConfigInfo);
      }
      this.LoadBallConfig(infos);
    }

    public BallConfigInfo InitBallConfig(XmlNode xNode) => XmlLinqConversion.Deserialize<BallConfigInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public BallConfigInfo[] Get(bool getNew) => !getNew ? this.BallConfig.ToArray() : this.NewBallConfig.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      BallConfigInfo[] ballConfigs = this.GetBallConfigs(isNew);
      foreach (BallConfigInfo ballConfigInfo in ballConfigs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (BallConfigMgr.FindBallConfig(ballConfigInfo.TemplateID) == null)
            produceBussiness.AddBallConfig(ballConfigInfo);
          else
            produceBussiness.UpdateBallConfig(ballConfigInfo);
        }
      }
      if (ballConfigs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) ballConfigs.Length));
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
            BallConfigInfo ballConfig = this.FindBallConfig(int.Parse(s));
            if (ballConfig != null)
            {
              if (BallConfigMgr.FindBallConfig(ballConfig.TemplateID) == null)
                produceBussiness.AddBallConfig(ballConfig);
              else
                produceBussiness.UpdateBallConfig(ballConfig);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) ballConfig.TemplateID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) ballConfig.TemplateID));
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

    public BallConfigModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, BallConfigInfo>();
      this.dictionary_1 = new Dictionary<int, BallConfigInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
