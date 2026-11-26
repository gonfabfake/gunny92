// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmDrop_Condiction
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Item;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmDrop_Condiction : XtraForm
  {
    private Drop_Condiction_Info m_info;
    private bool m_bAddNew = false;
    private int m_iDropID;
    private string m_para1;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtDropID;
    private LayoutControlItem lciDropID;
    private TextEdit txtCondictionType;
    private LayoutControlItem lciCondictionType;
    private TextEdit txtPara1;
    private LayoutControlItem lciPara1;
    private TextEdit txtPara2;
    private LayoutControlItem lciPara2;

    public FrmDrop_Condiction()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmDrop_Condiction(string para1)
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
      this.m_para1 = para1;
    }

    public FrmDrop_Condiction(int _iDropID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iDropID = _iDropID;
      this.LoadInfo();
    }

    private void FrmDrop_Condiction_Load(object sender, EventArgs e)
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
        this.m_info = new Drop_Condiction_Info();
        this.m_info.Para1 = "," + this.m_para1 + ",";
        this.m_info.Para2 = ",1,2,";
        this.m_info.CondictionType = 5;
        this.m_info.DropID = new ham().SelectSQL("DropID", "Drop_Condiction") + 1;
      }
      else
        this.m_info = new Drop_Condiction_Info(this.m_iDropID);
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Drop_Condiction_Info>(this.m_info);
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
        if (this.m_bAddNew)
        {
          this.m_info.Create();
          int num = (int) new additemPVE(this.m_info.DropID).ShowDialog();
          flag = true;
        }
        else
          flag = this.m_info.Update();
      }
      else
        flag = false;
      return flag;
    }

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

    private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

    private void FrmDrop_Condiction_Load_1(object sender, EventArgs e)
    {
      this.LoadInfo();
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
      this.txtDropID = new TextEdit();
      this.txtCondictionType = new TextEdit();
      this.txtPara1 = new TextEdit();
      this.txtPara2 = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciDropID = new LayoutControlItem();
      this.lciCondictionType = new LayoutControlItem();
      this.lciPara1 = new LayoutControlItem();
      this.lciPara2 = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtDropID.Properties.BeginInit();
      this.txtCondictionType.Properties.BeginInit();
      this.txtPara1.Properties.BeginInit();
      this.txtPara2.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciDropID.BeginInit();
      this.lciCondictionType.BeginInit();
      this.lciPara1.BeginInit();
      this.lciPara2.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 145);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtDropID);
      this.layoutControl1.Controls.Add((Control) this.txtCondictionType);
      this.layoutControl1.Controls.Add((Control) this.txtPara1);
      this.layoutControl1.Controls.Add((Control) this.txtPara2);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 121);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtDropID.Location = new Point(89, 12);
      this.txtDropID.Name = "txtDropID";
      this.txtDropID.Size = new Size(602, 20);
      this.txtDropID.StyleController = (IStyleController) this.layoutControl1;
      this.txtDropID.TabIndex = 1;
      this.txtCondictionType.Location = new Point(89, 84);
      this.txtCondictionType.Name = "txtCondictionType";
      this.txtCondictionType.Size = new Size(602, 20);
      this.txtCondictionType.StyleController = (IStyleController) this.layoutControl1;
      this.txtCondictionType.TabIndex = 2;
      this.txtPara1.Location = new Point(89, 60);
      this.txtPara1.Name = "txtPara1";
      this.txtPara1.Size = new Size(602, 20);
      this.txtPara1.StyleController = (IStyleController) this.layoutControl1;
      this.txtPara1.TabIndex = 3;
      this.txtPara2.Location = new Point(89, 36);
      this.txtPara2.Name = "txtPara2";
      this.txtPara2.Size = new Size(602, 20);
      this.txtPara2.StyleController = (IStyleController) this.layoutControl1;
      this.txtPara2.TabIndex = 4;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[4]
      {
        (BaseLayoutItem) this.lciDropID,
        (BaseLayoutItem) this.lciCondictionType,
        (BaseLayoutItem) this.lciPara1,
        (BaseLayoutItem) this.lciPara2
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 121);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciDropID.Control = (Control) this.txtDropID;
      this.lciDropID.CustomizationFormText = "lciDropID";
      this.lciDropID.Location = new Point(0, 0);
      this.lciDropID.Name = "lciDropID";
      this.lciDropID.Size = new Size(683, 24);
      this.lciDropID.Text = "DropID";
      this.lciDropID.TextSize = new Size(74, 13);
      this.lciCondictionType.Control = (Control) this.txtCondictionType;
      this.lciCondictionType.CustomizationFormText = "lciCondictionType";
      this.lciCondictionType.Location = new Point(0, 72);
      this.lciCondictionType.Name = "lciCondictionType";
      this.lciCondictionType.Size = new Size(683, 29);
      this.lciCondictionType.Text = "CondictionType";
      this.lciCondictionType.TextSize = new Size(74, 13);
      this.lciPara1.Control = (Control) this.txtPara1;
      this.lciPara1.CustomizationFormText = "lciPara1";
      this.lciPara1.Location = new Point(0, 48);
      this.lciPara1.Name = "lciPara1";
      this.lciPara1.Size = new Size(683, 24);
      this.lciPara1.Text = "Para1";
      this.lciPara1.TextSize = new Size(74, 13);
      this.lciPara2.Control = (Control) this.txtPara2;
      this.lciPara2.CustomizationFormText = "lciPara2";
      this.lciPara2.Location = new Point(0, 24);
      this.lciPara2.Name = "lciPara2";
      this.lciPara2.Size = new Size(683, 24);
      this.lciPara2.Text = "Para2";
      this.lciPara2.TextSize = new Size(74, 13);
      this.btnCancel.Location = new Point(620, 151);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click_1);
      this.btnSave.Location = new Point(507, 151);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click_1);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 185);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmDrop_Condiction);
      this.Text = "Drop_Condiction";
      this.Load += new EventHandler(this.FrmDrop_Condiction_Load_1);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtDropID.Properties.EndInit();
      this.txtCondictionType.Properties.EndInit();
      this.txtPara1.Properties.EndInit();
      this.txtPara2.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciDropID.EndInit();
      this.lciCondictionType.EndInit();
      this.lciPara1.EndInit();
      this.lciPara2.EndInit();
      this.ResumeLayout(false);
    }
  }
}
