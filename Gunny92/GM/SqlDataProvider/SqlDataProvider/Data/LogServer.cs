// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.LogServer
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class LogServer
  {
    public int ApplicationId { set; get; }

    public int SubId { set; get; }

    public DateTime EnterTime { set; get; }

    public int Online { set; get; }

    public int Reg { set; get; }

    public int PayMan { set; get; }
  }
}
