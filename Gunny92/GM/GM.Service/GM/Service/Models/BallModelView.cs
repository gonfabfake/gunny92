// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.BallModelView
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
  public class BallModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, BallInfo> dictionary_0;
    private Dictionary<int, BallInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<BallInfo> Ball => this.dictionary_0.Values.ToList<BallInfo>();

    public List<BallInfo> NewBall => this.dictionary_1.Values.ToList<BallInfo>();

    public void ResetBall(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadBall(List<BallInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, BallInfo> dictionary_2 = new Dictionary<int, BallInfo>();
        Dictionary<int, BallInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, BallInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, BallInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, BallInfo> method_0(
      List<BallInfo> UUP7QX9C95nUcLxI3X,
      ref Dictionary<int, BallInfo> dictionary_2)
    {
      Dictionary<int, BallInfo> dictionary = new Dictionary<int, BallInfo>();
      using (new ProduceBussiness())
      {
        foreach (BallInfo ballInfo in UUP7QX9C95nUcLxI3X)
        {
          if (!dictionary.ContainsKey(ballInfo.ID))
          {
            if (BallMgr.FindBall(ballInfo.ID) == null)
              dictionary_2.Add(ballInfo.ID, ballInfo);
            dictionary.Add(ballInfo.ID, ballInfo);
          }
        }
      }
      return dictionary;
    }

    public BallInfo[] GetBalls(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<BallInfo>() : this.dictionary_1.Values.ToArray<BallInfo>();

    public BallInfo FindBall(int id) => !this.dictionary_0.ContainsKey(id) ? (BallInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Ball.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetBall(url);
      url = xml.IndexOf("ashx", StringComparison.OrdinalIgnoreCase) <= 0 ? url + xml + ".xml" : url + xml;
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
      BallMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<BallInfo> infos = new List<BallInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        BallInfo ballInfo = this.InitBall(xNode);
        if (ballInfo != null)
          infos.Add(ballInfo);
      }
      this.LoadBall(infos);
    }

    public BallInfo InitBall(XmlNode xNode) => XmlLinqConversion.Deserialize<BallInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public BallInfo[] Get(bool getNew) => !getNew ? this.Ball.ToArray() : this.NewBall.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      BallInfo[] balls = this.GetBalls(isNew);
      foreach (BallInfo ballInfo in balls)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          ballInfo.Delay = 200;
          ballInfo.HasTunnel = ballInfo.Shake;
          ballInfo.Name = "Ball " + (object) ballInfo.ID;
          if (BallMgr.FindBall(ballInfo.ID) == null)
            produceBussiness.AddBall(ballInfo);
          else
            produceBussiness.UpdateBall(ballInfo);
        }
      }
      if (balls.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) balls.Length));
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
            BallInfo ball = this.FindBall(int.Parse(s));
            if (ball != null)
            {
              ball.Delay = 200;
              ball.HasTunnel = ball.Shake;
              ball.Name = "Ball " + (object) ball.ID;
              if (BallMgr.FindBall(ball.ID) == null)
                produceBussiness.AddBall(ball);
              else
                produceBussiness.UpdateBall(ball);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) ball.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) ball.Name));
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

    public BallModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, BallInfo>();
      this.dictionary_1 = new Dictionary<int, BallInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
