// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.DailyAwardInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class DailyAwardInfo
  {
    public int ID { set; get; }

    public int Type { set; get; }

    public int TemplateID { set; get; }

    public int Count { set; get; }

    public int ValidDate { set; get; }

    public bool IsBinds { set; get; }

    public int Sex { set; get; }

    public string Remark { set; get; }

    public string CountRemark { set; get; }

    public int GetWay { set; get; }

    public int AwardDays { set; get; }
  }
}
