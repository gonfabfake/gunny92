// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.EveryDayActivePointTemplateModelView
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
  public class EveryDayActivePointTemplateModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, EveryDayActivePointTemplateInfo> dictionary_0;
    private Dictionary<int, EveryDayActivePointTemplateInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<EveryDayActivePointTemplateInfo> EveryDayActivePointTemplate => this.dictionary_0.Values.ToList<EveryDayActivePointTemplateInfo>();

    public List<EveryDayActivePointTemplateInfo> NewEveryDayActivePointTemplate => this.dictionary_1.Values.ToList<EveryDayActivePointTemplateInfo>();

    public void ResetEveryDayActivePointTemplate(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadEveryDayActivePointTemplate(List<EveryDayActivePointTemplateInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, EveryDayActivePointTemplateInfo> dictionary_2 = new Dictionary<int, EveryDayActivePointTemplateInfo>();
        Dictionary<int, EveryDayActivePointTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, EveryDayActivePointTemplateInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, EveryDayActivePointTemplateInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, EveryDayActivePointTemplateInfo> method_0(
      List<EveryDayActivePointTemplateInfo> npT1stvQRrMEaKkJPi,
      ref Dictionary<int, EveryDayActivePointTemplateInfo> dictionary_2)
    {
      Dictionary<int, EveryDayActivePointTemplateInfo> dictionary = new Dictionary<int, EveryDayActivePointTemplateInfo>();
      using (new ProduceBussiness())
      {
        foreach (EveryDayActivePointTemplateInfo pointTemplateInfo in npT1stvQRrMEaKkJPi)
        {
          if (!dictionary.ContainsKey(pointTemplateInfo.ID))
          {
            if (EveryDayActivePointTemplateMgr.FindEveryDayActivePointTemplate(pointTemplateInfo.ID) == null)
              dictionary_2.Add(pointTemplateInfo.ID, pointTemplateInfo);
            dictionary.Add(pointTemplateInfo.ID, pointTemplateInfo);
          }
        }
      }
      return dictionary;
    }

    public EveryDayActivePointTemplateInfo[] GetEveryDayActivePointTemplates(
      bool newItem)
    {
      return !newItem ? this.dictionary_0.Values.ToArray<EveryDayActivePointTemplateInfo>() : this.dictionary_1.Values.ToArray<EveryDayActivePointTemplateInfo>();
    }

    public EveryDayActivePointTemplateInfo FindEveryDayActivePointTemplate(
      int id)
    {
      return !this.dictionary_0.ContainsKey(id) ? (EveryDayActivePointTemplateInfo) null : this.dictionary_0[id];
    }

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.EveryDayActivePointTemplate.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetEveryDayActivePointTemplate(url);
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
      EveryDayActivePointTemplateMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<EveryDayActivePointTemplateInfo> infos = new List<EveryDayActivePointTemplateInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        EveryDayActivePointTemplateInfo pointTemplateInfo = this.InitEveryDayActivePointTemplate(xNode);
        if (pointTemplateInfo != null)
          infos.Add(pointTemplateInfo);
      }
      this.LoadEveryDayActivePointTemplate(infos);
    }

    public EveryDayActivePointTemplateInfo InitEveryDayActivePointTemplate(
      XmlNode xNode)
    {
      return XmlLinqConversion.Deserialize<EveryDayActivePointTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));
    }

    public EveryDayActivePointTemplateInfo[] Get(bool getNew) => !getNew ? this.EveryDayActivePointTemplate.ToArray() : this.NewEveryDayActivePointTemplate.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      EveryDayActivePointTemplateInfo[] activePointTemplates = this.GetEveryDayActivePointTemplates(isNew);
      foreach (EveryDayActivePointTemplateInfo pointTemplateInfo in activePointTemplates)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (EveryDayActivePointTemplateMgr.FindEveryDayActivePointTemplate(pointTemplateInfo.ID) == null)
            produceBussiness.AddEveryDayActivePointTemplate(pointTemplateInfo);
          else
            produceBussiness.UpdateEveryDayActivePointTemplate(pointTemplateInfo);
        }
      }
      if (activePointTemplates.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) activePointTemplates.Length));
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
            EveryDayActivePointTemplateInfo activePointTemplate = this.FindEveryDayActivePointTemplate(int.Parse(s));
            if (activePointTemplate != null)
            {
              if (EveryDayActivePointTemplateMgr.FindEveryDayActivePointTemplate(activePointTemplate.ID) == null)
                produceBussiness.AddEveryDayActivePointTemplate(activePointTemplate);
              else
                produceBussiness.UpdateEveryDayActivePointTemplate(activePointTemplate);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) activePointTemplate.Description));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) activePointTemplate.Description));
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

    public EveryDayActivePointTemplateModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, EveryDayActivePointTemplateInfo>();
      this.dictionary_1 = new Dictionary<int, EveryDayActivePointTemplateInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
