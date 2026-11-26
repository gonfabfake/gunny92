// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ConsortiaEventInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ConsortiaEventInfo
  {
    public int ID { get; set; }

    public int ConsortiaID { get; set; }

    public string Remark { get; set; }

    public DateTime Date { get; set; }

    public bool IsExist { get; set; }

    public int Type { get; set; }
  }
}
