// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ShopGoodsShowListModelView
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
  public class ShopGoodsShowListModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ShopShowModel> dictionary_0;
    private Dictionary<int, ShopShowModel> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ShopShowModel> ShopGoodsShowList => this.dictionary_0.Values.ToList<ShopShowModel>();

    public List<ShopShowModel> NewShopGoodsShowList => this.dictionary_1.Values.ToList<ShopShowModel>();

    public void ResetShopGoodsShowList(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadShopGoodsShowList(List<ShopShowModel> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ShopShowModel> dictionary_2 = new Dictionary<int, ShopShowModel>();
        Dictionary<int, ShopShowModel> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ShopShowModel>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ShopShowModel>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ShopShowModel> method_0(
      List<ShopShowModel> xoRFCGkkkJ2hkqHAmDt,
      ref Dictionary<int, ShopShowModel> dictionary_2)
    {
      Dictionary<int, ShopShowModel> dictionary = new Dictionary<int, ShopShowModel>();
      using (new ProduceBussiness())
      {
        foreach (ShopShowModel shopShowModel in xoRFCGkkkJ2hkqHAmDt)
        {
          if (!dictionary.ContainsKey(shopShowModel.ShopShow.ShopId))
          {
            if (ShopGoodsShowListMgr.FindShopGoodsShowLists(shopShowModel.ShopShow.ShopId).Count == 0)
              dictionary_2.Add(shopShowModel.ShopShow.ShopId, shopShowModel);
            dictionary.Add(shopShowModel.ShopShow.ShopId, shopShowModel);
          }
        }
      }
      return dictionary;
    }

    public ShopShowModel[] GetShopGoodsShowLists(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ShopShowModel>() : this.dictionary_1.Values.ToArray<ShopShowModel>();

    public ShopShowModel FindShopGoodsShowList(int id) => !this.dictionary_0.ContainsKey(id) ? (ShopShowModel) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ShopGoodsShowList.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetShopGoodsShowList(url);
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
      ShopGoodsShowListMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ShopShowModel> infos = new List<ShopShowModel>();
      foreach (XmlNode xNode in xmlNodeList[0])
      {
        ShopGoodsShowListInfo goodsShowListInfo = this.InitShopGoodsShowList(xNode);
        if (goodsShowListInfo != null)
        {
          ShopShowModel shopShowModel = new ShopShowModel()
          {
            ShopShow = goodsShowListInfo,
            Shop = ShopItemMgr.FindShopItem(goodsShowListInfo.ShopId)
          };
          if (shopShowModel.Shop != null)
            shopShowModel.Template = ItemTemplateMgr.FindItemTemplate(shopShowModel.Shop.TemplateID);
          infos.Add(shopShowModel);
        }
      }
      this.LoadShopGoodsShowList(infos);
    }

    public ShopGoodsShowListInfo InitShopGoodsShowList(XmlNode xNode) => XmlLinqConversion.Deserialize<ShopGoodsShowListInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ShopShowModel[] Get(bool getNew) => !getNew ? this.ShopGoodsShowList.ToArray() : this.NewShopGoodsShowList.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ShopShowModel[] shopGoodsShowLists = this.GetShopGoodsShowLists(isNew);
      foreach (ShopShowModel shopShowModel in shopGoodsShowLists)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ShopGoodsShowListMgr.GetShopGoodsShow(shopShowModel.ShopShow.Type, shopShowModel.ShopShow.ShopId) == null)
            produceBussiness.AddShopGoodsShowList(shopShowModel.ShopShow);
        }
      }
      if (shopGoodsShowLists.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) shopGoodsShowLists.Length));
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
            ShopShowModel shopGoodsShowList = this.FindShopGoodsShowList(int.Parse(s));
            if (shopGoodsShowList != null)
            {
              if (ShopGoodsShowListMgr.GetShopGoodsShow(shopGoodsShowList.ShopShow.Type, shopGoodsShowList.ShopShow.ShopId) == null)
                produceBussiness.AddShopGoodsShowList(shopGoodsShowList.ShopShow);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) shopGoodsShowList.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) s));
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

    public ShopGoodsShowListModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ShopShowModel>();
      this.dictionary_1 = new Dictionary<int, ShopShowModel>();
      // ISSUE: explicit constructor call
      
    }
  }
}
