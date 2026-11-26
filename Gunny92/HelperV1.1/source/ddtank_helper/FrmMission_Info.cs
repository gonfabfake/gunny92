// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmMission_Info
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
  public class FrmMission_Info : XtraForm
  {
    private Mission_Info_Info m_info;
    private bool m_bAddNew = false;
    private int m_iId;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtId;
    private LayoutControlItem lciId;
    private TextEdit txtName;
    private LayoutControlItem lciName;
    private TextEdit txtTotalCount;
    private LayoutControlItem lciTotalCount;
    private TextEdit txtTotalTurn;
    private LayoutControlItem lciTotalTurn;
    private TextEdit txtScript;
    private LayoutControlItem lciScript;
    private TextEdit txtSuccess;
    private LayoutControlItem lciSuccess;
    private TextEdit txtFailure;
    private LayoutControlItem lciFailure;
    private TextEdit txtDescription;
    private LayoutControlItem lciDescription;
    private TextEdit txtIncrementDelay;
    private LayoutControlItem lciIncrementDelay;
    private TextEdit txtDelay;
    private LayoutControlItem lciDelay;
    private TextEdit txtTitle;
    private LayoutControlItem lciTitle;
    private TextEdit txtParam1;
    private LayoutControlItem lciParam1;
    private TextEdit txtParam2;
    private LayoutControlItem lciParam2;

    public FrmMission_Info()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmMission_Info(int _iId)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iId = _iId;
    }

    private void FrmMission_Info_Load(object sender, EventArgs e)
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
      this.m_info = !this.m_bAddNew ? new Mission_Info_Info(this.m_iId) : new Mission_Info_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Mission_Info_Info>(this.m_info);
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
      this.txtId = new TextEdit();
      this.txtName = new TextEdit();
      this.txtTotalCount = new TextEdit();
      this.txtTotalTurn = new TextEdit();
      this.txtScript = new TextEdit();
      this.txtSuccess = new TextEdit();
      this.txtFailure = new TextEdit();
      this.txtDescription = new TextEdit();
      this.txtIncrementDelay = new TextEdit();
      this.txtDelay = new TextEdit();
      this.txtTitle = new TextEdit();
      this.txtParam1 = new TextEdit();
      this.txtParam2 = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciId = new LayoutControlItem();
      this.lciName = new LayoutControlItem();
      this.lciTotalCount = new LayoutControlItem();
      this.lciTotalTurn = new LayoutControlItem();
      this.lciScript = new LayoutControlItem();
      this.lciSuccess = new LayoutControlItem();
      this.lciFailure = new LayoutControlItem();
      this.lciDescription = new LayoutControlItem();
      this.lciIncrementDelay = new LayoutControlItem();
      this.lciDelay = new LayoutControlItem();
      this.lciTitle = new LayoutControlItem();
      this.lciParam1 = new LayoutControlItem();
      this.lciParam2 = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtId.Properties.BeginInit();
      this.txtName.Properties.BeginInit();
      this.txtTotalCount.Properties.BeginInit();
      this.txtTotalTurn.Properties.BeginInit();
      this.txtScript.Properties.BeginInit();
      this.txtSuccess.Properties.BeginInit();
      this.txtFailure.Properties.BeginInit();
      this.txtDescription.Properties.BeginInit();
      this.txtIncrementDelay.Properties.BeginInit();
      this.txtDelay.Properties.BeginInit();
      this.txtTitle.Properties.BeginInit();
      this.txtParam1.Properties.BeginInit();
      this.txtParam2.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciId.BeginInit();
      this.lciName.BeginInit();
      this.lciTotalCount.BeginInit();
      this.lciTotalTurn.BeginInit();
      this.lciScript.BeginInit();
      this.lciSuccess.BeginInit();
      this.lciFailure.BeginInit();
      this.lciDescription.BeginInit();
      this.lciIncrementDelay.BeginInit();
      this.lciDelay.BeginInit();
      this.lciTitle.BeginInit();
      this.lciParam1.BeginInit();
      this.lciParam2.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(771, 367);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtId);
      this.layoutControl1.Controls.Add((Control) this.txtName);
      this.layoutControl1.Controls.Add((Control) this.txtTotalCount);
      this.layoutControl1.Controls.Add((Control) this.txtTotalTurn);
      this.layoutControl1.Controls.Add((Control) this.txtScript);
      this.layoutControl1.Controls.Add((Control) this.txtSuccess);
      this.layoutControl1.Controls.Add((Control) this.txtFailure);
      this.layoutControl1.Controls.Add((Control) this.txtDescription);
      this.layoutControl1.Controls.Add((Control) this.txtIncrementDelay);
      this.layoutControl1.Controls.Add((Control) this.txtDelay);
      this.layoutControl1.Controls.Add((Control) this.txtTitle);
      this.layoutControl1.Controls.Add((Control) this.txtParam1);
      this.layoutControl1.Controls.Add((Control) this.txtParam2);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(767, 343);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtId.Location = new Point(91, 12);
      this.txtId.Name = "txtId";
      this.txtId.Size = new Size(664, 20);
      this.txtId.StyleController = (IStyleController) this.layoutControl1;
      this.txtId.TabIndex = 1;
      this.txtName.Location = new Point(91, 300);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(664, 20);
      this.txtName.StyleController = (IStyleController) this.layoutControl1;
      this.txtName.TabIndex = 2;
      this.txtTotalCount.Location = new Point(91, 276);
      this.txtTotalCount.Name = "txtTotalCount";
      this.txtTotalCount.Size = new Size(664, 20);
      this.txtTotalCount.StyleController = (IStyleController) this.layoutControl1;
      this.txtTotalCount.TabIndex = 3;
      this.txtTotalTurn.Location = new Point(91, 252);
      this.txtTotalTurn.Name = "txtTotalTurn";
      this.txtTotalTurn.Size = new Size(664, 20);
      this.txtTotalTurn.StyleController = (IStyleController) this.layoutControl1;
      this.txtTotalTurn.TabIndex = 4;
      this.txtScript.Location = new Point(91, 228);
      this.txtScript.Name = "txtScript";
      this.txtScript.Size = new Size(664, 20);
      this.txtScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtScript.TabIndex = 5;
      this.txtSuccess.Location = new Point(91, 204);
      this.txtSuccess.Name = "txtSuccess";
      this.txtSuccess.Size = new Size(664, 20);
      this.txtSuccess.StyleController = (IStyleController) this.layoutControl1;
      this.txtSuccess.TabIndex = 6;
      this.txtFailure.Location = new Point(91, 180);
      this.txtFailure.Name = "txtFailure";
      this.txtFailure.Size = new Size(664, 20);
      this.txtFailure.StyleController = (IStyleController) this.layoutControl1;
      this.txtFailure.TabIndex = 7;
      this.txtDescription.Location = new Point(91, 156);
      this.txtDescription.Name = "txtDescription";
      this.txtDescription.Size = new Size(664, 20);
      this.txtDescription.StyleController = (IStyleController) this.layoutControl1;
      this.txtDescription.TabIndex = 8;
      this.txtIncrementDelay.Location = new Point(91, 132);
      this.txtIncrementDelay.Name = "txtIncrementDelay";
      this.txtIncrementDelay.Size = new Size(664, 20);
      this.txtIncrementDelay.StyleController = (IStyleController) this.layoutControl1;
      this.txtIncrementDelay.TabIndex = 9;
      this.txtDelay.Location = new Point(91, 108);
      this.txtDelay.Name = "txtDelay";
      this.txtDelay.Size = new Size(664, 20);
      this.txtDelay.StyleController = (IStyleController) this.layoutControl1;
      this.txtDelay.TabIndex = 10;
      this.txtTitle.Location = new Point(91, 84);
      this.txtTitle.Name = "txtTitle";
      this.txtTitle.Size = new Size(664, 20);
      this.txtTitle.StyleController = (IStyleController) this.layoutControl1;
      this.txtTitle.TabIndex = 11;
      this.txtParam1.Location = new Point(91, 60);
      this.txtParam1.Name = "txtParam1";
      this.txtParam1.Size = new Size(664, 20);
      this.txtParam1.StyleController = (IStyleController) this.layoutControl1;
      this.txtParam1.TabIndex = 12;
      this.txtParam2.Location = new Point(91, 36);
      this.txtParam2.Name = "txtParam2";
      this.txtParam2.Size = new Size(664, 20);
      this.txtParam2.StyleController = (IStyleController) this.layoutControl1;
      this.txtParam2.TabIndex = 13;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[13]
      {
        (BaseLayoutItem) this.lciId,
        (BaseLayoutItem) this.lciName,
        (BaseLayoutItem) this.lciTotalCount,
        (BaseLayoutItem) this.lciTotalTurn,
        (BaseLayoutItem) this.lciScript,
        (BaseLayoutItem) this.lciSuccess,
        (BaseLayoutItem) this.lciFailure,
        (BaseLayoutItem) this.lciDescription,
        (BaseLayoutItem) this.lciIncrementDelay,
        (BaseLayoutItem) this.lciDelay,
        (BaseLayoutItem) this.lciTitle,
        (BaseLayoutItem) this.lciParam1,
        (BaseLayoutItem) this.lciParam2
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(767, 343);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciId.Control = (Control) this.txtId;
      this.lciId.CustomizationFormText = "lciId";
      this.lciId.Location = new Point(0, 0);
      this.lciId.Name = "lciId";
      this.lciId.Size = new Size(747, 24);
      this.lciId.Text = "Id";
      this.lciId.TextSize = new Size(76, 13);
      this.lciName.Control = (Control) this.txtName;
      this.lciName.CustomizationFormText = "lciName";
      this.lciName.Location = new Point(0, 288);
      this.lciName.Name = "lciName";
      this.lciName.Size = new Size(747, 35);
      this.lciName.Text = "Name";
      this.lciName.TextSize = new Size(76, 13);
      this.lciTotalCount.Control = (Control) this.txtTotalCount;
      this.lciTotalCount.CustomizationFormText = "lciTotalCount";
      this.lciTotalCount.Location = new Point(0, 264);
      this.lciTotalCount.Name = "lciTotalCount";
      this.lciTotalCount.Size = new Size(747, 24);
      this.lciTotalCount.Text = "TotalCount";
      this.lciTotalCount.TextSize = new Size(76, 13);
      this.lciTotalTurn.Control = (Control) this.txtTotalTurn;
      this.lciTotalTurn.CustomizationFormText = "lciTotalTurn";
      this.lciTotalTurn.Location = new Point(0, 240);
      this.lciTotalTurn.Name = "lciTotalTurn";
      this.lciTotalTurn.Size = new Size(747, 24);
      this.lciTotalTurn.Text = "TotalTurn";
      this.lciTotalTurn.TextSize = new Size(76, 13);
      this.lciScript.Control = (Control) this.txtScript;
      this.lciScript.CustomizationFormText = "lciScript";
      this.lciScript.Location = new Point(0, 216);
      this.lciScript.Name = "lciScript";
      this.lciScript.Size = new Size(747, 24);
      this.lciScript.Text = "Script";
      this.lciScript.TextSize = new Size(76, 13);
      this.lciSuccess.Control = (Control) this.txtSuccess;
      this.lciSuccess.CustomizationFormText = "lciSuccess";
      this.lciSuccess.Location = new Point(0, 192);
      this.lciSuccess.Name = "lciSuccess";
      this.lciSuccess.Size = new Size(747, 24);
      this.lciSuccess.Text = "Success";
      this.lciSuccess.TextSize = new Size(76, 13);
      this.lciFailure.Control = (Control) this.txtFailure;
      this.lciFailure.CustomizationFormText = "lciFailure";
      this.lciFailure.Location = new Point(0, 168);
      this.lciFailure.Name = "lciFailure";
      this.lciFailure.Size = new Size(747, 24);
      this.lciFailure.Text = "Failure";
      this.lciFailure.TextSize = new Size(76, 13);
      this.lciDescription.Control = (Control) this.txtDescription;
      this.lciDescription.CustomizationFormText = "lciDescription";
      this.lciDescription.Location = new Point(0, 144);
      this.lciDescription.Name = "lciDescription";
      this.lciDescription.Size = new Size(747, 24);
      this.lciDescription.Text = "Description";
      this.lciDescription.TextSize = new Size(76, 13);
      this.lciIncrementDelay.Control = (Control) this.txtIncrementDelay;
      this.lciIncrementDelay.CustomizationFormText = "lciIncrementDelay";
      this.lciIncrementDelay.Location = new Point(0, 120);
      this.lciIncrementDelay.Name = "lciIncrementDelay";
      this.lciIncrementDelay.Size = new Size(747, 24);
      this.lciIncrementDelay.Text = "IncrementDelay";
      this.lciIncrementDelay.TextSize = new Size(76, 13);
      this.lciDelay.Control = (Control) this.txtDelay;
      this.lciDelay.CustomizationFormText = "lciDelay";
      this.lciDelay.Location = new Point(0, 96);
      this.lciDelay.Name = "lciDelay";
      this.lciDelay.Size = new Size(747, 24);
      this.lciDelay.Text = "Delay";
      this.lciDelay.TextSize = new Size(76, 13);
      this.lciTitle.Control = (Control) this.txtTitle;
      this.lciTitle.CustomizationFormText = "lciTitle";
      this.lciTitle.Location = new Point(0, 72);
      this.lciTitle.Name = "lciTitle";
      this.lciTitle.Size = new Size(747, 24);
      this.lciTitle.Text = "Title";
      this.lciTitle.TextSize = new Size(76, 13);
      this.lciParam1.Control = (Control) this.txtParam1;
      this.lciParam1.CustomizationFormText = "lciParam1";
      this.lciParam1.Location = new Point(0, 48);
      this.lciParam1.Name = "lciParam1";
      this.lciParam1.Size = new Size(747, 24);
      this.lciParam1.Text = "Param1";
      this.lciParam1.TextSize = new Size(76, 13);
      this.lciParam2.Control = (Control) this.txtParam2;
      this.lciParam2.CustomizationFormText = "lciParam2";
      this.lciParam2.Location = new Point(0, 24);
      this.lciParam2.Name = "lciParam2";
      this.lciParam2.Size = new Size(747, 24);
      this.lciParam2.Text = "Param2";
      this.lciParam2.TextSize = new Size(76, 13);
      this.btnCancel.Location = new Point(682, 383);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(569, 383);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(771, 428);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmMission_Info);
      this.Text = "Mission_Info";
      this.Load += new EventHandler(this.FrmMission_Info_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtId.Properties.EndInit();
      this.txtName.Properties.EndInit();
      this.txtTotalCount.Properties.EndInit();
      this.txtTotalTurn.Properties.EndInit();
      this.txtScript.Properties.EndInit();
      this.txtSuccess.Properties.EndInit();
      this.txtFailure.Properties.EndInit();
      this.txtDescription.Properties.EndInit();
      this.txtIncrementDelay.Properties.EndInit();
      this.txtDelay.Properties.EndInit();
      this.txtTitle.Properties.EndInit();
      this.txtParam1.Properties.EndInit();
      this.txtParam2.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciId.EndInit();
      this.lciName.EndInit();
      this.lciTotalCount.EndInit();
      this.lciTotalTurn.EndInit();
      this.lciScript.EndInit();
      this.lciSuccess.EndInit();
      this.lciFailure.EndInit();
      this.lciDescription.EndInit();
      this.lciIncrementDelay.EndInit();
      this.lciDelay.EndInit();
      this.lciTitle.EndInit();
      this.lciParam1.EndInit();
      this.lciParam2.EndInit();
      this.ResumeLayout(false);
    }
  }
}
