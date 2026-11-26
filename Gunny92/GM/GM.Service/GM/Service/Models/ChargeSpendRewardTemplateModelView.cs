// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ChargeSpendRewardTemplateModelView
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
  public class ChargeSpendRewardTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary_0;
    private Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ChargeSpendRewardTemplateInfo> ChargeSpendRewardTemplate => this.dictionary_0.Values.ToList<ChargeSpendRewardTemplateInfo>();

    public List<ChargeSpendRewardTemplateInfo> NewChargeSpendRewardTemplate => this.dictionary_1.Values.ToList<ChargeSpendRewardTemplateInfo>();

    public void ResetChargeSpendRewardTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadChargeSpendRewardTemplate(List<ChargeSpendRewardTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary_2 = new Dictionary<int, ChargeSpendRewardTemplateInfo>();
        Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ChargeSpendRewardTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ChargeSpendRewardTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ChargeSpendRewardTemplateInfo> method_0(
      List<ChargeSpendRewardTemplateInfo> R4FuNR4tsCiKOHrooi,
      ref Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary_2)
    {
      Dictionary<int, ChargeSpendRewardTemplateInfo> dictionary = new Dictionary<int, ChargeSpendRewardTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (ChargeSpendRewardTemplateInfo rewardTemplateInfo in R4FuNR4tsCiKOHrooi)
        {
          if (!dictionary.ContainsKey(rewardTemplateInfo.ID))
          {
            if (ChargeSpendRewardTemplateMgr.FindChargeSpendRewardTemplate(rewardTemplateInfo.ID) == null)
              dictionary_2.Add(rewardTemplateInfo.ID, rewardTemplateInfo);
            dictionary.Add(rewardTemplateInfo.ID, rewardTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public ChargeSpendRewardTemplateInfo[] GetChargeSpendRewardTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<ChargeSpendRewardTemplateInfo>() : this.dictionary_1.Values.ToArray<ChargeSpendRewardTemplateInfo>();
    }

    public ChargeSpendRewardTemplateInfo FindChargeSpendRewardTemplate(
      int id)
    {
      return !this.dictionary_0.ContainsKey(id) ? (ChargeSpendRewardTemplateInfo) null : this.dictionary_0[id];
    }

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ChargeSpendRewardTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetChargeSpendRewardTemplate(url);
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
      ChargeSpendRewardTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ChargeSpendRewardTemplateInfo> infos = new List<ChargeSpendRewardTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ChargeSpendRewardTemplateInfo rewardTemplateInfo = this.InitChargeSpendRewardTemplate(xNode);
        if (rewardTemplateInfo != null)
          infos.Add(rewardTemplateInfo);
      }
      this.LoadChargeSpendRewardTemplate(infos);
    }

    public ChargeSpendRewardTemplateInfo InitChargeSpendRewardTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<ChargeSpendRewardTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public ChargeSpendRewardTemplateInfo[] Get(bool getNew) => !getNew ? this.ChargeSpendRewardTemplate.ToArray() : this.NewChargeSpendRewardTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ChargeSpendRewardTemplateInfo[] spendRewardTemplates = this.GetChargeSpendRewardTemplates(isNew);
      foreach (ChargeSpendRewardTemplateInfo rewardTemplateInfo in spendRewardTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ChargeSpendRewardTemplateMgr.FindChargeSpendRewardTemplate(rewardTemplateInfo.ID) == null)
            produceBussiness.AddChargeSpendRewardTemplate(rewardTemplateInfo);
          else
            produceBussiness.UpdateChargeSpendRewardTemplate(rewardTemplateInfo);
        }
      }
      if (spendRewardTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) spendRewardTemplates.Length));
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
            ChargeSpendRewardTemplateInfo spendRewardTemplate = this.FindChargeSpendRewardTemplate(int.Parse(s));
            if (spendRewardTemplate != null)
            {
              if (ChargeSpendRewardTemplateMgr.FindChargeSpendRewardTemplate(spendRewardTemplate.ID) == null)
                produceBussiness.AddChargeSpendRewardTemplate(spendRewardTemplate);
              else
                produceBussiness.UpdateChargeSpendRewardTemplate(spendRewardTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) spendRewardTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) spendRewardTemplate.ID));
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

    public ChargeSpendRewardTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ChargeSpendRewardTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, ChargeSpendRewardTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
