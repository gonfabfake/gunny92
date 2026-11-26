// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.PveModelView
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
  public class PveModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, PveInfo> dictionary_0;
    private Dictionary<int, PveInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<PveInfo> Pve => this.dictionary_0.Values.ToList<PveInfo>();

    public List<PveInfo> NewPve => this.dictionary_1.Values.ToList<PveInfo>();

    public void ResetPve(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadPve(List<PveInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, PveInfo> dictionary_2 = new Dictionary<int, PveInfo>();
        Dictionary<int, PveInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, PveInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, PveInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, PveInfo> method_0(
      List<PveInfo> lI4s0ZSxNAUoM3rHiI,
      ref Dictionary<int, PveInfo> dictionary_2)
    {
      Dictionary<int, PveInfo> dictionary = new Dictionary<int, PveInfo>();
      using (new ProduceBussiness())
      {
        foreach (PveInfo pveInfo in lI4s0ZSxNAUoM3rHiI)
        {
          if (!dictionary.ContainsKey(pveInfo.ID))
          {
            if (PveMgr.FindPve(pveInfo.ID) == null)
              dictionary_2.Add(pveInfo.ID, pveInfo);
            dictionary.Add(pveInfo.ID, pveInfo);
          }
        }
      }
      return dictionary;
    }

    public PveInfo[] GetPves(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PveInfo>() : this.dictionary_1.Values.ToArray<PveInfo>();

    public PveInfo FindPve(int id) => !this.dictionary_0.ContainsKey(id) ? (PveInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Pve.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetPve(url);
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
      PveMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<PveInfo> infos = new List<PveInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        PveInfo pveInfo = this.InitPve(xNode);
        if (pveInfo != null)
          infos.Add(pveInfo);
      }
      this.LoadPve(infos);
    }

    public PveInfo InitPve(XmlNode xNode) => XmlLinqConversion.Deserialize<PveInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public PveInfo[] Get(bool getNew) => !getNew ? this.Pve.ToArray() : this.NewPve.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      PveInfo[] pves = this.GetPves(isNew);
      foreach (PveInfo pveInfo in pves)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          PveInfo pve = PveMgr.FindPve(pveInfo.ID);
          if (pve == null)
          {
            produceBussiness.AddPve(pveInfo);
          }
          else
          {
            pveInfo.SimpleGameScript = pve.SimpleGameScript;
            pveInfo.NormalGameScript = pve.NormalGameScript;
            pveInfo.HardGameScript = pve.HardGameScript;
            pveInfo.TerrorGameScript = pve.TerrorGameScript;
            pveInfo.EpicGameScript = pve.EpicGameScript;
            pveInfo.NightmareGameScript = pve.NightmareGameScript;
            produceBussiness.UpdatePve(pveInfo);
          }
        }
      }
      if (pves.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) pves.Length));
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
            PveInfo pve1 = this.FindPve(int.Parse(s));
            if (pve1 != null)
            {
              PveInfo pve2 = PveMgr.FindPve(pve1.ID);
              if (pve2 == null)
              {
                produceBussiness.AddPve(pve1);
              }
              else
              {
                pve1.SimpleGameScript = pve2.SimpleGameScript;
                pve1.NormalGameScript = pve2.NormalGameScript;
                pve1.HardGameScript = pve2.HardGameScript;
                pve1.TerrorGameScript = pve2.TerrorGameScript;
                pve1.EpicGameScript = pve2.EpicGameScript;
                pve1.NightmareGameScript = pve2.NightmareGameScript;
                produceBussiness.UpdatePve(pve1);
              }
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) pve1.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) pve1.Name));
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

    public PveModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, PveInfo>();
      this.dictionary_1 = new Dictionary<int, PveInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
