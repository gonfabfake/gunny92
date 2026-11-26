// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MapServerModelView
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
  public class MapServerModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MapServerInfo> dictionary_0;
    private Dictionary<int, MapServerInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MapServerInfo> MapServer => this.dictionary_0.Values.ToList<MapServerInfo>();

    public List<MapServerInfo> NewMapServer => this.dictionary_1.Values.ToList<MapServerInfo>();

    public void ResetMapServer(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMapServer(List<MapServerInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MapServerInfo> dictionary_2 = new Dictionary<int, MapServerInfo>();
        Dictionary<int, MapServerInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MapServerInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MapServerInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MapServerInfo> method_0(
      List<MapServerInfo> X0oyWHPnQwN69XCTB4,
      ref Dictionary<int, MapServerInfo> dictionary_2)
    {
      Dictionary<int, MapServerInfo> dictionary = new Dictionary<int, MapServerInfo>();
      using (new ProduceBussiness())
      {
        foreach (MapServerInfo mapServerInfo in X0oyWHPnQwN69XCTB4)
        {
          if (!dictionary.ContainsKey(mapServerInfo.ServerID))
          {
            if (MapServerMgr.FindMapServer(mapServerInfo.ServerID) == null)
              dictionary_2.Add(mapServerInfo.ServerID, mapServerInfo);
            dictionary.Add(mapServerInfo.ServerID, mapServerInfo);
          }
        }
      }
      return dictionary;
    }

    public MapServerInfo[] GetMapServers(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MapServerInfo>() : this.dictionary_1.Values.ToArray<MapServerInfo>();

    public MapServerInfo FindMapServer(int id) => !this.dictionary_0.ContainsKey(id) ? (MapServerInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.MapServer.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMapServer(url);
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
      MapServerMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MapServerInfo> infos = new List<MapServerInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MapServerInfo mapServerInfo = this.InitMapServer(xNode);
        if (mapServerInfo != null)
          infos.Add(mapServerInfo);
      }
      this.LoadMapServer(infos);
    }

    public MapServerInfo InitMapServer(XmlNode xNode) => XmlLinqConversion.Deserialize<MapServerInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MapServerInfo[] Get(bool getNew) => !getNew ? this.MapServer.ToArray() : this.NewMapServer.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MapServerInfo[] mapServers = this.GetMapServers(isNew);
      foreach (MapServerInfo mapServerInfo in mapServers)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (MapServerMgr.FindMapServer(mapServerInfo.ServerID) == null)
            produceBussiness.AddMapServer(mapServerInfo);
          else
            produceBussiness.UpdateMapServer(mapServerInfo);
        }
      }
      if (mapServers.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) mapServers.Length));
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
            MapServerInfo mapServer = this.FindMapServer(int.Parse(s));
            if (mapServer != null)
            {
              if (MapServerMgr.FindMapServer(mapServer.ServerID) == null)
                produceBussiness.AddMapServer(mapServer);
              else
                produceBussiness.UpdateMapServer(mapServer);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) mapServer.ServerID));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) mapServer.ServerID));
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

    public MapServerModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MapServerInfo>();
      this.dictionary_1 = new Dictionary<int, MapServerInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
