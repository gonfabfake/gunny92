// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.EventAwardInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class EventAwardInfo
  {
    public int ID;
    public int ActivityType;
    public int TemplateID;
    public int Count;
    public int ValidDate;
    public bool IsBinds;
    public int StrengthenLevel;
    public int AttackCompose;
    public int DefendCompose;
    public int AgilityCompose;
    public int LuckCompose;
    public int Random;

    public int Position { get; set; }
  }
}
