// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.DataObject
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class DataObject
  {
    protected bool _isDirty;

    public bool IsDirty
    {
      get => this._isDirty;
      set => this._isDirty = value;
    }
  }
}
