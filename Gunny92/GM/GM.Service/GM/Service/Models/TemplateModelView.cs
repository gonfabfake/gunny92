// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.TemplateModelView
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
  public class TemplateModelView
  {
    private XmlDocument xmlDocument_0;
    public List<string> m_listImgUrl;
    private Dictionary<int, ItemTemplateInfo> dictionary_0;
    private Dictionary<int, ItemTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public int m_index { set; get; }

    public List<ItemTemplateInfo> ItemTemplate => this.dictionary_0.Values.ToList<ItemTemplateInfo>();

    public List<ItemTemplateInfo> NewItemTemplate => this.dictionary_1.Values.ToList<ItemTemplateInfo>();

    public void ResetItemTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.m_index = 0;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
      this.m_listImgUrl.Clear();
    }

    public void Reset()
    {
      this.m_index = 0;
      this.m_listImgUrl.Clear();
    }

    public bool LoadItemTemplate(List<ItemTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ItemTemplateInfo> dictionary_2 = new Dictionary<int, ItemTemplateInfo>();
        Dictionary<int, ItemTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ItemTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ItemTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ItemTemplateInfo> method_0(
      List<ItemTemplateInfo> B3pXMmkIrLwm3sWdJmr,
      ref Dictionary<int, ItemTemplateInfo> dictionary_2)
    {
      Dictionary<int, ItemTemplateInfo> dictionary = new Dictionary<int, ItemTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (ItemTemplateInfo itemTemplateInfo in B3pXMmkIrLwm3sWdJmr)
        {
          if (!dictionary.ContainsKey(itemTemplateInfo.TemplateID))
          {
            if (ItemTemplateMgr.FindItemTemplate(itemTemplateInfo.TemplateID) == null)
              dictionary_2.Add(itemTemplateInfo.TemplateID, itemTemplateInfo);
            dictionary.Add(itemTemplateInfo.TemplateID, itemTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public ItemTemplateInfo[] GetItemTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ItemTemplateInfo>() : this.dictionary_1.Values.ToArray<ItemTemplateInfo>();

    public ItemTemplateInfo FindItemTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (ItemTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ItemTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetItemTemplate(url);
      url = xml.IndexOf("ashx", StringComparison.Ordinal) <= 0 ? url + xml + ".xml" : url + xml;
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
      ItemTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ItemTemplateInfo> infos = new List<ItemTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList[0])
      {
        ItemTemplateInfo itemTemplateInfo = this.InitItemTemplate(xNode);
        if (itemTemplateInfo != null)
          infos.Add(itemTemplateInfo);
      }
      this.LoadItemTemplate(infos);
    }

    public ItemTemplateInfo InitItemTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<ItemTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ItemTemplateInfo[] Get(bool getNew) => !getNew ? this.ItemTemplate.ToArray() : this.NewItemTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ItemTemplateInfo[] itemTemplates = this.GetItemTemplates(isNew);
      foreach (ItemTemplateInfo itemTemplateInfo in itemTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ItemTemplateMgr.FindItemTemplate(itemTemplateInfo.TemplateID) == null)
            produceBussiness.AddItemTemplate(itemTemplateInfo);
          else
            produceBussiness.UpdateItemTemplate(itemTemplateInfo);
        }
      }
      if (itemTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) itemTemplates.Length));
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
            ItemTemplateInfo itemTemplate = this.FindItemTemplate(int.Parse(s));
            if (itemTemplate != null)
            {
              if (ItemTemplateMgr.FindItemTemplate(itemTemplate.TemplateID) == null)
                produceBussiness.AddItemTemplate(itemTemplate);
              else
                produceBussiness.UpdateItemTemplate(itemTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) itemTemplate.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) itemTemplate.Name));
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

    public void BuildResource(string source, bool isNew, ref StringBuilder sb)
    {
      ItemTemplateInfo[] itemTemplates = this.GetItemTemplates(isNew);
      this.CreateUrl(itemTemplates, source);
      sb.Append(StaticFunction.GetTranslation("XMLController.BuildResource.Success", (object) itemTemplates.Length, (object) AppSettings.LocalRes));
    }

    public bool RipResource(
      string source,
      bool isNew,
      ref StringBuilder sb,
      ref int index,
      ref int total)
    {
      int num = isNew ? this.dictionary_1.Count : this.dictionary_0.Count;
      bool flag = this.m_index < this.m_listImgUrl.Count;
      string mess = "";
      if (flag)
      {
        string url = this.m_listImgUrl[this.m_index];
        XmlManager.Rip(url, source, ref mess);
        if (string.IsNullOrEmpty(mess))
          sb.Append(StaticFunction.GetTranslation("XMLController.RipResource.Success2", (object) url, (object) AppSettings.LocalRes));
        else
          sb.Append(mess);
        ++this.m_index;
      }
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.RipResource.Success1", (object) this.m_listImgUrl.Count, (object) AppSettings.LocalRes));
      index = this.m_index;
      total = this.m_listImgUrl.Count;
      return flag;
    }

    public void BuildResourceSelected(string ids, string source, ref StringBuilder sb)
    {
      List<ItemTemplateInfo> itemTemplateInfoList = new List<ItemTemplateInfo>();
      int num = 0;
      string str = ids;
      char[] chArray = new char[1]{ ',' };
      foreach (string s in str.Split(chArray))
      {
        try
        {
          ItemTemplateInfo itemTemplate = this.FindItemTemplate(int.Parse(s));
          if (itemTemplate != null)
          {
            itemTemplateInfoList.Add(itemTemplate);
          }
          else
          {
            sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) s));
            ++num;
          }
        }
        catch (Exception ex)
        {
          sb.Append(ex.ToString());
          ++num;
        }
      }
      this.CreateUrl(itemTemplateInfoList.ToArray(), source);
      sb.Append(StaticFunction.GetTranslation("XMLController.BuildResource.Success", (object) itemTemplateInfoList.Count, (object) AppSettings.LocalRes));
    }

    public void CreateUrl(ItemTemplateInfo[] infos, string source)
    {
      foreach (ItemTemplateInfo info in infos)
      {
        if (!(info.Pic.ToLower() == "default") && !string.IsNullOrEmpty(info.Pic) && info.CategoryID != 10)
        {
          string str1 = AppSettings.BuildSrc(info.Pic, info.CategoryID, info.NeedSex, -1);
          char[] chArray1 = new char[1]{ '|' };
          foreach (string str2 in str1.Split(chArray1))
            this.m_listImgUrl.Add(source + "/" + str2);
          if (info.CategoryID == 37)
          {
            string str3 = AppSettings.FurniturePath(info.Data, info.Property2);
            char[] chArray2 = new char[1]{ '|' };
            foreach (string str4 in str3.Split(chArray2))
              this.m_listImgUrl.Add(source + "/" + str4);
          }
        }
      }
    }

    public TemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.m_listImgUrl = new List<string>();
      this.dictionary_0 = new Dictionary<int, ItemTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, ItemTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
