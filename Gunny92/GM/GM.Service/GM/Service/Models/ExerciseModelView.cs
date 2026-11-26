// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ExerciseModelView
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
  public class ExerciseModelView
  {
    private XmlDocument xmlDocument_0;
    private Dictionary<int, ExerciseInfo> dictionary_0;
    private Dictionary<int, ExerciseInfo> dictionary_1;

    public XmlDocument XmlDocument
    {
      set => this.xmlDocument_0 = value;
      get => this.xmlDocument_0;
    }

    public List<ExerciseInfo> Exercise => this.dictionary_0.Values.ToList<ExerciseInfo>();

    public List<ExerciseInfo> NewExercise => this.dictionary_1.Values.ToList<ExerciseInfo>();

    public void ResetExercise(string url)
    {
      XmlManager.CurrentUrl = url;
      this.dictionary_0.Clear();
      this.dictionary_1.Clear();
    }

    public bool LoadExercise(List<ExerciseInfo> infos)
    {
      bool flag;
      try
      {
        Dictionary<int, ExerciseInfo> dictionary_2 = new Dictionary<int, ExerciseInfo>();
        Dictionary<int, ExerciseInfo> dictionary = this.method_0(infos, ref dictionary_2);
        if (dictionary.Count > 0)
        {
          Interlocked.Exchange<Dictionary<int, ExerciseInfo>>(ref this.dictionary_0, dictionary);
          Interlocked.Exchange<Dictionary<int, ExerciseInfo>>(ref this.dictionary_1, dictionary_2);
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

    private Dictionary<int, ExerciseInfo> method_0(
      List<ExerciseInfo> CR0RJILaMVyXMZcH3k,
      ref Dictionary<int, ExerciseInfo> dictionary_2)
    {
      Dictionary<int, ExerciseInfo> dictionary = new Dictionary<int, ExerciseInfo>();
      using (new ProduceBussiness())
      {
        foreach (ExerciseInfo exerciseInfo in CR0RJILaMVyXMZcH3k)
        {
          if (!dictionary.ContainsKey(exerciseInfo.Grage))
          {
            if (ExerciseMgr.FindExercise(exerciseInfo.Grage) == null)
              dictionary_2.Add(exerciseInfo.Grage, exerciseInfo);
            dictionary.Add(exerciseInfo.Grage, exerciseInfo);
          }
        }
      }
      return dictionary;
    }

    public ExerciseInfo[] GetExercises(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<ExerciseInfo>() : this.dictionary_1.Values.ToArray<ExerciseInfo>();

    public ExerciseInfo FindExercise(int id) => !this.dictionary_0.ContainsKey(id) ? (ExerciseInfo) null : this.dictionary_0[id];

    public void Setup(string url, string xml, ref string msg)
    {
      if ((XmlManager.CurrentUrl != url ? 1 : (this.Exercise.Count == 0 ? 1 : 0)) == 0)
        return;
      this.ResetExercise(url);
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
      ExerciseMgr.Init();
      XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
      List<ExerciseInfo> infos = new List<ExerciseInfo>();
      foreach (XmlNode xNode in xmlNodeList)
      {
        ExerciseInfo exerciseInfo = this.InitExercise(xNode);
        if (exerciseInfo != null)
          infos.Add(exerciseInfo);
      }
      this.LoadExercise(infos);
    }

    public ExerciseInfo InitExercise(XmlNode xNode) => XmlLinqConversion.Deserialize<ExerciseInfo>(XmlLinqConversion.XmlNodeToString(xNode));

    public ExerciseInfo[] Get(bool getNew) => !getNew ? this.Exercise.ToArray() : this.NewExercise.ToArray();

    public bool Import(bool isNew, ref StringBuilder sb)
    {
      ExerciseInfo[] exercises = this.GetExercises(isNew);
      foreach (ExerciseInfo exerciseInfo in exercises)
      {
        using (ProduceBussiness produceBussiness = new ProduceBussiness())
        {
          if (ExerciseMgr.FindExercise(exerciseInfo.Grage) == null)
            produceBussiness.AddExercise(exerciseInfo);
          else
            produceBussiness.UpdateExercise(exerciseInfo);
        }
      }
      if (exercises.Length == 0)
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
      else
        sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object) exercises.Length));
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
            ExerciseInfo exercise = this.FindExercise(int.Parse(s));
            if (exercise != null)
            {
              if (ExerciseMgr.FindExercise(exercise.Grage) == null)
                produceBussiness.AddExercise(exercise);
              else
                produceBussiness.UpdateExercise(exercise);
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object) exercise.Grage));
            }
            else
              sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object) exercise.Grage));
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

    public ExerciseModelView()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, ExerciseInfo>();
      this.dictionary_1 = new Dictionary<int, ExerciseInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
