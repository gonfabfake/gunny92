// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MarryProp
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class MarryProp
  {
    private bool _isMarried;
    private int _spouseID;
    private string _spouseName;
    private bool _isCreatedMarryRoom;
    private int _selfMarryRoomID;
    private bool _isGotRing;

    public bool IsMarried
    {
      get => this._isMarried;
      set => this._isMarried = value;
    }

    public int SpouseID
    {
      get => this._spouseID;
      set => this._spouseID = value;
    }

    public string SpouseName
    {
      get => this._spouseName;
      set => this._spouseName = value;
    }

    public bool IsCreatedMarryRoom
    {
      get => this._isCreatedMarryRoom;
      set => this._isCreatedMarryRoom = value;
    }

    public int SelfMarryRoomID
    {
      get => this._selfMarryRoomID;
      set => this._selfMarryRoomID = value;
    }

    public bool IsGotRing
    {
      get => this._isGotRing;
      set => this._isGotRing = value;
    }
  }
}
