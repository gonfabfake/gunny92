// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmPve_Info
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
  public class FrmPve_Info : XtraForm
  {
    private Pve_Info_Info m_info;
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
    private TextEdit txtType;
    private LayoutControlItem lciType;
    private TextEdit txtLevelLimits;
    private LayoutControlItem lciLevelLimits;
    private TextEdit txtSimpleTemplateIds;
    private LayoutControlItem lciSimpleTemplateIds;
    private TextEdit txtNormalTemplateIds;
    private LayoutControlItem lciNormalTemplateIds;
    private TextEdit txtHardTemplateIds;
    private LayoutControlItem lciHardTemplateIds;
    private TextEdit txtTerrorTemplateIds;
    private LayoutControlItem lciTerrorTemplateIds;
    private TextEdit txtPic;
    private LayoutControlItem lciPic;
    private TextEdit txtDescription;
    private LayoutControlItem lciDescription;
    private TextEdit txtSimpleGameScript;
    private LayoutControlItem lciSimpleGameScript;
    private TextEdit txtNormalGameScript;
    private LayoutControlItem lciNormalGameScript;
    private TextEdit txtHardGameScript;
    private LayoutControlItem lciHardGameScript;
    private TextEdit txtTerrorGameScript;
    private LayoutControlItem lciTerrorGameScript;
    private TextEdit txtOrdering;
    private LayoutControlItem lciOrdering;
    private TextEdit txtAdviceTips;
    private LayoutControlItem lciAdviceTips;

    public FrmPve_Info()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmPve_Info(int _iID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iID = _iID;
    }

    private void FrmPve_Info_Load(object sender, EventArgs e)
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
      this.m_info = !this.m_bAddNew ? new Pve_Info_Info(this.m_iID) : new Pve_Info_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Pve_Info_Info>(this.m_info);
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
      this.txtType = new TextEdit();
      this.txtLevelLimits = new TextEdit();
      this.txtSimpleTemplateIds = new TextEdit();
      this.txtNormalTemplateIds = new TextEdit();
      this.txtHardTemplateIds = new TextEdit();
      this.txtTerrorTemplateIds = new TextEdit();
      this.txtPic = new TextEdit();
      this.txtDescription = new TextEdit();
      this.txtSimpleGameScript = new TextEdit();
      this.txtNormalGameScript = new TextEdit();
      this.txtHardGameScript = new TextEdit();
      this.txtTerrorGameScript = new TextEdit();
      this.txtOrdering = new TextEdit();
      this.txtAdviceTips = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciName = new LayoutControlItem();
      this.lciType = new LayoutControlItem();
      this.lciLevelLimits = new LayoutControlItem();
      this.lciSimpleTemplateIds = new LayoutControlItem();
      this.lciNormalTemplateIds = new LayoutControlItem();
      this.lciHardTemplateIds = new LayoutControlItem();
      this.lciTerrorTemplateIds = new LayoutControlItem();
      this.lciPic = new LayoutControlItem();
      this.lciDescription = new LayoutControlItem();
      this.lciSimpleGameScript = new LayoutControlItem();
      this.lciNormalGameScript = new LayoutControlItem();
      this.lciHardGameScript = new LayoutControlItem();
      this.lciTerrorGameScript = new LayoutControlItem();
      this.lciOrdering = new LayoutControlItem();
      this.lciAdviceTips = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtName.Properties.BeginInit();
      this.txtType.Properties.BeginInit();
      this.txtLevelLimits.Properties.BeginInit();
      this.txtSimpleTemplateIds.Properties.BeginInit();
      this.txtNormalTemplateIds.Properties.BeginInit();
      this.txtHardTemplateIds.Properties.BeginInit();
      this.txtTerrorTemplateIds.Properties.BeginInit();
      this.txtPic.Properties.BeginInit();
      this.txtDescription.Properties.BeginInit();
      this.txtSimpleGameScript.Properties.BeginInit();
      this.txtNormalGameScript.Properties.BeginInit();
      this.txtHardGameScript.Properties.BeginInit();
      this.txtTerrorGameScript.Properties.BeginInit();
      this.txtOrdering.Properties.BeginInit();
      this.txtAdviceTips.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciName.BeginInit();
      this.lciType.BeginInit();
      this.lciLevelLimits.BeginInit();
      this.lciSimpleTemplateIds.BeginInit();
      this.lciNormalTemplateIds.BeginInit();
      this.lciHardTemplateIds.BeginInit();
      this.lciTerrorTemplateIds.BeginInit();
      this.lciPic.BeginInit();
      this.lciDescription.BeginInit();
      this.lciSimpleGameScript.BeginInit();
      this.lciNormalGameScript.BeginInit();
      this.lciHardGameScript.BeginInit();
      this.lciTerrorGameScript.BeginInit();
      this.lciOrdering.BeginInit();
      this.lciAdviceTips.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 442);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtName);
      this.layoutControl1.Controls.Add((Control) this.txtType);
      this.layoutControl1.Controls.Add((Control) this.txtLevelLimits);
      this.layoutControl1.Controls.Add((Control) this.txtSimpleTemplateIds);
      this.layoutControl1.Controls.Add((Control) this.txtNormalTemplateIds);
      this.layoutControl1.Controls.Add((Control) this.txtHardTemplateIds);
      this.layoutControl1.Controls.Add((Control) this.txtTerrorTemplateIds);
      this.layoutControl1.Controls.Add((Control) this.txtPic);
      this.layoutControl1.Controls.Add((Control) this.txtDescription);
      this.layoutControl1.Controls.Add((Control) this.txtSimpleGameScript);
      this.layoutControl1.Controls.Add((Control) this.txtNormalGameScript);
      this.layoutControl1.Controls.Add((Control) this.txtHardGameScript);
      this.layoutControl1.Controls.Add((Control) this.txtTerrorGameScript);
      this.layoutControl1.Controls.Add((Control) this.txtOrdering);
      this.layoutControl1.Controls.Add((Control) this.txtAdviceTips);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 418);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(107, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(584, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtName.Location = new Point(107, 372);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(584, 20);
      this.txtName.StyleController = (IStyleController) this.layoutControl1;
      this.txtName.TabIndex = 2;
      this.txtType.Location = new Point(107, 348);
      this.txtType.Name = "txtType";
      this.txtType.Size = new Size(584, 20);
      this.txtType.StyleController = (IStyleController) this.layoutControl1;
      this.txtType.TabIndex = 3;
      this.txtLevelLimits.Location = new Point(107, 324);
      this.txtLevelLimits.Name = "txtLevelLimits";
      this.txtLevelLimits.Size = new Size(584, 20);
      this.txtLevelLimits.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevelLimits.TabIndex = 4;
      this.txtSimpleTemplateIds.Location = new Point(107, 300);
      this.txtSimpleTemplateIds.Name = "txtSimpleTemplateIds";
      this.txtSimpleTemplateIds.Size = new Size(584, 20);
      this.txtSimpleTemplateIds.StyleController = (IStyleController) this.layoutControl1;
      this.txtSimpleTemplateIds.TabIndex = 5;
      this.txtNormalTemplateIds.Location = new Point(107, 276);
      this.txtNormalTemplateIds.Name = "txtNormalTemplateIds";
      this.txtNormalTemplateIds.Size = new Size(584, 20);
      this.txtNormalTemplateIds.StyleController = (IStyleController) this.layoutControl1;
      this.txtNormalTemplateIds.TabIndex = 6;
      this.txtHardTemplateIds.Location = new Point(107, 252);
      this.txtHardTemplateIds.Name = "txtHardTemplateIds";
      this.txtHardTemplateIds.Size = new Size(584, 20);
      this.txtHardTemplateIds.StyleController = (IStyleController) this.layoutControl1;
      this.txtHardTemplateIds.TabIndex = 7;
      this.txtTerrorTemplateIds.Location = new Point(107, 228);
      this.txtTerrorTemplateIds.Name = "txtTerrorTemplateIds";
      this.txtTerrorTemplateIds.Size = new Size(584, 20);
      this.txtTerrorTemplateIds.StyleController = (IStyleController) this.layoutControl1;
      this.txtTerrorTemplateIds.TabIndex = 8;
      this.txtPic.Location = new Point(107, 204);
      this.txtPic.Name = "txtPic";
      this.txtPic.Size = new Size(584, 20);
      this.txtPic.StyleController = (IStyleController) this.layoutControl1;
      this.txtPic.TabIndex = 9;
      this.txtDescription.Location = new Point(107, 180);
      this.txtDescription.Name = "txtDescription";
      this.txtDescription.Size = new Size(584, 20);
      this.txtDescription.StyleController = (IStyleController) this.layoutControl1;
      this.txtDescription.TabIndex = 10;
      this.txtSimpleGameScript.Location = new Point(107, 156);
      this.txtSimpleGameScript.Name = "txtSimpleGameScript";
      this.txtSimpleGameScript.Size = new Size(584, 20);
      this.txtSimpleGameScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtSimpleGameScript.TabIndex = 11;
      this.txtNormalGameScript.Location = new Point(107, 132);
      this.txtNormalGameScript.Name = "txtNormalGameScript";
      this.txtNormalGameScript.Size = new Size(584, 20);
      this.txtNormalGameScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtNormalGameScript.TabIndex = 12;
      this.txtHardGameScript.Location = new Point(107, 108);
      this.txtHardGameScript.Name = "txtHardGameScript";
      this.txtHardGameScript.Size = new Size(584, 20);
      this.txtHardGameScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtHardGameScript.TabIndex = 13;
      this.txtTerrorGameScript.Location = new Point(107, 84);
      this.txtTerrorGameScript.Name = "txtTerrorGameScript";
      this.txtTerrorGameScript.Size = new Size(584, 20);
      this.txtTerrorGameScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtTerrorGameScript.TabIndex = 14;
      this.txtOrdering.Location = new Point(107, 60);
      this.txtOrdering.Name = "txtOrdering";
      this.txtOrdering.Size = new Size(584, 20);
      this.txtOrdering.StyleController = (IStyleController) this.layoutControl1;
      this.txtOrdering.TabIndex = 15;
      this.txtAdviceTips.Location = new Point(107, 36);
      this.txtAdviceTips.Name = "txtAdviceTips";
      this.txtAdviceTips.Size = new Size(584, 20);
      this.txtAdviceTips.StyleController = (IStyleController) this.layoutControl1;
      this.txtAdviceTips.TabIndex = 16;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[16]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciName,
        (BaseLayoutItem) this.lciType,
        (BaseLayoutItem) this.lciLevelLimits,
        (BaseLayoutItem) this.lciSimpleTemplateIds,
        (BaseLayoutItem) this.lciNormalTemplateIds,
        (BaseLayoutItem) this.lciHardTemplateIds,
        (BaseLayoutItem) this.lciTerrorTemplateIds,
        (BaseLayoutItem) this.lciPic,
        (BaseLayoutItem) this.lciDescription,
        (BaseLayoutItem) this.lciSimpleGameScript,
        (BaseLayoutItem) this.lciNormalGameScript,
        (BaseLayoutItem) this.lciHardGameScript,
        (BaseLayoutItem) this.lciTerrorGameScript,
        (BaseLayoutItem) this.lciOrdering,
        (BaseLayoutItem) this.lciAdviceTips
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 418);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(683, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(92, 13);
      this.lciName.Control = (Control) this.txtName;
      this.lciName.CustomizationFormText = "lciName";
      this.lciName.Location = new Point(0, 360);
      this.lciName.Name = "lciName";
      this.lciName.Size = new Size(683, 38);
      this.lciName.Text = "Name";
      this.lciName.TextSize = new Size(92, 13);
      this.lciType.Control = (Control) this.txtType;
      this.lciType.CustomizationFormText = "lciType";
      this.lciType.Location = new Point(0, 336);
      this.lciType.Name = "lciType";
      this.lciType.Size = new Size(683, 24);
      this.lciType.Text = "Type";
      this.lciType.TextSize = new Size(92, 13);
      this.lciLevelLimits.Control = (Control) this.txtLevelLimits;
      this.lciLevelLimits.CustomizationFormText = "lciLevelLimits";
      this.lciLevelLimits.Location = new Point(0, 312);
      this.lciLevelLimits.Name = "lciLevelLimits";
      this.lciLevelLimits.Size = new Size(683, 24);
      this.lciLevelLimits.Text = "LevelLimits";
      this.lciLevelLimits.TextSize = new Size(92, 13);
      this.lciSimpleTemplateIds.Control = (Control) this.txtSimpleTemplateIds;
      this.lciSimpleTemplateIds.CustomizationFormText = "lciSimpleTemplateIds";
      this.lciSimpleTemplateIds.Location = new Point(0, 288);
      this.lciSimpleTemplateIds.Name = "lciSimpleTemplateIds";
      this.lciSimpleTemplateIds.Size = new Size(683, 24);
      this.lciSimpleTemplateIds.Text = "SimpleTemplateIds";
      this.lciSimpleTemplateIds.TextSize = new Size(92, 13);
      this.lciNormalTemplateIds.Control = (Control) this.txtNormalTemplateIds;
      this.lciNormalTemplateIds.CustomizationFormText = "lciNormalTemplateIds";
      this.lciNormalTemplateIds.Location = new Point(0, 264);
      this.lciNormalTemplateIds.Name = "lciNormalTemplateIds";
      this.lciNormalTemplateIds.Size = new Size(683, 24);
      this.lciNormalTemplateIds.Text = "NormalTemplateIds";
      this.lciNormalTemplateIds.TextSize = new Size(92, 13);
      this.lciHardTemplateIds.Control = (Control) this.txtHardTemplateIds;
      this.lciHardTemplateIds.CustomizationFormText = "lciHardTemplateIds";
      this.lciHardTemplateIds.Location = new Point(0, 240);
      this.lciHardTemplateIds.Name = "lciHardTemplateIds";
      this.lciHardTemplateIds.Size = new Size(683, 24);
      this.lciHardTemplateIds.Text = "HardTemplateIds";
      this.lciHardTemplateIds.TextSize = new Size(92, 13);
      this.lciTerrorTemplateIds.Control = (Control) this.txtTerrorTemplateIds;
      this.lciTerrorTemplateIds.CustomizationFormText = "lciTerrorTemplateIds";
      this.lciTerrorTemplateIds.Location = new Point(0, 216);
      this.lciTerrorTemplateIds.Name = "lciTerrorTemplateIds";
      this.lciTerrorTemplateIds.Size = new Size(683, 24);
      this.lciTerrorTemplateIds.Text = "TerrorTemplateIds";
      this.lciTerrorTemplateIds.TextSize = new Size(92, 13);
      this.lciPic.Control = (Control) this.txtPic;
      this.lciPic.CustomizationFormText = "lciPic";
      this.lciPic.Location = new Point(0, 192);
      this.lciPic.Name = "lciPic";
      this.lciPic.Size = new Size(683, 24);
      this.lciPic.Text = "Pic";
      this.lciPic.TextSize = new Size(92, 13);
      this.lciDescription.Control = (Control) this.txtDescription;
      this.lciDescription.CustomizationFormText = "lciDescription";
      this.lciDescription.Location = new Point(0, 168);
      this.lciDescription.Name = "lciDescription";
      this.lciDescription.Size = new Size(683, 24);
      this.lciDescription.Text = "Description";
      this.lciDescription.TextSize = new Size(92, 13);
      this.lciSimpleGameScript.Control = (Control) this.txtSimpleGameScript;
      this.lciSimpleGameScript.CustomizationFormText = "lciSimpleGameScript";
      this.lciSimpleGameScript.Location = new Point(0, 144);
      this.lciSimpleGameScript.Name = "lciSimpleGameScript";
      this.lciSimpleGameScript.Size = new Size(683, 24);
      this.lciSimpleGameScript.Text = "SimpleGameScript";
      this.lciSimpleGameScript.TextSize = new Size(92, 13);
      this.lciNormalGameScript.Control = (Control) this.txtNormalGameScript;
      this.lciNormalGameScript.CustomizationFormText = "lciNormalGameScript";
      this.lciNormalGameScript.Location = new Point(0, 120);
      this.lciNormalGameScript.Name = "lciNormalGameScript";
      this.lciNormalGameScript.Size = new Size(683, 24);
      this.lciNormalGameScript.Text = "NormalGameScript";
      this.lciNormalGameScript.TextSize = new Size(92, 13);
      this.lciHardGameScript.Control = (Control) this.txtHardGameScript;
      this.lciHardGameScript.CustomizationFormText = "lciHardGameScript";
      this.lciHardGameScript.Location = new Point(0, 96);
      this.lciHardGameScript.Name = "lciHardGameScript";
      this.lciHardGameScript.Size = new Size(683, 24);
      this.lciHardGameScript.Text = "HardGameScript";
      this.lciHardGameScript.TextSize = new Size(92, 13);
      this.lciTerrorGameScript.Control = (Control) this.txtTerrorGameScript;
      this.lciTerrorGameScript.CustomizationFormText = "lciTerrorGameScript";
      this.lciTerrorGameScript.Location = new Point(0, 72);
      this.lciTerrorGameScript.Name = "lciTerrorGameScript";
      this.lciTerrorGameScript.Size = new Size(683, 24);
      this.lciTerrorGameScript.Text = "TerrorGameScript";
      this.lciTerrorGameScript.TextSize = new Size(92, 13);
      this.lciOrdering.Control = (Control) this.txtOrdering;
      this.lciOrdering.CustomizationFormText = "lciOrdering";
      this.lciOrdering.Location = new Point(0, 48);
      this.lciOrdering.Name = "lciOrdering";
      this.lciOrdering.Size = new Size(683, 24);
      this.lciOrdering.Text = "Ordering";
      this.lciOrdering.TextSize = new Size(92, 13);
      this.lciAdviceTips.Control = (Control) this.txtAdviceTips;
      this.lciAdviceTips.CustomizationFormText = "lciAdviceTips";
      this.lciAdviceTips.Location = new Point(0, 24);
      this.lciAdviceTips.Name = "lciAdviceTips";
      this.lciAdviceTips.Size = new Size(683, 24);
      this.lciAdviceTips.Text = "AdviceTips";
      this.lciAdviceTips.TextSize = new Size(92, 13);
      this.btnCancel.Location = new Point(617, 448);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(504, 448);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 483);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmPve_Info);
      this.Text = "Pve_Info";
      this.Load += new EventHandler(this.FrmPve_Info_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtName.Properties.EndInit();
      this.txtType.Properties.EndInit();
      this.txtLevelLimits.Properties.EndInit();
      this.txtSimpleTemplateIds.Properties.EndInit();
      this.txtNormalTemplateIds.Properties.EndInit();
      this.txtHardTemplateIds.Properties.EndInit();
      this.txtTerrorTemplateIds.Properties.EndInit();
      this.txtPic.Properties.EndInit();
      this.txtDescription.Properties.EndInit();
      this.txtSimpleGameScript.Properties.EndInit();
      this.txtNormalGameScript.Properties.EndInit();
      this.txtHardGameScript.Properties.EndInit();
      this.txtTerrorGameScript.Properties.EndInit();
      this.txtOrdering.Properties.EndInit();
      this.txtAdviceTips.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciName.EndInit();
      this.lciType.EndInit();
      this.lciLevelLimits.EndInit();
      this.lciSimpleTemplateIds.EndInit();
      this.lciNormalTemplateIds.EndInit();
      this.lciHardTemplateIds.EndInit();
      this.lciTerrorTemplateIds.EndInit();
      this.lciPic.EndInit();
      this.lciDescription.EndInit();
      this.lciSimpleGameScript.EndInit();
      this.lciNormalGameScript.EndInit();
      this.lciHardGameScript.EndInit();
      this.lciTerrorGameScript.EndInit();
      this.lciOrdering.EndInit();
      this.lciAdviceTips.EndInit();
      this.ResumeLayout(false);
    }
  }
}
