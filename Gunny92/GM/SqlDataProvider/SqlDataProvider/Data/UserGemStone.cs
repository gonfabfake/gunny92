// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UserGemStone
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class UserGemStone : DataObject
  {
    private int _ID;
    private int _userID;
    private int _figSpiritId;
    private string _figSpiritIdValue;
    private int _equipPlace;

    public int ID
    {
      get => this._ID;
      set
      {
        this._ID = value;
        this._isDirty = true;
      }
    }

    public int UserID
    {
      get => this._userID;
      set
      {
        this._userID = value;
        this._isDirty = true;
      }
    }

    public int FigSpiritId
    {
      get => this._figSpiritId;
      set
      {
        this._figSpiritId = value;
        this._isDirty = true;
      }
    }

    public string FigSpiritIdValue
    {
      get => this._figSpiritIdValue;
      set
      {
        this._figSpiritIdValue = value;
        this._isDirty = true;
      }
    }

    public int EquipPlace
    {
      get => this._equipPlace;
      set
      {
        this._equipPlace = value;
        this._isDirty = true;
      }
    }
  }
}
