// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.FightSpiritTemplateModelView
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
  public class FightSpiritTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, FightSpiritTemplateInfo> airqKhenQE;
    private Dictionary<int, FightSpiritTemplateInfo> dictionary_0;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<FightSpiritTemplateInfo> FightSpiritTemplate => this.airqKhenQE.Values.ToList<FightSpiritTemplateInfo>();

    public List<FightSpiritTemplateInfo> NewFightSpiritTemplate => this.dictionary_0.Values.ToList<FightSpiritTemplateInfo>();

    public void ResetFightSpiritTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.airqKhenQE.Clear();
      this.dictionary_0.Clear();
    }

    public bool LoadFightSpiritTemplate(List<FightSpiritTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, FightSpiritTemplateInfo> dictionary_1 = new Dictionary<int, FightSpiritTemplateInfo>();
        Dictionary<int, FightSpiritTemplateInfo> dictionary = this.method_0(infos, ref dictionary_1);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, FightSpiritTemplateInfo>>(ref this.airqKhenQE, dictionary);
          Interlocked.Exchange<Dictionary<int, FightSpiritTemplateInfo>>(ref this.dictionary_0, dictionary_1);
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

    private Dictionary<int, FightSpiritTemplateInfo> method_0(
      List<FightSpiritTemplateInfo> WT9OJ6OIuo9GNqXZdN,
      ref Dictionary<int, FightSpiritTemplateInfo> dictionary_1)
    {
      Dictionary<int, FightSpiritTemplateInfo> dictionary = new Dictionary<int, FightSpiritTemplateInfo>();
      using (new ProduceBussiness())
      {
        int num = 1;
        foreach (FightSpiritTemplateInfo spiritTemplateInfo in WT9OJ6OIuo9GNqXZdN)
        {
          spiritTemplateInfo.ID = num + spiritTemplateInfo.FightSpiritID;
          if (!dictionary.ContainsKey(spiritTemplateInfo.ID))
          {
            if (FightSpiritTemplateMgr.FindFightSpiritTemplate(spiritTemplateInfo.FightSpiritID, spiritTemplateInfo.Level) == null)
              dictionary_1.Add(spiritTemplateInfo.ID, spiritTemplateInfo);
            dictionary.Add(spiritTemplateInfo.ID, spiritTemplateInfo);
          }
          ++num;
        }
      }
      return dictionary;
    }

    public FightSpiritTemplateInfo[] GetFightSpiritTemplates(bool newItem) => !newItem ? this.airqKhenQE.Values.ToArray<FightSpiritTemplateInfo>() : this.dictionary_0.Values.ToArray<FightSpiritTemplateInfo>();

    public FightSpiritTemplateInfo FindFightSpiritTemplate(int id) => !this.airqKhenQE.ContainsKey(id) ? (FightSpiritTemplateInfo) null : this.airqKhenQE[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.FightSpiritTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetFightSpiritTemplate(url);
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
      FightSpiritTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<FightSpiritTemplateInfo> infos = new List<FightSpiritTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        FightSpiritTemplateInfo spiritTemplateInfo = this.InitFightSpiritTemplate(xNode);
        if (spiritTemplateInfo != null)
          infos.Add(spiritTemplateInfo);
      }
      this.LoadFightSpiritTemplate(infos);
    }

    public FightSpiritTemplateInfo InitFightSpiritTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<FightSpiritTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public FightSpiritTemplateInfo[] Get(bool getNew) => !getNew ? this.FightSpiritTemplate.ToArray() : this.NewFightSpiritTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      FightSpiritTemplateInfo[] fightSpiritTemplates = this.GetFightSpiritTemplates(isNew);
      foreach (FightSpiritTemplateInfo spiritTemplateInfo in fightSpiritTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (FightSpiritTemplateMgr.FindFightSpiritTemplate(spiritTemplateInfo.FightSpiritID, spiritTemplateInfo.Level) == null)
            produceBussiness.AddFightSpiritTemplate(spiritTemplateInfo);
          else
            produceBussiness.UpdateFightSpiritTemplate(spiritTemplateInfo);
        }
      }
      if (fightSpiritTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) fightSpiritTemplates.Length));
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
            FightSpiritTemplateInfo fightSpiritTemplate = this.FindFightSpiritTemplate(int.Parse(s));
            if (fightSpiritTemplate != null)
            {
              if (FightSpiritTemplateMgr.FindFightSpiritTemplate(fightSpiritTemplate.FightSpiritID, fightSpiritTemplate.Level) == null)
                produceBussiness.AddFightSpiritTemplate(fightSpiritTemplate);
              else
                produceBussiness.UpdateFightSpiritTemplate(fightSpiritTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) fightSpiritTemplate.FightSpiritID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) fightSpiritTemplate.FightSpiritID));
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

    public FightSpiritTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.airqKhenQE = new Dictionary<int, FightSpiritTemplateInfo>();
      this.dictionary_0 = new Dictionary<int, FightSpiritTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
