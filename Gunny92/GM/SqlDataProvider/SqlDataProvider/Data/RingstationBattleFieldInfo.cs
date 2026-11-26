// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.RingstationBattleFieldInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class RingstationBattleFieldInfo : DataObject
  {
    public int ID { get; set; }

    public int UserID { get; set; }

    public bool DareFlag { get; set; }

    public string UserName { get; set; }

    public bool SuccessFlag { get; set; }

    public int Level { get; set; }

    public DateTime BattleTime { get; set; }
  }
}
