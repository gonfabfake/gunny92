// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ButtonConfigModelView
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
  public class ButtonConfigModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ButtonConfigInfo> dictionary_0;
    private Dictionary<int, ButtonConfigInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ButtonConfigInfo> ButtonConfig => this.dictionary_0.Values.ToList<ButtonConfigInfo>();

    public List<ButtonConfigInfo> NewButtonConfig => this.dictionary_1.Values.ToList<ButtonConfigInfo>();

    public void ResetButtonConfig(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadButtonConfig(List<ButtonConfigInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ButtonConfigInfo> dictionary_2 = new Dictionary<int, ButtonConfigInfo>();
        Dictionary<int, ButtonConfigInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ButtonConfigInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ButtonConfigInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ButtonConfigInfo> method_0(
      List<ButtonConfigInfo> gDN1n3s2Zkb9A6MFWq,
      ref Dictionary<int, ButtonConfigInfo> dictionary_2)
    {
      Dictionary<int, ButtonConfigInfo> dictionary = new Dictionary<int, ButtonConfigInfo>();
      using (new ProduceBussiness())
      {
        foreach (ButtonConfigInfo buttonConfigInfo in gDN1n3s2Zkb9A6MFWq)
        {
          if (!dictionary.ContainsKey(buttonConfigInfo.ID))
          {
            if (ButtonConfigMgr.FindButtonConfig(buttonConfigInfo.ID) == null)
              dictionary_2.Add(buttonConfigInfo.ID, buttonConfigInfo);
            dictionary.Add(buttonConfigInfo.ID, buttonConfigInfo);
          }
        }
      }
      return dictionary;
    }

    public ButtonConfigInfo[] GetButtonConfigs(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ButtonConfigInfo>() : this.dictionary_1.Values.ToArray<ButtonConfigInfo>();

    public ButtonConfigInfo FindButtonConfig(int id) => !this.dictionary_0.ContainsKey(id) ? (ButtonConfigInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.ButtonConfig.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetButtonConfig(url);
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
      ButtonConfigMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ButtonConfigInfo> infos = new List<ButtonConfigInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ButtonConfigInfo buttonConfigInfo = this.InitButtonConfig(xNode);
        if (buttonConfigInfo != null)
          infos.Add(buttonConfigInfo);
      }
      this.LoadButtonConfig(infos);
    }

    public ButtonConfigInfo InitButtonConfig(XmlNode xNode) => XmlLinqConversion.Deserialize<ButtonConfigInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ButtonConfigInfo[] Get(bool getNew) => !getNew ? this.ButtonConfig.ToArray() : this.NewButtonConfig.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ButtonConfigInfo[] buttonConfigs = this.GetButtonConfigs(isNew);
      foreach (ButtonConfigInfo buttonConfigInfo in buttonConfigs)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ButtonConfigMgr.FindButtonConfig(buttonConfigInfo.ID) == null)
            produceBussiness.AddButtonConfig(buttonConfigInfo);
          else
            produceBussiness.UpdateButtonConfig(buttonConfigInfo);
        }
      }
      if (buttonConfigs.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) buttonConfigs.Length));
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
            ButtonConfigInfo buttonConfig = this.FindButtonConfig(int.Parse(s));
            if (buttonConfig != null)
            {
              if (ButtonConfigMgr.FindButtonConfig(buttonConfig.ID) == null)
                produceBussiness.AddButtonConfig(buttonConfig);
              else
                produceBussiness.UpdateButtonConfig(buttonConfig);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) buttonConfig.Name));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) buttonConfig.Name));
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

    public ButtonConfigModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ButtonConfigInfo>();
      this.dictionary_1 = new Dictionary<int, ButtonConfigInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
