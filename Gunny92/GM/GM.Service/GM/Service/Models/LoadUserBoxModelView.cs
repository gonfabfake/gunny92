// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LoadUserBoxModelView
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
  public class LoadUserBoxModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, LoadUserBoxInfo> dictionary_0;
    private Dictionary<int, LoadUserBoxInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<LoadUserBoxInfo> LoadUserBox => this.dictionary_0.Values.ToList<LoadUserBoxInfo>();

    public List<LoadUserBoxInfo> NewLoadUserBox => this.dictionary_1.Values.ToList<LoadUserBoxInfo>();

    public void ResetLoadUserBox(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadLoadUserBox(List<LoadUserBoxInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, LoadUserBoxInfo> dictionary_2 = new Dictionary<int, LoadUserBoxInfo>();
        Dictionary<int, LoadUserBoxInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, LoadUserBoxInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, LoadUserBoxInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, LoadUserBoxInfo> method_0(
      List<LoadUserBoxInfo> vmvpCQmwvYJgUXk8dD,
      ref Dictionary<int, LoadUserBoxInfo> dictionary_2)
    {
      Dictionary<int, LoadUserBoxInfo> dictionary = new Dictionary<int, LoadUserBoxInfo>();
      using (new ProduceBussiness())
      {
        foreach (LoadUserBoxInfo loadUserBoxInfo in vmvpCQmwvYJgUXk8dD)
        {
          if (!dictionary.ContainsKey(loadUserBoxInfo.ID))
          {
            if (LoadUserBoxMgr.FindLoadUserBox(loadUserBoxInfo.ID) == null)
              dictionary_2.Add(loadUserBoxInfo.ID, loadUserBoxInfo);
            dictionary.Add(loadUserBoxInfo.ID, loadUserBoxInfo);
          }
        }
      }
      return dictionary;
    }

    public LoadUserBoxInfo[] GetLoadUserBoxs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<LoadUserBoxInfo>() : this.dictionary_1.Values.ToArray<LoadUserBoxInfo>();

    public LoadUserBoxInfo FindLoadUserBox(int id) => !this.dictionary_0.ContainsKey(id) ? (LoadUserBoxInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.LoadUserBox.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetLoadUserBox(url);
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
      LoadUserBoxMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<LoadUserBoxInfo> infos = new List<LoadUserBoxInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        LoadUserBoxInfo loadUserBoxInfo = this.InitLoadUserBox(xNode);
        if (loadUserBoxInfo != null)
          infos.Add(loadUserBoxInfo);
      }
      this.LoadLoadUserBox(infos);
    }

    public LoadUserBoxInfo InitLoadUserBox(XmlNode xNode) => XmlLinqConversion.Deserialize<LoadUserBoxInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public LoadUserBoxInfo[] Get(bool getNew) => !getNew ? this.LoadUserBox.ToArray() : this.NewLoadUserBox.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      LoadUserBoxInfo[] loadUserBoxs = this.GetLoadUserBoxs(isNew);
      foreach (LoadUserBoxInfo loadUserBoxInfo in loadUserBoxs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (LoadUserBoxMgr.FindLoadUserBox(loadUserBoxInfo.ID) == null)
            produceBussiness.AddLoadUserBox(loadUserBoxInfo);
          else
            produceBussiness.UpdateLoadUserBox(loadUserBoxInfo);
        }
      }
      if (loadUserBoxs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) loadUserBoxs.Length));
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
            LoadUserBoxInfo loadUserBox = this.FindLoadUserBox(int.Parse(s));
            if (loadUserBox != null)
            {
              if (LoadUserBoxMgr.FindLoadUserBox(loadUserBox.TemplateID) == null)
                produceBussiness.AddLoadUserBox(loadUserBox);
              else
                produceBussiness.UpdateLoadUserBox(loadUserBox);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) loadUserBox.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) loadUserBox.ID));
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

    public LoadUserBoxModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, LoadUserBoxInfo>();
      this.dictionary_1 = new Dictionary<int, LoadUserBoxInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
