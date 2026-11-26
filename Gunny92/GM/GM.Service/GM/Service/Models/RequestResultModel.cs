// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.RequestResultModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

namespace GM.Service.Models
{
  public class RequestResultModel
  {
    public ThemedDefaultName ThemedName;

    public int ID { get; set; }

    public string Name { get; set; }

    public string Title { get; set; }

    public string Message { get; set; }

    public string HolderName { get; set; }

    public int HideInSeconds { get; set; }

    public InfoType InfoType { get; set; }

    public string Height { get; set; }

    public string Width { get; set; }

    public NotifyType NotiteType { get; set; }

    public string Themed { get; set; }

    public ThemeType ThemedType { get; set; }

    public string JSCallBack { get; set; }

    public bool IsSeftModel { get; set; }

    public RequestResultModel()
    {
      Class3.y8CGEj4zl5aJ5();
      
      this.ThemedName = new ThemedDefaultName();
      this.InfoType = InfoType.Success;
      this.NotiteType = NotifyType.Dialog;
      this.ThemedType = ThemeType.Default;
      this.HideInSeconds = 2500;
      this.Height = "150px";
      this.Width = "500px";
      this.Title = StaticFunction.GetTranslation("Model.Notice");
      this.Message = "";
      this.Themed = this.ThemedName.ColorDark + " " + this.ThemedName.Background;
      this.JSCallBack = "";
      this.IsSeftModel = true;
    }

    public string GetCss()
    {
      string str;
      switch (this.InfoType)
      {
        case InfoType.Information:
          str = "alert alert-info";
          break;
        case InfoType.Success:
          str = "alert alert-success";
          break;
        case InfoType.Warning:
          str = "alert alert-warning";
          break;
        case InfoType.Danger:
          str = "alert alert-danger";
          break;
        default:
          str = "alert alert-dismissable";
          break;
      }
      return str;
    }

    public string GetCssGrowl()
    {
      string str;
      switch (this.InfoType)
      {
        case InfoType.Information:
          str = "info";
          break;
        case InfoType.Success:
          str = "success";
          break;
        case InfoType.Warning:
          str = "warning";
          break;
        case InfoType.Danger:
          str = "danger";
          break;
        default:
          str = "alert alert-dismissable";
          break;
      }
      return str;
    }

    public string GetThemed()
    {
      string str = "";
      switch (this.ThemedType)
      {
        case ThemeType.Default:
          str = "-default";
          break;
        case ThemeType.Night:
          str = "-night";
          break;
        case ThemeType.Amethyst:
          str = "-amethyst";
          break;
        case ThemeType.Modern:
          str = "-modern";
          break;
        case ThemeType.Autumn:
          str = "-autumn";
          break;
        case ThemeType.Flatie:
          str = "-flatie";
          break;
        case ThemeType.Spring:
          str = "-spring";
          break;
        case ThemeType.Fancy:
          str = "-fancy";
          break;
        case ThemeType.Fire:
          str = "-fire";
          break;
        case ThemeType.Coral:
          str = "-coral";
          break;
        case ThemeType.Lake:
          str = "-lake";
          break;
        case ThemeType.Forest:
          str = "-forest";
          break;
        case ThemeType.Waterlily:
          str = "-waterlily";
          break;
        case ThemeType.Emerald:
          str = "-emerald";
          break;
        case ThemeType.Blackberry:
          str = "-blackberry";
          break;
      }
      return this.Themed.Replace(this.ThemedName.Color, this.ThemedName.Color + str).Replace(this.ThemedName.ColorDark, this.ThemedName.ColorDark + str).Replace(this.ThemedName.Border, this.ThemedName.Border + str).Replace(this.ThemedName.BorderDark, this.ThemedName.BorderDark + str).Replace(this.ThemedName.Background, this.ThemedName.Background + str).Replace(this.ThemedName.BackgroundDark, this.ThemedName.BackgroundDark + str);
    }
  }
}
