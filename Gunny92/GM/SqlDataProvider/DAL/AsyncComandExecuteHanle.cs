// Decompiled with JetBrains decompiler
// Type: DAL.AsyncComandExecuteHanle
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;
using System.Data.SqlClient;

namespace DAL
{
  public delegate void AsyncComandExecuteHanle(SqlCommand cmd, IAsyncResult result, object state);
}
