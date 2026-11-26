// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ConsortiaApplyUserInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ConsortiaApplyUserInfo
  {
    public int ID { get; set; }

    public int ConsortiaID { get; set; }

    public string ConsortiaName { get; set; }

    public int ChairmanID { get; set; }

    public string ChairmanName { get; set; }

    public int UserID { get; set; }

    public string UserName { get; set; }

    public DateTime ApplyDate { get; set; }

    public string Remark { get; set; }

    public bool IsExist { get; set; }

    public int UserLevel { get; set; }

    public int Win { get; set; }

    public int Total { get; set; }

    public int Repute { get; set; }

    public int FightPower { get; set; }

    public int typeVIP { get; set; }

    public bool IsOld { get; set; }

    public int Offer { get; set; }
  }
}
