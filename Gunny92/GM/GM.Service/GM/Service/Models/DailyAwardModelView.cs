// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.DailyAwardModelView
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
  public class DailyAwardModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, DailyAwardInfo> dictionary_0;
    private Dictionary<int, DailyAwardInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<DailyAwardInfo> DailyAward => this.dictionary_0.Values.ToList<DailyAwardInfo>();

    public List<DailyAwardInfo> NewDailyAward => this.dictionary_1.Values.ToList<DailyAwardInfo>();

    public void ResetDailyAward(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadDailyAward(List<DailyAwardInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, DailyAwardInfo> dictionary_2 = new Dictionary<int, DailyAwardInfo>();
        Dictionary<int, DailyAwardInfo> dictionary = this.FrnMhyugpx(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, DailyAwardInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, DailyAwardInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, DailyAwardInfo> FrnMhyugpx(
      List<DailyAwardInfo> RCvYgIegoNeQLuVTME,
      ref Dictionary<int, DailyAwardInfo> dictionary_2)
    {
      Dictionary<int, DailyAwardInfo> dictionary = new Dictionary<int, DailyAwardInfo>();
      using (new ProduceBussiness())
      {
        foreach (DailyAwardInfo dailyAwardInfo in RCvYgIegoNeQLuVTME)
        {
          if (!dictionary.ContainsKey(dailyAwardInfo.ID))
          {
            if (DailyAwardMgr.FindDailyAward(dailyAwardInfo.ID) == null)
              dictionary_2.Add(dailyAwardInfo.ID, dailyAwardInfo);
            dictionary.Add(dailyAwardInfo.ID, dailyAwardInfo);
          }
        }
      }
      return dictionary;
    }

    public DailyAwardInfo[] GetDailyAwards(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<DailyAwardInfo>() : this.dictionary_1.Values.ToArray<DailyAwardInfo>();

    public DailyAwardInfo FindDailyAward(int id) => !this.dictionary_0.ContainsKey(id) ? (DailyAwardInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.DailyAward.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetDailyAward(url);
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
      DailyAwardMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<DailyAwardInfo> infos = new List<DailyAwardInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        DailyAwardInfo dailyAwardInfo = this.InitDailyAward(xNode);
        if (dailyAwardInfo != null)
          infos.Add(dailyAwardInfo);
      }
      this.LoadDailyAward(infos);
    }

    public DailyAwardInfo InitDailyAward(XmlNode xNode) => XmlLinqConversion.Deserialize<DailyAwardInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public DailyAwardInfo[] Get(bool getNew) => !getNew ? this.DailyAward.ToArray() : this.NewDailyAward.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      DailyAwardInfo[] dailyAwards = this.GetDailyAwards(isNew);
      foreach (DailyAwardInfo dailyAwardInfo in dailyAwards)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (DailyAwardMgr.FindDailyAward(dailyAwardInfo.ID) == null)
            produceBussiness.AddDailyAward(dailyAwardInfo);
          else
            produceBussiness.UpdateDailyAward(dailyAwardInfo);
        }
      }
      if (dailyAwards.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) dailyAwards.Length));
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
            DailyAwardInfo dailyAward = this.FindDailyAward(int.Parse(s));
            if (dailyAward != null)
            {
              if (DailyAwardMgr.FindDailyAward(dailyAward.ID) == null)
                produceBussiness.AddDailyAward(dailyAward);
              else
                produceBussiness.UpdateDailyAward(dailyAward);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) dailyAward.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) dailyAward.ID));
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

    public DailyAwardModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, DailyAwardInfo>();
      this.dictionary_1 = new Dictionary<int, DailyAwardInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
