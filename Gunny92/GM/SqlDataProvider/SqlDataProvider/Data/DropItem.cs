// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.DropItem
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class DropItem
  {
    public int Id { get; set; }

    public int DropId { get; set; }

    public int ItemId { get; set; }

    public int ValueDate { get; set; }

    public bool IsBind { get; set; }

    public int Random { get; set; }

    public int BeginData { get; set; }

    public int EndData { get; set; }

    public bool IsTips { get; set; }

    public bool IsLogs { get; set; }

    public string AutoAdd { get; set; }
  }
}
