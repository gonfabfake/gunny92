// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.FightRateInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class FightRateInfo
  {
    public int ID { set; get; }

    public int ServerID { set; get; }

    public int Rate { set; get; }

    public DateTime BeginDay { set; get; }

    public DateTime EndDay { set; get; }

    public DateTime BeginTime { set; get; }

    public DateTime EndTime { set; get; }

    public int BoyTemplateID { set; get; }

    public int GirlTemplateID { set; get; }

    public string SelfCue { set; get; }

    public string EnemyCue { set; get; }

    public string Name { set; get; }
  }
}
