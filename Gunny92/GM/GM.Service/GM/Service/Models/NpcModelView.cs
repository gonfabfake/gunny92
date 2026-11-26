// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.NpcModelView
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
  public class NpcModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, NpcInfo> dictionary_0;
    private Dictionary<int, NpcInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<NpcInfo> Npc => this.dictionary_0.Values.ToList<NpcInfo>();

    public List<NpcInfo> NewNpc => this.dictionary_1.Values.ToList<NpcInfo>();

    public void ResetNpc(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadNpc(List<NpcInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, NpcInfo> dictionary_2 = new Dictionary<int, NpcInfo>();
        Dictionary<int, NpcInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, NpcInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, NpcInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, NpcInfo> method_0(
      List<NpcInfo> qbshdaaqTiY3eaxRM8,
      ref Dictionary<int, NpcInfo> dictionary_2)
    {
      Dictionary<int, NpcInfo> dictionary = new Dictionary<int, NpcInfo>();
      using (new ProduceBussiness())
      {
        foreach (NpcInfo npcInfo in qbshdaaqTiY3eaxRM8)
        {
          if (!dictionary.ContainsKey(npcInfo.ID))
          {
            if (NpcMgr.FindNpc(npcInfo.ID) == null)
              dictionary_2.Add(npcInfo.ID, npcInfo);
            dictionary.Add(npcInfo.ID, npcInfo);
          }
        }
      }
      return dictionary;
    }

    public NpcInfo[] GetNpcs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<NpcInfo>() : this.dictionary_1.Values.ToArray<NpcInfo>();

    public NpcInfo FindNpc(int id) => !this.dictionary_0.ContainsKey(id) ? (NpcInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Npc.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetNpc(url);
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
      NpcMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<NpcInfo> infos = new List<NpcInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        NpcInfo npcInfo = this.InitNpc(xNode);
        if (npcInfo != null)
          infos.Add(npcInfo);
      }
      this.LoadNpc(infos);
    }

    public NpcInfo InitNpc(XmlNode xNode) => XmlLinqConversion.Deserialize<NpcInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public NpcInfo[] Get(bool getNew) => !getNew ? this.Npc.ToArray() : this.NewNpc.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      NpcInfo[] npcs = this.GetNpcs(isNew);
      foreach (NpcInfo npcInfo in npcs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          NpcInfo npc = NpcMgr.FindNpc(npcInfo.ID);
          if (npc == null)
          {
            npcInfo.X = -10;
            npcInfo.Y = -20;
            npcInfo.Width = 20;
            npcInfo.Height = 20;
            produceBussiness.AddNpc(npcInfo);
          }
          else
          {
            npcInfo.X = npc.X;
            npcInfo.Y = npc.Y;
            npcInfo.Width = npc.Width;
            npcInfo.Height = npc.Height;
            produceBussiness.UpdateNpc(npcInfo);
          }
        }
      }
      if (npcs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) npcs.Length));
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
            NpcInfo npc1 = this.FindNpc(int.Parse(s));
            if (npc1 != null)
            {
              NpcInfo npc2 = NpcMgr.FindNpc(npc1.ID);
              if (npc2 == null)
              {
                npc1.X = -10;
                npc1.Y = -20;
                npc1.Width = 20;
                npc1.Height = 20;
                produceBussiness.AddNpc(npc1);
              }
              else
              {
                npc1.X = npc2.X;
                npc1.Y = npc2.Y;
                npc1.Width = npc2.Width;
                npc1.Height = npc2.Height;
                produceBussiness.UpdateNpc(npc1);
              }
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) npc1.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) npc1.Name));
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

    public NpcModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, NpcInfo>();
      this.dictionary_1 = new Dictionary<int, NpcInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
