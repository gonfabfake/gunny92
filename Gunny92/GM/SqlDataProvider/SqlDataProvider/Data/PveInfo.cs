// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.PveInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

namespace SqlDataProvider.Data
{
  public class PveInfo
  {
    public int ID { set; get; }

    public string Name { set; get; }

    public string SimpleTemplateIds { set; get; }

    public string NormalTemplateIds { set; get; }

    public string HardTemplateIds { set; get; }

    public string TerrorTemplateIds { set; get; }

    public string EpicTemplateIds { set; get; }

    public string NightmareTemplateIds { get; set; }

    public int Type { set; get; }

    public int LevelLimits { set; get; }

    public string Pic { get; set; }

    public string Description { set; get; }

    public int Ordering { set; get; }

    public string AdviceTips { set; get; }

    public string SimpleGameScript { get; set; }

    public string NormalGameScript { get; set; }

    public string HardGameScript { get; set; }

    public string TerrorGameScript { get; set; }

    public string EpicGameScript { get; set; }

    public string NightmareGameScript { get; set; }

    public string BossFightNeedMoney { set; get; }

    public int MinLv { get; set; }

    public int MaxLv { get; set; }

    public int GetPrice(int selectedLevel)
    {
      int num = 1;
      string[] strArray = this.BossFightNeedMoney.Split('|');
      if ((uint) strArray.Length > 0U)
      {
        switch (selectedLevel)
        {
          case 0:
            num = int.Parse(strArray[0]);
            break;
          case 1:
            num = int.Parse(strArray[1]);
            break;
          case 2:
            num = int.Parse(strArray[2]);
            break;
          case 3:
            num = int.Parse(strArray[3]);
            break;
          case 4:
            num = int.Parse(strArray[4]);
            break;
        }
      }
      return num;
    }
  }
}
