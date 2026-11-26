// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ShopGoodsCategorysModelView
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
  public class ShopGoodsCategorysModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ShopGoodsCategorysInfo> dictionary_0;
    private Dictionary<int, ShopGoodsCategorysInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ShopGoodsCategorysInfo> ShopGoodsCategorys => this.dictionary_0.Values.ToList<ShopGoodsCategorysInfo>();

    public List<ShopGoodsCategorysInfo> NewShopGoodsCategorys => this.dictionary_1.Values.ToList<ShopGoodsCategorysInfo>();

    public void ResetShopGoodsCategorys(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadShopGoodsCategorys(List<ShopGoodsCategorysInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ShopGoodsCategorysInfo> dictionary_2 = new Dictionary<int, ShopGoodsCategorysInfo>();
        Dictionary<int, ShopGoodsCategorysInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ShopGoodsCategorysInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ShopGoodsCategorysInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ShopGoodsCategorysInfo> method_0(
      List<ShopGoodsCategorysInfo> w4tP9wkpjulGm2VrjtM,
      ref Dictionary<int, ShopGoodsCategorysInfo> dictionary_2)
    {
      Dictionary<int, ShopGoodsCategorysInfo> dictionary = new Dictionary<int, ShopGoodsCategorysInfo>();
      using (new ProduceBussiness())
      {
        foreach (ShopGoodsCategorysInfo goodsCategorysInfo in w4tP9wkpjulGm2VrjtM)
        {
          if (!dictionary.ContainsKey(goodsCategorysInfo.ID))
          {
            if (ShopGoodsCategorysMgr.FindShopGoodsCategorys(goodsCategorysInfo.ID) == null)
              dictionary_2.Add(goodsCategorysInfo.ID, goodsCategorysInfo);
            dictionary.Add(goodsCategorysInfo.ID, goodsCategorysInfo);
          }
        }
      }
      return dictionary;
    }

    public ShopGoodsCategorysInfo[] GetShopGoodsCategoryss(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ShopGoodsCategorysInfo>() : this.dictionary_1.Values.ToArray<ShopGoodsCategorysInfo>();

    public ShopGoodsCategorysInfo FindShopGoodsCategorys(int id) => !this.dictionary_0.ContainsKey(id) ? (ShopGoodsCategorysInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ShopGoodsCategorys.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetShopGoodsCategorys(url);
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
      ShopGoodsCategorysMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ShopGoodsCategorysInfo> infos = new List<ShopGoodsCategorysInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ShopGoodsCategorysInfo goodsCategorysInfo = this.InitShopGoodsCategorys(xNode);
        if (goodsCategorysInfo != null)
          infos.Add(goodsCategorysInfo);
      }
      this.LoadShopGoodsCategorys(infos);
    }

    public ShopGoodsCategorysInfo InitShopGoodsCategorys(XmlNode xNode) => XmlLinqConversion.Deserialize<ShopGoodsCategorysInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ShopGoodsCategorysInfo[] Get(bool getNew) => !getNew ? this.ShopGoodsCategorys.ToArray() : this.NewShopGoodsCategorys.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ShopGoodsCategorysInfo[] shopGoodsCategoryss = this.GetShopGoodsCategoryss(isNew);
      foreach (ShopGoodsCategorysInfo goodsCategorysInfo in shopGoodsCategoryss)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ShopGoodsCategorysMgr.FindShopGoodsCategorys(goodsCategorysInfo.ID) == null)
            produceBussiness.AddShopGoodsCategorys(goodsCategorysInfo);
          else
            produceBussiness.UpdateShopGoodsCategorys(goodsCategorysInfo);
        }
      }
      if (shopGoodsCategoryss.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) shopGoodsCategoryss.Length));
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
            ShopGoodsCategorysInfo shopGoodsCategorys = this.FindShopGoodsCategorys(int.Parse(s));
            if (shopGoodsCategorys != null)
            {
              if (ShopGoodsCategorysMgr.FindShopGoodsCategorys(shopGoodsCategorys.ID) == null)
                produceBussiness.AddShopGoodsCategorys(shopGoodsCategorys);
              else
                produceBussiness.UpdateShopGoodsCategorys(shopGoodsCategorys);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) shopGoodsCategorys.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) shopGoodsCategorys.Name));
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

    public ShopGoodsCategorysModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ShopGoodsCategorysInfo>();
      this.dictionary_1 = new Dictionary<int, ShopGoodsCategorysInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
