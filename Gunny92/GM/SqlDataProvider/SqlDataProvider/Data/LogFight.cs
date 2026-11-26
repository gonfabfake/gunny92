// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.LogFight
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class LogFight
  {
    public int ApplicationId { set; get; }

    public int SubId { set; get; }

    public int LineId { set; get; }

    public int RoomType { set; get; }

    public int FightType { set; get; }

    public DateTime PlayBegin { set; get; }

    public DateTime PlayEnd { set; get; }

    public int UserCount { set; get; }

    public int MapId { set; get; }

    public string Users { set; get; }

    public string PlayResult { set; get; }
  }
}
