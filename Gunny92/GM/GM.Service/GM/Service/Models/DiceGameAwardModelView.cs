// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.DiceGameAwardModelView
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
  public class DiceGameAwardModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, DiceGameAwardInfo> dictionary_0;
    private Dictionary<int, DiceGameAwardInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<DiceGameAwardInfo> DiceGameAward => this.dictionary_0.Values.ToList<DiceGameAwardInfo>();

    public List<DiceGameAwardInfo> NewDiceGameAward => this.dictionary_1.Values.ToList<DiceGameAwardInfo>();

    public void ResetDiceGameAward(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadDiceGameAward(List<DiceGameAwardInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, DiceGameAwardInfo> dictionary_2 = new Dictionary<int, DiceGameAwardInfo>();
        Dictionary<int, DiceGameAwardInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, DiceGameAwardInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, DiceGameAwardInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, DiceGameAwardInfo> method_0(
      List<DiceGameAwardInfo> PVHwxuJZGhFAGshglB,
      ref Dictionary<int, DiceGameAwardInfo> dictionary_2)
    {
      Dictionary<int, DiceGameAwardInfo> dictionary = new Dictionary<int, DiceGameAwardInfo>();
      using (new ProduceBussiness())
      {
        foreach (DiceGameAwardInfo diceGameAwardInfo in PVHwxuJZGhFAGshglB)
        {
          if (!dictionary.ContainsKey(diceGameAwardInfo.Rank))
          {
            if (DiceGameAwardMgr.FindDiceGameAward(diceGameAwardInfo.Rank) == null)
              dictionary_2.Add(diceGameAwardInfo.Rank, diceGameAwardInfo);
            dictionary.Add(diceGameAwardInfo.Rank, diceGameAwardInfo);
          }
        }
      }
      return dictionary;
    }

    public DiceGameAwardInfo[] GetDiceGameAwards(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<DiceGameAwardInfo>() : this.dictionary_1.Values.ToArray<DiceGameAwardInfo>();

    public DiceGameAwardInfo FindDiceGameAward(int id) => !this.dictionary_0.ContainsKey(id) ? (DiceGameAwardInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.DiceGameAward.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetDiceGameAward(url);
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
      DiceGameAwardMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<DiceGameAwardInfo> infos = new List<DiceGameAwardInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        DiceGameAwardInfo diceGameAwardInfo = this.InitDiceGameAward(xNode);
        if (diceGameAwardInfo != null)
          infos.Add(diceGameAwardInfo);
      }
      this.LoadDiceGameAward(infos);
    }

    public DiceGameAwardInfo InitDiceGameAward(XmlNode xNode) => XmlLinqConversion.Deserialize<DiceGameAwardInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public DiceGameAwardInfo[] Get(bool getNew) => !getNew ? this.DiceGameAward.ToArray() : this.NewDiceGameAward.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      DiceGameAwardInfo[] diceGameAwards = this.GetDiceGameAwards(isNew);
      foreach (DiceGameAwardInfo diceGameAwardInfo in diceGameAwards)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (DiceGameAwardMgr.FindDiceGameAward(diceGameAwardInfo.Rank) == null)
            produceBussiness.AddDiceGameAward(diceGameAwardInfo);
          else
            produceBussiness.UpdateDiceGameAward(diceGameAwardInfo);
        }
      }
      if (diceGameAwards.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) diceGameAwards.Length));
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
            DiceGameAwardInfo diceGameAward = this.FindDiceGameAward(int.Parse(s));
            if (diceGameAward != null)
            {
              if (DiceGameAwardMgr.FindDiceGameAward(diceGameAward.Rank) == null)
                produceBussiness.AddDiceGameAward(diceGameAward);
              else
                produceBussiness.UpdateDiceGameAward(diceGameAward);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) diceGameAward.Rank));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) diceGameAward.Rank));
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

    public DiceGameAwardModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, DiceGameAwardInfo>();
      this.dictionary_1 = new Dictionary<int, DiceGameAwardInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
