// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.RefineryInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System.Collections.Generic;

namespace SqlDataProvider.Data
{
  public class RefineryInfo
  {
    public List<int> m_Equip = new List<int>();
    public List<int> m_Reward = new List<int>();

    public int RefineryID { set; get; }

    public int Item1 { set; get; }

    public int Item1Count { get; set; }

    public int Item2 { set; get; }

    public int Item2Count { get; set; }

    public int Item3 { set; get; }

    public int Item3Count { get; set; }

    public int Item4 { set; get; }

    public int Item4Count { get; set; }
  }
}
