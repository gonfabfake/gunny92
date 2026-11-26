// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ServerPropertyModelView
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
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
  public class ServerPropertyModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary_0;
    private Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<SqlDataProvider.Data.ServerProperty> ServerProperty => this.dictionary_0.Values.ToList<SqlDataProvider.Data.ServerProperty>();

    public List<SqlDataProvider.Data.ServerProperty> NewServerProperty => this.dictionary_1.Values.ToList<SqlDataProvider.Data.ServerProperty>();

    public void ResetServerProperty(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadServerProperty(List<SqlDataProvider.Data.ServerProperty> infos)
    {
      bool flag;
      try
      {
        Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary_2 = new Dictionary<string, SqlDataProvider.Data.ServerProperty>();
        Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<string, SqlDataProvider.Data.ServerProperty>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<string, SqlDataProvider.Data.ServerProperty>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<string, SqlDataProvider.Data.ServerProperty> method_0(
      List<SqlDataProvider.Data.ServerProperty> cBq4Ya2wR5BrMDgxjy,
      ref Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary_2)
    {
      Dictionary<string, SqlDataProvider.Data.ServerProperty> dictionary = new Dictionary<string, SqlDataProvider.Data.ServerProperty>();
      using (new ProduceBussiness())
      {
        foreach (SqlDataProvider.Data.ServerProperty serverProperty1 in cBq4Ya2wR5BrMDgxjy)
        {
          if (!dictionary.ContainsKey(serverProperty1.Name))
          {
            SqlDataProvider.Data.ServerProperty serverProperty2 = ServerPropertyMgr.FindServerProperty(serverProperty1.Name);
            if (serverProperty2 == null)
            {
              if (serverProperty1.ID == 0)
                serverProperty1.ID = ServerPropertyMgr.NextId();
              dictionary_2.Add(serverProperty1.Name, serverProperty1);
            }
            else
              serverProperty1.ID = serverProperty2.ID;
            dictionary.Add(serverProperty1.Name, serverProperty1);
          }
        }
      }
      return dictionary;
    }

    public SqlDataProvider.Data.ServerProperty[] GetServerPropertys(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<SqlDataProvider.Data.ServerProperty>() : this.dictionary_1.Values.ToArray<SqlDataProvider.Data.ServerProperty>();

    public SqlDataProvider.Data.ServerProperty FindServerProperty(string name) => !this.dictionary_0.ContainsKey(name) ? (SqlDataProvider.Data.ServerProperty) null : this.dictionary_0[name];

    public SqlDataProvider.Data.ServerProperty FindServerPropertyID(string id)
    {
      SqlDataProvider.Data.ServerProperty serverProperty1;
      foreach (SqlDataProvider.Data.ServerProperty serverProperty2 in this.dictionary_0.Values)
      {
        if (serverProperty2.ID.ToString() == id)
        {
          serverProperty1 = serverProperty2;
          goto label_7;
        }
      }
      serverProperty1 = (SqlDataProvider.Data.ServerProperty) null;
label_7:
      return serverProperty1;
    }

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ServerProperty.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetServerProperty(url);
      url = xml.IndexOf("ashx", StringComparison.OrdinalIgnoreCase) <= 0 ? url + xml + ".xml" : url + xml;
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
      ServerPropertyMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<SqlDataProvider.Data.ServerProperty> infos = new List<SqlDataProvider.Data.ServerProperty>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        SqlDataProvider.Data.ServerProperty serverProperty = this.InitServerProperty(xNode);
        if (serverProperty != null)
          infos.Add(serverProperty);
      }
      this.LoadServerProperty(infos);
    }

    public SqlDataProvider.Data.ServerProperty InitServerProperty(XmlNode xNode) => XmlLinqConversion.Deserialize<SqlDataProvider.Data.ServerProperty>(XmlLinqConversion.XmlNodeToString(xNode));

    public SqlDataProvider.Data.ServerProperty[] Get(bool getNew) => !getNew ? this.ServerProperty.ToArray() : this.NewServerProperty.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      SqlDataProvider.Data.ServerProperty[] serverPropertys = this.GetServerPropertys(isNew);
      foreach (SqlDataProvider.Data.ServerProperty serverProperty in serverPropertys)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ServerPropertyMgr.FindServerProperty(serverProperty.Name) == null)
          {
            if (serverProperty.ID == 0)
              serverProperty.ID = ServerPropertyMgr.NextId();
            produceBussiness.AddServerProperty(serverProperty);
          }
          else
            produceBussiness.UpdateServerProperty(serverProperty);
        }
      }
      if (serverPropertys.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) serverPropertys.Length));
      this.Load();
      return true;
    }

    public bool ImportSelected(string ids, ref StringBuilder sb)
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        string str = ids;
        char[] chArray = new char[1]{ ',' };
        foreach (string id in str.Split(chArray))
        {
          try
          {
            SqlDataProvider.Data.ServerProperty serverPropertyId = this.FindServerPropertyID(id);
            if (serverPropertyId != null)
            {
              if (ServerPropertyMgr.FindServerProperty(serverPropertyId.Name) == null)
                produceBussiness.AddServerProperty(serverPropertyId);
              else
                produceBussiness.UpdateServerProperty(serverPropertyId);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) serverPropertyId.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) id));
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

    public ServerPropertyModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<string, SqlDataProvider.Data.ServerProperty>();
      this.dictionary_1 = new Dictionary<string, SqlDataProvider.Data.ServerProperty>();
      // ISSUE: explicit constructor call
      
    }
  }
}
