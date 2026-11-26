// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.AdornInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class AdornInfo : DataObject
  {
    private int _ID;
    private int _userID;
    private int _templateId;
    private int _category;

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

    public int TemplateId
    {
      get => this._templateId;
      set
      {
        this._templateId = value;
        this._isDirty = true;
      }
    }

    public int Category
    {
      get => this._category;
      set
      {
        this._category = value;
        this._isDirty = true;
      }
    }
  }
}
