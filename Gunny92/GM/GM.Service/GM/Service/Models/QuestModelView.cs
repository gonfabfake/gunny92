// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.QuestModelView
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models.GroupModels;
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
  public class QuestModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, QuestGroupModel> dictionary_0;
    private Dictionary<int, QuestGroupModel> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<QuestGroupModel> Quest => this.dictionary_0.Values.ToList<QuestGroupModel>();

    public List<QuestGroupModel> NewQuest => this.dictionary_1.Values.ToList<QuestGroupModel>();

    public void ResetQuest(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadQuest(List<QuestGroupModel> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, QuestGroupModel> dictionary_2 = new Dictionary<int, QuestGroupModel>();
        Dictionary<int, QuestGroupModel> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, QuestGroupModel>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, QuestGroupModel>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, QuestGroupModel> method_0(
      List<QuestGroupModel> kVrsEK0jJiqqEyC68h,
      ref Dictionary<int, QuestGroupModel> dictionary_2)
    {
      Dictionary<int, QuestGroupModel> dictionary = new Dictionary<int, QuestGroupModel>();
      foreach (QuestGroupModel questGroupModel in kVrsEK0jJiqqEyC68h)
      {
        if ((questGroupModel.Quest == null ? 1 : (dictionary.ContainsKey(questGroupModel.Quest.ID) ? 1 : 0)) == 0)
        {
          if (QuestMgr.GetSingleQuest(questGroupModel.Quest.ID) == null)
            dictionary_2.Add(questGroupModel.Quest.ID, questGroupModel);
          dictionary.Add(questGroupModel.Quest.ID, questGroupModel);
        }
      }
      return dictionary;
    }

    public QuestGroupModel[] GetQuests(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<QuestGroupModel>() : this.dictionary_1.Values.ToArray<QuestGroupModel>();

    public QuestGroupModel FindQuest(int id) => !this.dictionary_0.ContainsKey(id) ? (QuestGroupModel) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Quest.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetQuest(url);
      url = xml.IndexOf("ashx", StringComparison.Ordinal) <= 0 ? url + xml + ".xml" : url + xml;
      if (Functions.IsUrlAvailable(url))
      {
        try
        {
          Stream inStream = (Stream) new MemoryStream(XMLHepler.UncompressByUrl(url));
          this.xmlDocument_0 = new XmlDocument();
          this.xmlDocument_0.Load(inStream);
          this.Load();
        }
        catch (Exception ex)
        {
          msg = StaticFunction.GetTranslation("TemplateAllListModelView.LoadFail", (object) url);
          msg += ex.ToString();
        }
      }
      else
        msg = StaticFunction.GetTranslation("TemplateAllListModelView.NotFound", (object) url);
    }

    public void Load()
    {
      if (this.XmlDocument == null)
        return;
      QuestMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<QuestGroupModel> infos = new List<QuestGroupModel>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        QuestGroupModel questGroupModel = new QuestGroupModel();
        questGroupModel.Conditions = new List<QuestConditionInfo>();
        questGroupModel.Awards = new List<QuestAwardInfo>();
        if (xNode.Name == "Rate")
          questGroupModel.Rate = this.InitQuestRate(xNode);
        if (xNode.Name == "Item")
        {
          questGroupModel.Quest = this.InitQuest(xNode);
          foreach (XmlNode childNode in xNode.ChildNodes)
          {
            if (!(childNode.Name == "Item_Condiction"))
            {
              QuestAwardInfo questAwardInfo = this.InitQuestAward(childNode);
              questGroupModel.Awards.Add(questAwardInfo);
            }
            else
            {
              QuestConditionInfo questConditionInfo = this.InitQuestCondition(childNode);
              questGroupModel.Conditions.Add(questConditionInfo);
            }
          }
        }
        infos.Add(questGroupModel);
      }
      this.LoadQuest(infos);
    }

    public QuestInfo InitQuest(XmlNode xNode) => XmlLinqConversion.Deserialize<QuestInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public QuestConditionInfo InitQuestCondition(XmlNode xNode) => XmlLinqConversion.Deserialize<QuestConditionInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public QuestAwardInfo InitQuestAward(XmlNode xNode) => XmlLinqConversion.Deserialize<QuestAwardInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public QuestRateInfo InitQuestRate(XmlNode xNode) => XmlLinqConversion.Deserialize<QuestRateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public QuestGroupModel[] Get(bool getNew) => !getNew ? this.Quest.ToArray() : this.NewQuest.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      QuestGroupModel[] quests = this.GetQuests(isNew);
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        QuestRateInfo questRateInfo = (QuestRateInfo) null;
        foreach (QuestGroupModel questGroupModel in quests)
        {
          if (questRateInfo == null)
            questRateInfo = questGroupModel.Rate;
          if (QuestMgr.GetSingleQuest(questGroupModel.Quest.ID) == null)
          {
            produceBussiness.AddQuest(questGroupModel.Quest);
            foreach (QuestConditionInfo condition in questGroupModel.Conditions)
              produceBussiness.AddQuestCondiction(condition);
            foreach (QuestAwardInfo award in questGroupModel.Awards)
              produceBussiness.AddQuestAward(award);
          }
          else
          {
            produceBussiness.UpdateQuest(questGroupModel.Quest);
            foreach (QuestConditionInfo condition in questGroupModel.Conditions)
              produceBussiness.UpdateQuestCondiction(condition);
            foreach (QuestAwardInfo award in questGroupModel.Awards)
              produceBussiness.UpdateQuestAward(award);
          }
        }
        if (questRateInfo != null)
        {
          if (produceBussiness.GetAllQuestRate() == null)
            produceBussiness.AddQuestRate(questRateInfo);
        }
      }
      if (quests.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) quests.Length));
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
            QuestGroupModel quest = this.FindQuest(int.Parse(s));
            if (quest != null)
            {
              if (QuestMgr.GetSingleQuest(quest.Quest.ID) == null)
              {
                produceBussiness.AddQuest(quest.Quest);
                foreach (QuestConditionInfo condition in quest.Conditions)
                  produceBussiness.AddQuestCondiction(condition);
                foreach (QuestAwardInfo award in quest.Awards)
                  produceBussiness.AddQuestAward(award);
              }
              else
              {
                produceBussiness.UpdateQuest(quest.Quest);
                foreach (QuestConditionInfo condition in quest.Conditions)
                  produceBussiness.UpdateQuestCondiction(condition);
                foreach (QuestAwardInfo award in quest.Awards)
                  produceBussiness.UpdateQuestAward(award);
              }
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) quest.Quest.Title));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) quest.Quest.Title));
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

    public QuestModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, QuestGroupModel>();
      this.dictionary_1 = new Dictionary<int, QuestGroupModel>();
      // ISSUE: explicit constructor call
      
    }
  }
}
