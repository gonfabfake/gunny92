// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MarryRoomInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class MarryRoomInfo
  {
    public int ID { set; get; }

    public string Name { set; get; }

    public int PlayerID { set; get; }

    public string PlayerName { set; get; }

    public int GroomID { set; get; }

    public string GroomName { set; get; }

    public int BrideID { set; get; }

    public string BrideName { set; get; }

    public string Pwd { set; get; }

    public int AvailTime { set; get; }

    public int MaxCount { set; get; }

    public bool GuestInvite { set; get; }

    public int MapIndex { set; get; }

    public DateTime BeginTime { set; get; }

    public DateTime BreakTime { set; get; }

    public string RoomIntroduction { set; get; }

    public int ServerID { set; get; }

    public bool IsHymeneal { set; get; }

    public bool IsGunsaluteUsed { set; get; }
  }
}
