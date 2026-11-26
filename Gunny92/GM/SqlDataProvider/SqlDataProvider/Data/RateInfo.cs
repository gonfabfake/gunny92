// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.RateInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class RateInfo
  {
    public int ServerID { set; get; }

    public int Type { set; get; }

    public float Rate { set; get; }

    public DateTime BeginDay { set; get; }

    public DateTime EndDay { set; get; }

    public DateTime BeginTime { set; get; }

    public DateTime EndTime { set; get; }
  }
}
