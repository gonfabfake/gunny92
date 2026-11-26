// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.LogItem
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class LogItem
  {
    public int ApplicationId { set; get; }

    public int SubId { set; get; }

    public int LineId { set; get; }

    public DateTime EnterTime { set; get; }

    public int UserId { set; get; }

    public int Operation { set; get; }

    public string ItemName { set; get; }

    public int ItemID { set; get; }

    public string BeginProperty { set; get; }

    public string EndProperty { set; get; }

    public int Result { set; get; }
  }
}
