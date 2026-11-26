// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.DropInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class DropInfo
  {
    public int ID { get; set; }

    public int Time { get; set; }

    public int Count { get; set; }

    public int MaxCount { get; set; }

    public DropInfo(int id, int time, int count, int maxCount)
    {
      this.ID = id;
      this.Time = time;
      this.Count = count;
      this.MaxCount = maxCount;
    }
  }
}
