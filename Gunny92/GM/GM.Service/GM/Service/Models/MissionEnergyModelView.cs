// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MissionEnergyModelView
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
  public class MissionEnergyModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MissionEnergyInfo> dictionary_0;
    private Dictionary<int, MissionEnergyInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MissionEnergyInfo> MissionEnergy => this.dictionary_0.Values.ToList<MissionEnergyInfo>();

    public List<MissionEnergyInfo> NewMissionEnergy => this.dictionary_1.Values.ToList<MissionEnergyInfo>();

    public void ResetMissionEnergy(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMissionEnergy(List<MissionEnergyInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MissionEnergyInfo> dictionary_2 = new Dictionary<int, MissionEnergyInfo>();
        Dictionary<int, MissionEnergyInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MissionEnergyInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MissionEnergyInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MissionEnergyInfo> method_0(
      List<MissionEnergyInfo> gbaxxbnkk68iNG4m3c,
      ref Dictionary<int, MissionEnergyInfo> dictionary_2)
    {
      Dictionary<int, MissionEnergyInfo> dictionary = new Dictionary<int, MissionEnergyInfo>();
      using (new ProduceBussiness())
      {
        foreach (MissionEnergyInfo missionEnergyInfo in gbaxxbnkk68iNG4m3c)
        {
          if (!dictionary.ContainsKey(missionEnergyInfo.Count))
          {
            if (MissionEnergyMgr.FindMissionEnergy(missionEnergyInfo.Count) == null)
              dictionary_2.Add(missionEnergyInfo.Count, missionEnergyInfo);
            dictionary.Add(missionEnergyInfo.Count, missionEnergyInfo);
          }
        }
      }
      return dictionary;
    }

    public MissionEnergyInfo[] GetMissionEnergys(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MissionEnergyInfo>() : this.dictionary_1.Values.ToArray<MissionEnergyInfo>();

    public MissionEnergyInfo FindMissionEnergy(int id) => !this.dictionary_0.ContainsKey(id) ? (MissionEnergyInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MissionEnergy.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMissionEnergy(url);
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
      MissionEnergyMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MissionEnergyInfo> infos = new List<MissionEnergyInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MissionEnergyInfo missionEnergyInfo = this.InitMissionEnergy(xNode);
        if (missionEnergyInfo != null)
          infos.Add(missionEnergyInfo);
      }
      this.LoadMissionEnergy(infos);
    }

    public MissionEnergyInfo InitMissionEnergy(XmlNode xNode) => XmlLinqConversion.Deserialize<MissionEnergyInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MissionEnergyInfo[] Get(bool getNew) => !getNew ? this.MissionEnergy.ToArray() : this.NewMissionEnergy.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MissionEnergyInfo[] missionEnergys = this.GetMissionEnergys(isNew);
      foreach (MissionEnergyInfo missionEnergyInfo in missionEnergys)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MissionEnergyMgr.FindMissionEnergy(missionEnergyInfo.Count) == null)
            produceBussiness.AddMissionEnergy(missionEnergyInfo);
          else
            produceBussiness.UpdateMissionEnergy(missionEnergyInfo);
        }
      }
      if (missionEnergys.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) missionEnergys.Length));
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
            MissionEnergyInfo missionEnergy = this.FindMissionEnergy(int.Parse(s));
            if (missionEnergy != null)
            {
              if (MissionEnergyMgr.FindMissionEnergy(missionEnergy.Count) == null)
                produceBussiness.AddMissionEnergy(missionEnergy);
              else
                produceBussiness.UpdateMissionEnergy(missionEnergy);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) missionEnergy.Count));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) missionEnergy.Count));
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

    public MissionEnergyModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MissionEnergyInfo>();
      this.dictionary_1 = new Dictionary<int, MissionEnergyInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
