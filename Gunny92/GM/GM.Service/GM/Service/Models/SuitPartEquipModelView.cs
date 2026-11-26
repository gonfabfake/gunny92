// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.SuitPartEquipModelView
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
  public class SuitPartEquipModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, SuitPartEquipInfo> dictionary_0;
    private Dictionary<int, SuitPartEquipInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<SuitPartEquipInfo> SuitPartEquip => this.dictionary_0.Values.ToList<SuitPartEquipInfo>();

    public List<SuitPartEquipInfo> NewSuitPartEquip => this.dictionary_1.Values.ToList<SuitPartEquipInfo>();

    public void ResetSuitPartEquip(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadSuitPartEquip(List<SuitPartEquipInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, SuitPartEquipInfo> dictionary_2 = new Dictionary<int, SuitPartEquipInfo>();
        Dictionary<int, SuitPartEquipInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, SuitPartEquipInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, SuitPartEquipInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, SuitPartEquipInfo> method_0(
      List<SuitPartEquipInfo> YEBR7dk3idk9oansYIE,
      ref Dictionary<int, SuitPartEquipInfo> dictionary_2)
    {
      Dictionary<int, SuitPartEquipInfo> dictionary = new Dictionary<int, SuitPartEquipInfo>();
      using (new ProduceBussiness())
      {
        foreach (SuitPartEquipInfo suitPartEquipInfo in YEBR7dk3idk9oansYIE)
        {
          if (!dictionary.ContainsKey(suitPartEquipInfo.ID))
          {
            if (SuitPartEquipMgr.FindSuitPartEquip(suitPartEquipInfo.ID) == null)
              dictionary_2.Add(suitPartEquipInfo.ID, suitPartEquipInfo);
            dictionary.Add(suitPartEquipInfo.ID, suitPartEquipInfo);
          }
        }
      }
      return dictionary;
    }

    public SuitPartEquipInfo[] GetSuitPartEquips(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<SuitPartEquipInfo>() : this.dictionary_1.Values.ToArray<SuitPartEquipInfo>();

    public SuitPartEquipInfo FindSuitPartEquip(int id) => !this.dictionary_0.ContainsKey(id) ? (SuitPartEquipInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.SuitPartEquip.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetSuitPartEquip(url);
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
      SuitPartEquipMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<SuitPartEquipInfo> infos = new List<SuitPartEquipInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        SuitPartEquipInfo suitPartEquipInfo = this.InitSuitPartEquip(xNode);
        if (suitPartEquipInfo != null)
          infos.Add(suitPartEquipInfo);
      }
      this.LoadSuitPartEquip(infos);
    }

    public SuitPartEquipInfo InitSuitPartEquip(XmlNode xNode) => XmlLinqConversion.Deserialize<SuitPartEquipInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public SuitPartEquipInfo[] Get(bool getNew) => !getNew ? this.SuitPartEquip.ToArray() : this.NewSuitPartEquip.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      SuitPartEquipInfo[] suitPartEquips = this.GetSuitPartEquips(isNew);
      foreach (SuitPartEquipInfo suitPartEquipInfo in suitPartEquips)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (SuitPartEquipMgr.FindSuitPartEquip(suitPartEquipInfo.ID) == null)
            produceBussiness.AddSuitPartEquip(suitPartEquipInfo);
          else
            produceBussiness.UpdateSuitPartEquip(suitPartEquipInfo);
        }
      }
      if (suitPartEquips.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) suitPartEquips.Length));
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
            SuitPartEquipInfo suitPartEquip = this.FindSuitPartEquip(int.Parse(s));
            if (suitPartEquip != null)
            {
              if (SuitPartEquipMgr.FindSuitPartEquip(suitPartEquip.ID) == null)
                produceBussiness.AddSuitPartEquip(suitPartEquip);
              else
                produceBussiness.UpdateSuitPartEquip(suitPartEquip);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) suitPartEquip.PartName));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) suitPartEquip.PartName));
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

    public SuitPartEquipModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, SuitPartEquipInfo>();
      this.dictionary_1 = new Dictionary<int, SuitPartEquipInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
