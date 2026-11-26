// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ActiveNumberInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ActiveNumberInfo
  {
    public string AwardID { get; set; }

    public int ActiveID { get; set; }

    public bool PullDown { get; set; }

    public DateTime GetDate { get; set; }

    public int UserID { get; set; }

    public int Mark { get; set; }

    public int ZoneID { get; set; }
  }
}
