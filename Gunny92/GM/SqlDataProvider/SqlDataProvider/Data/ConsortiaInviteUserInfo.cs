// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ConsortiaInviteUserInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ConsortiaInviteUserInfo
  {
    public int ID { get; set; }

    public int ConsortiaID { get; set; }

    public string ConsortiaName { get; set; }

    public int UserID { get; set; }

    public string UserName { get; set; }

    public int InviteID { get; set; }

    public string InviteName { get; set; }

    public DateTime InviteDate { get; set; }

    public string Remark { get; set; }

    public bool IsExist { get; set; }

    public string ChairmanName { get; set; }

    public int CelebCount { get; set; }

    public int Honor { get; set; }

    public int Repute { get; set; }

    public int Count { get; set; }
  }
}
