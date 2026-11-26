// Decompiled with JetBrains decompiler
// Type: GM.Service.CacheMgr
// Assembly: GM.Service, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: FBB843ED-C81F-43FB-8AA3-E44DBF64D3AB
// Assembly location: D:\DDT36\decompiled\bin\GM.Service.dll

using Helpers;
using Newtonsoft.Json;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using Tank.Data;

namespace GM.Service
{
  public class CacheMgr
  {
    private Dictionary<int, SqlDataProvider.Data.ItemInfo> dictionary_0;

    public Dictionary<int, SqlDataProvider.Data.ItemInfo> Items => this.dictionary_0;

    public bool Init(string clientId)
    {
      bool flag;
      try
      {
        this.LoadItemsFromFile(clientId);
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

    public void LoadItemsFromFile(string clientId)
    {
      try
      {
        this.AddItems(JsonConvert.DeserializeObject<List<SqlDataProvider.Data.ItemInfo>>(new BinaryFile().ReadFile(StaticFunction.AppData(clientId))));
      }
      catch (Exception ex)
      {
        Logger.Error(ex.ToString());
      }
    }

    public void SaveItemsToFile(string clientId)
    {
      List<SqlDataProvider.Data.ItemInfo> allItem = this.GetAllItem();
      try
      {
        new BinaryFile().SaveFile(JsonConvert.SerializeObject((object) allItem), StaticFunction.AppData(clientId));
      }
      catch (Exception ex)
      {
        Logger.Error(ex.ToString());
      }
    }

    public int CartCount() => this.Items.Count;

    public List<SqlDataProvider.Data.ItemInfo> GetAllItem() => new List<SqlDataProvider.Data.ItemInfo>((IEnumerable<SqlDataProvider.Data.ItemInfo>) this.Items.Values);

    public List<SqlDataProvider.Data.ItemInfo> GetAllItemResetItemID()
    {
      List<SqlDataProvider.Data.ItemInfo> itemInfoList = new List<SqlDataProvider.Data.ItemInfo>();
      foreach (SqlDataProvider.Data.ItemInfo itemInfo1 in this.GetAllItem())
      {
        if (itemInfo1.Template != null)
        {
          SqlDataProvider.Data.ItemInfo itemInfo2 = SqlDataProvider.Data.ItemInfo.CloneFromTemplate(itemInfo1.Template, itemInfo1);
          itemInfo2.ItemID = 0;
          itemInfo2.IsExist = true;
          itemInfoList.Add(itemInfo2);
        }
      }
      return itemInfoList;
    }

    public bool AddItem(SqlDataProvider.Data.ItemInfo item)
    {
      int key = this.CartCount() + 1;
      bool flag;
      if (!this.dictionary_0.ContainsKey(key))
      {
        item.ItemID = key;
        this.dictionary_0.Add(key, item);
        flag = true;
      }
      else
        flag = false;
      return flag;
    }

    public void AddItems(List<SqlDataProvider.Data.ItemInfo> items)
    {
      if (items == null)
        return;
      foreach (SqlDataProvider.Data.ItemInfo itemInfo in items)
      {
        if (itemInfo.Template == null)
        {
          ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(itemInfo.TemplateID);
          if (itemTemplate != null)
            this.AddItem(SqlDataProvider.Data.ItemInfo.CloneFromTemplate(itemTemplate, itemInfo));
        }
        else
          this.AddItem(itemInfo);
      }
    }

    public bool UpdateItem(SqlDataProvider.Data.ItemInfo item)
    {
      bool flag;
      if (this.FindItem(item.ItemID) != null)
      {
        this.dictionary_0[item.ItemID] = item;
        flag = true;
      }
      else
        flag = false;
      return flag;
    }

    public bool RemoveItem(int id)
    {
      List<SqlDataProvider.Data.ItemInfo> itemInfoList = new List<SqlDataProvider.Data.ItemInfo>();
      int num = 0;
      if (this.dictionary_0.ContainsKey(id))
        itemInfoList.Add(this.dictionary_0[id]);
      foreach (SqlDataProvider.Data.ItemInfo itemInfo in itemInfoList)
      {
        if (this.dictionary_0.Remove(itemInfo.ItemID))
          ++num;
      }
      return num == itemInfoList.Count;
    }

    public void RemoveAll() => this.dictionary_0.Clear();

    public SqlDataProvider.Data.ItemInfo FindItem(int id) => !this.Items.ContainsKey(id) ? (SqlDataProvider.Data.ItemInfo) null : this.Items[id];

    public CacheMgr()
    {
      Class3.y8CGEj4zl5aJ5();
      this.dictionary_0 = new Dictionary<int, SqlDataProvider.Data.ItemInfo>();
      // ISSUE: explicit constructor call
      
    }
  }
}
