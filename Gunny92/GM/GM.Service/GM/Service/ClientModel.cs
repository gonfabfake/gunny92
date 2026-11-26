// Decompiled with JetBrains decompiler
// Type: GM.Service.ClientModel
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using SqlDataProvider.Data;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;
using Tank.Data;

namespace GM.Service
{
  public class ClientModel
  {
    private CacheMgr cacheMgr_0;
    public List<ItemInfo> Items;
    public List<QuestAwardInfo> QuestAwards;
    public List<ItemBoxInfo> BoxItems;
    public List<ActiveConvertItemInfo> ActiveConvertItems;
    public List<ActiveAwardInfo> ActiveAwards;
    public List<ShopGoodsShowListInfo> ShopGoodsShowLists;
    public List<ShopItemInfo> ShopItems;
    public List<DropItem> DropItems;
    public int autoId;
    public List<TopAwardInfo> TopAwards;

    public ClientModel(string clientId)
    {
      Class3.y8CGEj4zl5aJ5();
      this.Items = new List<ItemInfo>();
      this.QuestAwards = new List<QuestAwardInfo>();
      this.BoxItems = new List<ItemBoxInfo>();
      this.ActiveConvertItems = new List<ActiveConvertItemInfo>();
      this.ActiveAwards = new List<ActiveAwardInfo>();
      this.ShopGoodsShowLists = new List<ShopGoodsShowListInfo>();
      this.ShopItems = new List<ShopItemInfo>();
      this.DropItems = new List<DropItem>();
      this.autoId = 1000;
      this.TopAwards = new List<TopAwardInfo>();
      // ISSUE: explicit constructor call
      
      this.cacheMgr_0 = new CacheMgr();
      this.cacheMgr_0.Init(clientId);
    }

    public CacheMgr Cache
    {
      get => this.cacheMgr_0;
      set => this.cacheMgr_0 = value;
    }

    public void Clear()
    {
      this.DropItems.Clear();
      this.TopAwards.Clear();
      this.ShopItems.Clear();
      this.ShopGoodsShowLists.Clear();
      this.ActiveAwards.Clear();
      this.ActiveConvertItems.Clear();
      this.Items.Clear();
      this.BoxItems.Clear();
    }

    public void AddItems(List<ItemInfo> items)
    {
      foreach (ItemInfo itemInfo in items)
        this.Items.Add(itemInfo);
    }

    public List<ItemInfo> GetAllItem()
    {
      List<ItemInfo> itemInfoList = new List<ItemInfo>();
      foreach (ItemInfo itemInfo in this.Items)
      {
        itemInfo.ItemID = 0;
        itemInfo.IsExist = true;
        itemInfoList.Add(itemInfo);
      }
      return itemInfoList;
    }

    public ItemInfo GetItem(int id)
    {
      ItemInfo itemInfo1;
      foreach (ItemInfo itemInfo2 in this.Items)
      {
        if (itemInfo2.TemplateID == id)
        {
          itemInfo1 = itemInfo2;
          goto label_7;
        }
      }
      itemInfo1 = (ItemInfo) null;
label_7:
      return itemInfo1;
    }

    public void RemoveItem(int id)
    {
      List<ItemInfo> itemInfoList = new List<ItemInfo>();
      foreach (ItemInfo itemInfo in this.Items)
        itemInfoList.Add(itemInfo);
      foreach (ItemInfo itemInfo in itemInfoList)
      {
        if (itemInfo.TemplateID == id)
          this.Items.Remove(itemInfo);
      }
    }

    public void UpdateItem(ItemInfo item)
    {
      if (this.GetItem(item.TemplateID) == null)
        ;
    }

    public void SaveItem()
    {
      using (PlayerBussiness playerBussiness = new PlayerBussiness())
      {
        foreach (ItemInfo itemInfo in this.Items)
          playerBussiness.AddGoods(itemInfo);
        this.Items.Clear();
      }
    }

    public void DeserializeItem(ItemInfo info, FormCollection collect) => this.UpdateItem(DeserializeForm.InitItem(info, collect));

    public void AddQuestAwards(List<QuestAwardInfo> items)
    {
      foreach (QuestAwardInfo questAwardInfo in items)
      {
        if (!questAwardInfo.IsExits)
          this.QuestAwards.Add(questAwardInfo);
      }
    }

    public QuestAwardInfo GetQuestAward(int id)
    {
      QuestAwardInfo questAwardInfo;
      foreach (QuestAwardInfo questAward in this.QuestAwards)
      {
        if (questAward.RewardItemID == id)
        {
          questAwardInfo = questAward;
          goto label_7;
        }
      }
      questAwardInfo = (QuestAwardInfo) null;
label_7:
      return questAwardInfo;
    }

    public void RemoveQuestAward(int id)
    {
      List<QuestAwardInfo> questAwardInfoList = new List<QuestAwardInfo>();
      foreach (QuestAwardInfo questAward in this.QuestAwards)
        questAwardInfoList.Add(questAward);
      foreach (QuestAwardInfo questAwardInfo in questAwardInfoList)
      {
        if (questAwardInfo.RewardItemID == id)
          this.QuestAwards.Remove(questAwardInfo);
      }
    }

    public void UpdateQuestAward(QuestAwardInfo item)
    {
      if (this.GetQuestAward(item.RewardItemID) == null)
        ;
    }

    public void SaveQuestAward()
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        foreach (QuestAwardInfo questAward in this.QuestAwards)
          produceBussiness.AddQuestAward(questAward);
        this.QuestAwards.Clear();
      }
    }

    public void DeserializeQuestAward(QuestAwardInfo info, FormCollection collect) => this.UpdateQuestAward(DeserializeForm.InitQuestAward(info, collect));

    public void AddItemBoxs(List<ItemBoxInfo> items)
    {
      foreach (ItemBoxInfo itemBoxInfo in items)
      {
        if (!itemBoxInfo.IsExits)
          this.BoxItems.Add(itemBoxInfo);
      }
    }

    public ItemBoxInfo GetItemBox(int id)
    {
      ItemBoxInfo itemBoxInfo;
      foreach (ItemBoxInfo boxItem in this.BoxItems)
      {
        if (boxItem.TemplateId == id)
        {
          itemBoxInfo = boxItem;
          goto label_7;
        }
      }
      itemBoxInfo = (ItemBoxInfo) null;
label_7:
      return itemBoxInfo;
    }

    public void RemoveItemBox(int id)
    {
      List<ItemBoxInfo> itemBoxInfoList = new List<ItemBoxInfo>();
      foreach (ItemBoxInfo boxItem in this.BoxItems)
        itemBoxInfoList.Add(boxItem);
      foreach (ItemBoxInfo itemBoxInfo in itemBoxInfoList)
      {
        if (itemBoxInfo.TemplateId == id)
          this.BoxItems.Remove(itemBoxInfo);
      }
    }

    public void UpdateItemBox(ItemBoxInfo item)
    {
      ItemBoxInfo itemBox = this.GetItemBox(item.TemplateId);
      for (int index = 0; index < this.BoxItems.Count; ++index)
      {
        if (this.BoxItems[index].TemplateId == itemBox.TemplateId)
          this.BoxItems[index] = itemBox;
      }
    }

    public void SaveItemBox()
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        foreach (ItemBoxInfo boxItem in this.BoxItems)
          produceBussiness.AddItemBox(boxItem);
        this.BoxItems.Clear();
      }
    }

    public void DeserializeItemBox(ItemBoxInfo info, FormCollection collect) => this.UpdateItemBox(DeserializeForm.InitItemBox(info, collect));

    public void AddActiveConvertItems(List<ActiveConvertItemInfo> items)
    {
      foreach (ActiveConvertItemInfo activeConvertItemInfo in items)
      {
        if (!activeConvertItemInfo.IsExits)
          this.ActiveConvertItems.Add(activeConvertItemInfo);
      }
    }

    public ActiveConvertItemInfo GetActiveConvertItem(int id)
    {
      ActiveConvertItemInfo activeConvertItemInfo;
      foreach (ActiveConvertItemInfo activeConvertItem in this.ActiveConvertItems)
      {
        if (activeConvertItem.TemplateID == id)
        {
          activeConvertItemInfo = activeConvertItem;
          goto label_7;
        }
      }
      activeConvertItemInfo = (ActiveConvertItemInfo) null;
label_7:
      return activeConvertItemInfo;
    }

    public void RemoveActiveConvertItem(int id)
    {
      List<ActiveConvertItemInfo> activeConvertItemInfoList = new List<ActiveConvertItemInfo>();
      foreach (ActiveConvertItemInfo activeConvertItem in this.ActiveConvertItems)
        activeConvertItemInfoList.Add(activeConvertItem);
      foreach (ActiveConvertItemInfo activeConvertItemInfo in activeConvertItemInfoList)
      {
        if (activeConvertItemInfo.TemplateID == id)
          this.ActiveConvertItems.Remove(activeConvertItemInfo);
      }
    }

    public void UpdateActiveConvertItem(ActiveConvertItemInfo item)
    {
      if (this.GetActiveConvertItem(item.ID) == null)
        ;
    }

    public void SaveActiveConvertItem()
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        foreach (ActiveConvertItemInfo activeConvertItem in this.ActiveConvertItems)
          produceBussiness.AddActiveConvertItem(activeConvertItem);
        this.ActiveConvertItems.Clear();
      }
    }

    public void DeserializeActiveConvertItem(ActiveConvertItemInfo info, FormCollection collect) => this.UpdateActiveConvertItem(DeserializeForm.InitActiveConvertItem(info, collect));

    public void AddActiveAwards(List<ActiveAwardInfo> items)
    {
      foreach (ActiveAwardInfo activeAwardInfo in items)
      {
        if (!activeAwardInfo.IsExits)
          this.ActiveAwards.Add(activeAwardInfo);
      }
    }

    public ActiveAwardInfo GetActiveAward(int id)
    {
      ActiveAwardInfo activeAwardInfo;
      foreach (ActiveAwardInfo activeAward in this.ActiveAwards)
      {
        if (activeAward.ItemID == id)
        {
          activeAwardInfo = activeAward;
          goto label_7;
        }
      }
      activeAwardInfo = (ActiveAwardInfo) null;
label_7:
      return activeAwardInfo;
    }

    public void RemoveActiveAward(int id)
    {
      List<ActiveAwardInfo> activeAwardInfoList = new List<ActiveAwardInfo>();
      foreach (ActiveAwardInfo activeAward in this.ActiveAwards)
        activeAwardInfoList.Add(activeAward);
      foreach (ActiveAwardInfo activeAwardInfo in activeAwardInfoList)
      {
        if (activeAwardInfo.ItemID == id)
          this.ActiveAwards.Remove(activeAwardInfo);
      }
    }

    public void UpdateActiveAward(ActiveAwardInfo item)
    {
      if (this.GetActiveAward(item.ID) == null)
        ;
    }

    public void SaveActiveAward()
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        int id = 0;
        StringBuilder stringBuilder = new StringBuilder();
        foreach (ActiveAwardInfo activeAward in this.ActiveAwards)
        {
          produceBussiness.AddActiveAward(activeAward);
          id = activeAward.ActiveID;
          ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(activeAward.ItemID);
          if (itemTemplate != null)
          {
            int num = activeAward.Count;
            string str = "";
            switch (itemTemplate.NeedSex)
            {
              case 1:
                str = StaticFunction.GetTranslation("Controllers.Active.Male");
                break;
              case 2:
                str = StaticFunction.GetTranslation("Controllers.Active.Female");
                break;
            }
            switch (itemTemplate.TemplateID)
            {
              case -1100:
                num = activeAward.GiftToken;
                break;
              case -200:
                num = activeAward.Money;
                break;
              case -100:
                num = activeAward.Gold;
                break;
            }
            stringBuilder.AppendLine(itemTemplate.Name + " x" + (object) num + " " + str);
          }
        }
        ActiveInfo singleActive = produceBussiness.GetSingleActive(id);
        if (singleActive != null)
        {
          singleActive.AwardContent = stringBuilder.ToString();
          produceBussiness.UpdateActive(singleActive);
        }
        this.ActiveAwards.Clear();
      }
    }

    public void DeserializeActiveAward(ActiveAwardInfo info, FormCollection collect) => this.UpdateActiveAward(DeserializeForm.InitActiveAward(info, collect));

    public List<ShopItemInfo> GetShopShowList()
    {
      List<ShopItemInfo> shopItemInfoList = new List<ShopItemInfo>();
      foreach (ShopGoodsShowListInfo shopGoodsShowList in this.ShopGoodsShowLists)
      {
        ShopItemInfo shopItem = ShopItemMgr.FindShopItem(shopGoodsShowList.ShopId);
        if (shopItem != null)
          shopItemInfoList.Add(shopItem);
      }
      return shopItemInfoList;
    }

    public void AddShopGoodsShowLists(List<ShopGoodsShowListInfo> items)
    {
      foreach (ShopGoodsShowListInfo goodsShowListInfo in items)
      {
        if (!goodsShowListInfo.IsExits)
          this.ShopGoodsShowLists.Add(goodsShowListInfo);
      }
    }

    public ShopGoodsShowListInfo GetShopGoodsShowList(int id)
    {
      ShopGoodsShowListInfo goodsShowListInfo;
      foreach (ShopGoodsShowListInfo shopGoodsShowList in this.ShopGoodsShowLists)
      {
        if (shopGoodsShowList.ShopId == id)
        {
          goodsShowListInfo = shopGoodsShowList;
          goto label_7;
        }
      }
      goodsShowListInfo = (ShopGoodsShowListInfo) null;
label_7:
      return goodsShowListInfo;
    }

    public void RemoveShopGoodsShowList(int id)
    {
      List<ShopGoodsShowListInfo> goodsShowListInfoList = new List<ShopGoodsShowListInfo>();
      foreach (ShopGoodsShowListInfo shopGoodsShowList in this.ShopGoodsShowLists)
        goodsShowListInfoList.Add(shopGoodsShowList);
      foreach (ShopGoodsShowListInfo goodsShowListInfo in goodsShowListInfoList)
      {
        if (goodsShowListInfo.ShopId == id)
          this.ShopGoodsShowLists.Remove(goodsShowListInfo);
      }
    }

    public void UpdateShopGoodsShowList(ShopGoodsShowListInfo item)
    {
      if (this.GetShopGoodsShowList(item.ShopId) == null)
        ;
    }

    public void SaveShopGoodsShowList()
    {
      if (this.ShopGoodsShowLists.Count == 0)
        return;
      int type = this.ShopGoodsShowLists[0].Type;
      List<ShopGoodsShowListInfo> shopGoodsShowLists = ShopGoodsShowListMgr.FindShopGoodsShowLists(type);
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        produceBussiness.DeleteShopGoodsShowList(type);
        foreach (ShopGoodsShowListInfo shopGoodsShowList in this.ShopGoodsShowLists)
          produceBussiness.AddShopGoodsShowList(shopGoodsShowList);
        foreach (ShopGoodsShowListInfo goodsShowListInfo in shopGoodsShowLists)
          produceBussiness.AddShopGoodsShowList(goodsShowListInfo);
        this.ShopGoodsShowLists.Clear();
      }
    }

    public void DeserializeShopGoodsShowList(ShopGoodsShowListInfo info, FormCollection collect) => this.UpdateShopGoodsShowList(DeserializeForm.InitShopGoodsShowList(info, collect));

    public void AddShopItems(List<ShopItemInfo> items)
    {
      foreach (ShopItemInfo shopItemInfo in items)
      {
        if (!shopItemInfo.IsExits)
          this.ShopItems.Add(shopItemInfo);
      }
    }

    public ShopItemInfo GetShopItem(int shopID)
    {
      ShopItemInfo shopItemInfo;
      foreach (ShopItemInfo shopItem in this.ShopItems)
      {
        if (shopItem.ID == shopID)
        {
          shopItemInfo = shopItem;
          goto label_7;
        }
      }
      shopItemInfo = (ShopItemInfo) null;
label_7:
      return shopItemInfo;
    }

    public void RemoveShopItem(int shopID)
    {
      List<ShopItemInfo> shopItemInfoList = new List<ShopItemInfo>();
      foreach (ShopItemInfo shopItem in this.ShopItems)
        shopItemInfoList.Add(shopItem);
      foreach (ShopItemInfo shopItemInfo in shopItemInfoList)
      {
        if (shopItemInfo.ID == shopID)
          this.ShopItems.Remove(shopItemInfo);
      }
    }

    public void UpdateShopItem(ShopItemInfo item)
    {
      if (this.GetShopItem(item.ID) == null)
        ;
    }

    public void SaveShopItem(string type)
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        foreach (ShopItemInfo shopItem in this.ShopItems)
          produceBussiness.AddShopItem(shopItem);
        this.ShopItems.Clear();
      }
    }

    public void DeserializeShopItem(ShopItemInfo info, FormCollection collect) => this.UpdateShopItem(DeserializeForm.InitShopItem(info, collect));

    public int NextId()
    {
      ++this.autoId;
      return this.autoId;
    }

    public void AddDropItems(List<DropItem> awards)
    {
      foreach (DropItem award in awards)
        this.DropItems.Add(award);
    }

    public DropItem GetDropItem(int Id)
    {
      DropItem dropItem1;
      foreach (DropItem dropItem2 in this.DropItems)
      {
        if (dropItem2.Id == Id)
        {
          dropItem1 = dropItem2;
          goto label_7;
        }
      }
      dropItem1 = (DropItem) null;
label_7:
      return dropItem1;
    }

    public void RemoveDropItem(int id)
    {
      List<DropItem> dropItemList = new List<DropItem>();
      foreach (DropItem dropItem in this.DropItems)
        dropItemList.Add(dropItem);
      foreach (DropItem dropItem in dropItemList)
      {
        if (dropItem.Id == id)
          this.DropItems.Remove(dropItem);
      }
    }

    public void UpdateDropItem(DropItem award)
    {
      if (this.GetDropItem(award.Id) == null)
        ;
    }

    public void SaveDropItem()
    {
      using (ProduceBussiness produceBussiness = new ProduceBussiness())
      {
        foreach (DropItem dropItem in this.DropItems)
        {
          produceBussiness.AddDropItem(dropItem);
          if (!string.IsNullOrEmpty(dropItem.AutoAdd))
          {
            DropCondiction dropCondiction1 = DropCondictionMgr.FindDropCondiction(dropItem.DropId);
            if (dropCondiction1 != null)
            {
              foreach (DropCondiction dropCondiction2 in DropCondictionMgr.GetAllDropCondiction(dropCondiction1.CondictionType, dropCondiction1.Para1))
              {
                if (dropCondiction2.Para2 == dropItem.AutoAdd)
                {
                  dropItem.DropId = dropCondiction2.DropId;
                  produceBussiness.AddDropItem(dropItem);
                }
              }
            }
          }
        }
        this.DropItems.Clear();
      }
    }

    public void DeserializeDropItems(DropItem info, FormCollection collect) => this.UpdateDropItem(DeserializeForm.InitDropItem(info, collect));

    public void AddTopAwards(List<TopAwardInfo> awards)
    {
      foreach (TopAwardInfo award in awards)
      {
        if (!award.IsExits)
          this.TopAwards.Add(award);
      }
    }

    public TopAwardInfo GetTopAward(int templateID)
    {
      TopAwardInfo topAwardInfo;
      foreach (TopAwardInfo topAward in this.TopAwards)
      {
        if (topAward.TemplateID == templateID)
        {
          topAwardInfo = topAward;
          goto label_7;
        }
      }
      topAwardInfo = (TopAwardInfo) null;
label_7:
      return topAwardInfo;
    }

    public void RemoveTopAward(int templateID)
    {
      List<TopAwardInfo> topAwardInfoList = new List<TopAwardInfo>();
      foreach (TopAwardInfo topAward in this.TopAwards)
        topAwardInfoList.Add(topAward);
      foreach (TopAwardInfo topAwardInfo in topAwardInfoList)
      {
        if (topAwardInfo.TemplateID == templateID)
          this.TopAwards.Remove(topAwardInfo);
      }
    }

    public void UpdateTopAward(TopAwardInfo award)
    {
      if (this.GetTopAward(award.TemplateID) == null)
        ;
    }

    public void SaveTopAward()
    {
      using (WebBussiness webBussiness = new WebBussiness())
      {
        foreach (TopAwardInfo topAward in this.TopAwards)
          webBussiness.AddTopAward(topAward);
        this.TopAwards.Clear();
      }
    }

    public void DeserializeTopAward(TopAwardInfo info, FormCollection collect) => this.UpdateTopAward(DeserializeForm.InitTopAward(info, collect));
  }
}
