// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.MapModelView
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
  public class MapModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, MapInfo> dictionary_0;
    private Dictionary<int, MapInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<MapInfo> Map => this.dictionary_0.Values.ToList<MapInfo>();

    public List<MapInfo> NewMap => this.dictionary_1.Values.ToList<MapInfo>();

    public void ResetMap(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadMap(List<MapInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, MapInfo> dictionary_2 = new Dictionary<int, MapInfo>();
        Dictionary<int, MapInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, MapInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, MapInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, MapInfo> method_0(
      List<MapInfo> yuX9jU5ZSEXxB8dUK2,
      ref Dictionary<int, MapInfo> dictionary_2)
    {
      Dictionary<int, MapInfo> dictionary = new Dictionary<int, MapInfo>();
      using (new ProduceBussiness())
      {
        foreach (MapInfo mapInfo in yuX9jU5ZSEXxB8dUK2)
        {
          if (!dictionary.ContainsKey(mapInfo.ID))
          {
            if (MapMgr.FindMap(mapInfo.ID) == null)
              dictionary_2.Add(mapInfo.ID, mapInfo);
            dictionary.Add(mapInfo.ID, mapInfo);
          }
        }
      }
      return dictionary;
    }

    public MapInfo[] GetMaps(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<MapInfo>() : this.dictionary_1.Values.ToArray<MapInfo>();

    public MapInfo FindMap(int id) => !this.dictionary_0.ContainsKey(id) ? (MapInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Map.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetMap(url);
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
      MapMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<MapInfo> infos = new List<MapInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        MapInfo mapInfo = this.InitMap(xNode);
        if (mapInfo != null)
          infos.Add(mapInfo);
      }
      this.LoadMap(infos);
    }

    public MapInfo InitMap(XmlNode xNode) => XmlLinqConversion.Deserialize<MapInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public MapInfo[] Get(bool getNew) => !getNew ? this.Map.ToArray() : this.NewMap.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      MapInfo[] maps = this.GetMaps(isNew);
      foreach (MapInfo mapInfo in maps)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          MapInfo map = MapMgr.FindMap(mapInfo.ID);
          if (map == null)
          {
            mapInfo.PosX = "200,400|300,400|400,400|500,400";
            mapInfo.PosX1 = "600,400|700,400|800,400|900,400";
            produceBussiness.AddMap(mapInfo);
          }
          else
          {
            mapInfo.PosX = map.PosX;
            mapInfo.PosX1 = map.PosX1;
            produceBussiness.UpdateMap(mapInfo);
          }
        }
      }
      if (maps.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) maps.Length));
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
            MapInfo map1 = this.FindMap(int.Parse(s));
            if (map1 != null)
            {
              MapInfo map2 = MapMgr.FindMap(map1.ID);
              if (map2 == null)
              {
                map1.PosX = "200,400|300,400|400,400|500,400";
                map1.PosX1 = "600,400|700,400|800,400|900,400";
                produceBussiness.AddMap(map1);
              }
              else
              {
                map1.PosX = map2.PosX;
                map1.PosX1 = map2.PosX1;
                produceBussiness.UpdateMap(map1);
              }
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) map1.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) map1.Name));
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

    public MapModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, MapInfo>();
      this.dictionary_1 = new Dictionary<int, MapInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
