// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmGame_Map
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
  public class FrmGame_Map : XtraForm
  {
    private Game_Map_Info m_info;
    private bool m_bAddNew = false;
    private int m_iID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtID;
    private LayoutControlItem lciID;
    private TextEdit txtName;
    private LayoutControlItem lciName;
    private TextEdit txtDescription;
    private LayoutControlItem lciDescription;
    private TextEdit txtForegroundWidth;
    private LayoutControlItem lciForegroundWidth;
    private TextEdit txtForegroundHeight;
    private LayoutControlItem lciForegroundHeight;
    private TextEdit txtBackroundWidht;
    private LayoutControlItem lciBackroundWidht;
    private TextEdit txtBackroundHeight;
    private LayoutControlItem lciBackroundHeight;
    private TextEdit txtDeadWidth;
    private LayoutControlItem lciDeadWidth;
    private TextEdit txtDeadHeight;
    private LayoutControlItem lciDeadHeight;
    private TextEdit txtWeight;
    private LayoutControlItem lciWeight;
    private TextEdit txtDragIndex;
    private LayoutControlItem lciDragIndex;
    private TextEdit txtForePic;
    private LayoutControlItem lciForePic;
    private TextEdit txtBackPic;
    private LayoutControlItem lciBackPic;
    private TextEdit txtDeadPic;
    private LayoutControlItem lciDeadPic;
    private TextEdit txtPic;
    private LayoutControlItem lciPic;
    private TextEdit txtRemark;
    private LayoutControlItem lciRemark;
    private TextEdit txtBackMusic;
    private LayoutControlItem lciBackMusic;
    private TextEdit txtPosX;
    private LayoutControlItem lciPosX;
    private TextEdit txtType;
    private LayoutControlItem lciType;
    private TextEdit txtPosX1;
    private LayoutControlItem lciPosX1;

    public FrmGame_Map()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmGame_Map(int _iID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iID = _iID;
    }

    private void FrmGame_Map_Load(object sender, EventArgs e)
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
        this.DialogResult = DialogResult.OK;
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
      this.m_info = !this.m_bAddNew ? new Game_Map_Info(this.m_iID) : new Game_Map_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Game_Map_Info>(this.m_info);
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
      this.txtID = new TextEdit();
      this.txtName = new TextEdit();
      this.txtDescription = new TextEdit();
      this.txtForegroundWidth = new TextEdit();
      this.txtForegroundHeight = new TextEdit();
      this.txtBackroundWidht = new TextEdit();
      this.txtBackroundHeight = new TextEdit();
      this.txtDeadWidth = new TextEdit();
      this.txtDeadHeight = new TextEdit();
      this.txtWeight = new TextEdit();
      this.txtDragIndex = new TextEdit();
      this.txtForePic = new TextEdit();
      this.txtBackPic = new TextEdit();
      this.txtDeadPic = new TextEdit();
      this.txtPic = new TextEdit();
      this.txtRemark = new TextEdit();
      this.txtBackMusic = new TextEdit();
      this.txtPosX = new TextEdit();
      this.txtType = new TextEdit();
      this.txtPosX1 = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciName = new LayoutControlItem();
      this.lciDescription = new LayoutControlItem();
      this.lciForegroundWidth = new LayoutControlItem();
      this.lciForegroundHeight = new LayoutControlItem();
      this.lciBackroundWidht = new LayoutControlItem();
      this.lciBackroundHeight = new LayoutControlItem();
      this.lciDeadWidth = new LayoutControlItem();
      this.lciDeadHeight = new LayoutControlItem();
      this.lciWeight = new LayoutControlItem();
      this.lciDragIndex = new LayoutControlItem();
      this.lciForePic = new LayoutControlItem();
      this.lciBackPic = new LayoutControlItem();
      this.lciDeadPic = new LayoutControlItem();
      this.lciPic = new LayoutControlItem();
      this.lciRemark = new LayoutControlItem();
      this.lciBackMusic = new LayoutControlItem();
      this.lciPosX = new LayoutControlItem();
      this.lciType = new LayoutControlItem();
      this.lciPosX1 = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtName.Properties.BeginInit();
      this.txtDescription.Properties.BeginInit();
      this.txtForegroundWidth.Properties.BeginInit();
      this.txtForegroundHeight.Properties.BeginInit();
      this.txtBackroundWidht.Properties.BeginInit();
      this.txtBackroundHeight.Properties.BeginInit();
      this.txtDeadWidth.Properties.BeginInit();
      this.txtDeadHeight.Properties.BeginInit();
      this.txtWeight.Properties.BeginInit();
      this.txtDragIndex.Properties.BeginInit();
      this.txtForePic.Properties.BeginInit();
      this.txtBackPic.Properties.BeginInit();
      this.txtDeadPic.Properties.BeginInit();
      this.txtPic.Properties.BeginInit();
      this.txtRemark.Properties.BeginInit();
      this.txtBackMusic.Properties.BeginInit();
      this.txtPosX.Properties.BeginInit();
      this.txtType.Properties.BeginInit();
      this.txtPosX1.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciName.BeginInit();
      this.lciDescription.BeginInit();
      this.lciForegroundWidth.BeginInit();
      this.lciForegroundHeight.BeginInit();
      this.lciBackroundWidht.BeginInit();
      this.lciBackroundHeight.BeginInit();
      this.lciDeadWidth.BeginInit();
      this.lciDeadHeight.BeginInit();
      this.lciWeight.BeginInit();
      this.lciDragIndex.BeginInit();
      this.lciForePic.BeginInit();
      this.lciBackPic.BeginInit();
      this.lciDeadPic.BeginInit();
      this.lciPic.BeginInit();
      this.lciRemark.BeginInit();
      this.lciBackMusic.BeginInit();
      this.lciPosX.BeginInit();
      this.lciType.BeginInit();
      this.lciPosX1.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 291);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtName);
      this.layoutControl1.Controls.Add((Control) this.txtDescription);
      this.layoutControl1.Controls.Add((Control) this.txtForegroundWidth);
      this.layoutControl1.Controls.Add((Control) this.txtForegroundHeight);
      this.layoutControl1.Controls.Add((Control) this.txtBackroundWidht);
      this.layoutControl1.Controls.Add((Control) this.txtBackroundHeight);
      this.layoutControl1.Controls.Add((Control) this.txtDeadWidth);
      this.layoutControl1.Controls.Add((Control) this.txtDeadHeight);
      this.layoutControl1.Controls.Add((Control) this.txtWeight);
      this.layoutControl1.Controls.Add((Control) this.txtDragIndex);
      this.layoutControl1.Controls.Add((Control) this.txtForePic);
      this.layoutControl1.Controls.Add((Control) this.txtBackPic);
      this.layoutControl1.Controls.Add((Control) this.txtDeadPic);
      this.layoutControl1.Controls.Add((Control) this.txtPic);
      this.layoutControl1.Controls.Add((Control) this.txtRemark);
      this.layoutControl1.Controls.Add((Control) this.txtBackMusic);
      this.layoutControl1.Controls.Add((Control) this.txtPosX);
      this.layoutControl1.Controls.Add((Control) this.txtType);
      this.layoutControl1.Controls.Add((Control) this.txtPosX1);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 267);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(102, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(248, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtName.Location = new Point(444, 12);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(247, 20);
      this.txtName.StyleController = (IStyleController) this.layoutControl1;
      this.txtName.TabIndex = 2;
      this.txtDescription.Location = new Point(443, 228);
      this.txtDescription.Name = "txtDescription";
      this.txtDescription.Size = new Size(248, 20);
      this.txtDescription.StyleController = (IStyleController) this.layoutControl1;
      this.txtDescription.TabIndex = 3;
      this.txtForegroundWidth.Location = new Point(102, 228);
      this.txtForegroundWidth.Name = "txtForegroundWidth";
      this.txtForegroundWidth.Size = new Size(247, 20);
      this.txtForegroundWidth.StyleController = (IStyleController) this.layoutControl1;
      this.txtForegroundWidth.TabIndex = 4;
      this.txtForegroundHeight.Location = new Point(443, 204);
      this.txtForegroundHeight.Name = "txtForegroundHeight";
      this.txtForegroundHeight.Size = new Size(248, 20);
      this.txtForegroundHeight.StyleController = (IStyleController) this.layoutControl1;
      this.txtForegroundHeight.TabIndex = 5;
      this.txtBackroundWidht.Location = new Point(102, 204);
      this.txtBackroundWidht.Name = "txtBackroundWidht";
      this.txtBackroundWidht.Size = new Size(247, 20);
      this.txtBackroundWidht.StyleController = (IStyleController) this.layoutControl1;
      this.txtBackroundWidht.TabIndex = 6;
      this.txtBackroundHeight.Location = new Point(443, 180);
      this.txtBackroundHeight.Name = "txtBackroundHeight";
      this.txtBackroundHeight.Size = new Size(248, 20);
      this.txtBackroundHeight.StyleController = (IStyleController) this.layoutControl1;
      this.txtBackroundHeight.TabIndex = 7;
      this.txtDeadWidth.Location = new Point(102, 180);
      this.txtDeadWidth.Name = "txtDeadWidth";
      this.txtDeadWidth.Size = new Size(247, 20);
      this.txtDeadWidth.StyleController = (IStyleController) this.layoutControl1;
      this.txtDeadWidth.TabIndex = 8;
      this.txtDeadHeight.Location = new Point(443, 156);
      this.txtDeadHeight.Name = "txtDeadHeight";
      this.txtDeadHeight.Size = new Size(248, 20);
      this.txtDeadHeight.StyleController = (IStyleController) this.layoutControl1;
      this.txtDeadHeight.TabIndex = 9;
      this.txtWeight.Location = new Point(102, 156);
      this.txtWeight.Name = "txtWeight";
      this.txtWeight.Size = new Size(247, 20);
      this.txtWeight.StyleController = (IStyleController) this.layoutControl1;
      this.txtWeight.TabIndex = 10;
      this.txtDragIndex.Location = new Point(444, 132);
      this.txtDragIndex.Name = "txtDragIndex";
      this.txtDragIndex.Size = new Size(247, 20);
      this.txtDragIndex.StyleController = (IStyleController) this.layoutControl1;
      this.txtDragIndex.TabIndex = 11;
      this.txtForePic.Location = new Point(102, 132);
      this.txtForePic.Name = "txtForePic";
      this.txtForePic.Size = new Size(248, 20);
      this.txtForePic.StyleController = (IStyleController) this.layoutControl1;
      this.txtForePic.TabIndex = 12;
      this.txtBackPic.Location = new Point(444, 108);
      this.txtBackPic.Name = "txtBackPic";
      this.txtBackPic.Size = new Size(247, 20);
      this.txtBackPic.StyleController = (IStyleController) this.layoutControl1;
      this.txtBackPic.TabIndex = 13;
      this.txtDeadPic.Location = new Point(102, 108);
      this.txtDeadPic.Name = "txtDeadPic";
      this.txtDeadPic.Size = new Size(248, 20);
      this.txtDeadPic.StyleController = (IStyleController) this.layoutControl1;
      this.txtDeadPic.TabIndex = 14;
      this.txtPic.Location = new Point(444, 84);
      this.txtPic.Name = "txtPic";
      this.txtPic.Size = new Size(247, 20);
      this.txtPic.StyleController = (IStyleController) this.layoutControl1;
      this.txtPic.TabIndex = 15;
      this.txtRemark.Location = new Point(102, 84);
      this.txtRemark.Name = "txtRemark";
      this.txtRemark.Size = new Size(248, 20);
      this.txtRemark.StyleController = (IStyleController) this.layoutControl1;
      this.txtRemark.TabIndex = 16;
      this.txtBackMusic.Location = new Point(444, 60);
      this.txtBackMusic.Name = "txtBackMusic";
      this.txtBackMusic.Size = new Size(247, 20);
      this.txtBackMusic.StyleController = (IStyleController) this.layoutControl1;
      this.txtBackMusic.TabIndex = 17;
      this.txtPosX.Location = new Point(102, 60);
      this.txtPosX.Name = "txtPosX";
      this.txtPosX.Size = new Size(248, 20);
      this.txtPosX.StyleController = (IStyleController) this.layoutControl1;
      this.txtPosX.TabIndex = 18;
      this.txtType.Location = new Point(444, 36);
      this.txtType.Name = "txtType";
      this.txtType.Size = new Size(247, 20);
      this.txtType.StyleController = (IStyleController) this.layoutControl1;
      this.txtType.TabIndex = 19;
      this.txtPosX1.Location = new Point(102, 36);
      this.txtPosX1.Name = "txtPosX1";
      this.txtPosX1.Size = new Size(248, 20);
      this.txtPosX1.StyleController = (IStyleController) this.layoutControl1;
      this.txtPosX1.TabIndex = 20;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[20]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciForegroundWidth,
        (BaseLayoutItem) this.lciBackroundWidht,
        (BaseLayoutItem) this.lciDeadWidth,
        (BaseLayoutItem) this.lciWeight,
        (BaseLayoutItem) this.lciForePic,
        (BaseLayoutItem) this.lciDeadPic,
        (BaseLayoutItem) this.lciRemark,
        (BaseLayoutItem) this.lciPosX,
        (BaseLayoutItem) this.lciPosX1,
        (BaseLayoutItem) this.lciName,
        (BaseLayoutItem) this.lciType,
        (BaseLayoutItem) this.lciBackMusic,
        (BaseLayoutItem) this.lciPic,
        (BaseLayoutItem) this.lciBackPic,
        (BaseLayoutItem) this.lciDragIndex,
        (BaseLayoutItem) this.lciDeadHeight,
        (BaseLayoutItem) this.lciBackroundHeight,
        (BaseLayoutItem) this.lciForegroundHeight,
        (BaseLayoutItem) this.lciDescription
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 267);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(342, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(87, 13);
      this.lciName.Control = (Control) this.txtName;
      this.lciName.CustomizationFormText = "lciName";
      this.lciName.Location = new Point(342, 0);
      this.lciName.Name = "lciName";
      this.lciName.Size = new Size(341, 24);
      this.lciName.Text = "Name";
      this.lciName.TextSize = new Size(87, 13);
      this.lciDescription.Control = (Control) this.txtDescription;
      this.lciDescription.CustomizationFormText = "lciDescription";
      this.lciDescription.Location = new Point(341, 216);
      this.lciDescription.Name = "lciDescription";
      this.lciDescription.Size = new Size(342, 31);
      this.lciDescription.Text = "Description";
      this.lciDescription.TextSize = new Size(87, 13);
      this.lciForegroundWidth.Control = (Control) this.txtForegroundWidth;
      this.lciForegroundWidth.CustomizationFormText = "lciForegroundWidth";
      this.lciForegroundWidth.Location = new Point(0, 216);
      this.lciForegroundWidth.Name = "lciForegroundWidth";
      this.lciForegroundWidth.Size = new Size(341, 31);
      this.lciForegroundWidth.Text = "ForegroundWidth";
      this.lciForegroundWidth.TextSize = new Size(87, 13);
      this.lciForegroundHeight.Control = (Control) this.txtForegroundHeight;
      this.lciForegroundHeight.CustomizationFormText = "lciForegroundHeight";
      this.lciForegroundHeight.Location = new Point(341, 192);
      this.lciForegroundHeight.Name = "lciForegroundHeight";
      this.lciForegroundHeight.Size = new Size(342, 24);
      this.lciForegroundHeight.Text = "ForegroundHeight";
      this.lciForegroundHeight.TextSize = new Size(87, 13);
      this.lciBackroundWidht.Control = (Control) this.txtBackroundWidht;
      this.lciBackroundWidht.CustomizationFormText = "lciBackroundWidht";
      this.lciBackroundWidht.Location = new Point(0, 192);
      this.lciBackroundWidht.Name = "lciBackroundWidht";
      this.lciBackroundWidht.Size = new Size(341, 24);
      this.lciBackroundWidht.Text = "BackroundWidht";
      this.lciBackroundWidht.TextSize = new Size(87, 13);
      this.lciBackroundHeight.Control = (Control) this.txtBackroundHeight;
      this.lciBackroundHeight.CustomizationFormText = "lciBackroundHeight";
      this.lciBackroundHeight.Location = new Point(341, 168);
      this.lciBackroundHeight.Name = "lciBackroundHeight";
      this.lciBackroundHeight.Size = new Size(342, 24);
      this.lciBackroundHeight.Text = "BackroundHeight";
      this.lciBackroundHeight.TextSize = new Size(87, 13);
      this.lciDeadWidth.Control = (Control) this.txtDeadWidth;
      this.lciDeadWidth.CustomizationFormText = "lciDeadWidth";
      this.lciDeadWidth.Location = new Point(0, 168);
      this.lciDeadWidth.Name = "lciDeadWidth";
      this.lciDeadWidth.Size = new Size(341, 24);
      this.lciDeadWidth.Text = "DeadWidth";
      this.lciDeadWidth.TextSize = new Size(87, 13);
      this.lciDeadHeight.Control = (Control) this.txtDeadHeight;
      this.lciDeadHeight.CustomizationFormText = "lciDeadHeight";
      this.lciDeadHeight.Location = new Point(341, 144);
      this.lciDeadHeight.Name = "lciDeadHeight";
      this.lciDeadHeight.Size = new Size(342, 24);
      this.lciDeadHeight.Text = "DeadHeight";
      this.lciDeadHeight.TextSize = new Size(87, 13);
      this.lciWeight.Control = (Control) this.txtWeight;
      this.lciWeight.CustomizationFormText = "lciWeight";
      this.lciWeight.Location = new Point(0, 144);
      this.lciWeight.Name = "lciWeight";
      this.lciWeight.Size = new Size(341, 24);
      this.lciWeight.Text = "Weight";
      this.lciWeight.TextSize = new Size(87, 13);
      this.lciDragIndex.Control = (Control) this.txtDragIndex;
      this.lciDragIndex.CustomizationFormText = "lciDragIndex";
      this.lciDragIndex.Location = new Point(342, 120);
      this.lciDragIndex.Name = "lciDragIndex";
      this.lciDragIndex.Size = new Size(341, 24);
      this.lciDragIndex.Text = "DragIndex";
      this.lciDragIndex.TextSize = new Size(87, 13);
      this.lciForePic.Control = (Control) this.txtForePic;
      this.lciForePic.CustomizationFormText = "lciForePic";
      this.lciForePic.Location = new Point(0, 120);
      this.lciForePic.Name = "lciForePic";
      this.lciForePic.Size = new Size(342, 24);
      this.lciForePic.Text = "ForePic";
      this.lciForePic.TextSize = new Size(87, 13);
      this.lciBackPic.Control = (Control) this.txtBackPic;
      this.lciBackPic.CustomizationFormText = "lciBackPic";
      this.lciBackPic.Location = new Point(342, 96);
      this.lciBackPic.Name = "lciBackPic";
      this.lciBackPic.Size = new Size(341, 24);
      this.lciBackPic.Text = "BackPic";
      this.lciBackPic.TextSize = new Size(87, 13);
      this.lciDeadPic.Control = (Control) this.txtDeadPic;
      this.lciDeadPic.CustomizationFormText = "lciDeadPic";
      this.lciDeadPic.Location = new Point(0, 96);
      this.lciDeadPic.Name = "lciDeadPic";
      this.lciDeadPic.Size = new Size(342, 24);
      this.lciDeadPic.Text = "DeadPic";
      this.lciDeadPic.TextSize = new Size(87, 13);
      this.lciPic.Control = (Control) this.txtPic;
      this.lciPic.CustomizationFormText = "lciPic";
      this.lciPic.Location = new Point(342, 72);
      this.lciPic.Name = "lciPic";
      this.lciPic.Size = new Size(341, 24);
      this.lciPic.Text = "Pic";
      this.lciPic.TextSize = new Size(87, 13);
      this.lciRemark.Control = (Control) this.txtRemark;
      this.lciRemark.CustomizationFormText = "lciRemark";
      this.lciRemark.Location = new Point(0, 72);
      this.lciRemark.Name = "lciRemark";
      this.lciRemark.Size = new Size(342, 24);
      this.lciRemark.Text = "Remark";
      this.lciRemark.TextSize = new Size(87, 13);
      this.lciBackMusic.Control = (Control) this.txtBackMusic;
      this.lciBackMusic.CustomizationFormText = "lciBackMusic";
      this.lciBackMusic.Location = new Point(342, 48);
      this.lciBackMusic.Name = "lciBackMusic";
      this.lciBackMusic.Size = new Size(341, 24);
      this.lciBackMusic.Text = "BackMusic";
      this.lciBackMusic.TextSize = new Size(87, 13);
      this.lciPosX.Control = (Control) this.txtPosX;
      this.lciPosX.CustomizationFormText = "lciPosX";
      this.lciPosX.Location = new Point(0, 48);
      this.lciPosX.Name = "lciPosX";
      this.lciPosX.Size = new Size(342, 24);
      this.lciPosX.Text = "PosX";
      this.lciPosX.TextSize = new Size(87, 13);
      this.lciType.Control = (Control) this.txtType;
      this.lciType.CustomizationFormText = "lciType";
      this.lciType.Location = new Point(342, 24);
      this.lciType.Name = "lciType";
      this.lciType.Size = new Size(341, 24);
      this.lciType.Text = "Type";
      this.lciType.TextSize = new Size(87, 13);
      this.lciPosX1.Control = (Control) this.txtPosX1;
      this.lciPosX1.CustomizationFormText = "lciPosX1";
      this.lciPosX1.Location = new Point(0, 24);
      this.lciPosX1.Name = "lciPosX1";
      this.lciPosX1.Size = new Size(342, 24);
      this.lciPosX1.Text = "PosX1";
      this.lciPosX1.TextSize = new Size(87, 13);
      this.btnCancel.Location = new Point(620, 297);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(507, 297);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 334);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmGame_Map);
      this.Text = "Game_Map";
      this.Load += new EventHandler(this.FrmGame_Map_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtName.Properties.EndInit();
      this.txtDescription.Properties.EndInit();
      this.txtForegroundWidth.Properties.EndInit();
      this.txtForegroundHeight.Properties.EndInit();
      this.txtBackroundWidht.Properties.EndInit();
      this.txtBackroundHeight.Properties.EndInit();
      this.txtDeadWidth.Properties.EndInit();
      this.txtDeadHeight.Properties.EndInit();
      this.txtWeight.Properties.EndInit();
      this.txtDragIndex.Properties.EndInit();
      this.txtForePic.Properties.EndInit();
      this.txtBackPic.Properties.EndInit();
      this.txtDeadPic.Properties.EndInit();
      this.txtPic.Properties.EndInit();
      this.txtRemark.Properties.EndInit();
      this.txtBackMusic.Properties.EndInit();
      this.txtPosX.Properties.EndInit();
      this.txtType.Properties.EndInit();
      this.txtPosX1.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciName.EndInit();
      this.lciDescription.EndInit();
      this.lciForegroundWidth.EndInit();
      this.lciForegroundHeight.EndInit();
      this.lciBackroundWidht.EndInit();
      this.lciBackroundHeight.EndInit();
      this.lciDeadWidth.EndInit();
      this.lciDeadHeight.EndInit();
      this.lciWeight.EndInit();
      this.lciDragIndex.EndInit();
      this.lciForePic.EndInit();
      this.lciBackPic.EndInit();
      this.lciDeadPic.EndInit();
      this.lciPic.EndInit();
      this.lciRemark.EndInit();
      this.lciBackMusic.EndInit();
      this.lciPosX.EndInit();
      this.lciType.EndInit();
      this.lciPosX1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
