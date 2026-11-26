// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.SpecialItemBoxInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class SpecialItemBoxInfo
  {
    public int PetScore { get; set; }

    public int DamageScore { get; set; }

    public int EquestrianScore { get; set; }

    public int LaurelScore { get; set; }

    public int SummerScore { get; set; }

    public int Gold { get; set; }

    public int Offer { get; set; }

    public int Money { get; set; }

    public int DDTMoney { get; set; }

    public int Medal { get; set; }

    public int Honor { get; set; }

    public int HardCurrency { get; set; }

    public int LeagueMoney { get; set; }

    public int UseableScore { get; set; }

    public int Prestge { get; set; }

    public int LoveScore { get; set; }

    public int MagicstoneScore { get; set; }

    public int Exp { get; set; }

    public int iTemplateID { get; set; }

    public int iCount { get; set; }

    public int FishScore { get; set; }

    public int PayValue() => this.FishScore + this.DamageScore + this.PetScore + this.HardCurrency + (this.Gold + this.Money + this.Offer + this.DDTMoney + this.LeagueMoney + this.SummerScore);
  }
}
