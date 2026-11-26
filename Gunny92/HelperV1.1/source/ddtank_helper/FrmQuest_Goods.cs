// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmQuest_Goods
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmQuest_Goods : XtraForm
  {
    private Quest_Goods_Info m_info;
    private bool m_bAddNew = false;
    private int m_iQuestID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtQuestID;
    private LayoutControlItem lciQuestID;
    private TextEdit txtRewardItemID;
    private LayoutControlItem lciRewardItemID;
    private CheckEdit ckeIsSelect;
    private LayoutControlItem lciIsSelect;
    private TextEdit txtRewardItemValid;
    private LayoutControlItem lciRewardItemValid;
    private TextEdit txtRewardItemCount1;
    private LayoutControlItem lciRewardItemCount1;
    private TextEdit txtRewardItemCount2;
    private LayoutControlItem lciRewardItemCount2;
    private TextEdit txtRewardItemCount3;
    private LayoutControlItem lciRewardItemCount3;
    private TextEdit txtRewardItemCount4;
    private LayoutControlItem lciRewardItemCount4;
    private TextEdit txtRewardItemCount5;
    private LayoutControlItem lciRewardItemCount5;
    private TextEdit txtStrengthenLevel;
    private LayoutControlItem lciStrengthenLevel;
    private TextEdit txtAttackCompose;
    private LayoutControlItem lciAttackCompose;
    private TextEdit txtDefendCompose;
    private LayoutControlItem lciDefendCompose;
    private TextEdit txtAgilityCompose;
    private LayoutControlItem lciAgilityCompose;
    private TextEdit txtLuckCompose;
    private LayoutControlItem lciLuckCompose;
    private CheckEdit ckeIsCount;
    private LayoutControlItem lciIsCount;
    private CheckEdit ckeIsBind;
    private LayoutControlItem lciIsBind;

    public FrmQuest_Goods()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmQuest_Goods(int _iQuestID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iQuestID = _iQuestID;
    }

    private void FrmQuest_Goods_Load(object sender, EventArgs e)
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
      this.m_info = !this.m_bAddNew ? new Quest_Goods_Info(this.m_iQuestID) : new Quest_Goods_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Quest_Goods_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

    private void FrmQuest_Goods_Load_1(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.btnCancel.Text = "Close";
      this.btnSave.Text = "Save";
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
      this.txtQuestID = new TextEdit();
      this.txtRewardItemID = new TextEdit();
      this.ckeIsSelect = new CheckEdit();
      this.txtRewardItemValid = new TextEdit();
      this.txtRewardItemCount1 = new TextEdit();
      this.txtRewardItemCount2 = new TextEdit();
      this.txtRewardItemCount3 = new TextEdit();
      this.txtRewardItemCount4 = new TextEdit();
      this.txtRewardItemCount5 = new TextEdit();
      this.txtStrengthenLevel = new TextEdit();
      this.txtAttackCompose = new TextEdit();
      this.txtDefendCompose = new TextEdit();
      this.txtAgilityCompose = new TextEdit();
      this.txtLuckCompose = new TextEdit();
      this.ckeIsCount = new CheckEdit();
      this.ckeIsBind = new CheckEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciQuestID = new LayoutControlItem();
      this.lciRewardItemValid = new LayoutControlItem();
      this.lciRewardItemCount2 = new LayoutControlItem();
      this.lciRewardItemCount4 = new LayoutControlItem();
      this.lciStrengthenLevel = new LayoutControlItem();
      this.lciDefendCompose = new LayoutControlItem();
      this.lciLuckCompose = new LayoutControlItem();
      this.lciIsBind = new LayoutControlItem();
      this.lciAgilityCompose = new LayoutControlItem();
      this.lciAttackCompose = new LayoutControlItem();
      this.lciRewardItemCount5 = new LayoutControlItem();
      this.lciRewardItemCount3 = new LayoutControlItem();
      this.lciRewardItemCount1 = new LayoutControlItem();
      this.lciRewardItemID = new LayoutControlItem();
      this.lciIsCount = new LayoutControlItem();
      this.lciIsSelect = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtQuestID.Properties.BeginInit();
      this.txtRewardItemID.Properties.BeginInit();
      this.ckeIsSelect.Properties.BeginInit();
      this.txtRewardItemValid.Properties.BeginInit();
      this.txtRewardItemCount1.Properties.BeginInit();
      this.txtRewardItemCount2.Properties.BeginInit();
      this.txtRewardItemCount3.Properties.BeginInit();
      this.txtRewardItemCount4.Properties.BeginInit();
      this.txtRewardItemCount5.Properties.BeginInit();
      this.txtStrengthenLevel.Properties.BeginInit();
      this.txtAttackCompose.Properties.BeginInit();
      this.txtDefendCompose.Properties.BeginInit();
      this.txtAgilityCompose.Properties.BeginInit();
      this.txtLuckCompose.Properties.BeginInit();
      this.ckeIsCount.Properties.BeginInit();
      this.ckeIsBind.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciQuestID.BeginInit();
      this.lciRewardItemValid.BeginInit();
      this.lciRewardItemCount2.BeginInit();
      this.lciRewardItemCount4.BeginInit();
      this.lciStrengthenLevel.BeginInit();
      this.lciDefendCompose.BeginInit();
      this.lciLuckCompose.BeginInit();
      this.lciIsBind.BeginInit();
      this.lciAgilityCompose.BeginInit();
      this.lciAttackCompose.BeginInit();
      this.lciRewardItemCount5.BeginInit();
      this.lciRewardItemCount3.BeginInit();
      this.lciRewardItemCount1.BeginInit();
      this.lciRewardItemID.BeginInit();
      this.lciIsCount.BeginInit();
      this.lciIsSelect.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 261);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtQuestID);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemID);
      this.layoutControl1.Controls.Add((Control) this.ckeIsSelect);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemValid);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemCount1);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemCount2);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemCount3);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemCount4);
      this.layoutControl1.Controls.Add((Control) this.txtRewardItemCount5);
      this.layoutControl1.Controls.Add((Control) this.txtStrengthenLevel);
      this.layoutControl1.Controls.Add((Control) this.txtAttackCompose);
      this.layoutControl1.Controls.Add((Control) this.txtDefendCompose);
      this.layoutControl1.Controls.Add((Control) this.txtAgilityCompose);
      this.layoutControl1.Controls.Add((Control) this.txtLuckCompose);
      this.layoutControl1.Controls.Add((Control) this.ckeIsCount);
      this.layoutControl1.Controls.Add((Control) this.ckeIsBind);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 237);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtQuestID.Location = new Point(109, 12);
      this.txtQuestID.Name = "txtQuestID";
      this.txtQuestID.Size = new Size(240, 20);
      this.txtQuestID.StyleController = (IStyleController) this.layoutControl1;
      this.txtQuestID.TabIndex = 1;
      this.txtRewardItemID.Location = new Point(450, 179);
      this.txtRewardItemID.Name = "txtRewardItemID";
      this.txtRewardItemID.Size = new Size(241, 20);
      this.txtRewardItemID.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemID.TabIndex = 2;
      this.ckeIsSelect.Location = new Point(450, 12);
      this.ckeIsSelect.Name = "ckeIsSelect";
      this.ckeIsSelect.Properties.Caption = "IsSelect";
      this.ckeIsSelect.Size = new Size(241, 19);
      this.ckeIsSelect.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsSelect.TabIndex = 3;
      this.txtRewardItemValid.Location = new Point(109, 179);
      this.txtRewardItemValid.Name = "txtRewardItemValid";
      this.txtRewardItemValid.Size = new Size(240, 20);
      this.txtRewardItemValid.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemValid.TabIndex = 4;
      this.txtRewardItemCount1.Location = new Point(451, 155);
      this.txtRewardItemCount1.Name = "txtRewardItemCount1";
      this.txtRewardItemCount1.Size = new Size(240, 20);
      this.txtRewardItemCount1.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemCount1.TabIndex = 5;
      this.txtRewardItemCount2.Location = new Point(109, 155);
      this.txtRewardItemCount2.Name = "txtRewardItemCount2";
      this.txtRewardItemCount2.Size = new Size(241, 20);
      this.txtRewardItemCount2.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemCount2.TabIndex = 6;
      this.txtRewardItemCount3.Location = new Point(451, 131);
      this.txtRewardItemCount3.Name = "txtRewardItemCount3";
      this.txtRewardItemCount3.Size = new Size(240, 20);
      this.txtRewardItemCount3.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemCount3.TabIndex = 7;
      this.txtRewardItemCount4.Location = new Point(109, 131);
      this.txtRewardItemCount4.Name = "txtRewardItemCount4";
      this.txtRewardItemCount4.Size = new Size(241, 20);
      this.txtRewardItemCount4.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemCount4.TabIndex = 8;
      this.txtRewardItemCount5.Location = new Point(451, 107);
      this.txtRewardItemCount5.Name = "txtRewardItemCount5";
      this.txtRewardItemCount5.Size = new Size(240, 20);
      this.txtRewardItemCount5.StyleController = (IStyleController) this.layoutControl1;
      this.txtRewardItemCount5.TabIndex = 9;
      this.txtStrengthenLevel.Location = new Point(109, 107);
      this.txtStrengthenLevel.Name = "txtStrengthenLevel";
      this.txtStrengthenLevel.Size = new Size(241, 20);
      this.txtStrengthenLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtStrengthenLevel.TabIndex = 10;
      this.txtAttackCompose.Location = new Point(451, 83);
      this.txtAttackCompose.Name = "txtAttackCompose";
      this.txtAttackCompose.Size = new Size(240, 20);
      this.txtAttackCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtAttackCompose.TabIndex = 11;
      this.txtDefendCompose.Location = new Point(109, 83);
      this.txtDefendCompose.Name = "txtDefendCompose";
      this.txtDefendCompose.Size = new Size(241, 20);
      this.txtDefendCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtDefendCompose.TabIndex = 12;
      this.txtAgilityCompose.Location = new Point(451, 59);
      this.txtAgilityCompose.Name = "txtAgilityCompose";
      this.txtAgilityCompose.Size = new Size(240, 20);
      this.txtAgilityCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtAgilityCompose.TabIndex = 13;
      this.txtLuckCompose.Location = new Point(109, 59);
      this.txtLuckCompose.Name = "txtLuckCompose";
      this.txtLuckCompose.Size = new Size(241, 20);
      this.txtLuckCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtLuckCompose.TabIndex = 14;
      this.ckeIsCount.Location = new Point(450, 36);
      this.ckeIsCount.Name = "ckeIsCount";
      this.ckeIsCount.Properties.Caption = "IsCount";
      this.ckeIsCount.Size = new Size(241, 19);
      this.ckeIsCount.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsCount.TabIndex = 15;
      this.ckeIsBind.Location = new Point(109, 36);
      this.ckeIsBind.Name = "ckeIsBind";
      this.ckeIsBind.Properties.Caption = "IsBind";
      this.ckeIsBind.Size = new Size(240, 19);
      this.ckeIsBind.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsBind.TabIndex = 16;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[16]
      {
        (BaseLayoutItem) this.lciQuestID,
        (BaseLayoutItem) this.lciRewardItemValid,
        (BaseLayoutItem) this.lciRewardItemCount2,
        (BaseLayoutItem) this.lciRewardItemCount4,
        (BaseLayoutItem) this.lciStrengthenLevel,
        (BaseLayoutItem) this.lciDefendCompose,
        (BaseLayoutItem) this.lciLuckCompose,
        (BaseLayoutItem) this.lciIsBind,
        (BaseLayoutItem) this.lciAgilityCompose,
        (BaseLayoutItem) this.lciAttackCompose,
        (BaseLayoutItem) this.lciRewardItemCount5,
        (BaseLayoutItem) this.lciRewardItemCount3,
        (BaseLayoutItem) this.lciRewardItemCount1,
        (BaseLayoutItem) this.lciRewardItemID,
        (BaseLayoutItem) this.lciIsCount,
        (BaseLayoutItem) this.lciIsSelect
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 237);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciQuestID.Control = (Control) this.txtQuestID;
      this.lciQuestID.CustomizationFormText = "lciQuestID";
      this.lciQuestID.Location = new Point(0, 0);
      this.lciQuestID.Name = "lciQuestID";
      this.lciQuestID.Size = new Size(341, 24);
      this.lciQuestID.Text = "QuestID";
      this.lciQuestID.TextSize = new Size(94, 13);
      this.lciRewardItemValid.Control = (Control) this.txtRewardItemValid;
      this.lciRewardItemValid.CustomizationFormText = "lciRewardItemValid";
      this.lciRewardItemValid.Location = new Point(0, 167);
      this.lciRewardItemValid.Name = "lciRewardItemValid";
      this.lciRewardItemValid.Size = new Size(341, 50);
      this.lciRewardItemValid.Text = "RewardItemValid";
      this.lciRewardItemValid.TextSize = new Size(94, 13);
      this.lciRewardItemCount2.Control = (Control) this.txtRewardItemCount2;
      this.lciRewardItemCount2.CustomizationFormText = "lciRewardItemCount2";
      this.lciRewardItemCount2.Location = new Point(0, 143);
      this.lciRewardItemCount2.Name = "lciRewardItemCount2";
      this.lciRewardItemCount2.Size = new Size(342, 24);
      this.lciRewardItemCount2.Text = "RewardItemCount2";
      this.lciRewardItemCount2.TextSize = new Size(94, 13);
      this.lciRewardItemCount4.Control = (Control) this.txtRewardItemCount4;
      this.lciRewardItemCount4.CustomizationFormText = "lciRewardItemCount4";
      this.lciRewardItemCount4.Location = new Point(0, 119);
      this.lciRewardItemCount4.Name = "lciRewardItemCount4";
      this.lciRewardItemCount4.Size = new Size(342, 24);
      this.lciRewardItemCount4.Text = "RewardItemCount4";
      this.lciRewardItemCount4.TextSize = new Size(94, 13);
      this.lciStrengthenLevel.Control = (Control) this.txtStrengthenLevel;
      this.lciStrengthenLevel.CustomizationFormText = "lciStrengthenLevel";
      this.lciStrengthenLevel.Location = new Point(0, 95);
      this.lciStrengthenLevel.Name = "lciStrengthenLevel";
      this.lciStrengthenLevel.Size = new Size(342, 24);
      this.lciStrengthenLevel.Text = "StrengthenLevel";
      this.lciStrengthenLevel.TextSize = new Size(94, 13);
      this.lciDefendCompose.Control = (Control) this.txtDefendCompose;
      this.lciDefendCompose.CustomizationFormText = "lciDefendCompose";
      this.lciDefendCompose.Location = new Point(0, 71);
      this.lciDefendCompose.Name = "lciDefendCompose";
      this.lciDefendCompose.Size = new Size(342, 24);
      this.lciDefendCompose.Text = "DefendCompose";
      this.lciDefendCompose.TextSize = new Size(94, 13);
      this.lciLuckCompose.Control = (Control) this.txtLuckCompose;
      this.lciLuckCompose.CustomizationFormText = "lciLuckCompose";
      this.lciLuckCompose.Location = new Point(0, 47);
      this.lciLuckCompose.Name = "lciLuckCompose";
      this.lciLuckCompose.Size = new Size(342, 24);
      this.lciLuckCompose.Text = "LuckCompose";
      this.lciLuckCompose.TextSize = new Size(94, 13);
      this.lciIsBind.Control = (Control) this.ckeIsBind;
      this.lciIsBind.CustomizationFormText = "lciIsBind";
      this.lciIsBind.Location = new Point(0, 24);
      this.lciIsBind.Name = "lciIsBind";
      this.lciIsBind.Size = new Size(341, 23);
      this.lciIsBind.Text = "IsBind";
      this.lciIsBind.TextSize = new Size(94, 13);
      this.lciAgilityCompose.Control = (Control) this.txtAgilityCompose;
      this.lciAgilityCompose.CustomizationFormText = "lciAgilityCompose";
      this.lciAgilityCompose.Location = new Point(342, 47);
      this.lciAgilityCompose.Name = "lciAgilityCompose";
      this.lciAgilityCompose.Size = new Size(341, 24);
      this.lciAgilityCompose.Text = "AgilityCompose";
      this.lciAgilityCompose.TextSize = new Size(94, 13);
      this.lciAttackCompose.Control = (Control) this.txtAttackCompose;
      this.lciAttackCompose.CustomizationFormText = "lciAttackCompose";
      this.lciAttackCompose.Location = new Point(342, 71);
      this.lciAttackCompose.Name = "lciAttackCompose";
      this.lciAttackCompose.Size = new Size(341, 24);
      this.lciAttackCompose.Text = "AttackCompose";
      this.lciAttackCompose.TextSize = new Size(94, 13);
      this.lciRewardItemCount5.Control = (Control) this.txtRewardItemCount5;
      this.lciRewardItemCount5.CustomizationFormText = "lciRewardItemCount5";
      this.lciRewardItemCount5.Location = new Point(342, 95);
      this.lciRewardItemCount5.Name = "lciRewardItemCount5";
      this.lciRewardItemCount5.Size = new Size(341, 24);
      this.lciRewardItemCount5.Text = "RewardItemCount5";
      this.lciRewardItemCount5.TextSize = new Size(94, 13);
      this.lciRewardItemCount3.Control = (Control) this.txtRewardItemCount3;
      this.lciRewardItemCount3.CustomizationFormText = "lciRewardItemCount3";
      this.lciRewardItemCount3.Location = new Point(342, 119);
      this.lciRewardItemCount3.Name = "lciRewardItemCount3";
      this.lciRewardItemCount3.Size = new Size(341, 24);
      this.lciRewardItemCount3.Text = "RewardItemCount3";
      this.lciRewardItemCount3.TextSize = new Size(94, 13);
      this.lciRewardItemCount1.Control = (Control) this.txtRewardItemCount1;
      this.lciRewardItemCount1.CustomizationFormText = "lciRewardItemCount1";
      this.lciRewardItemCount1.Location = new Point(342, 143);
      this.lciRewardItemCount1.Name = "lciRewardItemCount1";
      this.lciRewardItemCount1.Size = new Size(341, 24);
      this.lciRewardItemCount1.Text = "RewardItemCount1";
      this.lciRewardItemCount1.TextSize = new Size(94, 13);
      this.lciRewardItemID.Control = (Control) this.txtRewardItemID;
      this.lciRewardItemID.CustomizationFormText = "lciRewardItemID";
      this.lciRewardItemID.Location = new Point(341, 167);
      this.lciRewardItemID.Name = "lciRewardItemID";
      this.lciRewardItemID.Size = new Size(342, 50);
      this.lciRewardItemID.Text = "RewardItemID";
      this.lciRewardItemID.TextSize = new Size(94, 13);
      this.lciIsCount.Control = (Control) this.ckeIsCount;
      this.lciIsCount.CustomizationFormText = "lciIsCount";
      this.lciIsCount.Location = new Point(341, 24);
      this.lciIsCount.Name = "lciIsCount";
      this.lciIsCount.Size = new Size(342, 23);
      this.lciIsCount.Text = "IsCount";
      this.lciIsCount.TextSize = new Size(94, 13);
      this.lciIsSelect.Control = (Control) this.ckeIsSelect;
      this.lciIsSelect.CustomizationFormText = "lciIsSelect";
      this.lciIsSelect.Location = new Point(341, 0);
      this.lciIsSelect.Name = "lciIsSelect";
      this.lciIsSelect.Size = new Size(342, 24);
      this.lciIsSelect.Text = "IsSelect";
      this.lciIsSelect.TextSize = new Size(94, 13);
      this.btnCancel.Location = new Point(618, 276);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnSave.Location = new Point(505, 276);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 314);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmQuest_Goods);
      this.Text = "Quest_Goods";
      this.Load += new EventHandler(this.FrmQuest_Goods_Load_1);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtQuestID.Properties.EndInit();
      this.txtRewardItemID.Properties.EndInit();
      this.ckeIsSelect.Properties.EndInit();
      this.txtRewardItemValid.Properties.EndInit();
      this.txtRewardItemCount1.Properties.EndInit();
      this.txtRewardItemCount2.Properties.EndInit();
      this.txtRewardItemCount3.Properties.EndInit();
      this.txtRewardItemCount4.Properties.EndInit();
      this.txtRewardItemCount5.Properties.EndInit();
      this.txtStrengthenLevel.Properties.EndInit();
      this.txtAttackCompose.Properties.EndInit();
      this.txtDefendCompose.Properties.EndInit();
      this.txtAgilityCompose.Properties.EndInit();
      this.txtLuckCompose.Properties.EndInit();
      this.ckeIsCount.Properties.EndInit();
      this.ckeIsBind.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciQuestID.EndInit();
      this.lciRewardItemValid.EndInit();
      this.lciRewardItemCount2.EndInit();
      this.lciRewardItemCount4.EndInit();
      this.lciStrengthenLevel.EndInit();
      this.lciDefendCompose.EndInit();
      this.lciLuckCompose.EndInit();
      this.lciIsBind.EndInit();
      this.lciAgilityCompose.EndInit();
      this.lciAttackCompose.EndInit();
      this.lciRewardItemCount5.EndInit();
      this.lciRewardItemCount3.EndInit();
      this.lciRewardItemCount1.EndInit();
      this.lciRewardItemID.EndInit();
      this.lciIsCount.EndInit();
      this.lciIsSelect.EndInit();
      this.ResumeLayout(false);
    }
  }
}
