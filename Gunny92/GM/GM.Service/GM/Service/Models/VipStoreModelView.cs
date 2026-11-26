// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.VipStoreModelView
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
  public class VipStoreModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, VipStoreInfo> dictionary_0;
    private Dictionary<int, VipStoreInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<VipStoreInfo> VipStore => this.dictionary_0.Values.ToList<VipStoreInfo>();

    public List<VipStoreInfo> NewVipStore => this.dictionary_1.Values.ToList<VipStoreInfo>();

    public void ResetVipStore(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadVipStore(List<VipStoreInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, VipStoreInfo> dictionary_2 = new Dictionary<int, VipStoreInfo>();
        Dictionary<int, VipStoreInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, VipStoreInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, VipStoreInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, VipStoreInfo> method_0(
      List<VipStoreInfo> wLQxu0kMVWSTwZ4UOjN,
      ref Dictionary<int, VipStoreInfo> dictionary_2)
    {
      Dictionary<int, VipStoreInfo> dictionary = new Dictionary<int, VipStoreInfo>();
      using (new ProduceBussiness())
      {
        foreach (VipStoreInfo vipStoreInfo in wLQxu0kMVWSTwZ4UOjN)
        {
          if (!dictionary.ContainsKey(vipStoreInfo.ID))
          {
            if (VipStoreMgr.FindVipStore(vipStoreInfo.ID) == null)
              dictionary_2.Add(vipStoreInfo.ID, vipStoreInfo);
            dictionary.Add(vipStoreInfo.ID, vipStoreInfo);
          }
        }
      }
      return dictionary;
    }

    public VipStoreInfo[] GetVipStores(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<VipStoreInfo>() : this.dictionary_1.Values.ToArray<VipStoreInfo>();

    public VipStoreInfo FindVipStore(int id) => !this.dictionary_0.ContainsKey(id) ? (VipStoreInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.VipStore.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetVipStore(url);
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
      VipStoreMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<VipStoreInfo> infos = new List<VipStoreInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        VipStoreInfo vipStoreInfo = this.InitVipStore(xNode);
        if (vipStoreInfo != null)
          infos.Add(vipStoreInfo);
      }
      this.LoadVipStore(infos);
    }

    public VipStoreInfo InitVipStore(XmlNode xNode) => XmlLinqConversion.Deserialize<VipStoreInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public VipStoreInfo[] Get(bool getNew) => !getNew ? this.VipStore.ToArray() : this.NewVipStore.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      VipStoreInfo[] vipStores = this.GetVipStores(isNew);
      foreach (VipStoreInfo vipStoreInfo in vipStores)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (VipStoreMgr.FindVipStore(vipStoreInfo.ID) == null)
            produceBussiness.AddVipStore(vipStoreInfo);
          else
            produceBussiness.UpdateVipStore(vipStoreInfo);
        }
      }
      if (vipStores.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) vipStores.Length));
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
            VipStoreInfo vipStore = this.FindVipStore(int.Parse(s));
            if (vipStore != null)
            {
              if (VipStoreMgr.FindVipStore(vipStore.ID) == null)
                produceBussiness.AddVipStore(vipStore);
              else
                produceBussiness.UpdateVipStore(vipStore);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) vipStore.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) vipStore.ID));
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

    public VipStoreModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, VipStoreInfo>();
      this.dictionary_1 = new Dictionary<int, VipStoreInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
