// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.GoldEquipTemplateModelView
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
  public class GoldEquipTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, GoldEquipTemplateInfo> dictionary_0;
    private Dictionary<int, GoldEquipTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<GoldEquipTemplateInfo> GoldEquipTemplate => this.dictionary_0.Values.ToList<GoldEquipTemplateInfo>();

    public List<GoldEquipTemplateInfo> NewGoldEquipTemplate => this.dictionary_1.Values.ToList<GoldEquipTemplateInfo>();

    public void ResetGoldEquipTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadGoldEquipTemplate(List<GoldEquipTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, GoldEquipTemplateInfo> dictionary_2 = new Dictionary<int, GoldEquipTemplateInfo>();
        Dictionary<int, GoldEquipTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, GoldEquipTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, GoldEquipTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, GoldEquipTemplateInfo> method_0(
      List<GoldEquipTemplateInfo> GSFiLdK6vab2ErBL7D,
      ref Dictionary<int, GoldEquipTemplateInfo> dictionary_2)
    {
      Dictionary<int, GoldEquipTemplateInfo> dictionary = new Dictionary<int, GoldEquipTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (GoldEquipTemplateInfo equipTemplateInfo in GSFiLdK6vab2ErBL7D)
        {
          if (!dictionary.ContainsKey(equipTemplateInfo.ID))
          {
            if (GoldEquipTemplateMgr.FindGoldEquipTemplate(equipTemplateInfo.ID) == null)
              dictionary_2.Add(equipTemplateInfo.ID, equipTemplateInfo);
            dictionary.Add(equipTemplateInfo.ID, equipTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public GoldEquipTemplateInfo[] GetGoldEquipTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<GoldEquipTemplateInfo>() : this.dictionary_1.Values.ToArray<GoldEquipTemplateInfo>();

    public GoldEquipTemplateInfo FindGoldEquipTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (GoldEquipTemplateInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.GoldEquipTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetGoldEquipTemplate(url);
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
      GoldEquipTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<GoldEquipTemplateInfo> infos = new List<GoldEquipTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        GoldEquipTemplateInfo equipTemplateInfo = this.InitGoldEquipTemplate(xNode);
        if (equipTemplateInfo != null)
          infos.Add(equipTemplateInfo);
      }
      this.LoadGoldEquipTemplate(infos);
    }

    public GoldEquipTemplateInfo InitGoldEquipTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<GoldEquipTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public GoldEquipTemplateInfo[] Get(bool getNew) => !getNew ? this.GoldEquipTemplate.ToArray() : this.NewGoldEquipTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      GoldEquipTemplateInfo[] goldEquipTemplates = this.GetGoldEquipTemplates(isNew);
      foreach (GoldEquipTemplateInfo equipTemplateInfo in goldEquipTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (GoldEquipTemplateMgr.FindGoldEquipTemplate(equipTemplateInfo.ID) == null)
            produceBussiness.AddGoldEquipTemplate(equipTemplateInfo);
          else
            produceBussiness.UpdateGoldEquipTemplate(equipTemplateInfo);
        }
      }
      if (goldEquipTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) goldEquipTemplates.Length));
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
            GoldEquipTemplateInfo goldEquipTemplate = this.FindGoldEquipTemplate(int.Parse(s));
            if (goldEquipTemplate != null)
            {
              if (GoldEquipTemplateMgr.FindGoldEquipTemplate(goldEquipTemplate.ID) == null)
                produceBussiness.AddGoldEquipTemplate(goldEquipTemplate);
              else
                produceBussiness.UpdateGoldEquipTemplate(goldEquipTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) goldEquipTemplate.ID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) goldEquipTemplate.ID));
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

    public GoldEquipTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, GoldEquipTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, GoldEquipTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
