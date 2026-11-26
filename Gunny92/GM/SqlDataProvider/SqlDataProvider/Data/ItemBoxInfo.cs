// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.ItemBoxInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class ItemBoxInfo : DataObject
  {
    public int ID { get; set; }

    public int TemplateId { get; set; }

    public bool IsSelect { get; set; }

    public bool IsBind { get; set; }

    public int ItemValid { get; set; }

    public int ItemCount { get; set; }

    public int StrengthenLevel { get; set; }

    public int AttackCompose { get; set; }

    public int DefendCompose { get; set; }

    public int AgilityCompose { get; set; }

    public int LuckCompose { get; set; }

    public int Random { get; set; }

    public int IsTips { get; set; }

    public bool IsLogs { get; set; }

    public bool IsExits { get; set; }
  }
}
