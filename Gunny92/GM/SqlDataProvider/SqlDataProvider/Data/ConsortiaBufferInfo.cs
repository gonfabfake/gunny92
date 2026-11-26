// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ConsortiaBufferInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class ConsortiaBufferInfo
  {
    public int ConsortiaID { get; set; }

    public int BufferID { get; set; }

    public DateTime BeginDate { get; set; }

    public int ValidDate { get; set; }

    public bool IsOpen { get; set; }

    public int Type { get; set; }

    public int Value { get; set; }
  }
}
