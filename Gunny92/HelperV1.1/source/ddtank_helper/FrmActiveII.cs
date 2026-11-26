// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmActiveII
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
  public class FrmActiveII : XtraForm
  {
    private Active_Info m_info;
    private bool m_bAddNew = false;
    private int m_iActiveID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtActiveID;
    private LayoutControlItem lciActiveID;
    private TextEdit txtTitle;
    private LayoutControlItem lciTitle;
    private TextEdit txtDescription;
    private LayoutControlItem lciDescription;
    private TextEdit txtContent;
    private LayoutControlItem lciContent;
    private TextEdit txtAwardContent;
    private LayoutControlItem lciAwardContent;
    private LookUpEdit lueHasKey;
    private LayoutControlItem lciHasKey;
    private DateEdit dteStartDate;
    private LayoutControlItem lciStartDate;
    private DateEdit dteEndDate;
    private LayoutControlItem lciEndDate;
    private TextEdit txtIsOnly;
    private LayoutControlItem lciIsOnly;
    private TextEdit txtType;
    private LayoutControlItem lciType;
    private TextEdit txtActionTimeContent;
    private LayoutControlItem lciActionTimeContent;
    private CheckEdit ckeIsAdvance;
    private LayoutControlItem lciIsAdvance;
    private TextEdit txtGoodsExchangeTypes;
    private LayoutControlItem lciGoodsExchangeTypes;
    private TextEdit txtGoodsExchangeNum;
    private LayoutControlItem lciGoodsExchangeNum;
    private TextEdit txtlimitType;
    private LayoutControlItem lcilimitType;
    private TextEdit txtlimitValue;
    private LayoutControlItem lcilimitValue;
    private CheckEdit ckeIsShow;
    private LayoutControlItem lciIsShow;
    private TextEdit txtActiveType;
    private LayoutControlItem lciActiveType;
    private TextEdit txtIconID;
    private LayoutControlItem lciIconID;

    public FrmActiveII()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmActiveII(int _iActiveID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iActiveID = _iActiveID;
    }

    private void FrmActive_Load(object sender, EventArgs e)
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
      this.m_info = !this.m_bAddNew ? new Active_Info(this.m_iActiveID) : new Active_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Active_Info>(this.m_info);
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
      this.txtActiveID = new TextEdit();
      this.txtTitle = new TextEdit();
      this.txtDescription = new TextEdit();
      this.txtContent = new TextEdit();
      this.txtAwardContent = new TextEdit();
      this.lueHasKey = new LookUpEdit();
      this.dteStartDate = new DateEdit();
      this.dteEndDate = new DateEdit();
      this.txtIsOnly = new TextEdit();
      this.txtType = new TextEdit();
      this.txtActionTimeContent = new TextEdit();
      this.ckeIsAdvance = new CheckEdit();
      this.txtGoodsExchangeTypes = new TextEdit();
      this.txtGoodsExchangeNum = new TextEdit();
      this.txtlimitType = new TextEdit();
      this.txtlimitValue = new TextEdit();
      this.ckeIsShow = new CheckEdit();
      this.txtActiveType = new TextEdit();
      this.txtIconID = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciActiveID = new LayoutControlItem();
      this.lciTitle = new LayoutControlItem();
      this.lciDescription = new LayoutControlItem();
      this.lciContent = new LayoutControlItem();
      this.lciAwardContent = new LayoutControlItem();
      this.lciHasKey = new LayoutControlItem();
      this.lciStartDate = new LayoutControlItem();
      this.lciEndDate = new LayoutControlItem();
      this.lciIsOnly = new LayoutControlItem();
      this.lciType = new LayoutControlItem();
      this.lciActionTimeContent = new LayoutControlItem();
      this.lciIsAdvance = new LayoutControlItem();
      this.lciGoodsExchangeTypes = new LayoutControlItem();
      this.lciGoodsExchangeNum = new LayoutControlItem();
      this.lcilimitType = new LayoutControlItem();
      this.lcilimitValue = new LayoutControlItem();
      this.lciIsShow = new LayoutControlItem();
      this.lciActiveType = new LayoutControlItem();
      this.lciIconID = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtActiveID.Properties.BeginInit();
      this.txtTitle.Properties.BeginInit();
      this.txtDescription.Properties.BeginInit();
      this.txtContent.Properties.BeginInit();
      this.txtAwardContent.Properties.BeginInit();
      this.lueHasKey.Properties.BeginInit();
      this.dteStartDate.Properties.VistaTimeProperties.BeginInit();
      this.dteStartDate.Properties.BeginInit();
      this.dteEndDate.Properties.VistaTimeProperties.BeginInit();
      this.dteEndDate.Properties.BeginInit();
      this.txtIsOnly.Properties.BeginInit();
      this.txtType.Properties.BeginInit();
      this.txtActionTimeContent.Properties.BeginInit();
      this.ckeIsAdvance.Properties.BeginInit();
      this.txtGoodsExchangeTypes.Properties.BeginInit();
      this.txtGoodsExchangeNum.Properties.BeginInit();
      this.txtlimitType.Properties.BeginInit();
      this.txtlimitValue.Properties.BeginInit();
      this.ckeIsShow.Properties.BeginInit();
      this.txtActiveType.Properties.BeginInit();
      this.txtIconID.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciActiveID.BeginInit();
      this.lciTitle.BeginInit();
      this.lciDescription.BeginInit();
      this.lciContent.BeginInit();
      this.lciAwardContent.BeginInit();
      this.lciHasKey.BeginInit();
      this.lciStartDate.BeginInit();
      this.lciEndDate.BeginInit();
      this.lciIsOnly.BeginInit();
      this.lciType.BeginInit();
      this.lciActionTimeContent.BeginInit();
      this.lciIsAdvance.BeginInit();
      this.lciGoodsExchangeTypes.BeginInit();
      this.lciGoodsExchangeNum.BeginInit();
      this.lcilimitType.BeginInit();
      this.lcilimitValue.BeginInit();
      this.lciIsShow.BeginInit();
      this.lciActiveType.BeginInit();
      this.lciIconID.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 405);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtActiveID);
      this.layoutControl1.Controls.Add((Control) this.txtTitle);
      this.layoutControl1.Controls.Add((Control) this.txtDescription);
      this.layoutControl1.Controls.Add((Control) this.txtContent);
      this.layoutControl1.Controls.Add((Control) this.txtAwardContent);
      this.layoutControl1.Controls.Add((Control) this.lueHasKey);
      this.layoutControl1.Controls.Add((Control) this.dteStartDate);
      this.layoutControl1.Controls.Add((Control) this.dteEndDate);
      this.layoutControl1.Controls.Add((Control) this.txtIsOnly);
      this.layoutControl1.Controls.Add((Control) this.txtType);
      this.layoutControl1.Controls.Add((Control) this.txtActionTimeContent);
      this.layoutControl1.Controls.Add((Control) this.ckeIsAdvance);
      this.layoutControl1.Controls.Add((Control) this.txtGoodsExchangeTypes);
      this.layoutControl1.Controls.Add((Control) this.txtGoodsExchangeNum);
      this.layoutControl1.Controls.Add((Control) this.txtlimitType);
      this.layoutControl1.Controls.Add((Control) this.txtlimitValue);
      this.layoutControl1.Controls.Add((Control) this.ckeIsShow);
      this.layoutControl1.Controls.Add((Control) this.txtActiveType);
      this.layoutControl1.Controls.Add((Control) this.txtIconID);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 381);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtActiveID.Location = new Point(121, -81);
      this.txtActiveID.Name = "txtActiveID";
      this.txtActiveID.Size = new Size(553, 20);
      this.txtActiveID.StyleController = (IStyleController) this.layoutControl1;
      this.txtActiveID.TabIndex = 1;
      this.txtTitle.Location = new Point(121, 349);
      this.txtTitle.Name = "txtTitle";
      this.txtTitle.Size = new Size(553, 20);
      this.txtTitle.StyleController = (IStyleController) this.layoutControl1;
      this.txtTitle.TabIndex = 2;
      this.txtDescription.Location = new Point(121, 325);
      this.txtDescription.Name = "txtDescription";
      this.txtDescription.Size = new Size(553, 20);
      this.txtDescription.StyleController = (IStyleController) this.layoutControl1;
      this.txtDescription.TabIndex = 3;
      this.txtContent.Location = new Point(121, 301);
      this.txtContent.Name = "txtContent";
      this.txtContent.Size = new Size(553, 20);
      this.txtContent.StyleController = (IStyleController) this.layoutControl1;
      this.txtContent.TabIndex = 4;
      this.txtAwardContent.Location = new Point(121, 277);
      this.txtAwardContent.Name = "txtAwardContent";
      this.txtAwardContent.Size = new Size(553, 20);
      this.txtAwardContent.StyleController = (IStyleController) this.layoutControl1;
      this.txtAwardContent.TabIndex = 5;
      this.lueHasKey.Location = new Point(121, 253);
      this.lueHasKey.Name = "lueHasKey";
      this.lueHasKey.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.lueHasKey.Size = new Size(553, 20);
      this.lueHasKey.StyleController = (IStyleController) this.layoutControl1;
      this.lueHasKey.TabIndex = 6;
      this.dteStartDate.EditValue = (object) null;
      this.dteStartDate.Location = new Point(121, 229);
      this.dteStartDate.Name = "dteStartDate";
      this.dteStartDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteStartDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteStartDate.Size = new Size(553, 20);
      this.dteStartDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteStartDate.TabIndex = 7;
      this.dteEndDate.EditValue = (object) null;
      this.dteEndDate.Location = new Point(121, 205);
      this.dteEndDate.Name = "dteEndDate";
      this.dteEndDate.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.dteEndDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton()
      });
      this.dteEndDate.Size = new Size(553, 20);
      this.dteEndDate.StyleController = (IStyleController) this.layoutControl1;
      this.dteEndDate.TabIndex = 8;
      this.txtIsOnly.Location = new Point(121, 181);
      this.txtIsOnly.Name = "txtIsOnly";
      this.txtIsOnly.Size = new Size(553, 20);
      this.txtIsOnly.StyleController = (IStyleController) this.layoutControl1;
      this.txtIsOnly.TabIndex = 9;
      this.txtType.Location = new Point(121, 157);
      this.txtType.Name = "txtType";
      this.txtType.Size = new Size(553, 20);
      this.txtType.StyleController = (IStyleController) this.layoutControl1;
      this.txtType.TabIndex = 10;
      this.txtActionTimeContent.Location = new Point(121, 133);
      this.txtActionTimeContent.Name = "txtActionTimeContent";
      this.txtActionTimeContent.Size = new Size(553, 20);
      this.txtActionTimeContent.StyleController = (IStyleController) this.layoutControl1;
      this.txtActionTimeContent.TabIndex = 11;
      this.ckeIsAdvance.Location = new Point(121, 110);
      this.ckeIsAdvance.Name = "ckeIsAdvance";
      this.ckeIsAdvance.Properties.Caption = "IsAdvance";
      this.ckeIsAdvance.Size = new Size(553, 19);
      this.ckeIsAdvance.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsAdvance.TabIndex = 12;
      this.txtGoodsExchangeTypes.Location = new Point(121, 86);
      this.txtGoodsExchangeTypes.Name = "txtGoodsExchangeTypes";
      this.txtGoodsExchangeTypes.Size = new Size(553, 20);
      this.txtGoodsExchangeTypes.StyleController = (IStyleController) this.layoutControl1;
      this.txtGoodsExchangeTypes.TabIndex = 13;
      this.txtGoodsExchangeNum.Location = new Point(121, 62);
      this.txtGoodsExchangeNum.Name = "txtGoodsExchangeNum";
      this.txtGoodsExchangeNum.Size = new Size(553, 20);
      this.txtGoodsExchangeNum.StyleController = (IStyleController) this.layoutControl1;
      this.txtGoodsExchangeNum.TabIndex = 14;
      this.txtlimitType.Location = new Point(121, 38);
      this.txtlimitType.Name = "txtlimitType";
      this.txtlimitType.Size = new Size(553, 20);
      this.txtlimitType.StyleController = (IStyleController) this.layoutControl1;
      this.txtlimitType.TabIndex = 15;
      this.txtlimitValue.Location = new Point(121, 14);
      this.txtlimitValue.Name = "txtlimitValue";
      this.txtlimitValue.Size = new Size(553, 20);
      this.txtlimitValue.StyleController = (IStyleController) this.layoutControl1;
      this.txtlimitValue.TabIndex = 16;
      this.ckeIsShow.Location = new Point(121, -9);
      this.ckeIsShow.Name = "ckeIsShow";
      this.ckeIsShow.Properties.Caption = "IsShow";
      this.ckeIsShow.Size = new Size(553, 19);
      this.ckeIsShow.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsShow.TabIndex = 17;
      this.txtActiveType.Location = new Point(121, -33);
      this.txtActiveType.Name = "txtActiveType";
      this.txtActiveType.Size = new Size(553, 20);
      this.txtActiveType.StyleController = (IStyleController) this.layoutControl1;
      this.txtActiveType.TabIndex = 18;
      this.txtIconID.Location = new Point(121, -57);
      this.txtIconID.Name = "txtIconID";
      this.txtIconID.Size = new Size(553, 20);
      this.txtIconID.StyleController = (IStyleController) this.layoutControl1;
      this.txtIconID.TabIndex = 19;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[19]
      {
        (BaseLayoutItem) this.lciActiveID,
        (BaseLayoutItem) this.lciTitle,
        (BaseLayoutItem) this.lciDescription,
        (BaseLayoutItem) this.lciContent,
        (BaseLayoutItem) this.lciAwardContent,
        (BaseLayoutItem) this.lciHasKey,
        (BaseLayoutItem) this.lciStartDate,
        (BaseLayoutItem) this.lciEndDate,
        (BaseLayoutItem) this.lciIsOnly,
        (BaseLayoutItem) this.lciType,
        (BaseLayoutItem) this.lciActionTimeContent,
        (BaseLayoutItem) this.lciIsAdvance,
        (BaseLayoutItem) this.lciGoodsExchangeTypes,
        (BaseLayoutItem) this.lciGoodsExchangeNum,
        (BaseLayoutItem) this.lcilimitType,
        (BaseLayoutItem) this.lcilimitValue,
        (BaseLayoutItem) this.lciIsShow,
        (BaseLayoutItem) this.lciActiveType,
        (BaseLayoutItem) this.lciIconID
      });
      this.layoutControlGroup1.Location = new Point(0, -93);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(686, 474);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciActiveID.Control = (Control) this.txtActiveID;
      this.lciActiveID.CustomizationFormText = "lciActiveID";
      this.lciActiveID.Location = new Point(0, 0);
      this.lciActiveID.Name = "lciActiveID";
      this.lciActiveID.Size = new Size(666, 24);
      this.lciActiveID.Text = "ActiveID";
      this.lciActiveID.TextSize = new Size(106, 13);
      this.lciTitle.Control = (Control) this.txtTitle;
      this.lciTitle.CustomizationFormText = "lciTitle";
      this.lciTitle.Location = new Point(0, 430);
      this.lciTitle.Name = "lciTitle";
      this.lciTitle.Size = new Size(666, 24);
      this.lciTitle.Text = "Title";
      this.lciTitle.TextSize = new Size(106, 13);
      this.lciDescription.Control = (Control) this.txtDescription;
      this.lciDescription.CustomizationFormText = "lciDescription";
      this.lciDescription.Location = new Point(0, 406);
      this.lciDescription.Name = "lciDescription";
      this.lciDescription.Size = new Size(666, 24);
      this.lciDescription.Text = "Description";
      this.lciDescription.TextSize = new Size(106, 13);
      this.lciContent.Control = (Control) this.txtContent;
      this.lciContent.CustomizationFormText = "lciContent";
      this.lciContent.Location = new Point(0, 382);
      this.lciContent.Name = "lciContent";
      this.lciContent.Size = new Size(666, 24);
      this.lciContent.Text = "Content";
      this.lciContent.TextSize = new Size(106, 13);
      this.lciAwardContent.Control = (Control) this.txtAwardContent;
      this.lciAwardContent.CustomizationFormText = "lciAwardContent";
      this.lciAwardContent.Location = new Point(0, 358);
      this.lciAwardContent.Name = "lciAwardContent";
      this.lciAwardContent.Size = new Size(666, 24);
      this.lciAwardContent.Text = "AwardContent";
      this.lciAwardContent.TextSize = new Size(106, 13);
      this.lciHasKey.Control = (Control) this.lueHasKey;
      this.lciHasKey.CustomizationFormText = "lciHasKey";
      this.lciHasKey.Location = new Point(0, 334);
      this.lciHasKey.Name = "lciHasKey";
      this.lciHasKey.Size = new Size(666, 24);
      this.lciHasKey.Text = "HasKey";
      this.lciHasKey.TextSize = new Size(106, 13);
      this.lciStartDate.Control = (Control) this.dteStartDate;
      this.lciStartDate.CustomizationFormText = "lciStartDate";
      this.lciStartDate.Location = new Point(0, 310);
      this.lciStartDate.Name = "lciStartDate";
      this.lciStartDate.Size = new Size(666, 24);
      this.lciStartDate.Text = "StartDate";
      this.lciStartDate.TextSize = new Size(106, 13);
      this.lciEndDate.Control = (Control) this.dteEndDate;
      this.lciEndDate.CustomizationFormText = "lciEndDate";
      this.lciEndDate.Location = new Point(0, 286);
      this.lciEndDate.Name = "lciEndDate";
      this.lciEndDate.Size = new Size(666, 24);
      this.lciEndDate.Text = "EndDate";
      this.lciEndDate.TextSize = new Size(106, 13);
      this.lciIsOnly.Control = (Control) this.txtIsOnly;
      this.lciIsOnly.CustomizationFormText = "lciIsOnly";
      this.lciIsOnly.Location = new Point(0, 262);
      this.lciIsOnly.Name = "lciIsOnly";
      this.lciIsOnly.Size = new Size(666, 24);
      this.lciIsOnly.Text = "IsOnly";
      this.lciIsOnly.TextSize = new Size(106, 13);
      this.lciType.Control = (Control) this.txtType;
      this.lciType.CustomizationFormText = "lciType";
      this.lciType.Location = new Point(0, 238);
      this.lciType.Name = "lciType";
      this.lciType.Size = new Size(666, 24);
      this.lciType.Text = "Type";
      this.lciType.TextSize = new Size(106, 13);
      this.lciActionTimeContent.Control = (Control) this.txtActionTimeContent;
      this.lciActionTimeContent.CustomizationFormText = "lciActionTimeContent";
      this.lciActionTimeContent.Location = new Point(0, 214);
      this.lciActionTimeContent.Name = "lciActionTimeContent";
      this.lciActionTimeContent.Size = new Size(666, 24);
      this.lciActionTimeContent.Text = "ActionTimeContent";
      this.lciActionTimeContent.TextSize = new Size(106, 13);
      this.lciIsAdvance.Control = (Control) this.ckeIsAdvance;
      this.lciIsAdvance.CustomizationFormText = "lciIsAdvance";
      this.lciIsAdvance.Location = new Point(0, 191);
      this.lciIsAdvance.Name = "lciIsAdvance";
      this.lciIsAdvance.Size = new Size(666, 23);
      this.lciIsAdvance.Text = "IsAdvance";
      this.lciIsAdvance.TextSize = new Size(106, 13);
      this.lciGoodsExchangeTypes.Control = (Control) this.txtGoodsExchangeTypes;
      this.lciGoodsExchangeTypes.CustomizationFormText = "lciGoodsExchangeTypes";
      this.lciGoodsExchangeTypes.Location = new Point(0, 167);
      this.lciGoodsExchangeTypes.Name = "lciGoodsExchangeTypes";
      this.lciGoodsExchangeTypes.Size = new Size(666, 24);
      this.lciGoodsExchangeTypes.Text = "GoodsExchangeTypes";
      this.lciGoodsExchangeTypes.TextSize = new Size(106, 13);
      this.lciGoodsExchangeNum.Control = (Control) this.txtGoodsExchangeNum;
      this.lciGoodsExchangeNum.CustomizationFormText = "lciGoodsExchangeNum";
      this.lciGoodsExchangeNum.Location = new Point(0, 143);
      this.lciGoodsExchangeNum.Name = "lciGoodsExchangeNum";
      this.lciGoodsExchangeNum.Size = new Size(666, 24);
      this.lciGoodsExchangeNum.Text = "GoodsExchangeNum";
      this.lciGoodsExchangeNum.TextSize = new Size(106, 13);
      this.lcilimitType.Control = (Control) this.txtlimitType;
      this.lcilimitType.CustomizationFormText = "lcilimitType";
      this.lcilimitType.Location = new Point(0, 119);
      this.lcilimitType.Name = "lcilimitType";
      this.lcilimitType.Size = new Size(666, 24);
      this.lcilimitType.Text = "limitType";
      this.lcilimitType.TextSize = new Size(106, 13);
      this.lcilimitValue.Control = (Control) this.txtlimitValue;
      this.lcilimitValue.CustomizationFormText = "lcilimitValue";
      this.lcilimitValue.Location = new Point(0, 95);
      this.lcilimitValue.Name = "lcilimitValue";
      this.lcilimitValue.Size = new Size(666, 24);
      this.lcilimitValue.Text = "limitValue";
      this.lcilimitValue.TextSize = new Size(106, 13);
      this.lciIsShow.Control = (Control) this.ckeIsShow;
      this.lciIsShow.CustomizationFormText = "lciIsShow";
      this.lciIsShow.Location = new Point(0, 72);
      this.lciIsShow.Name = "lciIsShow";
      this.lciIsShow.Size = new Size(666, 23);
      this.lciIsShow.Text = "IsShow";
      this.lciIsShow.TextSize = new Size(106, 13);
      this.lciActiveType.Control = (Control) this.txtActiveType;
      this.lciActiveType.CustomizationFormText = "lciActiveType";
      this.lciActiveType.Location = new Point(0, 48);
      this.lciActiveType.Name = "lciActiveType";
      this.lciActiveType.Size = new Size(666, 24);
      this.lciActiveType.Text = "ActiveType";
      this.lciActiveType.TextSize = new Size(106, 13);
      this.lciIconID.Control = (Control) this.txtIconID;
      this.lciIconID.CustomizationFormText = "lciIconID";
      this.lciIconID.Location = new Point(0, 24);
      this.lciIconID.Name = "lciIconID";
      this.lciIconID.Size = new Size(666, 24);
      this.lciIconID.Text = "IconID";
      this.lciIconID.TextSize = new Size(106, 13);
      this.btnCancel.Location = new Point(601, 411);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(488, 411);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 447);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmActiveII);
      this.Text = "Active";
      this.Load += new EventHandler(this.FrmActive_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtActiveID.Properties.EndInit();
      this.txtTitle.Properties.EndInit();
      this.txtDescription.Properties.EndInit();
      this.txtContent.Properties.EndInit();
      this.txtAwardContent.Properties.EndInit();
      this.lueHasKey.Properties.EndInit();
      this.dteStartDate.Properties.VistaTimeProperties.EndInit();
      this.dteStartDate.Properties.EndInit();
      this.dteEndDate.Properties.VistaTimeProperties.EndInit();
      this.dteEndDate.Properties.EndInit();
      this.txtIsOnly.Properties.EndInit();
      this.txtType.Properties.EndInit();
      this.txtActionTimeContent.Properties.EndInit();
      this.ckeIsAdvance.Properties.EndInit();
      this.txtGoodsExchangeTypes.Properties.EndInit();
      this.txtGoodsExchangeNum.Properties.EndInit();
      this.txtlimitType.Properties.EndInit();
      this.txtlimitValue.Properties.EndInit();
      this.ckeIsShow.Properties.EndInit();
      this.txtActiveType.Properties.EndInit();
      this.txtIconID.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciActiveID.EndInit();
      this.lciTitle.EndInit();
      this.lciDescription.EndInit();
      this.lciContent.EndInit();
      this.lciAwardContent.EndInit();
      this.lciHasKey.EndInit();
      this.lciStartDate.EndInit();
      this.lciEndDate.EndInit();
      this.lciIsOnly.EndInit();
      this.lciType.EndInit();
      this.lciActionTimeContent.EndInit();
      this.lciIsAdvance.EndInit();
      this.lciGoodsExchangeTypes.EndInit();
      this.lciGoodsExchangeNum.EndInit();
      this.lcilimitType.EndInit();
      this.lcilimitValue.EndInit();
      this.lciIsShow.EndInit();
      this.lciActiveType.EndInit();
      this.lciIconID.EndInit();
      this.ResumeLayout(false);
    }
  }
}
