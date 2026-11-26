// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.NewTitleModelView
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
  public class NewTitleModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, NewTitleInfo> dictionary_0;
    private Dictionary<int, NewTitleInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<NewTitleInfo> NewTitle => this.dictionary_0.Values.ToList<NewTitleInfo>();

    public List<NewTitleInfo> NewNewTitle => this.dictionary_1.Values.ToList<NewTitleInfo>();

    public void ResetNewTitle(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadNewTitle(List<NewTitleInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, NewTitleInfo> dictionary_2 = new Dictionary<int, NewTitleInfo>();
        Dictionary<int, NewTitleInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, NewTitleInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, NewTitleInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, NewTitleInfo> method_0(
      List<NewTitleInfo> JgVTptD1G0h2U16KuU,
      ref Dictionary<int, NewTitleInfo> dictionary_2)
    {
      Dictionary<int, NewTitleInfo> dictionary = new Dictionary<int, NewTitleInfo>();
      using (new ProduceBussiness())
      {
        foreach (NewTitleInfo newTitleInfo in JgVTptD1G0h2U16KuU)
        {
          if (!dictionary.ContainsKey(newTitleInfo.ID))
          {
            if (NewTitleMgr.FindNewTitle(newTitleInfo.ID) == null)
              dictionary_2.Add(newTitleInfo.ID, newTitleInfo);
            dictionary.Add(newTitleInfo.ID, newTitleInfo);
          }
        }
      }
      return dictionary;
    }

    public NewTitleInfo[] GetNewTitles(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<NewTitleInfo>() : this.dictionary_1.Values.ToArray<NewTitleInfo>();

    public NewTitleInfo FindNewTitle(int id) => !this.dictionary_0.ContainsKey(id) ? (NewTitleInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.NewTitle.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetNewTitle(url);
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
      NewTitleMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<NewTitleInfo> infos = new List<NewTitleInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        NewTitleInfo newTitleInfo = this.InitNewTitle(xNode);
        if (newTitleInfo != null)
          infos.Add(newTitleInfo);
      }
      this.LoadNewTitle(infos);
    }

    public NewTitleInfo InitNewTitle(XmlNode xNode) => XmlLinqConversion.Deserialize<NewTitleInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public NewTitleInfo[] Get(bool getNew) => !getNew ? this.NewTitle.ToArray() : this.NewNewTitle.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      NewTitleInfo[] newTitles = this.GetNewTitles(isNew);
      foreach (NewTitleInfo newTitleInfo in newTitles)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (NewTitleMgr.FindNewTitle(newTitleInfo.ID) == null)
            produceBussiness.AddNewTitle(newTitleInfo);
          else
            produceBussiness.UpdateNewTitle(newTitleInfo);
        }
      }
      if (newTitles.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) newTitles.Length));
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
            NewTitleInfo newTitle = this.FindNewTitle(int.Parse(s));
            if (newTitle != null)
            {
              if (NewTitleMgr.FindNewTitle(newTitle.ID) == null)
                produceBussiness.AddNewTitle(newTitle);
              else
                produceBussiness.UpdateNewTitle(newTitle);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) newTitle.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) newTitle.Name));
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

    public NewTitleModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, NewTitleInfo>();
      this.dictionary_1 = new Dictionary<int, NewTitleInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
