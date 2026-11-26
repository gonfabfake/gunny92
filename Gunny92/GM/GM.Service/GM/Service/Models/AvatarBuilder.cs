// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.AvatarBuilder
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Models
{
  public class AvatarBuilder
  {
    private AvatarViewModel avatarViewModel_0;
    private string string_0;

    public AvatarViewModel AvatarModel => this.avatarViewModel_0;

    public AvatarBuilder(string currentDomain, AvatarViewModel avatar)
    {
      Class3.y8CGEj4zl5aJ5();
      this.string_0 = string.Empty;
      // ISSUE: explicit constructor call
      
      bool isLocal = !avatar.IsLocal;
      this.string_0 = currentDomain;
      this.avatarViewModel_0 = new AvatarViewModel();
      this.avatarViewModel_0.Face = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/face/default/1/show.png";
      this.avatarViewModel_0.Eff = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/eff/default/1/show.png";
      this.avatarViewModel_0.Glass = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/glass/default/1/show.png";
      this.avatarViewModel_0.Hair = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/hair/default/1/a/show.png";
      this.avatarViewModel_0.Head = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/head/default/1/show.png";
      this.avatarViewModel_0.Cloth = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/cloth/default/1/show.png";
      this.avatarViewModel_0.Suits = AppSettings.Resource + "image/equip/" + (!avatar.Sex ? "f" : "m") + "/suits/default/1/show.png";
      this.avatarViewModel_0.Arm = "";
      this.avatarViewModel_0.Wing = this.BuilderWing(true);
      this.avatarViewModel_0.IsSuits = false;
      this.avatarViewModel_0.IsWing = false;
      this.avatarViewModel_0.IsCircle = false;
      this.avatarViewModel_0.IsSinple = false;
      this.avatarViewModel_0.ShowOption = !avatar.ShowOption;
      if (avatar == null)
        return;
      if ((uint) avatar.TempalteId > 0U)
      {
        ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(avatar.TempalteId);
        int nimbus = 0;
        if ((uint) avatar.StrengthenLevel > 0U)
          nimbus = this.GetNimbus(avatar.StrengthenLevel);
        if (avatar.IsGold)
          nimbus = 5;
        if (itemTemplate != null)
        {
          switch (itemTemplate.CategoryID)
          {
            case 1:
              this.avatarViewModel_0.Head = AppSettings.BuildSrc2(itemTemplate);
              this.avatarViewModel_0.Sinplelight = this.BuilderSinple(isLocal, nimbus);
              this.avatarViewModel_0.IsSinple = nimbus > 0;
              break;
            case 2:
              this.avatarViewModel_0.Glass = AppSettings.BuildSrc2(itemTemplate);
              break;
            case 3:
              this.avatarViewModel_0.Hair = AppSettings.BuildSrc2(itemTemplate);
              break;
            case 4:
              this.avatarViewModel_0.Eff = AppSettings.BuildSrc2(itemTemplate);
              break;
            case 5:
              this.avatarViewModel_0.Cloth = AppSettings.BuildSrc2(itemTemplate);
              this.avatarViewModel_0.Sinplelight = this.BuilderSinple(isLocal, nimbus);
              this.avatarViewModel_0.IsSinple = nimbus > 0;
              break;
            case 6:
              this.avatarViewModel_0.Face = AppSettings.BuildSrc2(itemTemplate);
              break;
            case 7:
            case 27:
              this.avatarViewModel_0.Arm = AppSettings.BuildSrc2(itemTemplate);
              this.avatarViewModel_0.CircleLight = this.BuilderCircle(isLocal, nimbus);
              this.avatarViewModel_0.IsCircle = nimbus > 0;
              break;
            case 13:
              this.avatarViewModel_0.Suits = AppSettings.BuildSrc2(itemTemplate);
              this.avatarViewModel_0.IsSuits = true;
              break;
            case 15:
              this.avatarViewModel_0.Wing = this.BuilderWing(isLocal, itemTemplate);
              this.avatarViewModel_0.IsWing = true;
              break;
          }
        }
      }
      if (!string.IsNullOrWhiteSpace(avatar.Style))
      {
        string[] strArray = avatar.Style.Split(',');
        int nimbusPlayer = this.GetNimbusPlayer(avatar.Nimbus, 0);
        foreach (string str in strArray)
        {
          if (!string.IsNullOrWhiteSpace(str))
          {
            try
            {
              int id = -1;
              if (str.IndexOf("|") != -1)
                id = int.Parse(str.Split('|')[0]);
              else if (StringHelper.IsValidNumber(str))
                id = int.Parse(str);
              ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(id);
              if (itemTemplate != null)
              {
                switch (itemTemplate.CategoryID)
                {
                  case 1:
                    this.avatarViewModel_0.Head = AppSettings.BuildSrc2(itemTemplate);
                    this.avatarViewModel_0.Sinplelight = this.BuilderSinple(isLocal, nimbusPlayer);
                    this.avatarViewModel_0.IsSinple = nimbusPlayer > 0;
                    continue;
                  case 2:
                    this.avatarViewModel_0.Glass = AppSettings.BuildSrc2(itemTemplate);
                    continue;
                  case 3:
                    this.avatarViewModel_0.Hair = AppSettings.BuildSrc2(itemTemplate);
                    continue;
                  case 4:
                    this.avatarViewModel_0.Eff = AppSettings.BuildSrc2(itemTemplate);
                    continue;
                  case 5:
                    this.avatarViewModel_0.Cloth = AppSettings.BuildSrc2(itemTemplate);
                    this.avatarViewModel_0.Sinplelight = this.BuilderSinple(isLocal, nimbusPlayer);
                    this.avatarViewModel_0.IsSinple = nimbusPlayer > 0;
                    continue;
                  case 6:
                    this.avatarViewModel_0.Face = AppSettings.BuildSrc2(itemTemplate);
                    continue;
                  case 7:
                  case 27:
                    this.avatarViewModel_0.Arm = AppSettings.BuildSrc2(itemTemplate);
                    nimbusPlayer = this.GetNimbusPlayer(avatar.Nimbus, 1);
                    this.avatarViewModel_0.CircleLight = this.BuilderCircle(isLocal, nimbusPlayer);
                    this.avatarViewModel_0.IsCircle = nimbusPlayer > 0;
                    continue;
                  case 13:
                    this.avatarViewModel_0.Suits = AppSettings.BuildSrc2(itemTemplate);
                    this.avatarViewModel_0.IsSuits = true;
                    continue;
                  case 15:
                    this.avatarViewModel_0.Wing = this.BuilderWing(isLocal, itemTemplate);
                    this.avatarViewModel_0.IsWing = true;
                    continue;
                  default:
                    continue;
                }
              }
            }
            catch
            {
            }
          }
        }
      }
      if (!string.IsNullOrWhiteSpace(avatar.Face))
        this.avatarViewModel_0.Face = avatar.Face;
      if (!string.IsNullOrWhiteSpace(avatar.Eff))
        this.avatarViewModel_0.Eff = avatar.Eff;
      if (!string.IsNullOrWhiteSpace(avatar.Glass))
        this.avatarViewModel_0.Glass = avatar.Glass;
      if (!string.IsNullOrWhiteSpace(avatar.Hair))
        this.avatarViewModel_0.Hair = avatar.Hair;
      if (!string.IsNullOrWhiteSpace(avatar.Head))
        this.avatarViewModel_0.Head = avatar.Head;
      if (!string.IsNullOrWhiteSpace(avatar.Cloth))
        this.avatarViewModel_0.Cloth = avatar.Cloth;
      if (!string.IsNullOrWhiteSpace(avatar.Suits))
        this.avatarViewModel_0.Suits = avatar.Suits;
      if (!string.IsNullOrWhiteSpace(avatar.Arm))
        this.avatarViewModel_0.Arm = avatar.Arm;
      if (!string.IsNullOrWhiteSpace(avatar.Wing))
        this.avatarViewModel_0.Wing = avatar.Wing;
      if (!string.IsNullOrWhiteSpace(avatar.CircleLight))
        this.avatarViewModel_0.CircleLight = avatar.CircleLight;
      if (string.IsNullOrWhiteSpace(avatar.Sinplelight))
        return;
      this.avatarViewModel_0.Sinplelight = avatar.Sinplelight;
    }

    public string BuilderWing(bool isLocal, ItemTemplateInfo temp) => !isLocal ? string.Format("Wing={0}image/equip/wing/{1}&WingId={2}", (object) AppSettings.Resource, (object) temp.Pic, (object) temp.TemplateID) : string.Format("Wing={2}/Backend/demo/wing/{0}&WingId={1}", (object) temp.Pic, (object) temp.TemplateID, (object) this.string_0);

    public string BuilderWing(bool isLocal) => !isLocal ? string.Format("Wing={0}image/equip/wing/default&WingId=15001", (object) AppSettings.Resource) : string.Format("Wing={0}/Backend/demo/wing/default&WingId=15001", (object) this.string_0);

    public string BuilderCircle(bool isLocal, int nimbus) => !isLocal ? string.Format("CircleLight={0}image/equip/circlelight&CLightNum={1}", (object) AppSettings.Resource, (object) nimbus) : string.Format("CircleLight={1}/Backend/demo/circlelight&CLightNum={0}", (object) nimbus, (object) this.string_0);

    public string BuilderSinple(bool isLocal, int nimbus) => !isLocal ? string.Format("SircleLight={0}image/equip/sinplelight&SLightNum={1}", (object) AppSettings.Resource, (object) nimbus) : string.Format("SircleLight={1}/Backend/demo/sinplelight&SLightNum={0}", (object) nimbus, (object) this.string_0);

    public string BuilderContainer(string path) => this.string_0 + "/" + path;

    public int GetNimbus(int strengthen) => (strengthen < 5 ? 0 : (strengthen <= 8 ? 1 : 0)) == 0 ? ((strengthen < 9 ? 0 : (strengthen < 12 ? 1 : 0)) == 0 ? ((strengthen < 12 ? 0 : (strengthen < 15 ? 1 : 0)) == 0 ? (strengthen != 15 ? 0 : 4) : 3) : 2) : 1;

    public int GetNimbusPlayer(int nimbus, int type)
    {
      int num;
      if ((type != 1 ? 0 : (nimbus > 0 ? 1 : 0)) != 0)
      {
        string str = nimbus.ToString();
        num = nimbus <= 100 ? nimbus : int.Parse(str.Substring(str.Length - 1));
      }
      else
        num = nimbus < 100 ? 0 : nimbus / 100;
      return num;
    }
  }
}
