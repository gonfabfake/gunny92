// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.CardGrooveUpdateModelView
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
  public class CardGrooveUpdateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, CardGrooveUpdateInfo> dictionary_0;
    private Dictionary<int, CardGrooveUpdateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<CardGrooveUpdateInfo> CardGrooveUpdate => this.dictionary_0.Values.ToList<CardGrooveUpdateInfo>();

    public List<CardGrooveUpdateInfo> NewCardGrooveUpdate => this.dictionary_1.Values.ToList<CardGrooveUpdateInfo>();

    public void ResetCardGrooveUpdate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadCardGrooveUpdate(List<CardGrooveUpdateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, CardGrooveUpdateInfo> dictionary_2 = new Dictionary<int, CardGrooveUpdateInfo>();
        Dictionary<int, CardGrooveUpdateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, CardGrooveUpdateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, CardGrooveUpdateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, CardGrooveUpdateInfo> method_0(
      List<CardGrooveUpdateInfo> CUMrRQMi0lOKdVOdsY,
      ref Dictionary<int, CardGrooveUpdateInfo> dictionary_2)
    {
      Dictionary<int, CardGrooveUpdateInfo> dictionary = new Dictionary<int, CardGrooveUpdateInfo>();
      using (new ProduceBussiness())
      {
        foreach (CardGrooveUpdateInfo grooveUpdateInfo in CUMrRQMi0lOKdVOdsY)
        {
          if (!dictionary.ContainsKey(grooveUpdateInfo.ID))
          {
            if (CardGrooveUpdateMgr.FindCardGrooveUpdate(grooveUpdateInfo.ID) == null)
              dictionary_2.Add(grooveUpdateInfo.ID, grooveUpdateInfo);
            dictionary.Add(grooveUpdateInfo.ID, grooveUpdateInfo);
          }
        }
      }
      return dictionary;
    }

    public CardGrooveUpdateInfo[] GetCardGrooveUpdates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<CardGrooveUpdateInfo>() : this.dictionary_1.Values.ToArray<CardGrooveUpdateInfo>();

    public CardGrooveUpdateInfo FindCardGrooveUpdate(int id) => !this.dictionary_0.ContainsKey(id) ? (CardGrooveUpdateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.CardGrooveUpdate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetCardGrooveUpdate(url);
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
      CardGrooveUpdateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<CardGrooveUpdateInfo> infos = new List<CardGrooveUpdateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        CardGrooveUpdateInfo grooveUpdateInfo = this.InitCardGrooveUpdate(xNode);
        if (grooveUpdateInfo != null)
          infos.Add(grooveUpdateInfo);
      }
      this.LoadCardGrooveUpdate(infos);
    }

    public CardGrooveUpdateInfo InitCardGrooveUpdate(XmlNode xNode) => XmlLinqConversion.Deserialize<CardGrooveUpdateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public CardGrooveUpdateInfo[] Get(bool getNew) => !getNew ? this.CardGrooveUpdate.ToArray() : this.NewCardGrooveUpdate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      CardGrooveUpdateInfo[] cardGrooveUpdates = this.GetCardGrooveUpdates(isNew);
      foreach (CardGrooveUpdateInfo grooveUpdateInfo in cardGrooveUpdates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (CardGrooveUpdateMgr.FindCardGrooveUpdate(grooveUpdateInfo.ID) == null)
            produceBussiness.AddCardGrooveUpdate(grooveUpdateInfo);
          else
            produceBussiness.UpdateCardGrooveUpdate(grooveUpdateInfo);
        }
      }
      if (cardGrooveUpdates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) cardGrooveUpdates.Length));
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
            CardGrooveUpdateInfo cardGrooveUpdate = this.FindCardGrooveUpdate(int.Parse(s));
            if (cardGrooveUpdate != null)
            {
              if (CardGrooveUpdateMgr.FindCardGrooveUpdate(cardGrooveUpdate.ID) == null)
                produceBussiness.AddCardGrooveUpdate(cardGrooveUpdate);
              else
                produceBussiness.UpdateCardGrooveUpdate(cardGrooveUpdate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) cardGrooveUpdate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) cardGrooveUpdate.ID));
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

    public CardGrooveUpdateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, CardGrooveUpdateInfo>();
      this.dictionary_1 = new Dictionary<int, CardGrooveUpdateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
