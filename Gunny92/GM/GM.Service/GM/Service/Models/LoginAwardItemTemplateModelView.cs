// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LoginAwardItemTemplateModelView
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
  public class LoginAwardItemTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, LoginAwardItemTemplateInfo> dictionary_0;
    private Dictionary<int, LoginAwardItemTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<LoginAwardItemTemplateInfo> LoginAwardItemTemplate => this.dictionary_0.Values.ToList<LoginAwardItemTemplateInfo>();

    public List<LoginAwardItemTemplateInfo> NewLoginAwardItemTemplate => this.dictionary_1.Values.ToList<LoginAwardItemTemplateInfo>();

    public void ResetLoginAwardItemTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadLoginAwardItemTemplate(List<LoginAwardItemTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, LoginAwardItemTemplateInfo> dictionary_2 = new Dictionary<int, LoginAwardItemTemplateInfo>();
        Dictionary<int, LoginAwardItemTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, LoginAwardItemTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, LoginAwardItemTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, LoginAwardItemTemplateInfo> method_0(
      List<LoginAwardItemTemplateInfo> WMYrYdFcDH6ccSREyu,
      ref Dictionary<int, LoginAwardItemTemplateInfo> dictionary_2)
    {
      Dictionary<int, LoginAwardItemTemplateInfo> dictionary = new Dictionary<int, LoginAwardItemTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (LoginAwardItemTemplateInfo itemTemplateInfo in WMYrYdFcDH6ccSREyu)
        {
          if (!dictionary.ContainsKey(itemTemplateInfo.ID))
          {
            if (LoginAwardItemTemplateMgr.FindLoginAwardItemTemplate(itemTemplateInfo.ID) == null)
              dictionary_2.Add(itemTemplateInfo.ID, itemTemplateInfo);
            dictionary.Add(itemTemplateInfo.ID, itemTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public LoginAwardItemTemplateInfo[] GetLoginAwardItemTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<LoginAwardItemTemplateInfo>() : this.dictionary_1.Values.ToArray<LoginAwardItemTemplateInfo>();
    }

    public LoginAwardItemTemplateInfo FindLoginAwardItemTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (LoginAwardItemTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.LoginAwardItemTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetLoginAwardItemTemplate(url);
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
      LoginAwardItemTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<LoginAwardItemTemplateInfo> infos = new List<LoginAwardItemTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        LoginAwardItemTemplateInfo itemTemplateInfo = this.InitLoginAwardItemTemplate(xNode);
        if (itemTemplateInfo != null)
          infos.Add(itemTemplateInfo);
      }
      this.LoadLoginAwardItemTemplate(infos);
    }

    public LoginAwardItemTemplateInfo InitLoginAwardItemTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<LoginAwardItemTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public LoginAwardItemTemplateInfo[] Get(bool getNew) => !getNew ? this.LoginAwardItemTemplate.ToArray() : this.NewLoginAwardItemTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      LoginAwardItemTemplateInfo[] awardItemTemplates = this.GetLoginAwardItemTemplates(isNew);
      foreach (LoginAwardItemTemplateInfo itemTemplateInfo in awardItemTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (LoginAwardItemTemplateMgr.FindLoginAwardItemTemplate(itemTemplateInfo.ID) == null)
            produceBussiness.AddLoginAwardItemTemplate(itemTemplateInfo);
          else
            produceBussiness.UpdateLoginAwardItemTemplate(itemTemplateInfo);
        }
      }
      if (awardItemTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) awardItemTemplates.Length));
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
            LoginAwardItemTemplateInfo awardItemTemplate = this.FindLoginAwardItemTemplate(int.Parse(s));
            if (awardItemTemplate != null)
            {
              if (LoginAwardItemTemplateMgr.FindLoginAwardItemTemplate(awardItemTemplate.ID) == null)
                produceBussiness.AddLoginAwardItemTemplate(awardItemTemplate);
              else
                produceBussiness.UpdateLoginAwardItemTemplate(awardItemTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) awardItemTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) awardItemTemplate.ID));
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

    public LoginAwardItemTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, LoginAwardItemTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, LoginAwardItemTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
