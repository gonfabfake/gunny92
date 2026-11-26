// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.EveryDayActiveProgressModelView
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
  public class EveryDayActiveProgressModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, EveryDayActiveProgressInfo> dictionary_0;
    private Dictionary<int, EveryDayActiveProgressInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<EveryDayActiveProgressInfo> EveryDayActiveProgress => this.dictionary_0.Values.ToList<EveryDayActiveProgressInfo>();

    public List<EveryDayActiveProgressInfo> NewEveryDayActiveProgress => this.dictionary_1.Values.ToList<EveryDayActiveProgressInfo>();

    public void ResetEveryDayActiveProgress(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadEveryDayActiveProgress(List<EveryDayActiveProgressInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, EveryDayActiveProgressInfo> dictionary_2 = new Dictionary<int, EveryDayActiveProgressInfo>();
        Dictionary<int, EveryDayActiveProgressInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, EveryDayActiveProgressInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, EveryDayActiveProgressInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, EveryDayActiveProgressInfo> method_0(
      List<EveryDayActiveProgressInfo> Ekn9XayTeyeLXhnhL9,
      ref Dictionary<int, EveryDayActiveProgressInfo> dictionary_2)
    {
      Dictionary<int, EveryDayActiveProgressInfo> dictionary = new Dictionary<int, EveryDayActiveProgressInfo>();
      using (new ProduceBussiness())
      {
        foreach (EveryDayActiveProgressInfo activeProgressInfo in Ekn9XayTeyeLXhnhL9)
        {
          if (!dictionary.ContainsKey(activeProgressInfo.ID))
          {
            if (EveryDayActiveProgressMgr.FindEveryDayActiveProgress(activeProgressInfo.ID) == null)
              dictionary_2.Add(activeProgressInfo.ID, activeProgressInfo);
            dictionary.Add(activeProgressInfo.ID, activeProgressInfo);
          }
        }
      }
      return dictionary;
    }

    public EveryDayActiveProgressInfo[] GetEveryDayActiveProgresss(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<EveryDayActiveProgressInfo>() : this.dictionary_1.Values.ToArray<EveryDayActiveProgressInfo>();
    }

    public EveryDayActiveProgressInfo FindEveryDayActiveProgress(int id) => !this.dictionary_0.ContainsKey(id) ? (EveryDayActiveProgressInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.EveryDayActiveProgress.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetEveryDayActiveProgress(url);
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
      EveryDayActiveProgressMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<EveryDayActiveProgressInfo> infos = new List<EveryDayActiveProgressInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        EveryDayActiveProgressInfo activeProgressInfo = this.InitEveryDayActiveProgress(xNode);
        if (activeProgressInfo != null)
          infos.Add(activeProgressInfo);
      }
      this.LoadEveryDayActiveProgress(infos);
    }

    public EveryDayActiveProgressInfo InitEveryDayActiveProgress(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<EveryDayActiveProgressInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public EveryDayActiveProgressInfo[] Get(bool getNew) => !getNew ? this.EveryDayActiveProgress.ToArray() : this.NewEveryDayActiveProgress.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      EveryDayActiveProgressInfo[] dayActiveProgresss = this.GetEveryDayActiveProgresss(isNew);
      foreach (EveryDayActiveProgressInfo activeProgressInfo in dayActiveProgresss)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (EveryDayActiveProgressMgr.FindEveryDayActiveProgress(activeProgressInfo.ID) == null)
            produceBussiness.AddEveryDayActiveProgress(activeProgressInfo);
          else
            produceBussiness.UpdateEveryDayActiveProgress(activeProgressInfo);
        }
      }
      if (dayActiveProgresss.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) dayActiveProgresss.Length));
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
            EveryDayActiveProgressInfo dayActiveProgress = this.FindEveryDayActiveProgress(int.Parse(s));
            if (dayActiveProgress != null)
            {
              if (EveryDayActiveProgressMgr.FindEveryDayActiveProgress(dayActiveProgress.ID) == null)
                produceBussiness.AddEveryDayActiveProgress(dayActiveProgress);
              else
                produceBussiness.UpdateEveryDayActiveProgress(dayActiveProgress);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) dayActiveProgress.ActiveName));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) dayActiveProgress.ActiveName));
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

    public EveryDayActiveProgressModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, EveryDayActiveProgressInfo>();
      this.dictionary_1 = new Dictionary<int, EveryDayActiveProgressInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
