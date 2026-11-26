// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.AllQuestionsModelView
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
  public class AllQuestionsModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, AllQuestionsInfo> dictionary_0;
    private Dictionary<int, AllQuestionsInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<AllQuestionsInfo> AllQuestions => this.dictionary_0.Values.ToList<AllQuestionsInfo>();

    public List<AllQuestionsInfo> NewAllQuestions => this.dictionary_1.Values.ToList<AllQuestionsInfo>();

    public void ResetAllQuestions(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadAllQuestions(List<AllQuestionsInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, AllQuestionsInfo> dictionary_2 = new Dictionary<int, AllQuestionsInfo>();
        Dictionary<int, AllQuestionsInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, AllQuestionsInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, AllQuestionsInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, AllQuestionsInfo> method_0(
      List<AllQuestionsInfo> hERyVSGrupb6PWQOTm,
      ref Dictionary<int, AllQuestionsInfo> dictionary_2)
    {
      Dictionary<int, AllQuestionsInfo> dictionary = new Dictionary<int, AllQuestionsInfo>();
      using (new ProduceBussiness())
      {
        foreach (AllQuestionsInfo allQuestionsInfo in hERyVSGrupb6PWQOTm)
        {
          if (!dictionary.ContainsKey(allQuestionsInfo.QuestionID))
          {
            if (AllQuestionsMgr.FindAllQuestions(allQuestionsInfo.QuestionID) == null)
              dictionary_2.Add(allQuestionsInfo.QuestionID, allQuestionsInfo);
            dictionary.Add(allQuestionsInfo.QuestionID, allQuestionsInfo);
          }
        }
      }
      return dictionary;
    }

    public AllQuestionsInfo[] GetAllQuestionss(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<AllQuestionsInfo>() : this.dictionary_1.Values.ToArray<AllQuestionsInfo>();

    public AllQuestionsInfo FindAllQuestions(int id) => !this.dictionary_0.ContainsKey(id) ? (AllQuestionsInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.AllQuestions.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetAllQuestions(url);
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
      AllQuestionsMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<AllQuestionsInfo> infos = new List<AllQuestionsInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        AllQuestionsInfo allQuestionsInfo = this.InitAllQuestions(xNode);
        if (allQuestionsInfo != null)
          infos.Add(allQuestionsInfo);
      }
      this.LoadAllQuestions(infos);
    }

    public AllQuestionsInfo InitAllQuestions(XmlNode xNode) => XmlLinqConversion.Deserialize<AllQuestionsInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public AllQuestionsInfo[] Get(bool getNew) => !getNew ? this.AllQuestions.ToArray() : this.NewAllQuestions.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      AllQuestionsInfo[] allQuestionss = this.GetAllQuestionss(isNew);
      foreach (AllQuestionsInfo allQuestionsInfo in allQuestionss)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (AllQuestionsMgr.FindAllQuestions(allQuestionsInfo.QuestionID) == null)
            produceBussiness.AddAllQuestions(allQuestionsInfo);
          else
            produceBussiness.UpdateAllQuestions(allQuestionsInfo);
        }
      }
      if (allQuestionss.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) allQuestionss.Length));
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
            AllQuestionsInfo allQuestions = this.FindAllQuestions(int.Parse(s));
            if (allQuestions != null)
            {
              if (AllQuestionsMgr.FindAllQuestions(allQuestions.QuestionID) == null)
                produceBussiness.AddAllQuestions(allQuestions);
              else
                produceBussiness.UpdateAllQuestions(allQuestions);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) allQuestions.QuestionContent));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) allQuestions.QuestionContent));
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

    public AllQuestionsModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, AllQuestionsInfo>();
      this.dictionary_1 = new Dictionary<int, AllQuestionsInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
