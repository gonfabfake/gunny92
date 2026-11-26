// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmShop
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
  public class FrmShop : XtraForm
  {
    private Shop_Info m_info;
    private bool m_bAddNew = false;
    private double m_dbID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtID;
    private LayoutControlItem lciID;
    private TextEdit txtShopID;
    private LayoutControlItem lciShopID;
    private TextEdit txtGroupID;
    private LayoutControlItem lciGroupID;
    private TextEdit txtTemplateID;
    private LayoutControlItem lciTemplateID;
    private TextEdit txtBuyType;
    private LayoutControlItem lciBuyType;
    private CheckEdit ckeIsContinue;
    private LayoutControlItem lciIsContinue;
    private TextEdit txtIsBind;
    private LayoutControlItem lciIsBind;
    private TextEdit txtIsVouch;
    private LayoutControlItem lciIsVouch;
    private TextEdit txtLabel;
    private LayoutControlItem lciLabel;
    private TextEdit txtBeat;
    private LayoutControlItem lciBeat;
    private TextEdit txtAUnit;
    private LayoutControlItem lciAUnit;
    private TextEdit txtAPrice1;
    private LayoutControlItem lciAPrice1;
    private TextEdit txtAValue1;
    private LayoutControlItem lciAValue1;
    private TextEdit txtAPrice2;
    private LayoutControlItem lciAPrice2;
    private TextEdit txtAValue2;
    private LayoutControlItem lciAValue2;
    private TextEdit txtAPrice3;
    private LayoutControlItem lciAPrice3;
    private TextEdit txtAValue3;
    private LayoutControlItem lciAValue3;
    private TextEdit txtBUnit;
    private LayoutControlItem lciBUnit;
    private TextEdit txtBPrice1;
    private LayoutControlItem lciBPrice1;
    private TextEdit txtBValue1;
    private LayoutControlItem lciBValue1;
    private TextEdit txtBPrice2;
    private LayoutControlItem lciBPrice2;
    private TextEdit txtBValue2;
    private LayoutControlItem lciBValue2;
    private TextEdit txtBPrice3;
    private LayoutControlItem lciBPrice3;
    private TextEdit txtBValue3;
    private LayoutControlItem lciBValue3;
    private TextEdit txtCUnit;
    private LayoutControlItem lciCUnit;
    private TextEdit txtCPrice1;
    private LayoutControlItem lciCPrice1;
    private TextEdit txtCValue1;
    private LayoutControlItem lciCValue1;
    private TextEdit txtCPrice2;
    private LayoutControlItem lciCPrice2;
    private TextEdit txtCValue2;
    private LayoutControlItem lciCValue2;
    private TextEdit txtCPrice3;
    private LayoutControlItem lciCPrice3;
    private TextEdit txtSort;
    private LayoutControlItem lciSort;
    private TextEdit txtCValue3;
    private LayoutControlItem lciCValue3;
    private CheckEdit ckeIsCheap;
    private LayoutControlItem lciIsCheap;
    private TextEdit txtLimitCount;
    private LayoutControlItem lciLimitCount;
    private DateEdit dteStartDate;
    private LayoutControlItem lciStartDate;
    private DateEdit dteEndDate;
    private LayoutControlItem lciEndDate;

    public FrmShop()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmShop(double _dbID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_dbID = _dbID;
    }

    private void FrmShop_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      this.LoadData();
      if (!(Form1.Lang == "eng"))
        return;
      this.btnCancel.Text = "Close";
      this.btnSave.Text = "Save";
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
      this.m_info = !this.m_bAddNew ? new Shop_Info(this.m_dbID) : new Shop_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Shop_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

    private void btnSave_Click_1(object sender, EventArgs e)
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
      this.txtShopID = new TextEdit();
      this.txtGroupID = new TextEdit();
      this.txtTemplateID = new TextEdit();
      this.txtBuyType = new TextEdit();
      this.ckeIsContinue = new CheckEdit();
      this.txtIsBind = new TextEdit();
      this.txtIsVouch = new TextEdit();
      this.txtLabel = new TextEdit();
      this.txtBeat = new TextEdit();
      this.txtAUnit = new TextEdit();
      this.txtAPrice1 = new TextEdit();
      this.txtAValue1 = new TextEdit();
      this.txtAPrice2 = new TextEdit();
      this.txtAValue2 = new TextEdit();
      this.txtAPrice3 = new TextEdit();
      this.txtAValue3 = new TextEdit();
      this.txtBUnit = new TextEdit();
      this.txtBPrice1 = new TextEdit();
      this.txtBValue1 = new TextEdit();
      this.txtBPrice2 = new TextEdit();
      this.txtBValue2 = new TextEdit();
      this.txtBPrice3 = new TextEdit();
      this.txtBValue3 = new TextEdit();
      this.txtCUnit = new TextEdit();
      this.txtCPrice1 = new TextEdit();
      this.txtCValue1 = new TextEdit();
      this.txtCPrice2 = new TextEdit();
      this.txtCValue2 = new TextEdit();
      this.txtCPrice3 = new TextEdit();
      this.txtSort = new TextEdit();
      this.txtCValue3 = new TextEdit();
      this.ckeIsCheap = new CheckEdit();
      this.txtLimitCount = new TextEdit();
      this.dteStartDate = new DateEdit();
      this.dteEndDate = new DateEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciGroupID = new LayoutControlItem();
      this.lciBuyType = new LayoutControlItem();
      this.lciIsBind = new LayoutControlItem();
      this.lciLabel = new LayoutControlItem();
      this.lciAUnit = new LayoutControlItem();
      this.lciAValue1 = new LayoutControlItem();
      this.lciAValue2 = new LayoutControlItem();
      this.lciAValue3 = new LayoutControlItem();
      this.lciBPrice1 = new LayoutControlItem();
      this.lciBPrice2 = new LayoutControlItem();
      this.lciBPrice3 = new LayoutControlItem();
      this.lciCUnit = new LayoutControlItem();
      this.lciCValue1 = new LayoutControlItem();
      this.lciCValue2 = new LayoutControlItem();
      this.lciSort = new LayoutControlItem();
      this.lciIsCheap = new LayoutControlItem();
      this.lciStartDate = new LayoutControlItem();
      this.lciEndDate = new LayoutControlItem();
      this.lciLimitCount = new LayoutControlItem();
      this.lciCValue3 = new LayoutControlItem();
      this.lciCPrice3 = new LayoutControlItem();
      this.lciCPrice2 = new LayoutControlItem();
      this.lciCPrice1 = new LayoutControlItem();
      this.lciBValue3 = new LayoutControlItem();
      this.lciBValue2 = new LayoutControlItem();
      this.lciBValue1 = new LayoutControlItem();
      this.lciBUnit = new LayoutControlItem();
      this.lciAPrice3 = new LayoutControlItem();
      this.lciAPrice2 = new LayoutControlItem();
      this.lciAPrice1 = new LayoutControlItem();
      this.lciBeat = new LayoutControlItem();
      this.lciIsVouch = new LayoutControlItem();
      this.lciIsContinue = new LayoutControlItem();
      this.lciTemplateID = new LayoutControlItem();
      this.lciShopID = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtShopID.Properties.BeginInit();
      this.txtGroupID.Properties.BeginInit();
      this.txtTemplateID.Properties.BeginInit();
      this.txtBuyType.Properties.BeginInit();
      this.ckeIsContinue.Properties.BeginInit();
      this.txtIsBind.Properties.BeginInit();
      this.txtIsVouch.Properties.BeginInit();
      this.txtLabel.Properties.BeginInit();
      this.txtBeat.Properties.BeginInit();
      this.txtAUnit.Properties.BeginInit();
      this.txtAPrice1.Properties.BeginInit();
      this.txtAValue1.Properties.BeginInit();
      this.txtAPrice2.Properties.BeginInit();
      this.txtAValue2.Properties.BeginInit();
      this.txtAPrice3.Properties.BeginInit();
      this.txtAValue3.Properties.BeginInit();
      this.txtBUnit.Properties.BeginInit();
      this.txtBPrice1.Properties.BeginInit();
      this.txtBValue1.Properties.BeginInit();
      this.txtBPrice2.Properties.BeginInit();
      this.txtBValue2.Properties.BeginInit();
      this.txtBPrice3.Properties.BeginInit();
      this.txtBValue3.Properties.BeginInit();
      this.txtCUnit.Properties.BeginInit();
      this.txtCPrice1.Properties.BeginInit();
      this.txtCValue1.Properties.BeginInit();
      this.txtCPrice2.Properties.BeginInit();
      this.txtCValue2.Properties.BeginInit();
      this.txtCPrice3.Properties.BeginInit();
      this.txtSort.Properties.BeginInit();
      this.txtCValue3.Properties.BeginInit();
      this.ckeIsCheap.Properties.BeginInit();
      this.txtLimitCount.Properties.BeginInit();
      this.dteStartDate.Properties.VistaTimeProperties.BeginInit();
      this.dteStartDate.Properties.BeginInit();
      this.dteEndDate.Properties.VistaTimeProperties.BeginInit();
      this.dteEndDate.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciGroupID.BeginInit();
      this.lciBuyType.BeginInit();
      this.lciIsBind.BeginInit();
      this.lciLabel.BeginInit();
      this.lciAUnit.BeginInit();
      this.lciAValue1.BeginInit();
      this.lciAValue2.BeginInit();
      this.lciAValue3.BeginInit();
      this.lciBPrice1.BeginInit();
      this.lciBPrice2.BeginInit();
      this.lciBPrice3.BeginInit();
      this.lciCUnit.BeginInit();
      this.lciCValue1.BeginInit();
      this.lciCValue2.BeginInit();
      this.lciSort.BeginInit();
      this.lciIsCheap.BeginInit();
      this.lciStartDate.BeginInit();
      this.lciEndDate.BeginInit();
      this.lciLimitCount.BeginInit();
      this.lciCValue3.BeginInit();
      this.lciCPrice3.BeginInit();
      this.lciCPrice2.BeginInit();
      this.lciCPrice1.BeginInit();
      this.lciBValue3.BeginInit();
      this.lciBValue2.BeginInit();
      this.lciBValue1.BeginInit();
      this.lciBUnit.BeginInit();
      this.lciAPrice3.BeginInit();
      this.lciAPrice2.BeginInit();
      this.lciAPrice1.BeginInit();
      this.lciBeat.BeginInit();
      this.lciIsVouch.BeginInit();
      this.lciIsContinue.BeginInit();
      this.lciTemplateID.BeginInit();
      this.lciShopID.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 481);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtShopID);
      this.layoutControl1.Controls.Add((Control) this.txtGroupID);
      this.layoutControl1.Controls.Add((Control) this.txtTemplateID);
      this.layoutControl1.Controls.Add((Control) this.txtBuyType);
      this.layoutControl1.Controls.Add((Control) this.ckeIsContinue);
      this.layoutControl1.Controls.Add((Control) this.txtIsBind);
      this.layoutControl1.Controls.Add((Control) this.txtIsVouch);
      this.layoutControl1.Controls.Add((Control) this.txtLabel);
      this.layoutControl1.Controls.Add((Control) this.txtBeat);
      this.layoutControl1.Controls.Add((Control) this.txtAUnit);
      this.layoutControl1.Controls.Add((Control) this.txtAPrice1);
      this.layoutControl1.Controls.Add((Control) this.txtAValue1);
      this.layoutControl1.Controls.Add((Control) this.txtAPrice2);
      this.layoutControl1.Controls.Add((Control) this.txtAValue2);
      this.layoutControl1.Controls.Add((Control) this.txtAPrice3);
      this.layoutControl1.Controls.Add((Control) this.txtAValue3);
      this.layoutControl1.Controls.Add((Control) this.txtBUnit);
      this.layoutControl1.Controls.Add((Control) this.txtBPrice1);
      this.layoutControl1.Controls.Add((Control) this.txtBValue1);
      this.layoutControl1.Controls.Add((Control) this.txtBPrice2);
      this.layoutControl1.Controls.Add((Control) this.txtBValue2);
      this.layoutControl1.Controls.Add((Control) this.txtBPrice3);
      this.layoutControl1.Controls.Add((Control) this.txtBValue3);
      this.layoutControl1.Controls.Add((Control) this.txtCUnit);
      this.layoutControl1.Controls.Add((Control) this.txtCPrice1);
      this.layoutControl1.Controls.Add((Control) this.txtCValue1);
      this.layoutControl1.Controls.Add((Control) this.txtCPrice2);
      this.layoutControl1.Controls.Add((Control) this.txtCValue2);
      this.layoutControl1.Controls.Add((Control) this.txtCPrice3);
      this.layoutControl1.Controls.Add((Control) this.txtSort);
      this.layoutControl1.Controls.Add((Control) this.txtCValue3);
      this.layoutControl1.Controls.Add((Control) this.ckeIsCheap);
      this.layoutControl1.Controls.Add((Control) this.txtLimitCount);
      this.layoutControl1.Controls.Add((Control) this.dteStartDate);
      this.layoutControl1.Controls.Add((Control) this.dteEndDate);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 457);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(70, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(280, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtShopID.Location = new Point(411, 420);
      this.txtShopID.Name = "txtShopID";
      this.txtShopID.Size = new Size(280, 20);
      this.txtShopID.StyleController = (IStyleController) this.layoutControl1;
      this.txtShopID.TabIndex = 2;
      this.txtGroupID.Location = new Point(70, 420);
      this.txtGroupID.Name = "txtGroupID";
      this.txtGroupID.Size = new Size(279, 20);
      this.txtGroupID.StyleController = (IStyleController) this.layoutControl1;
      this.txtGroupID.TabIndex = 3;
      this.txtTemplateID.Location = new Point(411, 396);
      this.txtTemplateID.Name = "txtTemplateID";
      this.txtTemplateID.Size = new Size(280, 20);
      this.txtTemplateID.StyleController = (IStyleController) this.layoutControl1;
      this.txtTemplateID.TabIndex = 4;
      this.txtBuyType.Location = new Point(70, 396);
      this.txtBuyType.Name = "txtBuyType";
      this.txtBuyType.Size = new Size(279, 20);
      this.txtBuyType.StyleController = (IStyleController) this.layoutControl1;
      this.txtBuyType.TabIndex = 5;
      this.ckeIsContinue.Location = new Point(411, 372);
      this.ckeIsContinue.Name = "ckeIsContinue";
      this.ckeIsContinue.Properties.Caption = "IsContinue";
      this.ckeIsContinue.Size = new Size(280, 19);
      this.ckeIsContinue.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsContinue.TabIndex = 6;
      this.txtIsBind.Location = new Point(70, 372);
      this.txtIsBind.Name = "txtIsBind";
      this.txtIsBind.Size = new Size(279, 20);
      this.txtIsBind.StyleController = (IStyleController) this.layoutControl1;
      this.txtIsBind.TabIndex = 7;
      this.txtIsVouch.Location = new Point(412, 348);
      this.txtIsVouch.Name = "txtIsVouch";
      this.txtIsVouch.Size = new Size(279, 20);
      this.txtIsVouch.StyleController = (IStyleController) this.layoutControl1;
      this.txtIsVouch.TabIndex = 8;
      this.txtLabel.Location = new Point(70, 348);
      this.txtLabel.Name = "txtLabel";
      this.txtLabel.Size = new Size(280, 20);
      this.txtLabel.StyleController = (IStyleController) this.layoutControl1;
      this.txtLabel.TabIndex = 9;
      this.txtBeat.Location = new Point(412, 324);
      this.txtBeat.Name = "txtBeat";
      this.txtBeat.Size = new Size(279, 20);
      this.txtBeat.StyleController = (IStyleController) this.layoutControl1;
      this.txtBeat.TabIndex = 10;
      this.txtAUnit.Location = new Point(70, 324);
      this.txtAUnit.Name = "txtAUnit";
      this.txtAUnit.Size = new Size(280, 20);
      this.txtAUnit.StyleController = (IStyleController) this.layoutControl1;
      this.txtAUnit.TabIndex = 11;
      this.txtAPrice1.Location = new Point(412, 300);
      this.txtAPrice1.Name = "txtAPrice1";
      this.txtAPrice1.Size = new Size(279, 20);
      this.txtAPrice1.StyleController = (IStyleController) this.layoutControl1;
      this.txtAPrice1.TabIndex = 12;
      this.txtAValue1.Location = new Point(70, 300);
      this.txtAValue1.Name = "txtAValue1";
      this.txtAValue1.Size = new Size(280, 20);
      this.txtAValue1.StyleController = (IStyleController) this.layoutControl1;
      this.txtAValue1.TabIndex = 13;
      this.txtAPrice2.Location = new Point(412, 276);
      this.txtAPrice2.Name = "txtAPrice2";
      this.txtAPrice2.Size = new Size(279, 20);
      this.txtAPrice2.StyleController = (IStyleController) this.layoutControl1;
      this.txtAPrice2.TabIndex = 14;
      this.txtAValue2.Location = new Point(70, 276);
      this.txtAValue2.Name = "txtAValue2";
      this.txtAValue2.Size = new Size(280, 20);
      this.txtAValue2.StyleController = (IStyleController) this.layoutControl1;
      this.txtAValue2.TabIndex = 15;
      this.txtAPrice3.Location = new Point(412, 252);
      this.txtAPrice3.Name = "txtAPrice3";
      this.txtAPrice3.Size = new Size(279, 20);
      this.txtAPrice3.StyleController = (IStyleController) this.layoutControl1;
      this.txtAPrice3.TabIndex = 16;
      this.txtAValue3.Location = new Point(70, 252);
      this.txtAValue3.Name = "txtAValue3";
      this.txtAValue3.Size = new Size(280, 20);
      this.txtAValue3.StyleController = (IStyleController) this.layoutControl1;
      this.txtAValue3.TabIndex = 17;
      this.txtBUnit.Location = new Point(412, 228);
      this.txtBUnit.Name = "txtBUnit";
      this.txtBUnit.Size = new Size(279, 20);
      this.txtBUnit.StyleController = (IStyleController) this.layoutControl1;
      this.txtBUnit.TabIndex = 18;
      this.txtBPrice1.Location = new Point(70, 228);
      this.txtBPrice1.Name = "txtBPrice1";
      this.txtBPrice1.Size = new Size(280, 20);
      this.txtBPrice1.StyleController = (IStyleController) this.layoutControl1;
      this.txtBPrice1.TabIndex = 19;
      this.txtBValue1.Location = new Point(412, 204);
      this.txtBValue1.Name = "txtBValue1";
      this.txtBValue1.Size = new Size(279, 20);
      this.txtBValue1.StyleController = (IStyleController) this.layoutControl1;
      this.txtBValue1.TabIndex = 20;
      this.txtBPrice2.Location = new Point(70, 204);
      this.txtBPrice2.Name = "txtBPrice2";
      this.txtBPrice2.Size = new Size(280, 20);
      this.txtBPrice2.StyleController = (IStyleController) this.layoutControl1;
      this.txtBPrice2.TabIndex = 21;
      this.txtBValue2.Location = new Point(412, 180);
      this.txtBValue2.Name = "txtBValue2";
      this.txtBValue2.Size = new Size(279, 20);
      this.txtBValue2.StyleController = (IStyleController) this.layoutControl1;
      this.txtBValue2.TabIndex = 22;
      this.txtBPrice3.Location = new Point(70, 180);
      this.txtBPrice3.Name = "txtBPrice3";
      this.txtBPrice3.Size = new Size(280, 20);
      this.txtBPrice3.StyleController = (IStyleController) this.layoutControl1;
      this.txtBPrice3.TabIndex = 23;
      this.txtBValue3.Location = new Point(412, 156);
      this.txtBValue3.Name = "txtBValue3";
      this.txtBValue3.Size = new Size(279, 20);
      this.txtBValue3.StyleController = (IStyleController) this.layoutControl1;
      this.txtBValue3.TabIndex = 24;
      this.txtCUnit.Location = new Point(70, 156);
      this.txtCUnit.Name = "txtCUnit";
      this.txtCUnit.Size = new Size(280, 20);
      this.txtCUnit.StyleController = (IStyleController) this.layoutControl1;
      this.txtCUnit.TabIndex = 25;
      this.txtCPrice1.Location = new Point(412, 132);
      this.txtCPrice1.Name = "txtCPrice1";
      this.txtCPrice1.Size = new Size(279, 20);
      this.txtCPrice1.StyleController = (IStyleController) this.layoutControl1;
      this.txtCPrice1.TabIndex = 26;
      this.txtCValue1.Location = new Point(70, 132);
      this.txtCValue1.Name = "txtCValue1";
      this.txtCValue1.Size = new Size(280, 20);
      this.txtCValue1.StyleController = (IStyleController) this.layoutControl1;
      this.txtCValue1.TabIndex = 27;
      this.txtCPrice2.Location = new Point(412, 108);
      this.txtCPrice2.Name = "txtCPrice2";
      this.txtCPrice2.Size = new Size(279, 20);
      this.txtCPrice2.StyleController = (IStyleController) this.layoutControl1;
      this.txtCPrice2.TabIndex = 28;
      this.txtCValue2.Location = new Point(70, 108);
      this.txtCValue2.Name = "txtCValue2";
      this.txtCValue2.Size = new Size(280, 20);
      this.txtCValue2.StyleController = (IStyleController) this.layoutControl1;
      this.txtCValue2.TabIndex = 29;
      this.txtCPrice3.Location = new Point(412, 84);
      this.txtCPrice3.Name = "txtCPrice3";
      this.txtCPrice3.Size = new Size(279, 20);
      this.txtCPrice3.StyleController = (IStyleController) this.layoutControl1;
      this.txtCPrice3.TabIndex = 30;
      this.txtSort.Location = new Point(70, 84);
      this.txtSort.Name = "txtSort";
      this.txtSort.Size = new Size(280, 20);
      this.txtSort.StyleController = (IStyleController) this.layoutControl1;
      this.txtSort.TabIndex = 31;
      this.txtCValue3.Location = new Point(412, 60);
      this.txtCValue3.Name = "txtCValue3";
      this.txtCValue3.Size = new Size(279, 20);
      this.txtCValue3.StyleController = (IStyleController) this.layoutControl1;
      this.txtCValue3.TabIndex = 32;
      this.ckeIsCheap.Location = new Point(70, 60);
      this.ckeIsCheap.Name = "ckeIsCheap";
      this.ckeIsCheap.Properties.Caption = "IsCheap";
      this.ckeIsCheap.Size = new Size(280, 19);
      this.ckeIsCheap.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsCheap.TabIndex = 33;
      this.txtLimitCount.Location = new Point(412, 36);
      this.txtLimitCount.Name = "txtLimitCount";
      this.txtLimitCount.Size = new Size(279, 20);
      this.txtLimitCount.StyleController = (IStyleController) this.layoutControl1;
      this.txtLimitCount.TabIndex = 34;
      this.dteStartDate.EditValue = (object) null;
      this.dteStartDate.Location = new Point(70, 36);
      this.dteStartDate.Name = "dteStartDate";
      this.dteStartDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteStartDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteStartDate.Size = new Size(280, 20);
      this.dteStartDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteStartDate.TabIndex = 35;
      this.dteEndDate.EditValue = (object) null;
      this.dteEndDate.Location = new Point(412, 12);
      this.dteEndDate.Name = "dteEndDate";
      this.dteEndDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteEndDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteEndDate.Size = new Size(279, 20);
      this.dteEndDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteEndDate.TabIndex = 36;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[36]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciGroupID,
        (BaseLayoutItem) this.lciBuyType,
        (BaseLayoutItem) this.lciIsBind,
        (BaseLayoutItem) this.lciLabel,
        (BaseLayoutItem) this.lciAUnit,
        (BaseLayoutItem) this.lciAValue1,
        (BaseLayoutItem) this.lciAValue2,
        (BaseLayoutItem) this.lciAValue3,
        (BaseLayoutItem) this.lciBPrice1,
        (BaseLayoutItem) this.lciBPrice2,
        (BaseLayoutItem) this.lciBPrice3,
        (BaseLayoutItem) this.lciCUnit,
        (BaseLayoutItem) this.lciCValue1,
        (BaseLayoutItem) this.lciCValue2,
        (BaseLayoutItem) this.lciSort,
        (BaseLayoutItem) this.lciIsCheap,
        (BaseLayoutItem) this.lciStartDate,
        (BaseLayoutItem) this.lciEndDate,
        (BaseLayoutItem) this.lciLimitCount,
        (BaseLayoutItem) this.lciCValue3,
        (BaseLayoutItem) this.lciCPrice3,
        (BaseLayoutItem) this.lciCPrice2,
        (BaseLayoutItem) this.lciCPrice1,
        (BaseLayoutItem) this.lciBValue3,
        (BaseLayoutItem) this.lciBValue2,
        (BaseLayoutItem) this.lciBValue1,
        (BaseLayoutItem) this.lciBUnit,
        (BaseLayoutItem) this.lciAPrice3,
        (BaseLayoutItem) this.lciAPrice2,
        (BaseLayoutItem) this.lciAPrice1,
        (BaseLayoutItem) this.lciBeat,
        (BaseLayoutItem) this.lciIsVouch,
        (BaseLayoutItem) this.lciIsContinue,
        (BaseLayoutItem) this.lciTemplateID,
        (BaseLayoutItem) this.lciShopID
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 457);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(342, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(55, 13);
      this.lciGroupID.Control = (Control) this.txtGroupID;
      this.lciGroupID.CustomizationFormText = "lciGroupID";
      this.lciGroupID.Location = new Point(0, 408);
      this.lciGroupID.Name = "lciGroupID";
      this.lciGroupID.Size = new Size(341, 29);
      this.lciGroupID.Text = "GroupID";
      this.lciGroupID.TextSize = new Size(55, 13);
      this.lciBuyType.Control = (Control) this.txtBuyType;
      this.lciBuyType.CustomizationFormText = "lciBuyType";
      this.lciBuyType.Location = new Point(0, 384);
      this.lciBuyType.Name = "lciBuyType";
      this.lciBuyType.Size = new Size(341, 24);
      this.lciBuyType.Text = "BuyType";
      this.lciBuyType.TextSize = new Size(55, 13);
      this.lciIsBind.Control = (Control) this.txtIsBind;
      this.lciIsBind.CustomizationFormText = "lciIsBind";
      this.lciIsBind.Location = new Point(0, 360);
      this.lciIsBind.Name = "lciIsBind";
      this.lciIsBind.Size = new Size(341, 24);
      this.lciIsBind.Text = "IsBind";
      this.lciIsBind.TextSize = new Size(55, 13);
      this.lciLabel.Control = (Control) this.txtLabel;
      this.lciLabel.CustomizationFormText = "lciLabel";
      this.lciLabel.Location = new Point(0, 336);
      this.lciLabel.Name = "lciLabel";
      this.lciLabel.Size = new Size(342, 24);
      this.lciLabel.Text = "Label";
      this.lciLabel.TextSize = new Size(55, 13);
      this.lciAUnit.Control = (Control) this.txtAUnit;
      this.lciAUnit.CustomizationFormText = "lciAUnit";
      this.lciAUnit.Location = new Point(0, 312);
      this.lciAUnit.Name = "lciAUnit";
      this.lciAUnit.Size = new Size(342, 24);
      this.lciAUnit.Text = "AUnit";
      this.lciAUnit.TextSize = new Size(55, 13);
      this.lciAValue1.Control = (Control) this.txtAValue1;
      this.lciAValue1.CustomizationFormText = "lciAValue1";
      this.lciAValue1.Location = new Point(0, 288);
      this.lciAValue1.Name = "lciAValue1";
      this.lciAValue1.Size = new Size(342, 24);
      this.lciAValue1.Text = "AValue1";
      this.lciAValue1.TextSize = new Size(55, 13);
      this.lciAValue2.Control = (Control) this.txtAValue2;
      this.lciAValue2.CustomizationFormText = "lciAValue2";
      this.lciAValue2.Location = new Point(0, 264);
      this.lciAValue2.Name = "lciAValue2";
      this.lciAValue2.Size = new Size(342, 24);
      this.lciAValue2.Text = "AValue2";
      this.lciAValue2.TextSize = new Size(55, 13);
      this.lciAValue3.Control = (Control) this.txtAValue3;
      this.lciAValue3.CustomizationFormText = "lciAValue3";
      this.lciAValue3.Location = new Point(0, 240);
      this.lciAValue3.Name = "lciAValue3";
      this.lciAValue3.Size = new Size(342, 24);
      this.lciAValue3.Text = "AValue3";
      this.lciAValue3.TextSize = new Size(55, 13);
      this.lciBPrice1.Control = (Control) this.txtBPrice1;
      this.lciBPrice1.CustomizationFormText = "lciBPrice1";
      this.lciBPrice1.Location = new Point(0, 216);
      this.lciBPrice1.Name = "lciBPrice1";
      this.lciBPrice1.Size = new Size(342, 24);
      this.lciBPrice1.Text = "BPrice1";
      this.lciBPrice1.TextSize = new Size(55, 13);
      this.lciBPrice2.Control = (Control) this.txtBPrice2;
      this.lciBPrice2.CustomizationFormText = "lciBPrice2";
      this.lciBPrice2.Location = new Point(0, 192);
      this.lciBPrice2.Name = "lciBPrice2";
      this.lciBPrice2.Size = new Size(342, 24);
      this.lciBPrice2.Text = "BPrice2";
      this.lciBPrice2.TextSize = new Size(55, 13);
      this.lciBPrice3.Control = (Control) this.txtBPrice3;
      this.lciBPrice3.CustomizationFormText = "lciBPrice3";
      this.lciBPrice3.Location = new Point(0, 168);
      this.lciBPrice3.Name = "lciBPrice3";
      this.lciBPrice3.Size = new Size(342, 24);
      this.lciBPrice3.Text = "BPrice3";
      this.lciBPrice3.TextSize = new Size(55, 13);
      this.lciCUnit.Control = (Control) this.txtCUnit;
      this.lciCUnit.CustomizationFormText = "lciCUnit";
      this.lciCUnit.Location = new Point(0, 144);
      this.lciCUnit.Name = "lciCUnit";
      this.lciCUnit.Size = new Size(342, 24);
      this.lciCUnit.Text = "CUnit";
      this.lciCUnit.TextSize = new Size(55, 13);
      this.lciCValue1.Control = (Control) this.txtCValue1;
      this.lciCValue1.CustomizationFormText = "lciCValue1";
      this.lciCValue1.Location = new Point(0, 120);
      this.lciCValue1.Name = "lciCValue1";
      this.lciCValue1.Size = new Size(342, 24);
      this.lciCValue1.Text = "CValue1";
      this.lciCValue1.TextSize = new Size(55, 13);
      this.lciCValue2.Control = (Control) this.txtCValue2;
      this.lciCValue2.CustomizationFormText = "lciCValue2";
      this.lciCValue2.Location = new Point(0, 96);
      this.lciCValue2.Name = "lciCValue2";
      this.lciCValue2.Size = new Size(342, 24);
      this.lciCValue2.Text = "CValue2";
      this.lciCValue2.TextSize = new Size(55, 13);
      this.lciSort.Control = (Control) this.txtSort;
      this.lciSort.CustomizationFormText = "lciSort";
      this.lciSort.Location = new Point(0, 72);
      this.lciSort.Name = "lciSort";
      this.lciSort.Size = new Size(342, 24);
      this.lciSort.Text = "Sort";
      this.lciSort.TextSize = new Size(55, 13);
      this.lciIsCheap.Control = (Control) this.ckeIsCheap;
      this.lciIsCheap.CustomizationFormText = "lciIsCheap";
      this.lciIsCheap.Location = new Point(0, 48);
      this.lciIsCheap.Name = "lciIsCheap";
      this.lciIsCheap.Size = new Size(342, 24);
      this.lciIsCheap.Text = "IsCheap";
      this.lciIsCheap.TextSize = new Size(55, 13);
      this.lciStartDate.Control = (Control) this.dteStartDate;
      this.lciStartDate.CustomizationFormText = "lciStartDate";
      this.lciStartDate.Location = new Point(0, 24);
      this.lciStartDate.Name = "lciStartDate";
      this.lciStartDate.Size = new Size(342, 24);
      this.lciStartDate.Text = "StartDate";
      this.lciStartDate.TextSize = new Size(55, 13);
      this.lciEndDate.Control = (Control) this.dteEndDate;
      this.lciEndDate.CustomizationFormText = "lciEndDate";
      this.lciEndDate.Location = new Point(342, 0);
      this.lciEndDate.Name = "lciEndDate";
      this.lciEndDate.Size = new Size(341, 24);
      this.lciEndDate.Text = "EndDate";
      this.lciEndDate.TextSize = new Size(55, 13);
      this.lciLimitCount.Control = (Control) this.txtLimitCount;
      this.lciLimitCount.CustomizationFormText = "lciLimitCount";
      this.lciLimitCount.Location = new Point(342, 24);
      this.lciLimitCount.Name = "lciLimitCount";
      this.lciLimitCount.Size = new Size(341, 24);
      this.lciLimitCount.Text = "LimitCount";
      this.lciLimitCount.TextSize = new Size(55, 13);
      this.lciCValue3.Control = (Control) this.txtCValue3;
      this.lciCValue3.CustomizationFormText = "lciCValue3";
      this.lciCValue3.Location = new Point(342, 48);
      this.lciCValue3.Name = "lciCValue3";
      this.lciCValue3.Size = new Size(341, 24);
      this.lciCValue3.Text = "CValue3";
      this.lciCValue3.TextSize = new Size(55, 13);
      this.lciCPrice3.Control = (Control) this.txtCPrice3;
      this.lciCPrice3.CustomizationFormText = "lciCPrice3";
      this.lciCPrice3.Location = new Point(342, 72);
      this.lciCPrice3.Name = "lciCPrice3";
      this.lciCPrice3.Size = new Size(341, 24);
      this.lciCPrice3.Text = "CPrice3";
      this.lciCPrice3.TextSize = new Size(55, 13);
      this.lciCPrice2.Control = (Control) this.txtCPrice2;
      this.lciCPrice2.CustomizationFormText = "lciCPrice2";
      this.lciCPrice2.Location = new Point(342, 96);
      this.lciCPrice2.Name = "lciCPrice2";
      this.lciCPrice2.Size = new Size(341, 24);
      this.lciCPrice2.Text = "CPrice2";
      this.lciCPrice2.TextSize = new Size(55, 13);
      this.lciCPrice1.Control = (Control) this.txtCPrice1;
      this.lciCPrice1.CustomizationFormText = "lciCPrice1";
      this.lciCPrice1.Location = new Point(342, 120);
      this.lciCPrice1.Name = "lciCPrice1";
      this.lciCPrice1.Size = new Size(341, 24);
      this.lciCPrice1.Text = "CPrice1";
      this.lciCPrice1.TextSize = new Size(55, 13);
      this.lciBValue3.Control = (Control) this.txtBValue3;
      this.lciBValue3.CustomizationFormText = "lciBValue3";
      this.lciBValue3.Location = new Point(342, 144);
      this.lciBValue3.Name = "lciBValue3";
      this.lciBValue3.Size = new Size(341, 24);
      this.lciBValue3.Text = "BValue3";
      this.lciBValue3.TextSize = new Size(55, 13);
      this.lciBValue2.Control = (Control) this.txtBValue2;
      this.lciBValue2.CustomizationFormText = "lciBValue2";
      this.lciBValue2.Location = new Point(342, 168);
      this.lciBValue2.Name = "lciBValue2";
      this.lciBValue2.Size = new Size(341, 24);
      this.lciBValue2.Text = "BValue2";
      this.lciBValue2.TextSize = new Size(55, 13);
      this.lciBValue1.Control = (Control) this.txtBValue1;
      this.lciBValue1.CustomizationFormText = "lciBValue1";
      this.lciBValue1.Location = new Point(342, 192);
      this.lciBValue1.Name = "lciBValue1";
      this.lciBValue1.Size = new Size(341, 24);
      this.lciBValue1.Text = "BValue1";
      this.lciBValue1.TextSize = new Size(55, 13);
      this.lciBUnit.Control = (Control) this.txtBUnit;
      this.lciBUnit.CustomizationFormText = "lciBUnit";
      this.lciBUnit.Location = new Point(342, 216);
      this.lciBUnit.Name = "lciBUnit";
      this.lciBUnit.Size = new Size(341, 24);
      this.lciBUnit.Text = "BUnit";
      this.lciBUnit.TextSize = new Size(55, 13);
      this.lciAPrice3.Control = (Control) this.txtAPrice3;
      this.lciAPrice3.CustomizationFormText = "lciAPrice3";
      this.lciAPrice3.Location = new Point(342, 240);
      this.lciAPrice3.Name = "lciAPrice3";
      this.lciAPrice3.Size = new Size(341, 24);
      this.lciAPrice3.Text = "APrice3";
      this.lciAPrice3.TextSize = new Size(55, 13);
      this.lciAPrice2.Control = (Control) this.txtAPrice2;
      this.lciAPrice2.CustomizationFormText = "lciAPrice2";
      this.lciAPrice2.Location = new Point(342, 264);
      this.lciAPrice2.Name = "lciAPrice2";
      this.lciAPrice2.Size = new Size(341, 24);
      this.lciAPrice2.Text = "APrice2";
      this.lciAPrice2.TextSize = new Size(55, 13);
      this.lciAPrice1.Control = (Control) this.txtAPrice1;
      this.lciAPrice1.CustomizationFormText = "lciAPrice1";
      this.lciAPrice1.Location = new Point(342, 288);
      this.lciAPrice1.Name = "lciAPrice1";
      this.lciAPrice1.Size = new Size(341, 24);
      this.lciAPrice1.Text = "APrice1";
      this.lciAPrice1.TextSize = new Size(55, 13);
      this.lciBeat.Control = (Control) this.txtBeat;
      this.lciBeat.CustomizationFormText = "lciBeat";
      this.lciBeat.Location = new Point(342, 312);
      this.lciBeat.Name = "lciBeat";
      this.lciBeat.Size = new Size(341, 24);
      this.lciBeat.Text = "Beat";
      this.lciBeat.TextSize = new Size(55, 13);
      this.lciIsVouch.Control = (Control) this.txtIsVouch;
      this.lciIsVouch.CustomizationFormText = "lciIsVouch";
      this.lciIsVouch.Location = new Point(342, 336);
      this.lciIsVouch.Name = "lciIsVouch";
      this.lciIsVouch.Size = new Size(341, 24);
      this.lciIsVouch.Text = "IsVouch";
      this.lciIsVouch.TextSize = new Size(55, 13);
      this.lciIsContinue.Control = (Control) this.ckeIsContinue;
      this.lciIsContinue.CustomizationFormText = "lciIsContinue";
      this.lciIsContinue.Location = new Point(341, 360);
      this.lciIsContinue.Name = "lciIsContinue";
      this.lciIsContinue.Size = new Size(342, 24);
      this.lciIsContinue.Text = "IsContinue";
      this.lciIsContinue.TextSize = new Size(55, 13);
      this.lciTemplateID.Control = (Control) this.txtTemplateID;
      this.lciTemplateID.CustomizationFormText = "lciTemplateID";
      this.lciTemplateID.Location = new Point(341, 384);
      this.lciTemplateID.Name = "lciTemplateID";
      this.lciTemplateID.Size = new Size(342, 24);
      this.lciTemplateID.Text = "TemplateID";
      this.lciTemplateID.TextSize = new Size(55, 13);
      this.lciShopID.Control = (Control) this.txtShopID;
      this.lciShopID.CustomizationFormText = "lciShopID";
      this.lciShopID.Location = new Point(341, 408);
      this.lciShopID.Name = "lciShopID";
      this.lciShopID.Size = new Size(342, 29);
      this.lciShopID.Text = "ShopID";
      this.lciShopID.TextSize = new Size(55, 13);
      this.btnCancel.Location = new Point(618, 487);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnSave.Location = new Point(505, 487);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click_1);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 516);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmShop);
      this.Text = "Shop";
      this.Load += new EventHandler(this.FrmShop_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtShopID.Properties.EndInit();
      this.txtGroupID.Properties.EndInit();
      this.txtTemplateID.Properties.EndInit();
      this.txtBuyType.Properties.EndInit();
      this.ckeIsContinue.Properties.EndInit();
      this.txtIsBind.Properties.EndInit();
      this.txtIsVouch.Properties.EndInit();
      this.txtLabel.Properties.EndInit();
      this.txtBeat.Properties.EndInit();
      this.txtAUnit.Properties.EndInit();
      this.txtAPrice1.Properties.EndInit();
      this.txtAValue1.Properties.EndInit();
      this.txtAPrice2.Properties.EndInit();
      this.txtAValue2.Properties.EndInit();
      this.txtAPrice3.Properties.EndInit();
      this.txtAValue3.Properties.EndInit();
      this.txtBUnit.Properties.EndInit();
      this.txtBPrice1.Properties.EndInit();
      this.txtBValue1.Properties.EndInit();
      this.txtBPrice2.Properties.EndInit();
      this.txtBValue2.Properties.EndInit();
      this.txtBPrice3.Properties.EndInit();
      this.txtBValue3.Properties.EndInit();
      this.txtCUnit.Properties.EndInit();
      this.txtCPrice1.Properties.EndInit();
      this.txtCValue1.Properties.EndInit();
      this.txtCPrice2.Properties.EndInit();
      this.txtCValue2.Properties.EndInit();
      this.txtCPrice3.Properties.EndInit();
      this.txtSort.Properties.EndInit();
      this.txtCValue3.Properties.EndInit();
      this.ckeIsCheap.Properties.EndInit();
      this.txtLimitCount.Properties.EndInit();
      this.dteStartDate.Properties.VistaTimeProperties.EndInit();
      this.dteStartDate.Properties.EndInit();
      this.dteEndDate.Properties.VistaTimeProperties.EndInit();
      this.dteEndDate.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciGroupID.EndInit();
      this.lciBuyType.EndInit();
      this.lciIsBind.EndInit();
      this.lciLabel.EndInit();
      this.lciAUnit.EndInit();
      this.lciAValue1.EndInit();
      this.lciAValue2.EndInit();
      this.lciAValue3.EndInit();
      this.lciBPrice1.EndInit();
      this.lciBPrice2.EndInit();
      this.lciBPrice3.EndInit();
      this.lciCUnit.EndInit();
      this.lciCValue1.EndInit();
      this.lciCValue2.EndInit();
      this.lciSort.EndInit();
      this.lciIsCheap.EndInit();
      this.lciStartDate.EndInit();
      this.lciEndDate.EndInit();
      this.lciLimitCount.EndInit();
      this.lciCValue3.EndInit();
      this.lciCPrice3.EndInit();
      this.lciCPrice2.EndInit();
      this.lciCPrice1.EndInit();
      this.lciBValue3.EndInit();
      this.lciBValue2.EndInit();
      this.lciBValue1.EndInit();
      this.lciBUnit.EndInit();
      this.lciAPrice3.EndInit();
      this.lciAPrice2.EndInit();
      this.lciAPrice1.EndInit();
      this.lciBeat.EndInit();
      this.lciIsVouch.EndInit();
      this.lciIsContinue.EndInit();
      this.lciTemplateID.EndInit();
      this.lciShopID.EndInit();
      this.ResumeLayout(false);
    }
  }
}
