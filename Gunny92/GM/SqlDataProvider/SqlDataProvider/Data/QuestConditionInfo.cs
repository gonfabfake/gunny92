// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.QuestConditionInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class QuestConditionInfo
  {
    public int QuestID { get; set; }

    public int CondictionID { get; set; }

    public string CondictionTitle { get; set; }

    public int CondictionType { get; set; }

    public int Para1 { get; set; }

    public int Para2 { get; set; }

    public bool isOpitional { get; set; }
  }
}
