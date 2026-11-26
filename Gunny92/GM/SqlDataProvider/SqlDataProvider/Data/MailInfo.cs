// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.MailInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;

namespace SqlDataProvider.Data
{
  public class MailInfo
  {
    public int ID { set; get; }

    public int SenderID { set; get; }

    public string Sender { set; get; }

    public int ReceiverID { set; get; }

    public string Receiver { set; get; }

    public string Title { set; get; }

    public string Content { set; get; }

    public string Annex1 { set; get; }

    public string Annex2 { set; get; }

    public int Gold { set; get; }

    public int Money { set; get; }

    public bool IsExist { set; get; }

    public int Type { set; get; }

    public int ValidDate { set; get; }

    public bool IsRead { set; get; }

    public DateTime SendTime { set; get; }

    public string Annex1Name { set; get; }

    public string Annex2Name { set; get; }

    public string Annex3 { set; get; }

    public string Annex4 { set; get; }

    public string Annex5 { set; get; }

    public string Annex3Name { set; get; }

    public string Annex4Name { set; get; }

    public string Annex5Name { set; get; }

    public string AnnexRemark { set; get; }

    public int GiftToken { set; get; }

    public void Revert()
    {
      this.ID = 0;
      this.SenderID = 0;
      this.Sender = "";
      this.ReceiverID = 0;
      this.Receiver = "";
      this.Title = "";
      this.Content = "";
      this.Annex1 = "";
      this.Annex2 = "";
      this.Gold = 0;
      this.Money = 0;
      this.GiftToken = 0;
      this.IsExist = false;
      this.Type = 0;
      this.ValidDate = 0;
      this.IsRead = false;
      this.SendTime = DateTime.Now;
      this.Annex1Name = "";
      this.Annex2Name = "";
      this.Annex3 = "";
      this.Annex4 = "";
      this.Annex5 = "";
      this.Annex3Name = "";
      this.Annex4Name = "";
      this.Annex5Name = "";
      this.AnnexRemark = "";
    }
  }
}
