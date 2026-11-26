// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.LightriddleQuestModelView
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
  public class LightriddleQuestModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, LightriddleQuestInfo> dictionary_0;
    private Dictionary<int, LightriddleQuestInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<LightriddleQuestInfo> LightriddleQuest => this.dictionary_0.Values.ToList<LightriddleQuestInfo>();

    public List<LightriddleQuestInfo> NewLightriddleQuest => this.dictionary_1.Values.ToList<LightriddleQuestInfo>();

    public void ResetLightriddleQuest(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadLightriddleQuest(List<LightriddleQuestInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, LightriddleQuestInfo> dictionary_2 = new Dictionary<int, LightriddleQuestInfo>();
        Dictionary<int, LightriddleQuestInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, LightriddleQuestInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, LightriddleQuestInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, LightriddleQuestInfo> method_0(
      List<LightriddleQuestInfo> scRoraZC0sy5PJdaQ4,
      ref Dictionary<int, LightriddleQuestInfo> dictionary_2)
    {
      Dictionary<int, LightriddleQuestInfo> dictionary = new Dictionary<int, LightriddleQuestInfo>();
      using (new ProduceBussiness())
      {
        foreach (LightriddleQuestInfo lightriddleQuestInfo in scRoraZC0sy5PJdaQ4)
        {
          if (!dictionary.ContainsKey(lightriddleQuestInfo.QuestionID))
          {
            if (LightriddleQuestMgr.FindLightriddleQuest(lightriddleQuestInfo.QuestionID) == null)
              dictionary_2.Add(lightriddleQuestInfo.QuestionID, lightriddleQuestInfo);
            dictionary.Add(lightriddleQuestInfo.QuestionID, lightriddleQuestInfo);
          }
        }
      }
      return dictionary;
    }

    public LightriddleQuestInfo[] GetLightriddleQuests(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<LightriddleQuestInfo>() : this.dictionary_1.Values.ToArray<LightriddleQuestInfo>();

    public LightriddleQuestInfo FindLightriddleQuest(int id) => !this.dictionary_0.ContainsKey(id) ? (LightriddleQuestInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.LightriddleQuest.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetLightriddleQuest(url);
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
      LightriddleQuestMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<LightriddleQuestInfo> infos = new List<LightriddleQuestInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        LightriddleQuestInfo lightriddleQuestInfo = this.InitLightriddleQuest(xNode);
        if (lightriddleQuestInfo != null)
          infos.Add(lightriddleQuestInfo);
      }
      this.LoadLightriddleQuest(infos);
    }

    public LightriddleQuestInfo InitLightriddleQuest(XmlNode xNode) => XmlLinqConversion.Deserialize<LightriddleQuestInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public LightriddleQuestInfo[] Get(bool getNew) => !getNew ? this.LightriddleQuest.ToArray() : this.NewLightriddleQuest.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      LightriddleQuestInfo[] lightriddleQuests = this.GetLightriddleQuests(isNew);
      foreach (LightriddleQuestInfo lightriddleQuestInfo in lightriddleQuests)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (LightriddleQuestMgr.FindLightriddleQuest(lightriddleQuestInfo.QuestionID) == null)
            produceBussiness.AddLightriddleQuest(lightriddleQuestInfo);
          else
            produceBussiness.UpdateLightriddleQuest(lightriddleQuestInfo);
        }
      }
      if (lightriddleQuests.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) lightriddleQuests.Length));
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
            LightriddleQuestInfo lightriddleQuest = this.FindLightriddleQuest(int.Parse(s));
            if (lightriddleQuest != null)
            {
              if (LightriddleQuestMgr.FindLightriddleQuest(lightriddleQuest.QuestionID) == null)
                produceBussiness.AddLightriddleQuest(lightriddleQuest);
              else
                produceBussiness.UpdateLightriddleQuest(lightriddleQuest);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) lightriddleQuest.QuestionContent));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) lightriddleQuest.QuestionContent));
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

    public LightriddleQuestModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, LightriddleQuestInfo>();
      this.dictionary_1 = new Dictionary<int, LightriddleQuestInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
