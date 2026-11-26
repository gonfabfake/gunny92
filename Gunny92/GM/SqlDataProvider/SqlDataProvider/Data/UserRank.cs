// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserRank
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class UserRank
  {
    public DateTime EndDate { get; set; }

    public string Rank { get; set; }

    public DateTime StartDate { get; set; }

    public int Type { get; set; }

    public int UserID { get; set; }
  }
}
