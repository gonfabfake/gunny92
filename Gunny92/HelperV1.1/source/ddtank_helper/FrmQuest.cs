// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmQuest
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmQuest : XtraForm
  {
    private Quest_Info m_info;
    private bool m_bAddNew = false;
    private int m_iID;
    private int m_iID2;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtID;
    private LayoutControlItem lciID;
    private LayoutControlItem lciQuestID;
    private TextEdit txtTitle;
    private LayoutControlItem lciTitle;
    private TextEdit txtDetail;
    private LayoutControlItem lciDetail;
    private TextEdit txtObjective;
    private LayoutControlItem lciObjective;
    private TextEdit txtNeedMinLevel;
    private LayoutControlItem lciNeedMinLevel;
    private TextEdit txtNeedMaxLevel;
    private LayoutControlItem lciNeedMaxLevel;
    private TextEdit txtPreQuestID;
    private LayoutControlItem lciPreQuestID;
    private TextEdit txtNextQuestID;
    private LayoutControlItem lciNextQuestID;
    private TextEdit txtIsOther;
    private LayoutControlItem lciIsOther;
    private CheckEdit ckeCanRepeat;
    private LayoutControlItem lciCanRepeat;
    private TextEdit txtRepeatInterval;
    private LayoutControlItem lciRepeatInterval;
    private TextEdit txtRepeatMax;
    private LayoutControlItem lciRepeatMax;
    private TextEdit txtRewardGP;
    private LayoutControlItem lciRewardGP;
    private TextEdit txtRewardGold;
    private LayoutControlItem lciRewardGold;
    private TextEdit txtRewardBindMoney;
    private LayoutControlItem lciRewardBindMoney;
    private TextEdit txtRewardOffer;
    private LayoutControlItem lciRewardOffer;
    private TextEdit txtRewardRiches;
    private LayoutControlItem lciRewardRiches;
    private TextEdit txtRewardBuffID;
    private LayoutControlItem lciRewardBuffID;
    private TextEdit txtRewardBuffDate;
    private LayoutControlItem lciRewardBuffDate;
    private TextEdit txtRewardMoney;
    private LayoutControlItem lciRewardMoney;
    private TextEdit txtRands;
    private LayoutControlItem lciRands;
    private TextEdit txtRandDouble;
    private LayoutControlItem lciRandDouble;
    private CheckEdit ckeTimeMode;
    private LayoutControlItem lciTimeMode;
    private DateEdit dteStartDate;
    private LayoutControlItem lciStartDate;
    private DateEdit dteEndDate;
    private LayoutControlItem lciEndDate;
    private TextEdit txtMapID;
    private LayoutControlItem lciMapID;
    private CheckEdit ckeAutoEquip;
    private LayoutControlItem lciAutoEquip;
    private TextEdit txtOneKeyFinishNeedMoney;
    private LayoutControlItem lciOneKeyFinishNeedMoney;
    private TextEdit txtRank;
    private LayoutControlItem lciRank;
    private TextEdit txtStarLev;
    private LayoutControlItem lciStarLev;
    private TextEdit txtNotMustCount;
    private LayoutControlItem lciNotMustCount;
    private TextEdit txtLevel2NeedMoney;
    private LayoutControlItem lciLevel2NeedMoney;
    private TextEdit txtLevel3NeedMoney;
    private LayoutControlItem lciLevel3NeedMoney;
    private TextEdit txtLevel4NeedMoney;
    private LayoutControlItem lciLevel4NeedMoney;
    private TextEdit txtLevel5NeedMoney;
    private LayoutControlItem lciLevel5NeedMoney;
    private ComboBoxEdit txxtQuestID;

    public FrmQuest()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmQuest(int _iID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iID = _iID;
    }

    public FrmQuest(int _iID, string me = "")
    {
      this.InitializeComponent();
      this.m_iID2 = _iID;
      this.m_bAddNew = true;
    }

    private void FrmQuest_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      this.LoadData();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.SaveInfo())
      {
        this.Close();
      }
      else
      {
        int num = (int) XtraMessageBox.Show("Error: " + this.m_info.Message);
      }
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    private void LoadInfo()
    {
      if (this.m_bAddNew)
      {
        this.m_info = new Quest_Info();
        this.m_info.StartDate = DateTime.Now;
        this.m_info.EndDate = Convert.ToDateTime("6/15/2222 3:49 AM");
        this.m_info.ID = this.m_iID2;
        this.m_info.NextQuestID = "0,";
        this.m_info.PreQuestID = "0,";
        this.m_info.RepeatInterval = 1;
        this.m_info.RepeatMax = 1;
        this.m_info.Rands = 0.0;
        this.m_info.RandDouble = 1;
        this.m_info.NeedMinLevel = 1;
        this.m_info.NeedMaxLevel = 65;
        Quest_Info info1 = this.m_info;
        Quest_Info info2 = this.m_info;
        Quest_Info info3 = this.m_info;
        this.m_info.Level5NeedMoney = -1;
        info3.Level4NeedMoney = -1;
        info2.Level3NeedMoney = -1;
        info1.Level2NeedMoney = -1;
      }
      else
      {
        this.m_info = new Quest_Info(this.m_iID);
        switch (this.m_info.QuestID)
        {
          case 0:
            this.txxtQuestID.Text = "Missão Principal";
            break;
          case 1:
            this.txxtQuestID.Text = "Missão Secundária";
            break;
          case 2:
            this.txxtQuestID.Text = "Missão Diária";
            break;
          case 3:
            this.txxtQuestID.Text = "Missão de Evento";
            break;
        }
      }
      if (this.m_info.ExistInDatabase)
        ;
      if (this.m_iID2 != 0)
        ;
      this.layoutControlGroup1.LoadInfo<Quest_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo()
    {
      bool flag;
      if (this.CheckSaveInfo())
      {
        switch (this.txxtQuestID.SelectedItem.ToString())
        {
          case "Missão Principal":
            this.m_info.QuestID = 0;
            break;
          case "Missão Secundária":
            this.m_info.QuestID = 1;
            break;
          case "Missão Diária":
            this.m_info.QuestID = 2;
            break;
          case "Missão de Evento":
            this.m_info.QuestID = 3;
            break;
        }
        flag = !this.m_bAddNew ? this.m_info.Update() : this.m_info.Create();
      }
      else
        flag = false;
      return flag;
    }

    private void btnSave_Click_1(object sender, EventArgs e)
    {
    }

    private void FrmQuest_Load_1(object sender, EventArgs e) => this.LoadInfo();

    private void FrmQuest_Load_2(object sender, EventArgs e)
    {
      this.LoadInfo();
      if (!(Form1.Lang == "eng"))
        return;
      this.btnCancel.Text = "Close";
      this.btnSave.Text = "Save";
    }

    private void btnSave_Click_2(object sender, EventArgs e)
    {
      if (this.SaveInfo())
      {
        this.Close();
      }
      else
      {
        int num = (int) XtraMessageBox.Show("Error: " + this.m_info.Message);
      }
    }

    private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupControl1 = new GroupControl();
      this.layoutControl1 = new LayoutControl();
      this.txtID = new TextEdit();
      this.txtTitle = new TextEdit();
      this.txtDetail = new TextEdit();
      this.txtObjective = new TextEdit();
      this.txtNeedMinLevel = new TextEdit();
      this.txtNeedMaxLevel = new TextEdit();
      this.txtPreQuestID = new TextEdit();
      this.txtNextQuestID = new TextEdit();
      this.txtIsOther = new TextEdit();
      this.ckeCanRepeat = new CheckEdit();
      this.txtRepeatInterval = new TextEdit();
      this.txtRepeatMax = new TextEdit();
      this.txtRewardGP = new TextEdit();
      this.txtRewardGold = new TextEdit();
      this.txtRewardBindMoney = new TextEdit();
      this.txtRewardOffer = new TextEdit();
      this.txtRewardRiches = new TextEdit();
      this.txtRewardBuffID = new TextEdit();
      this.txtRewardBuffDate = new TextEdit();
      this.txtRewardMoney = new TextEdit();
      this.txtRands = new TextEdit();
      this.txtRandDouble = new TextEdit();
      this.ckeTimeMode = new CheckEdit();
      this.dteStartDate = new DateEdit();
      this.dteEndDate = new DateEdit();
      this.txtMapID = new TextEdit();
      this.ckeAutoEquip = new CheckEdit();
      this.txtOneKeyFinishNeedMoney = new TextEdit();
      this.txtRank = new TextEdit();
      this.txtStarLev = new TextEdit();
      this.txtNotMustCount = new TextEdit();
      this.txtLevel2NeedMoney = new TextEdit();
      this.txtLevel3NeedMoney = new TextEdit();
      this.txtLevel4NeedMoney = new TextEdit();
      this.txtLevel5NeedMoney = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciQuestID = new LayoutControlItem();
      this.lciTitle = new LayoutControlItem();
      this.lciDetail = new LayoutControlItem();
      this.lciObjective = new LayoutControlItem();
      this.lciNeedMinLevel = new LayoutControlItem();
      this.lciNeedMaxLevel = new LayoutControlItem();
      this.lciPreQuestID = new LayoutControlItem();
      this.lciNextQuestID = new LayoutControlItem();
      this.lciIsOther = new LayoutControlItem();
      this.lciCanRepeat = new LayoutControlItem();
      this.lciRepeatInterval = new LayoutControlItem();
      this.lciRepeatMax = new LayoutControlItem();
      this.lciRewardGP = new LayoutControlItem();
      this.lciRewardGold = new LayoutControlItem();
      this.lciRewardBindMoney = new LayoutControlItem();
      this.lciRewardOffer = new LayoutControlItem();
      this.lciRewardRiches = new LayoutControlItem();
      this.lciRewardBuffID = new LayoutControlItem();
      this.lciRewardBuffDate = new LayoutControlItem();
      this.lciRewardMoney = new LayoutControlItem();
      this.lciRands = new LayoutControlItem();
      this.lciRandDouble = new LayoutControlItem();
      this.lciTimeMode = new LayoutControlItem();
      this.lciStartDate = new LayoutControlItem();
      this.lciEndDate = new LayoutControlItem();
      this.lciMapID = new LayoutControlItem();
      this.lciAutoEquip = new LayoutControlItem();
      this.lciOneKeyFinishNeedMoney = new LayoutControlItem();
      this.lciRank = new LayoutControlItem();
      this.lciStarLev = new LayoutControlItem();
      this.lciNotMustCount = new LayoutControlItem();
      this.lciLevel2NeedMoney = new LayoutControlItem();
      this.lciLevel3NeedMoney = new LayoutControlItem();
      this.lciLevel4NeedMoney = new LayoutControlItem();
      this.lciLevel5NeedMoney = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.txxtQuestID = new ComboBoxEdit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtTitle.Properties.BeginInit();
      this.txtDetail.Properties.BeginInit();
      this.txtObjective.Properties.BeginInit();
      this.txtNeedMinLevel.Properties.BeginInit();
      this.txtNeedMaxLevel.Properties.BeginInit();
      this.txtPreQuestID.Properties.BeginInit();
      this.txtNextQuestID.Properties.BeginInit();
      this.txtIsOther.Properties.BeginInit();
      this.ckeCanRepeat.Properties.BeginInit();
      this.txtRepeatInterval.Properties.BeginInit();
      this.txtRepeatMax.Properties.BeginInit();
      this.txtRewardGP.Properties.BeginInit();
      this.txtRewardGold.Properties.BeginInit();
      this.txtRewardBindMoney.Properties.BeginInit();
      this.txtRewardOffer.Properties.BeginInit();
      this.txtRewardRiches.Properties.BeginInit();
      this.txtRewardBuffID.Properties.BeginInit();
      this.txtRewardBuffDate.Properties.BeginInit();
      this.txtRewardMoney.Properties.BeginInit();
      this.txtRands.Properties.BeginInit();
      this.txtRandDouble.Properties.BeginInit();
      this.ckeTimeMode.Properties.BeginInit();
      this.dteStartDate.Properties.VistaTimeProperties.BeginInit();
      this.dteStartDate.Properties.BeginInit();
      this.dteEndDate.Properties.VistaTimeProperties.BeginInit();
      this.dteEndDate.Properties.BeginInit();
      this.txtMapID.Properties.BeginInit();
      this.ckeAutoEquip.Properties.BeginInit();
      this.txtOneKeyFinishNeedMoney.Properties.BeginInit();
      this.txtRank.Properties.BeginInit();
      this.txtStarLev.Properties.BeginInit();
      this.txtNotMustCount.Properties.BeginInit();
      this.txtLevel2NeedMoney.Properties.BeginInit();
      this.txtLevel3NeedMoney.Properties.BeginInit();
      this.txtLevel4NeedMoney.Properties.BeginInit();
      this.txtLevel5NeedMoney.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciQuestID.BeginInit();
      this.lciTitle.BeginInit();
      this.lciDetail.BeginInit();
      this.lciObjective.BeginInit();
      this.lciNeedMinLevel.BeginInit();
      this.lciNeedMaxLevel.BeginInit();
      this.lciPreQuestID.BeginInit();
      this.lciNextQuestID.BeginInit();
      this.lciIsOther.BeginInit();
      this.lciCanRepeat.BeginInit();
      this.lciRepeatInterval.BeginInit();
      this.lciRepeatMax.BeginInit();
      this.lciRewardGP.BeginInit();
      this.lciRewardGold.BeginInit();
      this.lciRewardBindMoney.BeginInit();
      this.lciRewardOffer.BeginInit();
      this.lciRewardRiches.BeginInit();
      this.lciRewardBuffID.BeginInit();
      this.lciRewardBuffDate.BeginInit();
      this.lciRewardMoney.BeginInit();
      this.lciRands.BeginInit();
      this.lciRandDouble.BeginInit();
      this.lciTimeMode.BeginInit();
      this.lciStartDate.BeginInit();
      this.lciEndDate.BeginInit();
      this.lciMapID.BeginInit();
      this.lciAutoEquip.BeginInit();
      this.lciOneKeyFinishNeedMoney.BeginInit();
      this.lciRank.BeginInit();
      this.lciStarLev.BeginInit();
      this.lciNotMustCount.BeginInit();
      this.lciLevel2NeedMoney.BeginInit();
      this.lciLevel3NeedMoney.BeginInit();
      this.lciLevel4NeedMoney.BeginInit();
      this.lciLevel5NeedMoney.BeginInit();
      this.txxtQuestID.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 478);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtTitle);
      this.layoutControl1.Controls.Add((Control) this.txtDetail);
      this.layoutControl1.Controls.Add((Control) this.txtObjective);
      this.layoutControl1.Controls.Add((Control) this.txtNeedMinLevel);
      this.layoutControl1.Controls.Add((Control) this.txtNeedMaxLevel);
      this.layoutControl1.Controls.Add((Control) this.txtPreQuestID);
      this.layoutControl1.Controls.Add((Control) this.txtNextQuestID);
      this.layoutControl1.Controls.Add((Control) this.txtIsOther);
      this.layoutControl1.Controls.Add((Control) this.ckeCanRepeat);
      this.layoutControl1.Controls.Add((Control) this.txtRepeatInterval);
      this.layoutControl1.Controls.Add((Control) this.txtRepeatMax);
      this.layoutControl1.Controls.Add((Control) this.txtRewardGP);
      this.layoutControl1.Controls.Add((Control) this.txtRewardGold);
      this.layoutControl1.Controls.Add((Control) this.txtRewardBindMoney);
      this.layoutControl1.Controls.Add((Control) this.txtRewardOffer);
      this.layoutControl1.Controls.Add((Control) this.txtRewardRiches);
      this.layoutControl1.Controls.Add((Control) this.txtRewardBuffID);
      this.layoutControl1.Controls.Add((Control) this.txtRewardBuffDate);
      this.layoutControl1.Controls.Add((Control) this.txtRewardMoney);
      this.layoutControl1.Controls.Add((Control) this.txtRands);
      this.layoutControl1.Controls.Add((Control) this.txtRandDouble);
      this.layoutControl1.Controls.Add((Control) this.ckeTimeMode);
      this.layoutControl1.Controls.Add((Control) this.dteStartDate);
      this.layoutControl1.Controls.Add((Control) this.dteEndDate);
      this.layoutControl1.Controls.Add((Control) this.txtMapID);
      this.layoutControl1.Controls.Add((Control) this.ckeAutoEquip);
      this.layoutControl1.Controls.Add((Control) this.txtOneKeyFinishNeedMoney);
      this.layoutControl1.Controls.Add((Control) this.txtRank);
      this.layoutControl1.Controls.Add((Control) this.txtStarLev);
      this.layoutControl1.Controls.Add((Control) this.txtNotMustCount);
      this.layoutControl1.Controls.Add((Control) this.txtLevel2NeedMoney);
      this.layoutControl1.Controls.Add((Control) this.txtLevel3NeedMoney);
      this.layoutControl1.Controls.Add((Control) this.txtLevel4NeedMoney);
      this.layoutControl1.Controls.Add((Control) this.txtLevel5NeedMoney);
      this.layoutControl1.Controls.Add((Control) this.txxtQuestID);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 454);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(137, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(213, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtTitle.Location = new Point(137, 420);
      this.txtTitle.Name = "txtTitle";
      this.txtTitle.Size = new Size(213, 20);
      this.txtTitle.StyleController = (IStyleController) this.layoutControl1;
      this.txtTitle.TabIndex = 3;
      this.txtDetail.Location = new Point(479, 396);
      this.txtDetail.Name = "txtDetail";
      this.txtDetail.Size = new Size(212, 20);
      this.txtDetail.StyleController = (IStyleController) this.layoutControl1;
      this.txtDetail.TabIndex = 4;
      this.txtObjective.Location = new Point(137, 396);
      this.txtObjective.Name = "txtObjective";
      this.txtObjective.Size = new Size(213, 20);
      this.txtObjective.StyleController = (IStyleController) this.layoutControl1;
      this.txtObjective.TabIndex = 5;
      this.txtNeedMinLevel.Location = new Point(479, 372);
      this.txtNeedMinLevel.Name = "txtNeedMinLevel";
      this.txtNeedMinLevel.Size = new Size(212, 20);
      this.txtNeedMinLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtNeedMinLevel.TabIndex = 6;
      this.txtNeedMaxLevel.Location = new Point(137, 372);
      this.txtNeedMaxLevel.Name = "txtNeedMaxLevel";
      this.txtNeedMaxLevel.Size = new Size(213, 20);
      this.txtNeedMaxLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtNeedMaxLevel.TabIndex = 7;
      this.txtPreQuestID.Location = new Point(479, 348);
      this.txtPreQuestID.Name = "txtPreQuestID";
      this.txtPreQuestID.Size = new Size(212, 20);
      this.txtPreQuestID.StyleController = (IStyleController) this.layoutControl1;
      this.txtPreQuestID.TabIndex = 8;
      this.txtNextQuestID.Location = new Point(137, 348);
      this.txtNextQuestID.Name = "txtNextQuestID";
      this.txtNextQuestID.Size = new Size(213, 20);
      this.txtNextQuestID.StyleController = (IStyleController) this.layoutControl1;
      this.txtNextQuestID.TabIndex = 9;
      this.txtIsOther.Location = new Point(479, 324);
      this.txtIsOther.Name = "txtIsOther";
      this.txtIsOther.Size = new Size(212, 20);
      this.txtIsOther.StyleController = (IStyleController) this.layoutControl1;
      this.txtIsOther.TabIndex = 10;
      this.ckeCanRepeat.Location = new Point(137, 324);
      this.ckeCanRepeat.Name = "ckeCanRepeat";
      this.ckeCanRepeat.Properties.Caption = "CanRepeat";
      this.ckeCanRepeat.Size = new Size(213, 19);
      this.ckeCanRepeat.StyleController = (IStyleController) this.layoutControl1;
      this.ckeCanRepeat.TabIndex = 11;
      this.txtRepeatInterval.Location = new Point(479, 300);
      this.txtRepeatInterval.Name = "txtRepeatInterval";
      this.txtRepeatInterval.Size = new Size(212, 20);
      this.txtRepeatInterval.StyleController = (IStyleController) this.layoutControl1;
      this.txtRepeatInterval.TabIndex = 12;
      this.txtRepeatMax.Location = new Point(137, 300);
      this.txtRepeatMax.Name = "txtRepeatMax";
      this.txtRepeatMax.Size = new Size(213, 20);
      this.txtRepeatMax.StyleController = (IStyleController) this.layoutControl1;
      this.txtRepeatMax.TabIndex = 13;
      this.txtRewardGP.Location = new Point(479, 276);
      this.txtRewardGP.Name = "txtRewardGP";
      this.txtRewardGP.Size = new Size(212, 20);
      this.txtRewardGP.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardGP.TabIndex = 14;
      this.txtRewardGold.Location = new Point(137, 276);
      this.txtRewardGold.Name = "txtRewardGold";
      this.txtRewardGold.Size = new Size(213, 20);
      this.txtRewardGold.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardGold.TabIndex = 15;
      this.txtRewardBindMoney.Location = new Point(479, 252);
      this.txtRewardBindMoney.Name = "txtRewardBindMoney";
      this.txtRewardBindMoney.Size = new Size(212, 20);
      this.txtRewardBindMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardBindMoney.TabIndex = 16;
      this.txtRewardOffer.Location = new Point(137, 252);
      this.txtRewardOffer.Name = "txtRewardOffer";
      this.txtRewardOffer.Size = new Size(213, 20);
      this.txtRewardOffer.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardOffer.TabIndex = 17;
      this.txtRewardRiches.Location = new Point(479, 228);
      this.txtRewardRiches.Name = "txtRewardRiches";
      this.txtRewardRiches.Size = new Size(212, 20);
      this.txtRewardRiches.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardRiches.TabIndex = 18;
      this.txtRewardBuffID.Location = new Point(137, 228);
      this.txtRewardBuffID.Name = "txtRewardBuffID";
      this.txtRewardBuffID.Size = new Size(213, 20);
      this.txtRewardBuffID.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardBuffID.TabIndex = 19;
      this.txtRewardBuffDate.Location = new Point(479, 204);
      this.txtRewardBuffDate.Name = "txtRewardBuffDate";
      this.txtRewardBuffDate.Size = new Size(212, 20);
      this.txtRewardBuffDate.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardBuffDate.TabIndex = 20;
      this.txtRewardMoney.Location = new Point(137, 204);
      this.txtRewardMoney.Name = "txtRewardMoney";
      this.txtRewardMoney.Size = new Size(213, 20);
      this.txtRewardMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardMoney.TabIndex = 21;
      this.txtRands.Location = new Point(479, 180);
      this.txtRands.Name = "txtRands";
      this.txtRands.Size = new Size(212, 20);
      this.txtRands.StyleController = (IStyleController) this.layoutControl1;
      this.txtRands.TabIndex = 22;
      this.txtRandDouble.Location = new Point(137, 180);
      this.txtRandDouble.Name = "txtRandDouble";
      this.txtRandDouble.Size = new Size(213, 20);
      this.txtRandDouble.StyleController = (IStyleController) this.layoutControl1;
      this.txtRandDouble.TabIndex = 23;
      this.ckeTimeMode.Location = new Point(479, 156);
      this.ckeTimeMode.Name = "ckeTimeMode";
      this.ckeTimeMode.Properties.Caption = "TimeMode";
      this.ckeTimeMode.Size = new Size(212, 19);
      this.ckeTimeMode.StyleController = (IStyleController) this.layoutControl1;
      this.ckeTimeMode.TabIndex = 24;
      this.dteStartDate.EditValue = (object) null;
      this.dteStartDate.Location = new Point(137, 156);
      this.dteStartDate.Name = "dteStartDate";
      this.dteStartDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteStartDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteStartDate.Size = new Size(213, 20);
      this.dteStartDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteStartDate.TabIndex = 25;
      this.dteEndDate.EditValue = (object) null;
      this.dteEndDate.Location = new Point(479, 132);
      this.dteEndDate.Name = "dteEndDate";
      this.dteEndDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteEndDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteEndDate.Size = new Size(212, 20);
      this.dteEndDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteEndDate.TabIndex = 26;
      this.txtMapID.Location = new Point(137, 132);
      this.txtMapID.Name = "txtMapID";
      this.txtMapID.Size = new Size(213, 20);
      this.txtMapID.StyleController = (IStyleController) this.layoutControl1;
      this.txtMapID.TabIndex = 27;
      this.ckeAutoEquip.Location = new Point(479, 108);
      this.ckeAutoEquip.Name = "ckeAutoEquip";
      this.ckeAutoEquip.Properties.Caption = "AutoEquip";
      this.ckeAutoEquip.Size = new Size(212, 19);
      this.ckeAutoEquip.StyleController = (IStyleController) this.layoutControl1;
      this.ckeAutoEquip.TabIndex = 28;
      this.txtOneKeyFinishNeedMoney.Location = new Point(137, 108);
      this.txtOneKeyFinishNeedMoney.Name = "txtOneKeyFinishNeedMoney";
      this.txtOneKeyFinishNeedMoney.Size = new Size(213, 20);
      this.txtOneKeyFinishNeedMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtOneKeyFinishNeedMoney.TabIndex = 29;
      this.txtRank.Location = new Point(479, 84);
      this.txtRank.Name = "txtRank";
      this.txtRank.Size = new Size(212, 20);
      this.txtRank.StyleController = (IStyleController) this.layoutControl1;
      this.txtRank.TabIndex = 30;
      this.txtStarLev.Location = new Point(137, 84);
      this.txtStarLev.Name = "txtStarLev";
      this.txtStarLev.Size = new Size(213, 20);
      this.txtStarLev.StyleController = (IStyleController) this.layoutControl1;
      this.txtStarLev.TabIndex = 31;
      this.txtNotMustCount.Location = new Point(479, 60);
      this.txtNotMustCount.Name = "txtNotMustCount";
      this.txtNotMustCount.Size = new Size(212, 20);
      this.txtNotMustCount.StyleController = (IStyleController) this.layoutControl1;
      this.txtNotMustCount.TabIndex = 32;
      this.txtLevel2NeedMoney.Location = new Point(137, 60);
      this.txtLevel2NeedMoney.Name = "txtLevel2NeedMoney";
      this.txtLevel2NeedMoney.Size = new Size(213, 20);
      this.txtLevel2NeedMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevel2NeedMoney.TabIndex = 33;
      this.txtLevel3NeedMoney.Location = new Point(479, 36);
      this.txtLevel3NeedMoney.Name = "txtLevel3NeedMoney";
      this.txtLevel3NeedMoney.Size = new Size(212, 20);
      this.txtLevel3NeedMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevel3NeedMoney.TabIndex = 34;
      this.txtLevel4NeedMoney.Location = new Point(137, 36);
      this.txtLevel4NeedMoney.Name = "txtLevel4NeedMoney";
      this.txtLevel4NeedMoney.Size = new Size(213, 20);
      this.txtLevel4NeedMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevel4NeedMoney.TabIndex = 35;
      this.txtLevel5NeedMoney.Location = new Point(479, 12);
      this.txtLevel5NeedMoney.Name = "txtLevel5NeedMoney";
      this.txtLevel5NeedMoney.Size = new Size(212, 20);
      this.txtLevel5NeedMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevel5NeedMoney.TabIndex = 36;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[36]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciTitle,
        (BaseLayoutItem) this.lciObjective,
        (BaseLayoutItem) this.lciNeedMaxLevel,
        (BaseLayoutItem) this.lciNextQuestID,
        (BaseLayoutItem) this.lciCanRepeat,
        (BaseLayoutItem) this.lciRepeatMax,
        (BaseLayoutItem) this.lciRewardGold,
        (BaseLayoutItem) this.lciRewardOffer,
        (BaseLayoutItem) this.lciRewardBuffID,
        (BaseLayoutItem) this.lciRewardMoney,
        (BaseLayoutItem) this.lciRandDouble,
        (BaseLayoutItem) this.lciStartDate,
        (BaseLayoutItem) this.lciMapID,
        (BaseLayoutItem) this.lciOneKeyFinishNeedMoney,
        (BaseLayoutItem) this.lciStarLev,
        (BaseLayoutItem) this.lciLevel2NeedMoney,
        (BaseLayoutItem) this.lciLevel4NeedMoney,
        (BaseLayoutItem) this.lciLevel5NeedMoney,
        (BaseLayoutItem) this.lciLevel3NeedMoney,
        (BaseLayoutItem) this.lciNotMustCount,
        (BaseLayoutItem) this.lciRank,
        (BaseLayoutItem) this.lciAutoEquip,
        (BaseLayoutItem) this.lciEndDate,
        (BaseLayoutItem) this.lciTimeMode,
        (BaseLayoutItem) this.lciRands,
        (BaseLayoutItem) this.lciRewardBuffDate,
        (BaseLayoutItem) this.lciRewardRiches,
        (BaseLayoutItem) this.lciRewardBindMoney,
        (BaseLayoutItem) this.lciRewardGP,
        (BaseLayoutItem) this.lciRepeatInterval,
        (BaseLayoutItem) this.lciIsOther,
        (BaseLayoutItem) this.lciPreQuestID,
        (BaseLayoutItem) this.lciNeedMinLevel,
        (BaseLayoutItem) this.lciDetail,
        (BaseLayoutItem) this.lciQuestID
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 454);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(342, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(122, 13);
      this.lciQuestID.Control = (Control) this.txxtQuestID;
      this.lciQuestID.CustomizationFormText = "lciQuestID";
      this.lciQuestID.Location = new Point(342, 408);
      this.lciQuestID.Name = "lciQuestID";
      this.lciQuestID.Size = new Size(341, 26);
      this.lciQuestID.Text = "QuestID";
      this.lciQuestID.TextSize = new Size(122, 13);
      this.lciTitle.Control = (Control) this.txtTitle;
      this.lciTitle.CustomizationFormText = "lciTitle";
      this.lciTitle.Location = new Point(0, 408);
      this.lciTitle.Name = "lciTitle";
      this.lciTitle.Size = new Size(342, 26);
      this.lciTitle.Text = "Title";
      this.lciTitle.TextSize = new Size(122, 13);
      this.lciDetail.Control = (Control) this.txtDetail;
      this.lciDetail.CustomizationFormText = "lciDetail";
      this.lciDetail.Location = new Point(342, 384);
      this.lciDetail.Name = "lciDetail";
      this.lciDetail.Size = new Size(341, 24);
      this.lciDetail.Text = "Detail";
      this.lciDetail.TextSize = new Size(122, 13);
      this.lciObjective.Control = (Control) this.txtObjective;
      this.lciObjective.CustomizationFormText = "lciObjective";
      this.lciObjective.Location = new Point(0, 384);
      this.lciObjective.Name = "lciObjective";
      this.lciObjective.Size = new Size(342, 24);
      this.lciObjective.Text = "Objective";
      this.lciObjective.TextSize = new Size(122, 13);
      this.lciNeedMinLevel.Control = (Control) this.txtNeedMinLevel;
      this.lciNeedMinLevel.CustomizationFormText = "lciNeedMinLevel";
      this.lciNeedMinLevel.Location = new Point(342, 360);
      this.lciNeedMinLevel.Name = "lciNeedMinLevel";
      this.lciNeedMinLevel.Size = new Size(341, 24);
      this.lciNeedMinLevel.Text = "NeedMinLevel";
      this.lciNeedMinLevel.TextSize = new Size(122, 13);
      this.lciNeedMaxLevel.Control = (Control) this.txtNeedMaxLevel;
      this.lciNeedMaxLevel.CustomizationFormText = "lciNeedMaxLevel";
      this.lciNeedMaxLevel.Location = new Point(0, 360);
      this.lciNeedMaxLevel.Name = "lciNeedMaxLevel";
      this.lciNeedMaxLevel.Size = new Size(342, 24);
      this.lciNeedMaxLevel.Text = "NeedMaxLevel";
      this.lciNeedMaxLevel.TextSize = new Size(122, 13);
      this.lciPreQuestID.Control = (Control) this.txtPreQuestID;
      this.lciPreQuestID.CustomizationFormText = "lciPreQuestID";
      this.lciPreQuestID.Location = new Point(342, 336);
      this.lciPreQuestID.Name = "lciPreQuestID";
      this.lciPreQuestID.Size = new Size(341, 24);
      this.lciPreQuestID.Text = "PreQuestID";
      this.lciPreQuestID.TextSize = new Size(122, 13);
      this.lciNextQuestID.Control = (Control) this.txtNextQuestID;
      this.lciNextQuestID.CustomizationFormText = "lciNextQuestID";
      this.lciNextQuestID.Location = new Point(0, 336);
      this.lciNextQuestID.Name = "lciNextQuestID";
      this.lciNextQuestID.Size = new Size(342, 24);
      this.lciNextQuestID.Text = "NextQuestID";
      this.lciNextQuestID.TextSize = new Size(122, 13);
      this.lciIsOther.Control = (Control) this.txtIsOther;
      this.lciIsOther.CustomizationFormText = "lciIsOther";
      this.lciIsOther.Location = new Point(342, 312);
      this.lciIsOther.Name = "lciIsOther";
      this.lciIsOther.Size = new Size(341, 24);
      this.lciIsOther.Text = "IsOther";
      this.lciIsOther.TextSize = new Size(122, 13);
      this.lciCanRepeat.Control = (Control) this.ckeCanRepeat;
      this.lciCanRepeat.CustomizationFormText = "lciCanRepeat";
      this.lciCanRepeat.Location = new Point(0, 312);
      this.lciCanRepeat.Name = "lciCanRepeat";
      this.lciCanRepeat.Size = new Size(342, 24);
      this.lciCanRepeat.Text = "CanRepeat";
      this.lciCanRepeat.TextSize = new Size(122, 13);
      this.lciRepeatInterval.Control = (Control) this.txtRepeatInterval;
      this.lciRepeatInterval.CustomizationFormText = "lciRepeatInterval";
      this.lciRepeatInterval.Location = new Point(342, 288);
      this.lciRepeatInterval.Name = "lciRepeatInterval";
      this.lciRepeatInterval.Size = new Size(341, 24);
      this.lciRepeatInterval.Text = "RepeatInterval";
      this.lciRepeatInterval.TextSize = new Size(122, 13);
      this.lciRepeatMax.Control = (Control) this.txtRepeatMax;
      this.lciRepeatMax.CustomizationFormText = "lciRepeatMax";
      this.lciRepeatMax.Location = new Point(0, 288);
      this.lciRepeatMax.Name = "lciRepeatMax";
      this.lciRepeatMax.Size = new Size(342, 24);
      this.lciRepeatMax.Text = "RepeatMax";
      this.lciRepeatMax.TextSize = new Size(122, 13);
      this.lciRewardGP.Control = (Control) this.txtRewardGP;
      this.lciRewardGP.CustomizationFormText = "lciRewardGP";
      this.lciRewardGP.Location = new Point(342, 264);
      this.lciRewardGP.Name = "lciRewardGP";
      this.lciRewardGP.Size = new Size(341, 24);
      this.lciRewardGP.Text = "RewardGP";
      this.lciRewardGP.TextSize = new Size(122, 13);
      this.lciRewardGold.Control = (Control) this.txtRewardGold;
      this.lciRewardGold.CustomizationFormText = "lciRewardGold";
      this.lciRewardGold.Location = new Point(0, 264);
      this.lciRewardGold.Name = "lciRewardGold";
      this.lciRewardGold.Size = new Size(342, 24);
      this.lciRewardGold.Text = "RewardGold";
      this.lciRewardGold.TextSize = new Size(122, 13);
      this.lciRewardBindMoney.Control = (Control) this.txtRewardBindMoney;
      this.lciRewardBindMoney.CustomizationFormText = "lciRewardBindMoney";
      this.lciRewardBindMoney.Location = new Point(342, 240);
      this.lciRewardBindMoney.Name = "lciRewardBindMoney";
      this.lciRewardBindMoney.Size = new Size(341, 24);
      this.lciRewardBindMoney.Text = "RewardBindMoney";
      this.lciRewardBindMoney.TextSize = new Size(122, 13);
      this.lciRewardOffer.Control = (Control) this.txtRewardOffer;
      this.lciRewardOffer.CustomizationFormText = "lciRewardOffer";
      this.lciRewardOffer.Location = new Point(0, 240);
      this.lciRewardOffer.Name = "lciRewardOffer";
      this.lciRewardOffer.Size = new Size(342, 24);
      this.lciRewardOffer.Text = "RewardOffer";
      this.lciRewardOffer.TextSize = new Size(122, 13);
      this.lciRewardRiches.Control = (Control) this.txtRewardRiches;
      this.lciRewardRiches.CustomizationFormText = "lciRewardRiches";
      this.lciRewardRiches.Location = new Point(342, 216);
      this.lciRewardRiches.Name = "lciRewardRiches";
      this.lciRewardRiches.Size = new Size(341, 24);
      this.lciRewardRiches.Text = "RewardRiches";
      this.lciRewardRiches.TextSize = new Size(122, 13);
      this.lciRewardBuffID.Control = (Control) this.txtRewardBuffID;
      this.lciRewardBuffID.CustomizationFormText = "lciRewardBuffID";
      this.lciRewardBuffID.Location = new Point(0, 216);
      this.lciRewardBuffID.Name = "lciRewardBuffID";
      this.lciRewardBuffID.Size = new Size(342, 24);
      this.lciRewardBuffID.Text = "RewardBuffID";
      this.lciRewardBuffID.TextSize = new Size(122, 13);
      this.lciRewardBuffDate.Control = (Control) this.txtRewardBuffDate;
      this.lciRewardBuffDate.CustomizationFormText = "lciRewardBuffDate";
      this.lciRewardBuffDate.Location = new Point(342, 192);
      this.lciRewardBuffDate.Name = "lciRewardBuffDate";
      this.lciRewardBuffDate.Size = new Size(341, 24);
      this.lciRewardBuffDate.Text = "RewardBuffDate";
      this.lciRewardBuffDate.TextSize = new Size(122, 13);
      this.lciRewardMoney.Control = (Control) this.txtRewardMoney;
      this.lciRewardMoney.CustomizationFormText = "lciRewardMoney";
      this.lciRewardMoney.Location = new Point(0, 192);
      this.lciRewardMoney.Name = "lciRewardMoney";
      this.lciRewardMoney.Size = new Size(342, 24);
      this.lciRewardMoney.Text = "RewardMoney";
      this.lciRewardMoney.TextSize = new Size(122, 13);
      this.lciRands.Control = (Control) this.txtRands;
      this.lciRands.CustomizationFormText = "lciRands";
      this.lciRands.Location = new Point(342, 168);
      this.lciRands.Name = "lciRands";
      this.lciRands.Size = new Size(341, 24);
      this.lciRands.Text = "Rands";
      this.lciRands.TextSize = new Size(122, 13);
      this.lciRandDouble.Control = (Control) this.txtRandDouble;
      this.lciRandDouble.CustomizationFormText = "lciRandDouble";
      this.lciRandDouble.Location = new Point(0, 168);
      this.lciRandDouble.Name = "lciRandDouble";
      this.lciRandDouble.Size = new Size(342, 24);
      this.lciRandDouble.Text = "RandDouble";
      this.lciRandDouble.TextSize = new Size(122, 13);
      this.lciTimeMode.Control = (Control) this.ckeTimeMode;
      this.lciTimeMode.CustomizationFormText = "lciTimeMode";
      this.lciTimeMode.Location = new Point(342, 144);
      this.lciTimeMode.Name = "lciTimeMode";
      this.lciTimeMode.Size = new Size(341, 24);
      this.lciTimeMode.Text = "TimeMode";
      this.lciTimeMode.TextSize = new Size(122, 13);
      this.lciStartDate.Control = (Control) this.dteStartDate;
      this.lciStartDate.CustomizationFormText = "lciStartDate";
      this.lciStartDate.Location = new Point(0, 144);
      this.lciStartDate.Name = "lciStartDate";
      this.lciStartDate.Size = new Size(342, 24);
      this.lciStartDate.Text = "StartDate";
      this.lciStartDate.TextSize = new Size(122, 13);
      this.lciEndDate.Control = (Control) this.dteEndDate;
      this.lciEndDate.CustomizationFormText = "lciEndDate";
      this.lciEndDate.Location = new Point(342, 120);
      this.lciEndDate.Name = "lciEndDate";
      this.lciEndDate.Size = new Size(341, 24);
      this.lciEndDate.Text = "EndDate";
      this.lciEndDate.TextSize = new Size(122, 13);
      this.lciMapID.Control = (Control) this.txtMapID;
      this.lciMapID.CustomizationFormText = "lciMapID";
      this.lciMapID.Location = new Point(0, 120);
      this.lciMapID.Name = "lciMapID";
      this.lciMapID.Size = new Size(342, 24);
      this.lciMapID.Text = "MapID";
      this.lciMapID.TextSize = new Size(122, 13);
      this.lciAutoEquip.Control = (Control) this.ckeAutoEquip;
      this.lciAutoEquip.CustomizationFormText = "lciAutoEquip";
      this.lciAutoEquip.Location = new Point(342, 96);
      this.lciAutoEquip.Name = "lciAutoEquip";
      this.lciAutoEquip.Size = new Size(341, 24);
      this.lciAutoEquip.Text = "AutoEquip";
      this.lciAutoEquip.TextSize = new Size(122, 13);
      this.lciOneKeyFinishNeedMoney.Control = (Control) this.txtOneKeyFinishNeedMoney;
      this.lciOneKeyFinishNeedMoney.CustomizationFormText = "lciOneKeyFinishNeedMoney";
      this.lciOneKeyFinishNeedMoney.Location = new Point(0, 96);
      this.lciOneKeyFinishNeedMoney.Name = "lciOneKeyFinishNeedMoney";
      this.lciOneKeyFinishNeedMoney.Size = new Size(342, 24);
      this.lciOneKeyFinishNeedMoney.Text = "OneKeyFinishNeedMoney";
      this.lciOneKeyFinishNeedMoney.TextSize = new Size(122, 13);
      this.lciRank.Control = (Control) this.txtRank;
      this.lciRank.CustomizationFormText = "lciRank";
      this.lciRank.Location = new Point(342, 72);
      this.lciRank.Name = "lciRank";
      this.lciRank.Size = new Size(341, 24);
      this.lciRank.Text = "Rank";
      this.lciRank.TextSize = new Size(122, 13);
      this.lciStarLev.Control = (Control) this.txtStarLev;
      this.lciStarLev.CustomizationFormText = "lciStarLev";
      this.lciStarLev.Location = new Point(0, 72);
      this.lciStarLev.Name = "lciStarLev";
      this.lciStarLev.Size = new Size(342, 24);
      this.lciStarLev.Text = "StarLev";
      this.lciStarLev.TextSize = new Size(122, 13);
      this.lciNotMustCount.Control = (Control) this.txtNotMustCount;
      this.lciNotMustCount.CustomizationFormText = "lciNotMustCount";
      this.lciNotMustCount.Location = new Point(342, 48);
      this.lciNotMustCount.Name = "lciNotMustCount";
      this.lciNotMustCount.Size = new Size(341, 24);
      this.lciNotMustCount.Text = "NotMustCount";
      this.lciNotMustCount.TextSize = new Size(122, 13);
      this.lciLevel2NeedMoney.Control = (Control) this.txtLevel2NeedMoney;
      this.lciLevel2NeedMoney.CustomizationFormText = "lciLevel2NeedMoney";
      this.lciLevel2NeedMoney.Location = new Point(0, 48);
      this.lciLevel2NeedMoney.Name = "lciLevel2NeedMoney";
      this.lciLevel2NeedMoney.Size = new Size(342, 24);
      this.lciLevel2NeedMoney.Text = "Level2NeedMoney";
      this.lciLevel2NeedMoney.TextSize = new Size(122, 13);
      this.lciLevel3NeedMoney.Control = (Control) this.txtLevel3NeedMoney;
      this.lciLevel3NeedMoney.CustomizationFormText = "lciLevel3NeedMoney";
      this.lciLevel3NeedMoney.Location = new Point(342, 24);
      this.lciLevel3NeedMoney.Name = "lciLevel3NeedMoney";
      this.lciLevel3NeedMoney.Size = new Size(341, 24);
      this.lciLevel3NeedMoney.Text = "Level3NeedMoney";
      this.lciLevel3NeedMoney.TextSize = new Size(122, 13);
      this.lciLevel4NeedMoney.Control = (Control) this.txtLevel4NeedMoney;
      this.lciLevel4NeedMoney.CustomizationFormText = "lciLevel4NeedMoney";
      this.lciLevel4NeedMoney.Location = new Point(0, 24);
      this.lciLevel4NeedMoney.Name = "lciLevel4NeedMoney";
      this.lciLevel4NeedMoney.Size = new Size(342, 24);
      this.lciLevel4NeedMoney.Text = "Level4NeedMoney";
      this.lciLevel4NeedMoney.TextSize = new Size(122, 13);
      this.lciLevel5NeedMoney.Control = (Control) this.txtLevel5NeedMoney;
      this.lciLevel5NeedMoney.CustomizationFormText = "lciLevel5NeedMoney";
      this.lciLevel5NeedMoney.Location = new Point(342, 0);
      this.lciLevel5NeedMoney.Name = "lciLevel5NeedMoney";
      this.lciLevel5NeedMoney.Size = new Size(341, 24);
      this.lciLevel5NeedMoney.Text = "Level5NeedMoney";
      this.lciLevel5NeedMoney.TextSize = new Size(122, 13);
      this.btnCancel.Location = new Point(626, 484);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click_1);
      this.btnSave.Location = new Point(513, 484);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click_2);
      this.txxtQuestID.EditValue = (object) "Missão Principal";
      this.txxtQuestID.Location = new Point(479, 420);
      this.txxtQuestID.Name = "txxtQuestID";
      this.txxtQuestID.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.txxtQuestID.Properties.Items.AddRange(new object[4]
      {
        (object) "Missão Principal",
        (object) "Missão Secundária",
        (object) "Missão Diária",
        (object) "Missão de Evento"
      });
      this.txxtQuestID.Size = new Size(212, 20);
      this.txxtQuestID.StyleController = (IStyleController) this.layoutControl1;
      this.txxtQuestID.TabIndex = 2;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 519);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmQuest);
      this.Text = "Quest";
      this.Load += new EventHandler(this.FrmQuest_Load_2);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtTitle.Properties.EndInit();
      this.txtDetail.Properties.EndInit();
      this.txtObjective.Properties.EndInit();
      this.txtNeedMinLevel.Properties.EndInit();
      this.txtNeedMaxLevel.Properties.EndInit();
      this.txtPreQuestID.Properties.EndInit();
      this.txtNextQuestID.Properties.EndInit();
      this.txtIsOther.Properties.EndInit();
      this.ckeCanRepeat.Properties.EndInit();
      this.txtRepeatInterval.Properties.EndInit();
      this.txtRepeatMax.Properties.EndInit();
      this.txtRewardGP.Properties.EndInit();
      this.txtRewardGold.Properties.EndInit();
      this.txtRewardBindMoney.Properties.EndInit();
      this.txtRewardOffer.Properties.EndInit();
      this.txtRewardRiches.Properties.EndInit();
      this.txtRewardBuffID.Properties.EndInit();
      this.txtRewardBuffDate.Properties.EndInit();
      this.txtRewardMoney.Properties.EndInit();
      this.txtRands.Properties.EndInit();
      this.txtRandDouble.Properties.EndInit();
      this.ckeTimeMode.Properties.EndInit();
      this.dteStartDate.Properties.VistaTimeProperties.EndInit();
      this.dteStartDate.Properties.EndInit();
      this.dteEndDate.Properties.VistaTimeProperties.EndInit();
      this.dteEndDate.Properties.EndInit();
      this.txtMapID.Properties.EndInit();
      this.ckeAutoEquip.Properties.EndInit();
      this.txtOneKeyFinishNeedMoney.Properties.EndInit();
      this.txtRank.Properties.EndInit();
      this.txtStarLev.Properties.EndInit();
      this.txtNotMustCount.Properties.EndInit();
      this.txtLevel2NeedMoney.Properties.EndInit();
      this.txtLevel3NeedMoney.Properties.EndInit();
      this.txtLevel4NeedMoney.Properties.EndInit();
      this.txtLevel5NeedMoney.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciQuestID.EndInit();
      this.lciTitle.EndInit();
      this.lciDetail.EndInit();
      this.lciObjective.EndInit();
      this.lciNeedMinLevel.EndInit();
      this.lciNeedMaxLevel.EndInit();
      this.lciPreQuestID.EndInit();
      this.lciNextQuestID.EndInit();
      this.lciIsOther.EndInit();
      this.lciCanRepeat.EndInit();
      this.lciRepeatInterval.EndInit();
      this.lciRepeatMax.EndInit();
      this.lciRewardGP.EndInit();
      this.lciRewardGold.EndInit();
      this.lciRewardBindMoney.EndInit();
      this.lciRewardOffer.EndInit();
      this.lciRewardRiches.EndInit();
      this.lciRewardBuffID.EndInit();
      this.lciRewardBuffDate.EndInit();
      this.lciRewardMoney.EndInit();
      this.lciRands.EndInit();
      this.lciRandDouble.EndInit();
      this.lciTimeMode.EndInit();
      this.lciStartDate.EndInit();
      this.lciEndDate.EndInit();
      this.lciMapID.EndInit();
      this.lciAutoEquip.EndInit();
      this.lciOneKeyFinishNeedMoney.EndInit();
      this.lciRank.EndInit();
      this.lciStarLev.EndInit();
      this.lciNotMustCount.EndInit();
      this.lciLevel2NeedMoney.EndInit();
      this.lciLevel3NeedMoney.EndInit();
      this.lciLevel4NeedMoney.EndInit();
      this.lciLevel5NeedMoney.EndInit();
      this.txxtQuestID.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
