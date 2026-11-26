// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.UsersPetFormInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class UsersPetFormInfo : DataObject
  {
    private int _iD;
    private int _userID;
    private int _petsID;
    private string _activePets;

    public int ID
    {
      get => this._iD;
      set
      {
        this._iD = value;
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

    public int PetsID
    {
      get => this._petsID;
      set
      {
        this._petsID = value;
        this._isDirty = true;
      }
    }

    public string ActivePets
    {
      get => this._activePets;
      set
      {
        this._activePets = value;
        this._isDirty = true;
      }
    }
  }
}
