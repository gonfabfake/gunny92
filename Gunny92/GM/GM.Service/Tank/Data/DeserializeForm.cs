// Decompiled with JetBrains decompiler
// Type: Tank.Data.DeserializeForm
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace Tank.Data
{
    public class DeserializeForm
    {
        public static QuestInfo InitQuest(QuestInfo info, FormCollection collect)
        {
            info.ID = Convert.ToInt32(collect["ID"]);
            info.QuestID = Convert.ToInt32(collect["QuestID"]);
            info.Title = string.IsNullOrWhiteSpace(collect["Title"]) ? "" : collect["Title"].ToString();
            info.Detail = string.IsNullOrWhiteSpace(collect["Detail"]) ? "" : collect["Detail"].ToString();
            info.Objective = string.IsNullOrWhiteSpace(collect["Objective"]) ? "" : collect["Objective"].ToString();
            info.NeedMinLevel = Convert.ToInt32(collect["NeedMinLevel"]);
            info.NeedMaxLevel = Convert.ToInt32(collect["NeedMaxLevel"]);
            info.PreQuestID = string.IsNullOrWhiteSpace(collect["PreQuestID"]) ? "" : collect["PreQuestID"].ToString();
            info.NextQuestID = string.IsNullOrWhiteSpace(collect["NextQuestID"]) ? "" : collect["NextQuestID"].ToString();
            info.IsOther = Convert.ToInt32(collect["IsOther"]);
            QuestInfo questInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["CanRepeat"]))
                num1 = Convert.ToBoolean(collect["CanRepeat"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            questInfo1.CanRepeat = num1 != 0;
            info.RepeatInterval = Convert.ToInt32(collect["RepeatInterval"]);
            info.RepeatMax = Convert.ToInt32(collect["RepeatMax"]);
            info.RewardGP = Convert.ToInt32(collect["RewardGP"]);
            info.RewardGold = Convert.ToInt32(collect["RewardGold"]);
            info.RewardBindMoney = Convert.ToInt32(collect["RewardBindMoney"]);
            info.RewardOffer = Convert.ToInt32(collect["RewardOffer"]);
            info.RewardRiches = Convert.ToInt32(collect["RewardRiches"]);
            info.RewardBuffID = Convert.ToInt32(collect["RewardBuffID"]);
            info.RewardBuffDate = Convert.ToInt32(collect["RewardBuffDate"]);
            info.RewardMoney = Convert.ToInt32(collect["RewardMoney"]);
            info.Rands = string.IsNullOrWhiteSpace(collect["Rands"]) ? 0M : Convert.ToDecimal(collect["Rands"]);
            info.RandDouble = Convert.ToInt32(collect["RandDouble"]);
            QuestInfo questInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["TimeMode"]))
                num2 = Convert.ToBoolean(collect["TimeMode"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            questInfo2.TimeMode = num2 != 0;
            info.StartDate = string.IsNullOrWhiteSpace(collect["StartDate"]) ? DateTime.Now : Convert.ToDateTime(collect["StartDate"]);
            info.EndDate = string.IsNullOrWhiteSpace(collect["EndDate"]) ? DateTime.Now : Convert.ToDateTime(collect["EndDate"]);
            info.MapID = Convert.ToInt32(collect["MapID"]);
            QuestInfo questInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["AutoEquip"]))
                num3 = Convert.ToBoolean(collect["AutoEquip"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            questInfo3.AutoEquip = num3 != 0;
            info.OneKeyFinishNeedMoney = Convert.ToInt32(collect["OneKeyFinishNeedMoney"]);
            info.Rank = string.IsNullOrWhiteSpace(collect["Rank"]) ? "" : collect["Rank"].ToString();
            info.StarLev = Convert.ToInt32(collect["StarLev"]);
            info.NotMustCount = Convert.ToInt32(collect["NotMustCount"]);
            info.Level2NeedMoney = Convert.ToInt32(collect["Level2NeedMoney"]);
            info.Level3NeedMoney = Convert.ToInt32(collect["Level3NeedMoney"]);
            info.Level4NeedMoney = Convert.ToInt32(collect["Level4NeedMoney"]);
            info.Level5NeedMoney = Convert.ToInt32(collect["Level5NeedMoney"]);
            info.CollocationCost = Convert.ToInt32(collect["CollocationCost"]);
            info.CollocationColdTime = Convert.ToInt32(collect["CollocationColdTime"]);
            QuestInfo questInfo4 = info;
            int num4;
            if (!string.IsNullOrWhiteSpace(collect["IsAccept"]))
                num4 = Convert.ToBoolean(collect["IsAccept"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num4 = 0;
            questInfo4.IsAccept = num4 != 0;
            return info;
        }

        public static QuestConditionInfo InitQuestCondition(
          QuestConditionInfo info,
          FormCollection collect)
        {
            info.QuestID = Convert.ToInt32(collect["QuestID"]);
            info.CondictionID = Convert.ToInt32(collect["CondictionID"]);
            info.CondictionType = Convert.ToInt32(collect["CondictionType"]);
            info.CondictionTitle = string.IsNullOrWhiteSpace(collect["CondictionTitle"]) ? "" : collect["CondictionTitle"].ToString();
            info.Para1 = Convert.ToInt32(collect["Para1"]);
            info.Para2 = Convert.ToInt32(collect["Para2"]);
            QuestConditionInfo questConditionInfo = info;
            int num;
            if (!string.IsNullOrWhiteSpace(collect["isOpitional"]))
                num = Convert.ToBoolean(collect["isOpitional"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num = 0;
            questConditionInfo.isOpitional = num != 0;
            return info;
        }

        public static QuestAwardInfo InitQuestAward(
          QuestAwardInfo info,
          FormCollection collect)
        {
            info.QuestID = Convert.ToInt32(collect["QuestID"]);
            info.RewardItemID = Convert.ToInt32(collect["RewardItemID"]);
            QuestAwardInfo questAwardInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsSelect"]))
                num1 = Convert.ToBoolean(collect["IsSelect"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            questAwardInfo1.IsSelect = num1 != 0;
            info.RewardItemValid = Convert.ToInt32(collect["RewardItemValid"]);
            info.RewardItemCount1 = Convert.ToInt32(collect["RewardItemCount1"]);
            info.RewardItemCount2 = Convert.ToInt32(collect["RewardItemCount2"]);
            info.RewardItemCount3 = Convert.ToInt32(collect["RewardItemCount3"]);
            info.RewardItemCount4 = Convert.ToInt32(collect["RewardItemCount4"]);
            info.RewardItemCount5 = Convert.ToInt32(collect["RewardItemCount5"]);
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            QuestAwardInfo questAwardInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsCount"]))
                num2 = Convert.ToBoolean(collect["IsCount"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            questAwardInfo2.IsCount = num2 != 0;
            QuestAwardInfo questAwardInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["IsBind"]))
                num3 = Convert.ToBoolean(collect["IsBind"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            questAwardInfo3.IsBind = num3 != 0;
            info.MagicAttack = Convert.ToInt32(collect["MagicAttack"]);
            info.MagicDefence = Convert.ToInt32(collect["MagicDefence"]);
            return info;
        }

        public static BattleBonusInfo InitBattleBonus(
          BattleBonusInfo info,
          FormCollection collect)
        {
            info.ID = Convert.ToInt32(collect["ID"]);
            info.Rate = Convert.ToInt32(collect["Rate"]);
            info.MinValue = Convert.ToInt32(collect["MinValue"]);
            info.MaxValue = Convert.ToInt32(collect["MaxValue"]);
            info.BeginTime = string.IsNullOrWhiteSpace(collect["BeginTime"]) ? DateTime.Now : Convert.ToDateTime(collect["BeginTime"]);
            info.EndTime = string.IsNullOrWhiteSpace(collect["EndTime"]) ? DateTime.Now : Convert.ToDateTime(collect["EndTime"]);
            info.Notice = string.IsNullOrWhiteSpace(collect["Notice"]) ? "" : collect["Notice"].ToString();
            info.TemplateID = Convert.ToInt32(collect["TemplateID"]);
            info.Type = Convert.ToInt32(collect["Type"]);
            BattleBonusInfo battleBonusInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsLog"]))
                num1 = Convert.ToBoolean(collect["IsLog"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            battleBonusInfo1.IsLog = num1 != 0;
            BattleBonusInfo battleBonusInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsBinds"]))
                num2 = Convert.ToBoolean(collect["IsBinds"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            battleBonusInfo2.IsBinds = num2 != 0;
            info.ValidDate = Convert.ToInt32(collect["ValidDate"]);
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            info.Random = Convert.ToInt32(collect["Random"]);
            info.MagicAttack = Convert.ToInt32(collect["MagicAttack"]);
            info.MagicDefence = Convert.ToInt32(collect["MagicDefence"]);
            BattleBonusInfo battleBonusInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["HasValidate"]))
                num3 = Convert.ToBoolean(collect["HasValidate"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            battleBonusInfo3.HasValidate = num3 != 0;
            info.goldValidate = Convert.ToInt32(collect["goldValidate"]);
            info.Detail = string.IsNullOrWhiteSpace(collect["Detail"]) ? "" : collect["Detail"].ToString();
            BattleBonusInfo battleBonusInfo4 = info;
            int num4;
            if (!string.IsNullOrWhiteSpace(collect["DisableRandom"]))
                num4 = Convert.ToBoolean(collect["DisableRandom"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num4 = 0;
            battleBonusInfo4.DisableRandom = num4 != 0;
            BattleBonusInfo battleBonusInfo5 = info;
            int num5;
            if (!string.IsNullOrWhiteSpace(collect["IsExist"]))
                num5 = Convert.ToBoolean(collect["IsExist"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num5 = 0;
            battleBonusInfo5.IsExist = num5 != 0;
            return info;
        }

        public static ItemTemplateInfo InitItemTemplate(
          ItemTemplateInfo info,
          FormCollection collect)
        {
            info.TemplateID = Convert.ToInt32(collect["TemplateID"]);
            info.Name = string.IsNullOrWhiteSpace(collect["Name"]) ? "" : collect["Name"].ToString();
            info.CategoryID = Convert.ToInt32(collect["CategoryID"]);
            info.Description = string.IsNullOrWhiteSpace(collect["Description"]) ? "" : collect["Description"].ToString();
            info.Attack = Convert.ToInt32(collect["Attack"]);
            info.Defence = Convert.ToInt32(collect["Defence"]);
            info.Agility = Convert.ToInt32(collect["Agility"]);
            info.Luck = Convert.ToInt32(collect["Luck"]);
            info.Level = Convert.ToInt32(collect["Level"]);
            info.Quality = Convert.ToInt32(collect["Quality"]);
            info.Pic = string.IsNullOrWhiteSpace(collect["Pic"]) ? "" : collect["Pic"].ToString();
            info.MaxCount = Convert.ToInt32(collect["MaxCount"]);
            info.NeedSex = Convert.ToInt32(collect["NeedSex"]);
            info.NeedLevel = Convert.ToInt32(collect["NeedLevel"]);
            ItemTemplateInfo itemTemplateInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["CanStrengthen"]))
                num1 = Convert.ToBoolean(collect["CanStrengthen"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            itemTemplateInfo1.CanStrengthen = num1 != 0;
            ItemTemplateInfo itemTemplateInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["CanCompose"]))
                num2 = Convert.ToBoolean(collect["CanCompose"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            itemTemplateInfo2.CanCompose = num2 != 0;
            ItemTemplateInfo itemTemplateInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["CanDrop"]))
                num3 = Convert.ToBoolean(collect["CanDrop"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            itemTemplateInfo3.CanDrop = num3 != 0;
            ItemTemplateInfo itemTemplateInfo4 = info;
            int num4;
            if (!string.IsNullOrWhiteSpace(collect["CanEquip"]))
                num4 = Convert.ToBoolean(collect["CanEquip"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num4 = 0;
            itemTemplateInfo4.CanEquip = num4 != 0;
            ItemTemplateInfo itemTemplateInfo5 = info;
            int num5;
            if (!string.IsNullOrWhiteSpace(collect["CanUse"]))
                num5 = Convert.ToBoolean(collect["CanUse"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num5 = 0;
            itemTemplateInfo5.CanUse = num5 != 0;
            ItemTemplateInfo itemTemplateInfo6 = info;
            int num6;
            if (!string.IsNullOrWhiteSpace(collect["CanDelete"]))
                num6 = Convert.ToBoolean(collect["CanDelete"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num6 = 0;
            itemTemplateInfo6.CanDelete = num6 != 0;
            info.Script = string.IsNullOrWhiteSpace(collect["Script"]) ? "" : collect["Script"].ToString();
            info.Data = string.IsNullOrWhiteSpace(collect["Data"]) ? "" : collect["Data"].ToString();
            info.Colors = string.IsNullOrWhiteSpace(collect["Colors"]) ? "" : collect["Colors"].ToString();
            info.Property1 = Convert.ToInt32(collect["Property1"]);
            info.Property2 = Convert.ToInt32(collect["Property2"]);
            info.Property3 = Convert.ToInt32(collect["Property3"]);
            info.Property4 = Convert.ToInt32(collect["Property4"]);
            info.Property5 = Convert.ToInt32(collect["Property5"]);
            info.Property6 = Convert.ToInt32(collect["Property6"]);
            info.Property7 = Convert.ToInt32(collect["Property7"]);
            info.Property8 = Convert.ToInt32(collect["Property8"]);
            info.AddTime = string.IsNullOrWhiteSpace(collect["AddTime"]) ? DateTime.Now.ToString((IFormatProvider)CultureInfo.InvariantCulture) : collect["AddTime"].ToString();
            info.BindType = Convert.ToInt32(collect["BindType"]);
            info.FusionType = Convert.ToInt32(collect["FusionType"]);
            info.FusionRate = Convert.ToInt32(collect["FusionRate"]);
            info.FusionNeedRate = Convert.ToInt32(collect["FusionNeedRate"]);
            info.Hole = string.IsNullOrWhiteSpace(collect["Hole"]) ? "" : collect["Hole"].ToString();
            info.RefineryLevel = Convert.ToInt32(collect["RefineryLevel"]);
            info.ReclaimValue = Convert.ToInt32(collect["ReclaimValue"]);
            info.ReclaimType = Convert.ToInt32(collect["ReclaimType"]);
            info.CanRecycle = Convert.ToInt32(collect["CanRecycle"]);
            info.FloorPrice = Convert.ToInt32(collect["FloorPrice"]);
            info.SuitId = Convert.ToInt32(collect["SuitId"]);
            info.CanTransfer = Convert.ToInt32(collect["CanTransfer"]);
            return info;
        }

        public static ItemBoxInfo InitItemBox(ItemBoxInfo info, FormCollection collect)
        {
            info.ID = Convert.ToInt32(collect["BID"]);
            info.TemplateId = Convert.ToInt32(collect["TemplateId"]);
            ItemBoxInfo itemBoxInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsSelect"]))
                num1 = Convert.ToBoolean(collect["IsSelect"].Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            itemBoxInfo1.IsSelect = num1 != 0;
            ItemBoxInfo itemBoxInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsBind"]))
                num2 = Convert.ToBoolean(collect["IsBind"].Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            itemBoxInfo2.IsBind = num2 != 0;
            info.ItemValid = Convert.ToInt32(collect["ItemValid"]);
            info.ItemCount = Convert.ToInt32(collect["ItemCount"]);
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            info.Random = Convert.ToInt32(collect["Random"]);
            info.IsTips = Convert.ToInt32(collect["IsTips"]);
            ItemBoxInfo itemBoxInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["IsLogs"]))
                num3 = Convert.ToBoolean(collect["IsLogs"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            itemBoxInfo3.IsLogs = num3 != 0;
            return info;
        }

        public static FightSpiritTemplateInfo InitFightSpiritTemplate(
          FightSpiritTemplateInfo info,
          FormCollection collect)
        {
            info.FightSpiritID = Convert.ToInt32(collect["FightSpiritID"]);
            info.FightSpiritIcon = string.IsNullOrWhiteSpace(collect["FightSpiritIcon"]) ? "" : collect["FightSpiritIcon"].ToString();
            info.Level = Convert.ToInt32(collect["Level"]);
            info.Exp = Convert.ToInt32(collect["Exp"]);
            info.Attack = Convert.ToInt32(collect["Attack"]);
            info.Defence = Convert.ToInt32(collect["Defence"]);
            info.Agility = Convert.ToInt32(collect["Agility"]);
            info.Lucky = Convert.ToInt32(collect["Lucky"]);
            info.Blood = Convert.ToInt32(collect["Blood"]);
            return info;
        }

        public static ServerInfo InitServer(ServerInfo info, FormCollection collect)
        {
            info.Name = string.IsNullOrWhiteSpace(collect["Name"]) ? "" : collect["Name"].ToString();
            info.IP = string.IsNullOrWhiteSpace(collect["IP"]) ? "" : collect["IP"].ToString();
            info.Port = Convert.ToInt32(collect["Port"]);
            info.State = Convert.ToInt32(collect["State"]);
            info.Online = Convert.ToInt32(collect["Online"]);
            info.Total = Convert.ToInt32(collect["Total"]);
            info.Room = Convert.ToInt32(collect["Room"]);
            info.Remark = string.IsNullOrWhiteSpace(collect["Remark"]) ? "" : collect["Remark"].ToString();
            info.RSA = string.IsNullOrWhiteSpace(collect["RSA"]) ? "" : collect["RSA"].ToString();
            info.MustLevel = Convert.ToInt32(collect["MustLevel"]);
            info.LowestLevel = Convert.ToInt32(collect["LowestLevel"]);
            ServerInfo serverInfo = info;
            int num;
            if (!string.IsNullOrWhiteSpace(collect["NewerServer"]))
                num = Convert.ToBoolean(collect["NewerServer"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num = 0;
            serverInfo.NewerServer = num != 0;
            info.ZoneId = Convert.ToInt32(collect["ZoneId"]);
            return info;
        }

        public static AreaConfigInfo InitAreaConfig(
          AreaConfigInfo info,
          FormCollection collect)
        {
            info.AreaServer = string.IsNullOrWhiteSpace(collect["AreaServer"]) ? "" : collect["AreaServer"].ToString();
            info.AreaName = string.IsNullOrWhiteSpace(collect["AreaName"]) ? "" : collect["AreaName"].ToString();
            info.DataSource = string.IsNullOrWhiteSpace(collect["DataSource"]) ? "" : collect["DataSource"].ToString();
            info.Catalog = string.IsNullOrWhiteSpace(collect["Catalog"]) ? "" : collect["Catalog"].ToString();
            info.UserID = string.IsNullOrWhiteSpace(collect["UserID"]) ? "" : collect["UserID"].ToString();
            info.Password = CHANGE_ME"Password"]) ? "" : collect["Password"].ToString();
            info.RequestUrl = string.IsNullOrWhiteSpace(collect["RequestUrl"]) ? "" : collect["RequestUrl"].ToString();
            AreaConfigInfo areaConfigInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["CrossChatAllow"]))
                num1 = Convert.ToBoolean(collect["CrossChatAllow"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            areaConfigInfo1.CrossChatAllow = num1 != 0;
            AreaConfigInfo areaConfigInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["CrossPrivateChat"]))
                num2 = Convert.ToBoolean(collect["CrossPrivateChat"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            areaConfigInfo2.CrossPrivateChat = num2 != 0;
            return info;
        }

        public static ActiveInfo InitActive(ActiveInfo info, FormCollection collect)
        {
            info.Title = string.IsNullOrWhiteSpace(collect["Title"]) ? "" : collect["Title"].ToString();
            info.Description = string.IsNullOrWhiteSpace(collect["Description"]) ? "" : collect["Description"].ToString();
            info.Content = string.IsNullOrWhiteSpace(collect["Content"]) ? "" : collect["Content"].ToString();
            info.AwardContent = string.IsNullOrWhiteSpace(collect["AwardContent"]) ? "" : collect["AwardContent"].ToString();
            info.HasKey = Convert.ToInt32(collect["HasKey"]);
            info.StartDate = string.IsNullOrWhiteSpace(collect["StartDate"]) ? DateTime.Now : Convert.ToDateTime(collect["StartDate"]);
            info.EndDate = string.IsNullOrWhiteSpace(collect["EndDate"]) ? DateTime.Now : Convert.ToDateTime(collect["EndDate"]);
            info.IsOnly = Convert.ToInt32(collect["IsOnly"]);
            info.Type = Convert.ToInt32(collect["Type"]);
            info.ActionTimeContent = string.IsNullOrWhiteSpace(collect["ActionTimeContent"]) ? "" : collect["ActionTimeContent"].ToString();
            ActiveInfo activeInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsAdvance"]))
                num1 = Convert.ToBoolean(collect["IsAdvance"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            activeInfo1.IsAdvance = num1 != 0;
            info.GoodsExchangeTypes = string.IsNullOrWhiteSpace(collect["GoodsExchangeTypes"]) ? "" : collect["GoodsExchangeTypes"].ToString();
            info.GoodsExchangeNum = string.IsNullOrWhiteSpace(collect["GoodsExchangeNum"]) ? "" : collect["GoodsExchangeNum"].ToString();
            info.limitType = string.IsNullOrWhiteSpace(collect["limitType"]) ? "" : collect["limitType"].ToString();
            info.limitValue = string.IsNullOrWhiteSpace(collect["limitValue"]) ? "" : collect["limitValue"].ToString();
            ActiveInfo activeInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsShow"]))
                num2 = Convert.ToBoolean(collect["IsShow"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            activeInfo2.IsShow = num2 != 0;
            info.ActiveType = Convert.ToInt32(collect["ActiveType"]);
            info.IconID = Convert.ToInt32(collect["IconID"]);
            return info;
        }

        public static ActiveAwardInfo InitActiveAward(
          ActiveAwardInfo info,
          FormCollection collect)
        {
            info.ItemID = Convert.ToInt32(collect["ItemID"]);
            info.Count = Convert.ToInt32(collect["Count"]);
            info.ValidDate = Convert.ToInt32(collect["ValidDate"]);
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.Gold = Convert.ToInt32(collect["Gold"]);
            info.Money = Convert.ToInt32(collect["Money"]);
            info.Sex = Convert.ToInt32(collect["Sex"]);
            info.Mark = Convert.ToInt32(collect["Mark"]);
            return info;
        }

        public static ActiveConvertItemInfo InitActiveConvertItem(
          ActiveConvertItemInfo info,
          FormCollection collect)
        {
            info.TemplateID = Convert.ToInt32(collect["TemplateID"]);
            info.ItemType = Convert.ToInt32(collect["ItemType"]);
            info.ItemCount = Convert.ToInt32(collect["ItemCount"]);
            info.LimitValue = Convert.ToInt32(collect["LimitValue"]);
            ActiveConvertItemInfo activeConvertItemInfo = info;
            int num;
            if (!string.IsNullOrWhiteSpace(collect["IsBind"]))
                num = Convert.ToBoolean(collect["IsBind"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num = 0;
            activeConvertItemInfo.IsBind = num != 0;
            info.ValidDate = Convert.ToInt32(collect["ValidDate"]);
            return info;
        }

        public static ActiveNumberInfo InitActiveNumber(
          ActiveNumberInfo info,
          FormCollection collect)
        {
            info.AwardID = string.IsNullOrWhiteSpace(collect["AwardID"]) ? "" : collect["AwardID"].ToString();
            info.ActiveID = Convert.ToInt32(collect["ActiveID"]);
            ActiveNumberInfo activeNumberInfo = info;
            int num;
            if (!string.IsNullOrWhiteSpace(collect["PullDown"]))
                num = Convert.ToBoolean(collect["PullDown"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num = 0;
            activeNumberInfo.PullDown = num != 0;
            info.GetDate = string.IsNullOrWhiteSpace(collect["GetDate"]) ? DateTime.Now : Convert.ToDateTime(collect["GetDate"]);
            info.UserID = Convert.ToInt32(collect["UserID"]);
            info.Mark = Convert.ToInt32(collect["Mark"]);
            return info;
        }

        public static ShopGoodsShowListInfo InitShopGoodsShowList(
          ShopGoodsShowListInfo info,
          FormCollection collect)
        {
            info.Type = Convert.ToInt32(collect["Type"]);
            info.ShopId = Convert.ToInt32(collect["ShopId"]);
            return info;
        }

        public static ShopItemInfo InitShopItem(ShopItemInfo info, FormCollection collect)
        {
            info.ShopID = Convert.ToInt32(collect["ShopID"]);
            info.GroupID = Convert.ToInt32(collect["GroupID"]);
            info.BuyType = Convert.ToInt32(collect["BuyType"]);
            ShopItemInfo shopItemInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsContinue"]))
                num1 = Convert.ToBoolean(collect["IsContinue"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            shopItemInfo1.IsContinue = num1 != 0;
            info.IsBind = Convert.ToInt32(collect["IsBind"]);
            info.Label = Convert.ToInt32(collect["Label"]);
            info.Beat = (Decimal)Convert.ToInt32(collect["Beat"]);
            info.AUnit = Convert.ToInt32(collect["AUnit"]);
            info.APrice1 = Convert.ToInt32(collect["APrice1"]);
            info.AValue1 = Convert.ToInt32(collect["AValue1"]);
            info.APrice2 = Convert.ToInt32(collect["APrice2"]);
            info.AValue2 = Convert.ToInt32(collect["AValue2"]);
            info.APrice3 = Convert.ToInt32(collect["APrice3"]);
            info.AValue3 = Convert.ToInt32(collect["AValue3"]);
            info.BUnit = Convert.ToInt32(collect["BUnit"]);
            info.BPrice1 = Convert.ToInt32(collect["BPrice1"]);
            info.BValue1 = Convert.ToInt32(collect["BValue1"]);
            info.BPrice2 = Convert.ToInt32(collect["BPrice2"]);
            info.BValue2 = Convert.ToInt32(collect["BValue2"]);
            info.BPrice3 = Convert.ToInt32(collect["BPrice3"]);
            info.BValue3 = Convert.ToInt32(collect["BValue3"]);
            info.CUnit = Convert.ToInt32(collect["CUnit"]);
            info.CPrice1 = Convert.ToInt32(collect["CPrice1"]);
            info.CValue1 = Convert.ToInt32(collect["CValue1"]);
            info.CPrice2 = Convert.ToInt32(collect["CPrice2"]);
            info.CValue2 = Convert.ToInt32(collect["CValue2"]);
            info.CPrice3 = Convert.ToInt32(collect["CPrice3"]);
            info.CValue3 = Convert.ToInt32(collect["CValue3"]);
            ShopItemInfo shopItemInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsCheap"]))
                num2 = Convert.ToBoolean(collect["IsCheap"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            shopItemInfo2.IsCheap = num2 != 0;
            info.LimitCount = Convert.ToInt32(collect["LimitCount"]);
            info.StartDate = string.IsNullOrWhiteSpace(collect["StartDate"]) ? DateTime.Now : Convert.ToDateTime(collect["StartDate"]);
            info.EndDate = string.IsNullOrWhiteSpace(collect["EndDate"]) ? DateTime.Now : Convert.ToDateTime(collect["EndDate"]);
            info.LimitGrade = Convert.ToInt32(collect["LimitGrade"]);
            ShopItemInfo shopItemInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["CanBuy"]))
                num3 = Convert.ToBoolean(collect["CanBuy"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            shopItemInfo3.CanBuy = num3 != 0;
            info.LimitPersonalCount = 0;
            return info;
        }

        public static DropCondiction InitDropCondiction(
          DropCondiction info,
          FormCollection collect)
        {
            info.CondictionType = Convert.ToInt32(collect["CondictionType"]);
            info.Para1 = string.IsNullOrWhiteSpace(collect["Para1"]) ? "" : collect["Para1"].ToString();
            info.Para2 = string.IsNullOrWhiteSpace(collect["Para2"]) ? "" : collect["Para2"].ToString();
            info.Name = string.IsNullOrWhiteSpace(collect["Name"]) ? "" : collect["Name"].ToString();
            info.Detail = string.IsNullOrWhiteSpace(collect["Detail"]) ? "" : collect["Detail"].ToString();
            return info;
        }

        public static DropItem InitDropItem(DropItem info, FormCollection collect)
        {
            info.DropId = Convert.ToInt32(collect["DropId"]);
            info.ItemId = Convert.ToInt32(collect["ItemId"]);
            info.ValueDate = Convert.ToInt32(collect["ValueDate"]);
            DropItem dropItem1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsBind"]))
                num1 = Convert.ToBoolean(collect["IsBind"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            dropItem1.IsBind = num1 != 0;
            info.Random = Convert.ToInt32(collect["Random"]);
            info.BeginData = Convert.ToInt32(collect["BeginData"]);
            info.EndData = Convert.ToInt32(collect["EndData"]);
            DropItem dropItem2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsTips"]))
                num2 = Convert.ToBoolean(collect["IsTips"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            dropItem2.IsTips = num2 != 0;
            DropItem dropItem3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["IsLogs"]))
                num3 = Convert.ToBoolean(collect["IsLogs"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            dropItem3.IsLogs = num3 != 0;
            info.AutoAdd = string.IsNullOrWhiteSpace(collect["AutoAdd"]) ? "" : collect["AutoAdd"].ToString();
            return info;
        }

        public static UsersExtraInfo InitUsersExtra(
          UsersExtraInfo info,
          FormCollection collect)
        {
            info.starlevel = Convert.ToInt32(collect["starlevel"]);
            info.nowPosition = Convert.ToInt32(collect["nowPosition"]);
            info.FreeCount = Convert.ToInt32(collect["FreeCount"]);
            info.SearchGoodItems = string.IsNullOrWhiteSpace(collect["SearchGoodItems"]) ? "" : collect["SearchGoodItems"].ToString();
            info.FreeAddAutionCount = Convert.ToInt32(collect["FreeAddAutionCount"]);
            info.FreeSendMailCount = Convert.ToInt32(collect["FreeSendMailCount"]);
            info.KingBlessInfo = string.IsNullOrWhiteSpace(collect["KingBlessInfo"]) ? "" : collect["KingBlessInfo"].ToString();
            info.MissionEnergy = Convert.ToInt32(collect["MissionEnergy"]);
            info.buyEnergyCount = Convert.ToInt32(collect["buyEnergyCount"]);
            info.KingBlessEnddate = string.IsNullOrWhiteSpace(collect["KingBlessEnddate"]) ? DateTime.Now : Convert.ToDateTime(collect["KingBlessEnddate"]);
            info.KingBlessIndex = Convert.ToInt32(collect["KingBlessIndex"]);
            info.DressModelArr = string.IsNullOrWhiteSpace(collect["DressModelArr"]) ? "" : collect["DressModelArr"].ToString();
            info.CurentDressModel = Convert.ToInt32(collect["CurentDressModel"]);
            info.ScoreMagicstone = Convert.ToInt32(collect["ScoreMagicstone"]);
            info.DeedInfo = string.IsNullOrWhiteSpace(collect["DeedInfo"]) ? "" : collect["DeedInfo"].ToString();
            info.DeedEnddate = string.IsNullOrWhiteSpace(collect["DeedEnddate"]) ? DateTime.Now : Convert.ToDateTime(collect["DeedEnddate"]);
            info.DeedIndex = Convert.ToInt32(collect["DeedIndex"]);
            info.Score = Convert.ToInt32(collect["Score"]);
            info.SummerScore = Convert.ToInt32(collect["SummerScore"]);
            info.CatchInsectGetPrize = string.IsNullOrWhiteSpace(collect["CatchInsectGetPrize"]) ? "" : collect["CatchInsectGetPrize"].ToString();
            info.PrizeStatus = Convert.ToInt32(collect["PrizeStatus"]);
            UsersExtraInfo usersExtraInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["CakeStatus"]))
                num1 = Convert.ToBoolean(collect["CakeStatus"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            usersExtraInfo1.CakeStatus = num1 != 0;
            info.NormalFightNum = Convert.ToInt32(collect["NormalFightNum"]);
            info.HardFightNum = Convert.ToInt32(collect["HardFightNum"]);
            UsersExtraInfo usersExtraInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsDoubleScore"]))
                num2 = Convert.ToBoolean(collect["IsDoubleScore"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            usersExtraInfo2.IsDoubleScore = num2 != 0;
            info.MagpieBridgeItems = string.IsNullOrWhiteSpace(collect["MagpieBridgeItems"]) ? "" : collect["MagpieBridgeItems"].ToString();
            info.NowPositionMB = Convert.ToInt32(collect["NowPositionMB"]);
            info.LastNum = Convert.ToInt32(collect["LastNum"]);
            info.MagpieNum = Convert.ToInt32(collect["MagpieNum"]);
            info.FreePresentGoodsCount = Convert.ToInt32(collect["FreePresentGoodsCount"]);
            return info;
        }

        public static SqlDataProvider.Data.ItemInfo InitItem(
          SqlDataProvider.Data.ItemInfo info,
          FormCollection collect)
        {
            info.BagType = Convert.ToInt32(collect["BagType"]);
            info.TemplateID = Convert.ToInt32(collect["TemplateID"]);
            info.Place = Convert.ToInt32(collect["Place"]);
            info.Count = Convert.ToInt32(collect["Count"]);
            if ((info.Template == null || info.Count <= info.Template.MaxCount ? 0 : (info.TemplateID > 0 ? 1 : 0)) != 0)
                info.Count = info.Template.MaxCount;
            SqlDataProvider.Data.ItemInfo itemInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsJudge"]))
                num1 = Convert.ToBoolean(collect["IsJudge"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            itemInfo1.IsJudge = num1 != 0;
            info.Color = string.IsNullOrWhiteSpace(collect["Color"]) ? "" : collect["Color"].ToString();
            SqlDataProvider.Data.ItemInfo itemInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsExist"]))
                num2 = Convert.ToBoolean(collect["IsExist"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            itemInfo2.IsExist = num2 != 0;
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.Skin = string.IsNullOrWhiteSpace(collect["Skin"]) ? "" : collect["Skin"].ToString();
            SqlDataProvider.Data.ItemInfo itemInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["IsBinds"]))
                num3 = Convert.ToBoolean(collect["IsBinds"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            itemInfo3.IsBinds = num3 != 0;
            SqlDataProvider.Data.ItemInfo itemInfo4 = info;
            int num4;
            if (!string.IsNullOrWhiteSpace(collect["IsUsed"]))
                num4 = Convert.ToBoolean(collect["IsUsed"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num4 = 0;
            itemInfo4.IsUsed = num4 != 0;
            info.BeginDate = string.IsNullOrWhiteSpace(collect["BeginDate"]) ? DateTime.Now : Convert.ToDateTime(collect["BeginDate"]);
            info.ValidDate = Convert.ToInt32(collect["ValidDate"]);
            info.RemoveDate = string.IsNullOrWhiteSpace(collect["RemoveDate"]) ? DateTime.Now : Convert.ToDateTime(collect["RemoveDate"]);
            info.RemoveType = Convert.ToInt32(collect["RemoveType"]);
            info.Hole1 = Convert.ToInt32(collect["Hole1"]);
            info.Hole2 = Convert.ToInt32(collect["Hole2"]);
            info.Hole3 = Convert.ToInt32(collect["Hole3"]);
            info.Hole4 = Convert.ToInt32(collect["Hole4"]);
            info.Hole5 = Convert.ToInt32(collect["Hole5"]);
            info.Hole6 = Convert.ToInt32(collect["Hole6"]);
            info.StrengthenTimes = Convert.ToInt32(collect["StrengthenTimes"]);
            info.Hole5Level = Convert.ToInt32(collect["Hole5Level"]);
            info.Hole5Exp = Convert.ToInt32(collect["Hole5Exp"]);
            info.Hole6Level = Convert.ToInt32(collect["Hole6Level"]);
            info.Hole6Exp = Convert.ToInt32(collect["Hole6Exp"]);
            info.goldBeginTime = string.IsNullOrWhiteSpace(collect["goldBeginTime"]) ? DateTime.Now : Convert.ToDateTime(collect["goldBeginTime"]);
            info.goldValidDate = Convert.ToInt32(collect["goldValidDate"]);
            info.StrengthenExp = Convert.ToInt32(collect["StrengthenExp"]);
            info.beadExp = Convert.ToInt32(collect["beadExp"]);
            info.beadLevel = Convert.ToInt32(collect["beadLevel"]);
            SqlDataProvider.Data.ItemInfo itemInfo5 = info;
            int num5;
            if (!string.IsNullOrWhiteSpace(collect["beadIsLock"]))
                num5 = Convert.ToBoolean(collect["beadIsLock"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num5 = 0;
            itemInfo5.beadIsLock = num5 != 0;
            SqlDataProvider.Data.ItemInfo itemInfo6 = info;
            int num6;
            if (!string.IsNullOrWhiteSpace(collect["isShowBind"]))
                num6 = Convert.ToBoolean(collect["isShowBind"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num6 = 0;
            itemInfo6.isShowBind = num6 != 0;
            info.latentEnergyCurStr = string.IsNullOrWhiteSpace(collect["latentEnergyCurStr"]) ? "" : collect["latentEnergyCurStr"].ToString();
            info.latentEnergyNewStr = string.IsNullOrWhiteSpace(collect["latentEnergyNewStr"]) ? "" : collect["latentEnergyNewStr"].ToString();
            info.latentEnergyEndTime = string.IsNullOrWhiteSpace(collect["latentEnergyEndTime"]) ? DateTime.Now : Convert.ToDateTime(collect["latentEnergyEndTime"]);
            info.Damage = Convert.ToInt32(collect["Damage"]);
            info.Guard = Convert.ToInt32(collect["Guard"]);
            info.Blood = Convert.ToInt32(collect["Blood"]);
            info.Bless = Convert.ToInt32(collect["Bless"]);
            info.AdvanceDate = string.IsNullOrWhiteSpace(collect["AdvanceDate"]) ? DateTime.Now : Convert.ToDateTime(collect["AdvanceDate"]);
            SqlDataProvider.Data.ItemInfo itemInfo7 = info;
            int num7;
            if (!string.IsNullOrWhiteSpace(collect["AvatarActivity"]))
                num7 = Convert.ToBoolean(collect["AvatarActivity"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num7 = 0;
            itemInfo7.AvatarActivity = num7 != 0;
            SqlDataProvider.Data.ItemInfo itemInfo8 = info;
            int num8;
            if (!string.IsNullOrWhiteSpace(collect["goodsLock"]))
                num8 = Convert.ToBoolean(collect["goodsLock"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num8 = 0;
            itemInfo8.goodsLock = num8 != 0;
            info.MagicAttack = Convert.ToInt32(collect["MagicAttack"]);
            info.MagicDefence = Convert.ToInt32(collect["MagicDefence"]);
            info.MagicExp = Convert.ToInt32(collect["MagicExp"]);
            info.MagicLevel = Convert.ToInt32(collect["MagicLevel"]);
            info.curExp = Convert.ToInt32(collect["curExp"]);
            SqlDataProvider.Data.ItemInfo itemInfo9 = info;
            int num9;
            if (!string.IsNullOrWhiteSpace(collect["cellLocked"]))
                num9 = Convert.ToBoolean(collect["cellLocked"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num9 = 0;
            itemInfo9.cellLocked = num9 != 0;
            return info;
        }

        public static ActiveSystemInfo InitActiveSystem(
          ActiveSystemInfo info,
          FormCollection collect)
        {
            info.useableScore = Convert.ToInt32(collect["useableScore"]);
            info.totalScore = Convert.ToInt32(collect["totalScore"]);
            info.AvailTime = Convert.ToInt32(collect["AvailTime"]);
            info.NickName = string.IsNullOrWhiteSpace(collect["NickName"]) ? "" : collect["NickName"].ToString();
            info.dayScore = Convert.ToInt32(collect["dayScore"]);
            ActiveSystemInfo activeSystemInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["CanGetGift"]))
                num1 = Convert.ToBoolean(collect["CanGetGift"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            activeSystemInfo1.CanGetGift = num1 != 0;
            info.canOpenCounts = Convert.ToInt32(collect["canOpenCounts"]);
            info.canEagleEyeCounts = Convert.ToInt32(collect["canEagleEyeCounts"]);
            info.lastFlushTime = string.IsNullOrWhiteSpace(collect["lastFlushTime"]) ? DateTime.Now : Convert.ToDateTime(collect["lastFlushTime"]);
            ActiveSystemInfo activeSystemInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["isShowAll"]))
                num2 = Convert.ToBoolean(collect["isShowAll"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            activeSystemInfo2.isShowAll = num2 != 0;
            info.ActiveMoney = Convert.ToInt32(collect["AvtiveMoney"]);
            info.activityTanabataNum = Convert.ToInt32(collect["activityTanabataNum"]);
            info.ChallengeNum = Convert.ToInt32(collect["ChallengeNum"]);
            info.BuyBuffNum = Convert.ToInt32(collect["BuyBuffNum"]);
            info.lastEnterYearMonter = string.IsNullOrWhiteSpace(collect["lastEnterYearMonter"]) ? DateTime.Now : Convert.ToDateTime(collect["lastEnterYearMonter"]);
            info.DamageNum = Convert.ToInt32(collect["DamageNum"]);
            info.BoxState = string.IsNullOrWhiteSpace(collect["BoxState"]) ? "" : collect["BoxState"].ToString();
            info.LuckystarCoins = Convert.ToInt32(collect["LuckystarCoins"]);
            info.CryptBoss = string.IsNullOrWhiteSpace(collect["CryptBoss"]) ? "" : collect["CryptBoss"].ToString();
            info.DDPlayPoint = Convert.ToInt32(collect["DDPlayPoint"]);
            info.updateFreeCounts = Convert.ToInt32(collect["updateFreeCounts"]);
            info.updateWorshipedCounts = Convert.ToInt32(collect["updateWorshipedCounts"]);
            info.update200State = Convert.ToInt32(collect["update200State"]);
            info.lastEnterWorshiped = string.IsNullOrWhiteSpace(collect["lastEnterWorshiped"]) ? DateTime.Now : Convert.ToDateTime(collect["lastEnterWorshiped"]);
            info.luckCount = Convert.ToInt32(collect["luckCount"]);
            info.remainTimes = Convert.ToInt32(collect["remainTimes"]);
            info.LastRefresh = string.IsNullOrWhiteSpace(collect["LastRefresh"]) ? DateTime.Now : Convert.ToDateTime(collect["LastRefresh"]);
            info.CurRefreshedTimes = Convert.ToInt32(collect["CurRefreshedTimes"]);
            info.EntertamentPoint = Convert.ToInt32(collect["EntertamentPoint"]);
            info.ChickActiveData = string.IsNullOrWhiteSpace(collect["ChickActiveData"]) ? "" : collect["ChickActiveData"].ToString();
            return info;
        }

        public static TexpInfo InitTexp(TexpInfo info, FormCollection collect)
        {
            info.spdTexpExp = Convert.ToInt32(collect["spdTexpExp"]);
            info.attTexpExp = Convert.ToInt32(collect["attTexpExp"]);
            info.defTexpExp = Convert.ToInt32(collect["defTexpExp"]);
            info.hpTexpExp = Convert.ToInt32(collect["hpTexpExp"]);
            info.lukTexpExp = Convert.ToInt32(collect["lukTexpExp"]);
            info.texpTaskCount = Convert.ToInt32(collect["texpTaskCount"]);
            info.texpCount = Convert.ToInt32(collect["texpCount"]);
            info.texpTaskDate = Convert.ToDateTime(collect["texpTaskDate"]);
            info.magicAtkTexpExp = Convert.ToInt32(collect["magicAtkTexpExp"]);
            info.magicDefTexpExp = Convert.ToInt32(collect["magicDefTexpExp"]);
            info.magicTexpCount = Convert.ToInt32(collect["magicTexpCount"]);
            return info;
        }

        public static TopInfo InitTop(TopInfo info, FormCollection collect)
        {
            info.ZoneID = Convert.ToInt32(collect["ZoneID"]);
            info.Type = Convert.ToInt32(collect["Type"]);
            info.Name = collect["Name"] == null ? "" : collect["Name"].ToString();
            info.Detail = collect["Detail"] == null ? "" : collect["Detail"].ToString();
            info.Condition1 = collect["Condition1"] == null ? "" : collect["Condition1"].ToString();
            info.Condition2 = collect["Condition2"] == null ? "" : collect["Condition2"].ToString();
            info.GetTable = collect["GetTable"] == null ? "" : collect["GetTable"].ToString();
            return info;
        }

        public static TopAwardInfo InitTopAward(TopAwardInfo info, FormCollection collect)
        {
            info.Rank = Convert.ToInt32(collect["Rank"]);
            info.Count = Convert.ToInt32(collect["Count"]);
            info.ValidDate = Convert.ToInt32(collect["ValidDate"]);
            TopAwardInfo topAwardInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IsBinds"]))
                num1 = Convert.ToBoolean(collect["IsBinds"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            topAwardInfo1.IsBinds = num1 != 0;
            info.StrengthenLevel = Convert.ToInt32(collect["StrengthenLevel"]);
            info.AttackCompose = Convert.ToInt32(collect["AttackCompose"]);
            info.DefendCompose = Convert.ToInt32(collect["DefendCompose"]);
            info.AgilityCompose = Convert.ToInt32(collect["AgilityCompose"]);
            info.LuckCompose = Convert.ToInt32(collect["LuckCompose"]);
            info.MagicAttack = Convert.ToInt32(collect["MagicAttack"]);
            info.MagicDefend = Convert.ToInt32(collect["MagicDefend"]);
            TopAwardInfo topAwardInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsGold"]))
                num2 = Convert.ToBoolean(collect["IsGold"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            topAwardInfo2.IsGold = num2 != 0;
            info.GoldValidate = Convert.ToInt32(collect["GoldValidate"]);
            return info;
        }

        public static TableInfo InitTableGames(TableInfo info, FormCollection collect)
        {
            info.Type = Convert.ToInt32(collect["Type"]);
            info.Name = collect["Name"] == null ? "" : collect["Name"].ToString();
            info.Class = collect["Class"] == null ? "" : collect["Class"].ToString();
            info.Keys = collect["Keys"] == null ? "" : collect["Keys"].ToString();
            info.XmlName = collect["XmlName"] == null ? "" : collect["XmlName"].ToString();
            return info;
        }

        public static TableDesignInfo InitTableDesign(
          TableDesignInfo info,
          FormCollection collect)
        {
            info.TableID = Convert.ToInt32(collect["TableID"]);
            info.Type = collect["Type"] == null ? "" : collect["Type"].ToString();
            info.Name = collect["Name"] == null ? "" : collect["Name"].ToString();
            TableDesignInfo tableDesignInfo1 = info;
            int num1;
            if (!string.IsNullOrWhiteSpace(collect["IdEntity"]))
                num1 = Convert.ToBoolean(collect["IdEntity"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num1 = 0;
            tableDesignInfo1.IdEntity = num1 != 0;
            TableDesignInfo tableDesignInfo2 = info;
            int num2;
            if (!string.IsNullOrWhiteSpace(collect["IsPrimary"]))
                num2 = Convert.ToBoolean(collect["IsPrimary"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num2 = 0;
            tableDesignInfo2.IsPrimary = num2 != 0;
            TableDesignInfo tableDesignInfo3 = info;
            int num3;
            if (!string.IsNullOrWhiteSpace(collect["IsNotNull"]))
                num3 = Convert.ToBoolean(collect["IsNotNull"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num3 = 0;
            tableDesignInfo3.IsNotNull = num3 != 0;
            TableDesignInfo tableDesignInfo4 = info;
            int num4;
            if (!string.IsNullOrWhiteSpace(collect["IsShowHide"]))
                num4 = Convert.ToBoolean(collect["IsShowHide"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num4 = 0;
            tableDesignInfo4.IsShowHide = num4 != 0;
            info.TableGetMax = collect["TableGetMax"] == null ? "" : collect["TableGetMax"].ToString();
            info.ColGetMax = collect["ColGetMax"] == null ? "" : collect["ColGetMax"].ToString();
            info.Conditon = collect["Conditon"] == null ? "" : collect["Conditon"].ToString();
            TableDesignInfo tableDesignInfo5 = info;
            int num5;
            if (!string.IsNullOrWhiteSpace(collect["IntParse"]))
                num5 = Convert.ToBoolean(collect["IntParse"].ToString().Split(',')[0]) ? 1 : 0;
            else
                num5 = 0;
            tableDesignInfo5.IntParse = num5 != 0;
            return info;
        }

        public DeserializeForm()
        {
            Class3.y8CGEj4zl5aJ5();
            // ISSUE: explicit constructor call

        }
    }
}
