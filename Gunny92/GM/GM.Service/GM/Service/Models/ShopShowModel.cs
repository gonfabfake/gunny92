// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.ShopShowModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
using SqlDataProvider.Data;

namespace GM.Service.Models
{
  public class ShopShowModel
  {
    public ShopGoodsShowListInfo ShopShow { get; set; }

    public string Name => this.Template != null ? this.Template.Name : LanguageMgr.GetTranslation("LoadData.Null");

    public int TemplateID => this.Template != null ? this.Template.TemplateID : -1;

    public int CategoryID => this.Template != null ? this.Template.CategoryID : -1;

    public ItemTemplateInfo Template { get; set; }

    public ShopItemInfo Shop { get; set; }

    public ShopShowModel()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
