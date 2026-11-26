// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.XmlModel.ActivitySystemItemsModelView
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
using Tank.Data.Managers;

namespace GM.Service.Models.XmlModel
{
  public class ActivitySystemItemsModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ActivitySystemItemInfo> dictionary_0;
    private Dictionary<int, ActivitySystemItemInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ActivitySystemItemInfo> DailyAward => this.dictionary_0.Values.ToList<ActivitySystemItemInfo>();

    public List<ActivitySystemItemInfo> NewDailyAward => this.dictionary_1.Values.ToList<ActivitySystemItemInfo>();

    public void ResetActivitySystemItems(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadActivitySystemItems(List<ActivitySystemItemInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ActivitySystemItemInfo> dictionary_2 = new Dictionary<int, ActivitySystemItemInfo>();
        Dictionary<int, ActivitySystemItemInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ActivitySystemItemInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ActivitySystemItemInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ActivitySystemItemInfo> method_0(
      List<ActivitySystemItemInfo> DIRZqDkikxhXojkUm4c,
      ref Dictionary<int, ActivitySystemItemInfo> dictionary_2)
    {
      Dictionary<int, ActivitySystemItemInfo> dictionary = new Dictionary<int, ActivitySystemItemInfo>();
      using (new ProduceBussiness())
      {
        foreach (ActivitySystemItemInfo activitySystemItemInfo in DIRZqDkikxhXojkUm4c)
        {
          if (ActivitySystemItemsMgr.FindActivitySystemItems(activitySystemItemInfo.ActivityType, activitySystemItemInfo.Quality, activitySystemItemInfo.TemplateID) == null)
            dictionary_2.Add(activitySystemItemInfo.ID, activitySystemItemInfo);
          dictionary.Add(activitySystemItemInfo.ID, activitySystemItemInfo);
        }
      }
      return dictionary;
    }

    public ActivitySystemItemInfo[] GetActivitySystemItems(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ActivitySystemItemInfo>() : this.dictionary_1.Values.ToArray<ActivitySystemItemInfo>();

    public ActivitySystemItemInfo FindActivitySystemItems(int id) => !this.dictionary_0.ContainsKey(id) ? (ActivitySystemItemInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.DailyAward.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetActivitySystemItems(url);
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
      List<ActivitySystemItemInfo> infos = new List<ActivitySystemItemInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ActivitySystemItemInfo activitySystemItemInfo = this.InitActivitySystemItems(xNode);
        if (activitySystemItemInfo != null)
          infos.Add(activitySystemItemInfo);
      }
      this.LoadActivitySystemItems(infos);
    }

    public ActivitySystemItemInfo InitActivitySystemItems(XmlNode xNode) => XmlLinqConversion.Deserialize<ActivitySystemItemInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ActivitySystemItemInfo[] Get(bool getNew) => !getNew ? this.DailyAward.ToArray() : this.NewDailyAward.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ActivitySystemItemInfo[] activitySystemItems = this.GetActivitySystemItems(isNew);
      foreach (ActivitySystemItemInfo activitySystemItemInfo in activitySystemItems)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ActivitySystemItemsMgr.FindActivitySystemItems(activitySystemItemInfo.ActivityType, activitySystemItemInfo.Quality, activitySystemItemInfo.TemplateID) == null)
            produceBussiness.AddActivitySystemItems(activitySystemItemInfo);
          else
            produceBussiness.UpdateActivitySystemItems(activitySystemItemInfo);
        }
      }
      if (activitySystemItems.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) activitySystemItems.Length));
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
            ActivitySystemItemInfo activitySystemItems = this.FindActivitySystemItems(int.Parse(s));
            if (activitySystemItems != null)
            {
              if (DailyAwardMgr.FindDailyAward(activitySystemItems.ID) == null)
                produceBussiness.AddActivitySystemItems(activitySystemItems);
              else
                produceBussiness.UpdateActivitySystemItems(activitySystemItems);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) activitySystemItems.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) activitySystemItems.ID));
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

    public ActivitySystemItemsModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ActivitySystemItemInfo>();
      this.dictionary_1 = new Dictionary<int, ActivitySystemItemInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
