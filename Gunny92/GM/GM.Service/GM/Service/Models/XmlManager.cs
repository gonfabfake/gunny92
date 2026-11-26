// Decompiled with JetBrains decompiler
// Type: GM.Service.Models.XmlManager
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using GM.Service.Models.XmlModel;
using Helpers;
using System;
using System.IO;
using System.Net;
using System.Xml;
using Tank.Data;

namespace GM.Service.Models
{
  public class XmlManager
  {
    public static TemplateModelView m_templateModel;
    public static RuneTemplateModelView m_runeTemplateModel;
    public static FightSpiritTemplateModelView m_fightSpiritTemplateModel;
    public static PetTemplateModelView m_petTemplateModel;
    public static PetSkillTemplateModelView m_petSkillTemplateModel;
    public static PetSkillElementModelView m_petSkillElementModel;
    public static PetSkillModelView m_petSkillModel;
    public static ExerciseModelView m_exerciseModel;
    public static PetFightPropertyModelView m_petFightPropertyModel;
    public static PetMoePropertyModelView m_petMoePropertyModel;
    public static DailyAwardModelView m_dailyAwardModel;
    private static ActivitySystemItemsModelView activitySystemItemsModelView_0;
    public static VipStoreModelView m_vipStoreModel;
    public static SetsBuildTempModelView m_setsBuildTempModel;
    public static LoveLevelModelView m_loveLevelModel;
    public static HomeTempPracticeModelView m_homeTempPracticeModel;
    public static GuardCoreLevelTemplateModelView m_guardCoreLevelTemplateModel;
    public static GuardCoreTemplateModelView m_guardCoreTemplateModel;
    public static TreeTemplateModelView m_treeTemplateModel;
    public static ClothGroupTemplateModelView m_clothGroupTemplateModel;
    public static ShopGoodsShowListModelView m_shopGoodsShowListModel;
    public static PetFormDataModelView m_petFormDataModel;
    public static NpcModelView m_npcModel;
    public static MountDrawTemplateModelView m_mountDrawTemplateModel;
    public static StrengthenGoodsModelView m_strengthenGoodsModel;
    public static FusionModelView m_fusionModel;
    public static GoldEquipTemplateModelView m_goldEquipTemplateModel;
    public static NewTitleModelView m_newTitleModel;
    public static MapModelView m_mapModel;
    public static MapServerModelView m_mapServerModel;
    public static PveModelView m_pveModel;
    public static RankTemplateModelView m_rankTemplateModel;
    public static MountTemplateModelView m_mountTemplateModel;
    public static MountSkillTemplateModelView m_mountSkillTemplateModel;
    public static MountSkillGetTemplateModelView m_mountSkillGetTemplateModel;
    public static SuitPartEquipModelView m_suitPartEquipModel;
    public static SuitTemplateModelView m_suitTemplateModel;
    public static ShopGoodsCategorysModelView m_shopGoodsCategorysModel;
    public static ConsortiaBadgeConfigModelView m_consortiaBadgeConfigModel;
    public static ConsortiaBossConfigModelView m_consortiaBossConfigModel;
    public static ConsortiaBufferTempModelView m_consortiaBufferTempModel;
    public static ClothPropertyTemplateModelView m_clothPropertyTemplateModel;
    public static StrengThenExpModelView m_strengThenExpModel;
    public static MagicItemTemplateModelView m_magicItemTemplateModel;
    public static MagicFusionDataModelView m_magicFusionDataModel;
    public static LoginAwardItemTemplateModelView m_loginAwardItemTemplateModel;
    public static LoadUserBoxModelView m_loadUserBoxModel;
    public static LevelModelView m_levelModel;
    public static GoodsCollectModelView m_goodsCollectModel;
    public static EveryDayActiveRewardTemplateModelView m_everyDayActiveRewardTemplateModel;
    public static EveryDayActiveProgressModelView m_everyDayActiveProgressModel;
    public static EveryDayActivePointTemplateModelView m_everyDayActivePointTemplateModel;
    public static DiceGameAwardModelView m_diceGameAwardModel;
    public static BallModelView m_ballModel;
    public static BallConfigModelView m_ballConfigModel;
    public static ShopItemModelView m_shopItemModel;
    public static TotemHonorTemplateModelView m_totemHonorTemplateModel;
    public static ButtonConfigModelView m_buttonConfigModel;
    public static CardGrooveUpdateModelView m_cardGrooveUpdateModel;
    public static ChargeSpendRewardTemplateModelView m_chargeSpendRewardTemplateModel;
    public static FairBattleRewardModelView m_fairBattleRewardModel;
    public static LightriddleQuestModelView m_lightriddleQuestModel;
    public static MissionEnergyModelView m_missionEnergyModel;
    public static MountSkillElementTemplateModelView m_mountSkillElementTemplateModel;
    public static AllQuestionsModelView m_allQuestionsModel;
    public static QuestModelView m_questModel;
    public static DailyLeagueModelView m_dailyLeagueModel;
    public static ServerPropertyModelView m_serverPropertyModel;
    public static RuneAdvanceTemplateModelView m_runeAdvanceTemplateModel;
    public static CardAchievementModelView m_cardAchievementModel;
    public static MaxLevelTemplateModelView m_maxLevelTemplateModel;

    public static string CurrentUrl { set; get; }

    public static XmlDocument CurrentXmlView { set; get; }

    public static TemplateModelView TemplateModel
    {
      set => XmlManager.m_templateModel = value;
      get => XmlManager.m_templateModel;
    }

    public static RuneTemplateModelView RuneTemplateModel
    {
      set => XmlManager.m_runeTemplateModel = value;
      get => XmlManager.m_runeTemplateModel;
    }

    public static FightSpiritTemplateModelView FightSpiritTemplateModel
    {
      set => XmlManager.m_fightSpiritTemplateModel = value;
      get => XmlManager.m_fightSpiritTemplateModel;
    }

    public static PetTemplateModelView PetTemplateModel
    {
      set => XmlManager.m_petTemplateModel = value;
      get => XmlManager.m_petTemplateModel;
    }

    public static PetSkillTemplateModelView PetSkillTemplateModel
    {
      set => XmlManager.m_petSkillTemplateModel = value;
      get => XmlManager.m_petSkillTemplateModel;
    }

    public static PetSkillElementModelView PetSkillElementModel
    {
      set => XmlManager.m_petSkillElementModel = value;
      get => XmlManager.m_petSkillElementModel;
    }

    public static PetSkillModelView PetSkillModel
    {
      set => XmlManager.m_petSkillModel = value;
      get => XmlManager.m_petSkillModel;
    }

    public static ExerciseModelView ExerciseModel
    {
      set => XmlManager.m_exerciseModel = value;
      get => XmlManager.m_exerciseModel;
    }

    public static PetFightPropertyModelView PetFightPropertyModel
    {
      set => XmlManager.m_petFightPropertyModel = value;
      get => XmlManager.m_petFightPropertyModel;
    }

    public static PetMoePropertyModelView PetMoePropertyModel
    {
      set => XmlManager.m_petMoePropertyModel = value;
      get => XmlManager.m_petMoePropertyModel;
    }

    public static DailyAwardModelView DailyAwardModel
    {
      set => XmlManager.m_dailyAwardModel = value;
      get => XmlManager.m_dailyAwardModel;
    }

    public static ActivitySystemItemsModelView ActivitySystemItemsModelView
    {
      get => XmlManager.activitySystemItemsModelView_0;
      set => XmlManager.activitySystemItemsModelView_0 = value;
    }

    public static VipStoreModelView VipStoreModel
    {
      set => XmlManager.m_vipStoreModel = value;
      get => XmlManager.m_vipStoreModel;
    }

    public static SetsBuildTempModelView SetsBuildTempModel
    {
      set => XmlManager.m_setsBuildTempModel = value;
      get => XmlManager.m_setsBuildTempModel;
    }

    public static LoveLevelModelView LoveLevelModel
    {
      set => XmlManager.m_loveLevelModel = value;
      get => XmlManager.m_loveLevelModel;
    }

    public static HomeTempPracticeModelView HomeTempPracticeModel
    {
      set => XmlManager.m_homeTempPracticeModel = value;
      get => XmlManager.m_homeTempPracticeModel;
    }

    public static GuardCoreLevelTemplateModelView GuardCoreLevelTemplateModel
    {
      set => XmlManager.m_guardCoreLevelTemplateModel = value;
      get => XmlManager.m_guardCoreLevelTemplateModel;
    }

    public static GuardCoreTemplateModelView GuardCoreTemplateModel
    {
      set => XmlManager.m_guardCoreTemplateModel = value;
      get => XmlManager.m_guardCoreTemplateModel;
    }

    public static TreeTemplateModelView TreeTemplateModel
    {
      set => XmlManager.m_treeTemplateModel = value;
      get => XmlManager.m_treeTemplateModel;
    }

    public static ClothGroupTemplateModelView ClothGroupTemplateModel
    {
      set => XmlManager.m_clothGroupTemplateModel = value;
      get => XmlManager.m_clothGroupTemplateModel;
    }

    public static ShopGoodsShowListModelView ShopGoodsShowListModel
    {
      set => XmlManager.m_shopGoodsShowListModel = value;
      get => XmlManager.m_shopGoodsShowListModel;
    }

    public static PetFormDataModelView PetFormDataModel
    {
      set => XmlManager.m_petFormDataModel = value;
      get => XmlManager.m_petFormDataModel;
    }

    public static NpcModelView NpcModel
    {
      set => XmlManager.m_npcModel = value;
      get => XmlManager.m_npcModel;
    }

    public static MountDrawTemplateModelView MountDrawTemplateModel
    {
      set => XmlManager.m_mountDrawTemplateModel = value;
      get => XmlManager.m_mountDrawTemplateModel;
    }

    public static StrengthenGoodsModelView StrengthenGoodsModel
    {
      set => XmlManager.m_strengthenGoodsModel = value;
      get => XmlManager.m_strengthenGoodsModel;
    }

    public static FusionModelView FusionModel
    {
      set => XmlManager.m_fusionModel = value;
      get => XmlManager.m_fusionModel;
    }

    public static GoldEquipTemplateModelView GoldEquipTemplateModel
    {
      set => XmlManager.m_goldEquipTemplateModel = value;
      get => XmlManager.m_goldEquipTemplateModel;
    }

    public static NewTitleModelView NewTitleModel
    {
      set => XmlManager.m_newTitleModel = value;
      get => XmlManager.m_newTitleModel;
    }

    public static MapModelView MapModel
    {
      set => XmlManager.m_mapModel = value;
      get => XmlManager.m_mapModel;
    }

    public static MapServerModelView MapServerModel
    {
      set => XmlManager.m_mapServerModel = value;
      get => XmlManager.m_mapServerModel;
    }

    public static PveModelView PveModel
    {
      set => XmlManager.m_pveModel = value;
      get => XmlManager.m_pveModel;
    }

    public static RankTemplateModelView RankTemplateModel
    {
      set => XmlManager.m_rankTemplateModel = value;
      get => XmlManager.m_rankTemplateModel;
    }

    public static MountTemplateModelView MountTemplateModel
    {
      set => XmlManager.m_mountTemplateModel = value;
      get => XmlManager.m_mountTemplateModel;
    }

    public static MountSkillTemplateModelView MountSkillTemplateModel
    {
      set => XmlManager.m_mountSkillTemplateModel = value;
      get => XmlManager.m_mountSkillTemplateModel;
    }

    public static MountSkillGetTemplateModelView MountSkillGetTemplateModel
    {
      set => XmlManager.m_mountSkillGetTemplateModel = value;
      get => XmlManager.m_mountSkillGetTemplateModel;
    }

    public static SuitPartEquipModelView SuitPartEquipModel
    {
      set => XmlManager.m_suitPartEquipModel = value;
      get => XmlManager.m_suitPartEquipModel;
    }

    public static SuitTemplateModelView SuitTemplateModel
    {
      set => XmlManager.m_suitTemplateModel = value;
      get => XmlManager.m_suitTemplateModel;
    }

    public static ShopGoodsCategorysModelView ShopGoodsCategorysModel
    {
      set => XmlManager.m_shopGoodsCategorysModel = value;
      get => XmlManager.m_shopGoodsCategorysModel;
    }

    public static ConsortiaBadgeConfigModelView ConsortiaBadgeConfigModel
    {
      set => XmlManager.m_consortiaBadgeConfigModel = value;
      get => XmlManager.m_consortiaBadgeConfigModel;
    }

    public static ConsortiaBossConfigModelView ConsortiaBossConfigModel
    {
      set => XmlManager.m_consortiaBossConfigModel = value;
      get => XmlManager.m_consortiaBossConfigModel;
    }

    public static ConsortiaBufferTempModelView ConsortiaBufferTempModel
    {
      set => XmlManager.m_consortiaBufferTempModel = value;
      get => XmlManager.m_consortiaBufferTempModel;
    }

    public static ClothPropertyTemplateModelView ClothPropertyTemplateModel
    {
      set => XmlManager.m_clothPropertyTemplateModel = value;
      get => XmlManager.m_clothPropertyTemplateModel;
    }

    public static StrengThenExpModelView StrengThenExpModel
    {
      set => XmlManager.m_strengThenExpModel = value;
      get => XmlManager.m_strengThenExpModel;
    }

    public static MagicItemTemplateModelView MagicItemTemplateModel
    {
      set => XmlManager.m_magicItemTemplateModel = value;
      get => XmlManager.m_magicItemTemplateModel;
    }

    public static MagicFusionDataModelView MagicFusionDataModel
    {
      set => XmlManager.m_magicFusionDataModel = value;
      get => XmlManager.m_magicFusionDataModel;
    }

    public static LoginAwardItemTemplateModelView LoginAwardItemTemplateModel
    {
      set => XmlManager.m_loginAwardItemTemplateModel = value;
      get => XmlManager.m_loginAwardItemTemplateModel;
    }

    public static LoadUserBoxModelView LoadUserBoxModel
    {
      set => XmlManager.m_loadUserBoxModel = value;
      get => XmlManager.m_loadUserBoxModel;
    }

    public static LevelModelView LevelModel
    {
      set => XmlManager.m_levelModel = value;
      get => XmlManager.m_levelModel;
    }

    public static GoodsCollectModelView GoodsCollectModel
    {
      set => XmlManager.m_goodsCollectModel = value;
      get => XmlManager.m_goodsCollectModel;
    }

    public static EveryDayActiveRewardTemplateModelView EveryDayActiveRewardTemplateModel
    {
      set => XmlManager.m_everyDayActiveRewardTemplateModel = value;
      get => XmlManager.m_everyDayActiveRewardTemplateModel;
    }

    public static EveryDayActiveProgressModelView EveryDayActiveProgressModel
    {
      set => XmlManager.m_everyDayActiveProgressModel = value;
      get => XmlManager.m_everyDayActiveProgressModel;
    }

    public static EveryDayActivePointTemplateModelView EveryDayActivePointTemplateModel
    {
      set => XmlManager.m_everyDayActivePointTemplateModel = value;
      get => XmlManager.m_everyDayActivePointTemplateModel;
    }

    public static DiceGameAwardModelView DiceGameAwardModel
    {
      set => XmlManager.m_diceGameAwardModel = value;
      get => XmlManager.m_diceGameAwardModel;
    }

    public static BallModelView BallModel
    {
      set => XmlManager.m_ballModel = value;
      get => XmlManager.m_ballModel;
    }

    public static BallConfigModelView BallConfigModel
    {
      set => XmlManager.m_ballConfigModel = value;
      get => XmlManager.m_ballConfigModel;
    }

    public static ShopItemModelView ShopItemModel
    {
      set => XmlManager.m_shopItemModel = value;
      get => XmlManager.m_shopItemModel;
    }

    public static TotemHonorTemplateModelView TotemHonorTemplateModel
    {
      set => XmlManager.m_totemHonorTemplateModel = value;
      get => XmlManager.m_totemHonorTemplateModel;
    }

    public static ButtonConfigModelView ButtonConfigModel
    {
      set => XmlManager.m_buttonConfigModel = value;
      get => XmlManager.m_buttonConfigModel;
    }

    public static CardGrooveUpdateModelView CardGrooveUpdateModel
    {
      set => XmlManager.m_cardGrooveUpdateModel = value;
      get => XmlManager.m_cardGrooveUpdateModel;
    }

    public static ChargeSpendRewardTemplateModelView ChargeSpendRewardTemplateModel
    {
      set => XmlManager.m_chargeSpendRewardTemplateModel = value;
      get => XmlManager.m_chargeSpendRewardTemplateModel;
    }

    public static FairBattleRewardModelView FairBattleRewardModel
    {
      set => XmlManager.m_fairBattleRewardModel = value;
      get => XmlManager.m_fairBattleRewardModel;
    }

    public static LightriddleQuestModelView LightriddleQuestModel
    {
      set => XmlManager.m_lightriddleQuestModel = value;
      get => XmlManager.m_lightriddleQuestModel;
    }

    public static MissionEnergyModelView MissionEnergyModel
    {
      set => XmlManager.m_missionEnergyModel = value;
      get => XmlManager.m_missionEnergyModel;
    }

    public static MountSkillElementTemplateModelView MountSkillElementTemplateModel
    {
      set => XmlManager.m_mountSkillElementTemplateModel = value;
      get => XmlManager.m_mountSkillElementTemplateModel;
    }

    public static AllQuestionsModelView AllQuestionsModel
    {
      set => XmlManager.m_allQuestionsModel = value;
      get => XmlManager.m_allQuestionsModel;
    }

    public static QuestModelView QuestModel
    {
      set => XmlManager.m_questModel = value;
      get => XmlManager.m_questModel;
    }

    public static DailyLeagueModelView DailyLeagueModel
    {
      set => XmlManager.m_dailyLeagueModel = value;
      get => XmlManager.m_dailyLeagueModel;
    }

    public static ServerPropertyModelView ServerPropertyModel
    {
      set => XmlManager.m_serverPropertyModel = value;
      get => XmlManager.m_serverPropertyModel;
    }

    public static RuneAdvanceTemplateModelView RuneAdvanceTemplateModel
    {
      set => XmlManager.m_runeAdvanceTemplateModel = value;
      get => XmlManager.m_runeAdvanceTemplateModel;
    }

    public static CardAchievementModelView CardAchievementModel
    {
      set => XmlManager.m_cardAchievementModel = value;
      get => XmlManager.m_cardAchievementModel;
    }

    public static MaxLevelTemplateModelView MaxLevelTemplateModel
    {
      set => XmlManager.m_maxLevelTemplateModel = value;
      get => XmlManager.m_maxLevelTemplateModel;
    }

    public static bool Init()
    {
      bool flag;
      try
      {
        XmlManager.CurrentUrl = "";
        XmlManager.m_maxLevelTemplateModel = new MaxLevelTemplateModelView();
        XmlManager.m_cardAchievementModel = new CardAchievementModelView();
        XmlManager.m_runeAdvanceTemplateModel = new RuneAdvanceTemplateModelView();
        XmlManager.m_serverPropertyModel = new ServerPropertyModelView();
        XmlManager.m_dailyLeagueModel = new DailyLeagueModelView();
        XmlManager.m_questModel = new QuestModelView();
        XmlManager.m_allQuestionsModel = new AllQuestionsModelView();
        XmlManager.m_mountSkillElementTemplateModel = new MountSkillElementTemplateModelView();
        XmlManager.m_missionEnergyModel = new MissionEnergyModelView();
        XmlManager.m_lightriddleQuestModel = new LightriddleQuestModelView();
        XmlManager.m_fairBattleRewardModel = new FairBattleRewardModelView();
        XmlManager.m_chargeSpendRewardTemplateModel = new ChargeSpendRewardTemplateModelView();
        XmlManager.m_cardGrooveUpdateModel = new CardGrooveUpdateModelView();
        XmlManager.m_buttonConfigModel = new ButtonConfigModelView();
        XmlManager.m_totemHonorTemplateModel = new TotemHonorTemplateModelView();
        XmlManager.m_shopItemModel = new ShopItemModelView();
        XmlManager.m_ballConfigModel = new BallConfigModelView();
        XmlManager.m_ballModel = new BallModelView();
        XmlManager.m_diceGameAwardModel = new DiceGameAwardModelView();
        XmlManager.m_everyDayActivePointTemplateModel = new EveryDayActivePointTemplateModelView();
        XmlManager.m_everyDayActiveProgressModel = new EveryDayActiveProgressModelView();
        XmlManager.m_everyDayActiveRewardTemplateModel = new EveryDayActiveRewardTemplateModelView();
        XmlManager.m_goodsCollectModel = new GoodsCollectModelView();
        XmlManager.m_levelModel = new LevelModelView();
        XmlManager.m_loadUserBoxModel = new LoadUserBoxModelView();
        XmlManager.m_loginAwardItemTemplateModel = new LoginAwardItemTemplateModelView();
        XmlManager.m_magicFusionDataModel = new MagicFusionDataModelView();
        XmlManager.m_magicItemTemplateModel = new MagicItemTemplateModelView();
        XmlManager.m_strengThenExpModel = new StrengThenExpModelView();
        XmlManager.m_clothPropertyTemplateModel = new ClothPropertyTemplateModelView();
        XmlManager.m_consortiaBufferTempModel = new ConsortiaBufferTempModelView();
        XmlManager.m_consortiaBossConfigModel = new ConsortiaBossConfigModelView();
        XmlManager.m_consortiaBadgeConfigModel = new ConsortiaBadgeConfigModelView();
        XmlManager.m_shopGoodsCategorysModel = new ShopGoodsCategorysModelView();
        XmlManager.m_suitTemplateModel = new SuitTemplateModelView();
        XmlManager.m_suitPartEquipModel = new SuitPartEquipModelView();
        XmlManager.m_mountSkillGetTemplateModel = new MountSkillGetTemplateModelView();
        XmlManager.m_mountSkillTemplateModel = new MountSkillTemplateModelView();
        XmlManager.m_mountTemplateModel = new MountTemplateModelView();
        XmlManager.m_rankTemplateModel = new RankTemplateModelView();
        XmlManager.m_pveModel = new PveModelView();
        XmlManager.m_mapServerModel = new MapServerModelView();
        XmlManager.m_mapModel = new MapModelView();
        XmlManager.m_newTitleModel = new NewTitleModelView();
        XmlManager.m_goldEquipTemplateModel = new GoldEquipTemplateModelView();
        XmlManager.m_fusionModel = new FusionModelView();
        XmlManager.m_guardCoreTemplateModel = new GuardCoreTemplateModelView();
        XmlManager.m_guardCoreLevelTemplateModel = new GuardCoreLevelTemplateModelView();
        XmlManager.m_setsBuildTempModel = new SetsBuildTempModelView();
        XmlManager.m_vipStoreModel = new VipStoreModelView();
        XmlManager.m_dailyAwardModel = new DailyAwardModelView();
        XmlManager.m_petMoePropertyModel = new PetMoePropertyModelView();
        XmlManager.m_petFightPropertyModel = new PetFightPropertyModelView();
        XmlManager.m_exerciseModel = new ExerciseModelView();
        XmlManager.m_petSkillModel = new PetSkillModelView();
        XmlManager.m_petSkillElementModel = new PetSkillElementModelView();
        XmlManager.m_petSkillTemplateModel = new PetSkillTemplateModelView();
        XmlManager.m_templateModel = new TemplateModelView();
        XmlManager.m_runeTemplateModel = new RuneTemplateModelView();
        XmlManager.m_fightSpiritTemplateModel = new FightSpiritTemplateModelView();
        XmlManager.m_petTemplateModel = new PetTemplateModelView();
        XmlManager.m_loveLevelModel = new LoveLevelModelView();
        XmlManager.m_homeTempPracticeModel = new HomeTempPracticeModelView();
        XmlManager.m_treeTemplateModel = new TreeTemplateModelView();
        XmlManager.m_clothGroupTemplateModel = new ClothGroupTemplateModelView();
        XmlManager.m_shopGoodsShowListModel = new ShopGoodsShowListModelView();
        XmlManager.m_petFormDataModel = new PetFormDataModelView();
        XmlManager.m_npcModel = new NpcModelView();
        XmlManager.m_mountDrawTemplateModel = new MountDrawTemplateModelView();
        XmlManager.m_strengthenGoodsModel = new StrengthenGoodsModelView();
        XmlManager.activitySystemItemsModelView_0 = new ActivitySystemItemsModelView();
      }
      catch (Exception ex)
      {
        Logger.Error(ex.ToString());
        flag = false;
        goto label_4;
      }
      flag = true;
label_4:
      return flag;
    }

    public static void Rip(string url, string source, ref string mess)
    {
      if (!Functions.IsUrlAvailable(url.Replace(source, AppSettings.Resource)))
      {
        if (Functions.IsUrlAvailable(url))
        {
          string str = url.Replace(source, AppSettings.LocalRes);
          string path = str.Substring(0, str.LastIndexOf("/") + 1).Replace("/", "\\");
          if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
          WebClient webClient = new WebClient();
          string fileName = str.Replace("/", "\\");
          webClient.DownloadFile(url, fileName);
        }
        else
          mess = StaticFunction.GetTranslation("XmlManager.Rip.Msg", (object) url);
      }
      else
        mess = StaticFunction.GetTranslation("XmlManager.Rip.Exit", (object) url);
    }

    public XmlManager()
    {
      Class3.y8CGEj4zl5aJ5();
      // ISSUE: explicit constructor call
      
    }
  }
}
