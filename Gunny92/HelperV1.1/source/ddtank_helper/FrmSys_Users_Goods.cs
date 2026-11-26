// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmSys_Users_Goods
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.WebService;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmSys_Users_Goods : XtraForm
  {
    private Sys_Users_Goods_Info m_info;
    private bool m_bAddNew = false;
    private int m_iValidDate;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtValidDate;
    private LayoutControlItem lciValidDate;
    private TextEdit txtStrengthenLevel;
    private LayoutControlItem lciStrengthenLevel;
    private TextEdit txtLuckCompose;
    private LayoutControlItem lciLuckCompose;
    private CheckEdit ckeIsBinds;
    private LayoutControlItem lciIsBinds;
    private TextEdit txtHole6Level;
    private LayoutControlItem lciHole6Level;
    private TextEdit txtHole6Exp;
    private LayoutControlItem lciHole6Exp;
    private TextEdit txtHole6;
    private LayoutControlItem lciHole6;
    private TextEdit txtHole5Level;
    private LayoutControlItem lciHole5Level;
    private TextEdit txtHole5Exp;
    private LayoutControlItem lciHole5Exp;
    private TextEdit txtHole5;
    private LayoutControlItem lciHole5;
    private TextEdit txtHole4;
    private LayoutControlItem lciHole4;
    private TextEdit txtHole3;
    private LayoutControlItem lciHole3;
    private TextEdit txtHole2;
    private LayoutControlItem lciHole2;
    private TextEdit txtHole1;
    private LayoutControlItem lciHole1;
    private TextEdit txtDefendCompose;
    private LayoutControlItem lciDefendCompose;
    private TextEdit txtCount;
    private LayoutControlItem lciCount;
    private DateEdit dteBeginDate;
    private LayoutControlItem lciBeginDate;
    private TextEdit txtBagType;
    private LayoutControlItem lciBagType;
    private TextEdit txtAttackCompose;
    private LayoutControlItem lciAttackCompose;
    private TextEdit txtAgilityCompose;
    private LayoutControlItem lciAgilityCompose;
    private TextEdit txtPlace;
    private LayoutControlItem layoutControlItem1;
    private TextEdit txtTemplateID;
    private LayoutControlItem layoutControlItem2;

    public FrmSys_Users_Goods()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmSys_Users_Goods(int _iValidDate)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iValidDate = _iValidDate;
    }

    private void FrmSys_Users_Goods_Load(object sender, EventArgs e)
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
      string text = !(Form1.Lang == "eng") ? "O jogador ainda está online. Para realizar esta ação é necessário desconectá-lo do servidor. Deseja desconectar?" : "The player is still online, to perform this operation you need to kick the play from Server, Do you want?";
      if (new Sys_Users_Detail_Info(this.m_info.UserID, "").State == 1)
      {
        if (XtraMessageBox.Show(text, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
          return;
        new CenterServiceClient().KitoffUser(this.m_info.UserID, "Você foi desconectado pelo administrador porque um item do seu inventário foi alterado. Faça login novamente");
        Thread.Sleep(5000);
        if (this.SaveInfo())
        {
          this.Close();
        }
        else
        {
          int num = (int) XtraMessageBox.Show("Error: " + this.m_info.Message);
        }
      }
      else if (this.SaveInfo())
      {
        this.Close();
      }
      else
      {
        int num1 = (int) XtraMessageBox.Show("Error: " + this.m_info.Message);
      }
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    private void LoadInfo()
    {
      this.m_info = !this.m_bAddNew ? new Sys_Users_Goods_Info(this.m_iValidDate) : new Sys_Users_Goods_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Sys_Users_Goods_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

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
      this.txtTemplateID = new TextEdit();
      this.txtPlace = new TextEdit();
      this.txtValidDate = new TextEdit();
      this.txtStrengthenLevel = new TextEdit();
      this.txtLuckCompose = new TextEdit();
      this.ckeIsBinds = new CheckEdit();
      this.txtHole6Level = new TextEdit();
      this.txtHole6Exp = new TextEdit();
      this.txtHole6 = new TextEdit();
      this.txtHole5Level = new TextEdit();
      this.txtHole5Exp = new TextEdit();
      this.txtHole5 = new TextEdit();
      this.txtHole4 = new TextEdit();
      this.txtHole3 = new TextEdit();
      this.txtHole2 = new TextEdit();
      this.txtHole1 = new TextEdit();
      this.txtDefendCompose = new TextEdit();
      this.txtCount = new TextEdit();
      this.dteBeginDate = new DateEdit();
      this.txtBagType = new TextEdit();
      this.txtAttackCompose = new TextEdit();
      this.txtAgilityCompose = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciHole6Level = new LayoutControlItem();
      this.lciHole6 = new LayoutControlItem();
      this.lciHole4 = new LayoutControlItem();
      this.lciHole3 = new LayoutControlItem();
      this.lciHole2 = new LayoutControlItem();
      this.lciHole1 = new LayoutControlItem();
      this.lciAttackCompose = new LayoutControlItem();
      this.lciDefendCompose = new LayoutControlItem();
      this.lciAgilityCompose = new LayoutControlItem();
      this.lciLuckCompose = new LayoutControlItem();
      this.lciStrengthenLevel = new LayoutControlItem();
      this.lciBagType = new LayoutControlItem();
      this.lciCount = new LayoutControlItem();
      this.lciBeginDate = new LayoutControlItem();
      this.lciValidDate = new LayoutControlItem();
      this.lciIsBinds = new LayoutControlItem();
      this.layoutControlItem1 = new LayoutControlItem();
      this.lciHole5 = new LayoutControlItem();
      this.lciHole5Exp = new LayoutControlItem();
      this.lciHole5Level = new LayoutControlItem();
      this.lciHole6Exp = new LayoutControlItem();
      this.layoutControlItem2 = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtTemplateID.Properties.BeginInit();
      this.txtPlace.Properties.BeginInit();
      this.txtValidDate.Properties.BeginInit();
      this.txtStrengthenLevel.Properties.BeginInit();
      this.txtLuckCompose.Properties.BeginInit();
      this.ckeIsBinds.Properties.BeginInit();
      this.txtHole6Level.Properties.BeginInit();
      this.txtHole6Exp.Properties.BeginInit();
      this.txtHole6.Properties.BeginInit();
      this.txtHole5Level.Properties.BeginInit();
      this.txtHole5Exp.Properties.BeginInit();
      this.txtHole5.Properties.BeginInit();
      this.txtHole4.Properties.BeginInit();
      this.txtHole3.Properties.BeginInit();
      this.txtHole2.Properties.BeginInit();
      this.txtHole1.Properties.BeginInit();
      this.txtDefendCompose.Properties.BeginInit();
      this.txtCount.Properties.BeginInit();
      this.dteBeginDate.Properties.VistaTimeProperties.BeginInit();
      this.dteBeginDate.Properties.BeginInit();
      this.txtBagType.Properties.BeginInit();
      this.txtAttackCompose.Properties.BeginInit();
      this.txtAgilityCompose.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciHole6Level.BeginInit();
      this.lciHole6.BeginInit();
      this.lciHole4.BeginInit();
      this.lciHole3.BeginInit();
      this.lciHole2.BeginInit();
      this.lciHole1.BeginInit();
      this.lciAttackCompose.BeginInit();
      this.lciDefendCompose.BeginInit();
      this.lciAgilityCompose.BeginInit();
      this.lciLuckCompose.BeginInit();
      this.lciStrengthenLevel.BeginInit();
      this.lciBagType.BeginInit();
      this.lciCount.BeginInit();
      this.lciBeginDate.BeginInit();
      this.lciValidDate.BeginInit();
      this.lciIsBinds.BeginInit();
      this.layoutControlItem1.BeginInit();
      this.lciHole5.BeginInit();
      this.lciHole5Exp.BeginInit();
      this.lciHole5Level.BeginInit();
      this.lciHole6Exp.BeginInit();
      this.layoutControlItem2.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(522, 312);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtTemplateID);
      this.layoutControl1.Controls.Add((Control) this.txtPlace);
      this.layoutControl1.Controls.Add((Control) this.txtValidDate);
      this.layoutControl1.Controls.Add((Control) this.txtStrengthenLevel);
      this.layoutControl1.Controls.Add((Control) this.txtLuckCompose);
      this.layoutControl1.Controls.Add((Control) this.ckeIsBinds);
      this.layoutControl1.Controls.Add((Control) this.txtHole6Level);
      this.layoutControl1.Controls.Add((Control) this.txtHole6Exp);
      this.layoutControl1.Controls.Add((Control) this.txtHole6);
      this.layoutControl1.Controls.Add((Control) this.txtHole5Level);
      this.layoutControl1.Controls.Add((Control) this.txtHole5Exp);
      this.layoutControl1.Controls.Add((Control) this.txtHole5);
      this.layoutControl1.Controls.Add((Control) this.txtHole4);
      this.layoutControl1.Controls.Add((Control) this.txtHole3);
      this.layoutControl1.Controls.Add((Control) this.txtHole2);
      this.layoutControl1.Controls.Add((Control) this.txtHole1);
      this.layoutControl1.Controls.Add((Control) this.txtDefendCompose);
      this.layoutControl1.Controls.Add((Control) this.txtCount);
      this.layoutControl1.Controls.Add((Control) this.dteBeginDate);
      this.layoutControl1.Controls.Add((Control) this.txtBagType);
      this.layoutControl1.Controls.Add((Control) this.txtAttackCompose);
      this.layoutControl1.Controls.Add((Control) this.txtAgilityCompose);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(518, 288);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtTemplateID.Location = new Point(343, 252);
      this.txtTemplateID.Name = "txtTemplateID";
      this.txtTemplateID.Size = new Size(163, 20);
      this.txtTemplateID.StyleController = (IStyleController) this.layoutControl1;
      this.txtTemplateID.TabIndex = 35;
      this.txtPlace.Location = new Point(343, 132);
      this.txtPlace.Name = "txtPlace";
      this.txtPlace.Size = new Size(163, 20);
      this.txtPlace.StyleController = (IStyleController) this.layoutControl1;
      this.txtPlace.TabIndex = 34;
      this.txtValidDate.Location = new Point(343, 84);
      this.txtValidDate.Name = "txtValidDate";
      this.txtValidDate.Size = new Size(163, 20);
      this.txtValidDate.StyleController = (IStyleController) this.layoutControl1;
      this.txtValidDate.TabIndex = 1;
      this.txtStrengthenLevel.Location = new Point(94, 12);
      this.txtStrengthenLevel.Name = "txtStrengthenLevel";
      this.txtStrengthenLevel.Size = new Size(163, 20);
      this.txtStrengthenLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtStrengthenLevel.TabIndex = 6;
      this.txtLuckCompose.Location = new Point(94, 108);
      this.txtLuckCompose.Name = "txtLuckCompose";
      this.txtLuckCompose.Size = new Size(163, 20);
      this.txtLuckCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtLuckCompose.TabIndex = 11;
      this.ckeIsBinds.Location = new Point(343, 108);
      this.ckeIsBinds.Name = "ckeIsBinds";
      this.ckeIsBinds.Properties.Caption = "IsBinds";
      this.ckeIsBinds.Size = new Size(163, 19);
      this.ckeIsBinds.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsBinds.TabIndex = 16;
      this.txtHole6Level.Location = new Point(94, 252);
      this.txtHole6Level.Name = "txtHole6Level";
      this.txtHole6Level.Size = new Size(163, 20);
      this.txtHole6Level.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole6Level.TabIndex = 17;
      this.txtHole6Exp.Location = new Point(343, 228);
      this.txtHole6Exp.Name = "txtHole6Exp";
      this.txtHole6Exp.Size = new Size(163, 20);
      this.txtHole6Exp.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole6Exp.TabIndex = 18;
      this.txtHole6.Location = new Point(94, 228);
      this.txtHole6.Name = "txtHole6";
      this.txtHole6.Size = new Size(163, 20);
      this.txtHole6.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole6.TabIndex = 19;
      this.txtHole5Level.Location = new Point(343, 204);
      this.txtHole5Level.Name = "txtHole5Level";
      this.txtHole5Level.Size = new Size(163, 20);
      this.txtHole5Level.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole5Level.TabIndex = 20;
      this.txtHole5Exp.Location = new Point(343, 180);
      this.txtHole5Exp.Name = "txtHole5Exp";
      this.txtHole5Exp.Size = new Size(163, 20);
      this.txtHole5Exp.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole5Exp.TabIndex = 21;
      this.txtHole5.Location = new Point(343, 156);
      this.txtHole5.Name = "txtHole5";
      this.txtHole5.Size = new Size(163, 20);
      this.txtHole5.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole5.TabIndex = 22;
      this.txtHole4.Location = new Point(94, 204);
      this.txtHole4.Name = "txtHole4";
      this.txtHole4.Size = new Size(163, 20);
      this.txtHole4.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole4.TabIndex = 23;
      this.txtHole3.Location = new Point(94, 180);
      this.txtHole3.Name = "txtHole3";
      this.txtHole3.Size = new Size(163, 20);
      this.txtHole3.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole3.TabIndex = 24;
      this.txtHole2.Location = new Point(94, 156);
      this.txtHole2.Name = "txtHole2";
      this.txtHole2.Size = new Size(163, 20);
      this.txtHole2.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole2.TabIndex = 25;
      this.txtHole1.Location = new Point(94, 132);
      this.txtHole1.Name = "txtHole1";
      this.txtHole1.Size = new Size(163, 20);
      this.txtHole1.StyleController = (IStyleController) this.layoutControl1;
      this.txtHole1.TabIndex = 26;
      this.txtDefendCompose.Location = new Point(94, 60);
      this.txtDefendCompose.Name = "txtDefendCompose";
      this.txtDefendCompose.Size = new Size(163, 20);
      this.txtDefendCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtDefendCompose.TabIndex = 27;
      this.txtCount.Location = new Point(343, 36);
      this.txtCount.Name = "txtCount";
      this.txtCount.Size = new Size(163, 20);
      this.txtCount.StyleController = (IStyleController) this.layoutControl1;
      this.txtCount.TabIndex = 28;
      this.dteBeginDate.EditValue = (object) null;
      this.dteBeginDate.Location = new Point(343, 60);
      this.dteBeginDate.Name = "dteBeginDate";
      this.dteBeginDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteBeginDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteBeginDate.Size = new Size(163, 20);
      this.dteBeginDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteBeginDate.TabIndex = 30;
      this.txtBagType.Location = new Point(343, 12);
      this.txtBagType.Name = "txtBagType";
      this.txtBagType.Size = new Size(163, 20);
      this.txtBagType.StyleController = (IStyleController) this.layoutControl1;
      this.txtBagType.TabIndex = 31;
      this.txtAttackCompose.Location = new Point(94, 36);
      this.txtAttackCompose.Name = "txtAttackCompose";
      this.txtAttackCompose.Size = new Size(163, 20);
      this.txtAttackCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtAttackCompose.TabIndex = 32;
      this.txtAgilityCompose.Location = new Point(94, 84);
      this.txtAgilityCompose.Name = "txtAgilityCompose";
      this.txtAgilityCompose.Size = new Size(163, 20);
      this.txtAgilityCompose.StyleController = (IStyleController) this.layoutControl1;
      this.txtAgilityCompose.TabIndex = 33;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[22]
      {
        (BaseLayoutItem) this.lciHole6Level,
        (BaseLayoutItem) this.lciHole6,
        (BaseLayoutItem) this.lciHole4,
        (BaseLayoutItem) this.lciHole3,
        (BaseLayoutItem) this.lciHole2,
        (BaseLayoutItem) this.lciHole1,
        (BaseLayoutItem) this.lciAttackCompose,
        (BaseLayoutItem) this.lciDefendCompose,
        (BaseLayoutItem) this.lciAgilityCompose,
        (BaseLayoutItem) this.lciLuckCompose,
        (BaseLayoutItem) this.lciStrengthenLevel,
        (BaseLayoutItem) this.lciBagType,
        (BaseLayoutItem) this.lciCount,
        (BaseLayoutItem) this.lciBeginDate,
        (BaseLayoutItem) this.lciValidDate,
        (BaseLayoutItem) this.lciIsBinds,
        (BaseLayoutItem) this.layoutControlItem1,
        (BaseLayoutItem) this.lciHole5,
        (BaseLayoutItem) this.lciHole5Exp,
        (BaseLayoutItem) this.lciHole5Level,
        (BaseLayoutItem) this.lciHole6Exp,
        (BaseLayoutItem) this.layoutControlItem2
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(518, 288);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciHole6Level.Control = (Control) this.txtHole6Level;
      this.lciHole6Level.CustomizationFormText = "lciHole6Level";
      this.lciHole6Level.Location = new Point(0, 240);
      this.lciHole6Level.Name = "lciHole6Level";
      this.lciHole6Level.Size = new Size(249, 28);
      this.lciHole6Level.Text = "Hole6Level";
      this.lciHole6Level.TextSize = new Size(79, 13);
      this.lciHole6.Control = (Control) this.txtHole6;
      this.lciHole6.CustomizationFormText = "lciHole6";
      this.lciHole6.Location = new Point(0, 216);
      this.lciHole6.Name = "lciHole6";
      this.lciHole6.Size = new Size(249, 24);
      this.lciHole6.Text = "Hole6";
      this.lciHole6.TextSize = new Size(79, 13);
      this.lciHole4.Control = (Control) this.txtHole4;
      this.lciHole4.CustomizationFormText = "lciHole4";
      this.lciHole4.Location = new Point(0, 192);
      this.lciHole4.Name = "lciHole4";
      this.lciHole4.Size = new Size(249, 24);
      this.lciHole4.Text = "Hole4";
      this.lciHole4.TextSize = new Size(79, 13);
      this.lciHole3.Control = (Control) this.txtHole3;
      this.lciHole3.CustomizationFormText = "lciHole3";
      this.lciHole3.Location = new Point(0, 168);
      this.lciHole3.Name = "lciHole3";
      this.lciHole3.Size = new Size(249, 24);
      this.lciHole3.Text = "Hole3";
      this.lciHole3.TextSize = new Size(79, 13);
      this.lciHole2.Control = (Control) this.txtHole2;
      this.lciHole2.CustomizationFormText = "lciHole2";
      this.lciHole2.Location = new Point(0, 144);
      this.lciHole2.Name = "lciHole2";
      this.lciHole2.Size = new Size(249, 24);
      this.lciHole2.Text = "Hole2";
      this.lciHole2.TextSize = new Size(79, 13);
      this.lciHole1.Control = (Control) this.txtHole1;
      this.lciHole1.CustomizationFormText = "lciHole1";
      this.lciHole1.Location = new Point(0, 120);
      this.lciHole1.Name = "lciHole1";
      this.lciHole1.Size = new Size(249, 24);
      this.lciHole1.Text = "Hole1";
      this.lciHole1.TextSize = new Size(79, 13);
      this.lciAttackCompose.Control = (Control) this.txtAttackCompose;
      this.lciAttackCompose.CustomizationFormText = "lciAttackCompose";
      this.lciAttackCompose.Location = new Point(0, 24);
      this.lciAttackCompose.Name = "lciAttackCompose";
      this.lciAttackCompose.Size = new Size(249, 24);
      this.lciAttackCompose.Text = "AttackCompose";
      this.lciAttackCompose.TextSize = new Size(79, 13);
      this.lciDefendCompose.Control = (Control) this.txtDefendCompose;
      this.lciDefendCompose.CustomizationFormText = "lciDefendCompose";
      this.lciDefendCompose.Location = new Point(0, 48);
      this.lciDefendCompose.Name = "lciDefendCompose";
      this.lciDefendCompose.Size = new Size(249, 24);
      this.lciDefendCompose.Text = "DefendCompose";
      this.lciDefendCompose.TextSize = new Size(79, 13);
      this.lciAgilityCompose.Control = (Control) this.txtAgilityCompose;
      this.lciAgilityCompose.CustomizationFormText = "lciAgilityCompose";
      this.lciAgilityCompose.Location = new Point(0, 72);
      this.lciAgilityCompose.Name = "lciAgilityCompose";
      this.lciAgilityCompose.Size = new Size(249, 24);
      this.lciAgilityCompose.Text = "AgilityCompose";
      this.lciAgilityCompose.TextSize = new Size(79, 13);
      this.lciLuckCompose.Control = (Control) this.txtLuckCompose;
      this.lciLuckCompose.CustomizationFormText = "lciLuckCompose";
      this.lciLuckCompose.Location = new Point(0, 96);
      this.lciLuckCompose.Name = "lciLuckCompose";
      this.lciLuckCompose.Size = new Size(249, 24);
      this.lciLuckCompose.Text = "LuckCompose";
      this.lciLuckCompose.TextSize = new Size(79, 13);
      this.lciStrengthenLevel.Control = (Control) this.txtStrengthenLevel;
      this.lciStrengthenLevel.CustomizationFormText = "lciStrengthenLevel";
      this.lciStrengthenLevel.Location = new Point(0, 0);
      this.lciStrengthenLevel.Name = "lciStrengthenLevel";
      this.lciStrengthenLevel.Size = new Size(249, 24);
      this.lciStrengthenLevel.Text = "StrengthenLevel";
      this.lciStrengthenLevel.TextSize = new Size(79, 13);
      this.lciBagType.Control = (Control) this.txtBagType;
      this.lciBagType.CustomizationFormText = "lciBagType";
      this.lciBagType.Location = new Point(249, 0);
      this.lciBagType.Name = "lciBagType";
      this.lciBagType.Size = new Size(249, 24);
      this.lciBagType.Text = "BagType";
      this.lciBagType.TextSize = new Size(79, 13);
      this.lciCount.Control = (Control) this.txtCount;
      this.lciCount.CustomizationFormText = "lciCount";
      this.lciCount.Location = new Point(249, 24);
      this.lciCount.Name = "lciCount";
      this.lciCount.Size = new Size(249, 24);
      this.lciCount.Text = "Count";
      this.lciCount.TextSize = new Size(79, 13);
      this.lciBeginDate.Control = (Control) this.dteBeginDate;
      this.lciBeginDate.CustomizationFormText = "lciBeginDate";
      this.lciBeginDate.Location = new Point(249, 48);
      this.lciBeginDate.Name = "lciBeginDate";
      this.lciBeginDate.Size = new Size(249, 24);
      this.lciBeginDate.Text = "BeginDate";
      this.lciBeginDate.TextSize = new Size(79, 13);
      this.lciValidDate.Control = (Control) this.txtValidDate;
      this.lciValidDate.CustomizationFormText = "lciValidDate";
      this.lciValidDate.Location = new Point(249, 72);
      this.lciValidDate.Name = "lciValidDate";
      this.lciValidDate.Size = new Size(249, 24);
      this.lciValidDate.Text = "ValidDate";
      this.lciValidDate.TextSize = new Size(79, 13);
      this.lciIsBinds.Control = (Control) this.ckeIsBinds;
      this.lciIsBinds.CustomizationFormText = "lciIsBinds";
      this.lciIsBinds.Location = new Point(249, 96);
      this.lciIsBinds.Name = "lciIsBinds";
      this.lciIsBinds.Size = new Size(249, 24);
      this.lciIsBinds.Text = "IsBinds";
      this.lciIsBinds.TextSize = new Size(79, 13);
      this.layoutControlItem1.Control = (Control) this.txtPlace;
      this.layoutControlItem1.CustomizationFormText = "Place";
      this.layoutControlItem1.Location = new Point(249, 120);
      this.layoutControlItem1.Name = "layoutControlItem1";
      this.layoutControlItem1.Size = new Size(249, 24);
      this.layoutControlItem1.Text = "Place";
      this.layoutControlItem1.TextSize = new Size(79, 13);
      this.lciHole5.Control = (Control) this.txtHole5;
      this.lciHole5.CustomizationFormText = "lciHole5";
      this.lciHole5.Location = new Point(249, 144);
      this.lciHole5.Name = "lciHole5";
      this.lciHole5.Size = new Size(249, 24);
      this.lciHole5.Text = "Hole5";
      this.lciHole5.TextSize = new Size(79, 13);
      this.lciHole5Exp.Control = (Control) this.txtHole5Exp;
      this.lciHole5Exp.CustomizationFormText = "lciHole5Exp";
      this.lciHole5Exp.Location = new Point(249, 168);
      this.lciHole5Exp.Name = "lciHole5Exp";
      this.lciHole5Exp.Size = new Size(249, 24);
      this.lciHole5Exp.Text = "Hole5Exp";
      this.lciHole5Exp.TextSize = new Size(79, 13);
      this.lciHole5Level.Control = (Control) this.txtHole5Level;
      this.lciHole5Level.CustomizationFormText = "lciHole5Level";
      this.lciHole5Level.Location = new Point(249, 192);
      this.lciHole5Level.Name = "lciHole5Level";
      this.lciHole5Level.Size = new Size(249, 24);
      this.lciHole5Level.Text = "Hole5Level";
      this.lciHole5Level.TextSize = new Size(79, 13);
      this.lciHole6Exp.Control = (Control) this.txtHole6Exp;
      this.lciHole6Exp.CustomizationFormText = "lciHole6Exp";
      this.lciHole6Exp.Location = new Point(249, 216);
      this.lciHole6Exp.Name = "lciHole6Exp";
      this.lciHole6Exp.Size = new Size(249, 24);
      this.lciHole6Exp.Text = "Hole6Exp";
      this.lciHole6Exp.TextSize = new Size(79, 13);
      this.layoutControlItem2.Control = (Control) this.txtTemplateID;
      this.layoutControlItem2.CustomizationFormText = "TemplateID";
      this.layoutControlItem2.Location = new Point(249, 240);
      this.layoutControlItem2.Name = "layoutControlItem2";
      this.layoutControlItem2.Size = new Size(249, 28);
      this.layoutControlItem2.Text = "TemplateID";
      this.layoutControlItem2.TextSize = new Size(79, 13);
      this.btnCancel.Location = new Point(423, 328);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(320, 328);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(522, 360);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmSys_Users_Goods);
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = "Sys_Users_Goods";
      this.Load += new EventHandler(this.FrmSys_Users_Goods_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtTemplateID.Properties.EndInit();
      this.txtPlace.Properties.EndInit();
      this.txtValidDate.Properties.EndInit();
      this.txtStrengthenLevel.Properties.EndInit();
      this.txtLuckCompose.Properties.EndInit();
      this.ckeIsBinds.Properties.EndInit();
      this.txtHole6Level.Properties.EndInit();
      this.txtHole6Exp.Properties.EndInit();
      this.txtHole6.Properties.EndInit();
      this.txtHole5Level.Properties.EndInit();
      this.txtHole5Exp.Properties.EndInit();
      this.txtHole5.Properties.EndInit();
      this.txtHole4.Properties.EndInit();
      this.txtHole3.Properties.EndInit();
      this.txtHole2.Properties.EndInit();
      this.txtHole1.Properties.EndInit();
      this.txtDefendCompose.Properties.EndInit();
      this.txtCount.Properties.EndInit();
      this.dteBeginDate.Properties.VistaTimeProperties.EndInit();
      this.dteBeginDate.Properties.EndInit();
      this.txtBagType.Properties.EndInit();
      this.txtAttackCompose.Properties.EndInit();
      this.txtAgilityCompose.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciHole6Level.EndInit();
      this.lciHole6.EndInit();
      this.lciHole4.EndInit();
      this.lciHole3.EndInit();
      this.lciHole2.EndInit();
      this.lciHole1.EndInit();
      this.lciAttackCompose.EndInit();
      this.lciDefendCompose.EndInit();
      this.lciAgilityCompose.EndInit();
      this.lciLuckCompose.EndInit();
      this.lciStrengthenLevel.EndInit();
      this.lciBagType.EndInit();
      this.lciCount.EndInit();
      this.lciBeginDate.EndInit();
      this.lciValidDate.EndInit();
      this.lciIsBinds.EndInit();
      this.layoutControlItem1.EndInit();
      this.lciHole5.EndInit();
      this.lciHole5Exp.EndInit();
      this.lciHole5Level.EndInit();
      this.lciHole6Exp.EndInit();
      this.layoutControlItem2.EndInit();
      this.ResumeLayout(false);
    }
  }
}
