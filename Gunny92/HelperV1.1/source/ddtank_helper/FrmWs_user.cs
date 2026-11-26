// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmWs_user
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmWs_user : XtraForm
  {
    private Ws_user_Info m_info;
    private bool m_bAddNew = false;
    private string m_iid;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtid;
    private LayoutControlItem lciid;
    private TextEdit txtUserName;
    private LayoutControlItem lciUserName;
    private TextEdit txtPassword;
    private LayoutControlItem lciPassword;
    private TextEdit txtUserId;
    private LayoutControlItem lciUserId;
    private TextEdit txtEmail;
    private LayoutControlItem lciEmail;
    private TextEdit txtPhone;
    private LayoutControlItem lciPhone;
    private TextEdit txtCash;
    private LayoutControlItem lciCash;
    private TextEdit txtSum_card;
    private LayoutControlItem lciSum_card;
    private SimpleButton simpleButton1;
    private TextEdit txtpw;

    public FrmWs_user()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmWs_user(string _iid)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iid = _iid;
    }

    private void FrmWs_user_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      this.LoadData();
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
      this.m_info = !this.m_bAddNew ? new Ws_user_Info(this.m_iid) : new Ws_user_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Ws_user_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

    private void simpleButton1_Click(object sender, EventArgs e) => this.m_info.Password = CHANGE_ME;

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
      this.txtid = new TextEdit();
      this.txtUserName = new TextEdit();
      this.txtPassword = new TextEdit();
      this.txtUserId = new TextEdit();
      this.txtEmail = new TextEdit();
      this.txtPhone = new TextEdit();
      this.txtCash = new TextEdit();
      this.txtSum_card = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciid = new LayoutControlItem();
      this.lciPhone = new LayoutControlItem();
      this.lciSum_card = new LayoutControlItem();
      this.lciUserName = new LayoutControlItem();
      this.lciEmail = new LayoutControlItem();
      this.lciCash = new LayoutControlItem();
      this.lciUserId = new LayoutControlItem();
      this.lciPassword = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.simpleButton1 = new SimpleButton();
      this.txtpw = new TextEdit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtid.Properties.BeginInit();
      this.txtUserName.Properties.BeginInit();
      this.txtPassword.Properties.BeginInit();
      this.txtUserId.Properties.BeginInit();
      this.txtEmail.Properties.BeginInit();
      this.txtPhone.Properties.BeginInit();
      this.txtCash.Properties.BeginInit();
      this.txtSum_card.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciid.BeginInit();
      this.lciPhone.BeginInit();
      this.lciSum_card.BeginInit();
      this.lciUserName.BeginInit();
      this.lciEmail.BeginInit();
      this.lciCash.BeginInit();
      this.lciUserId.BeginInit();
      this.lciPassword.BeginInit();
      this.txtpw.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 145);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtid);
      this.layoutControl1.Controls.Add((Control) this.txtUserName);
      this.layoutControl1.Controls.Add((Control) this.txtPassword);
      this.layoutControl1.Controls.Add((Control) this.txtUserId);
      this.layoutControl1.Controls.Add((Control) this.txtEmail);
      this.layoutControl1.Controls.Add((Control) this.txtPhone);
      this.layoutControl1.Controls.Add((Control) this.txtCash);
      this.layoutControl1.Controls.Add((Control) this.txtSum_card);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 121);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtid.Enabled = false;
      this.txtid.Location = new Point(64, 12);
      this.txtid.Name = "txtid";
      this.txtid.Size = new Size(286, 20);
      this.txtid.StyleController = (IStyleController) this.layoutControl1;
      this.txtid.TabIndex = 1;
      this.txtUserName.Enabled = false;
      this.txtUserName.Location = new Point(406, 12);
      this.txtUserName.Name = "txtUserName";
      this.txtUserName.Size = new Size(285, 20);
      this.txtUserName.StyleController = (IStyleController) this.layoutControl1;
      this.txtUserName.TabIndex = 2;
      this.txtPassword.Location = new Point(406, 36);
      this.txtPassword.Name = "txtPassword";
      this.txtPassword.Size = new Size(285, 20);
      this.txtPassword.StyleController = (IStyleController) this.layoutControl1;
      this.txtPassword.TabIndex = 3;
      this.txtUserId.Enabled = false;
      this.txtUserId.Location = new Point(406, 84);
      this.txtUserId.Name = "txtUserId";
      this.txtUserId.Size = new Size(285, 20);
      this.txtUserId.StyleController = (IStyleController) this.layoutControl1;
      this.txtUserId.TabIndex = 4;
      this.txtEmail.Location = new Point(64, 84);
      this.txtEmail.Name = "txtEmail";
      this.txtEmail.Size = new Size(286, 20);
      this.txtEmail.StyleController = (IStyleController) this.layoutControl1;
      this.txtEmail.TabIndex = 5;
      this.txtPhone.Location = new Point(64, 60);
      this.txtPhone.Name = "txtPhone";
      this.txtPhone.Size = new Size(286, 20);
      this.txtPhone.StyleController = (IStyleController) this.layoutControl1;
      this.txtPhone.TabIndex = 6;
      this.txtCash.Location = new Point(406, 60);
      this.txtCash.Name = "txtCash";
      this.txtCash.Size = new Size(285, 20);
      this.txtCash.StyleController = (IStyleController) this.layoutControl1;
      this.txtCash.TabIndex = 7;
      this.txtSum_card.Location = new Point(64, 36);
      this.txtSum_card.Name = "txtSum_card";
      this.txtSum_card.Size = new Size(286, 20);
      this.txtSum_card.StyleController = (IStyleController) this.layoutControl1;
      this.txtSum_card.TabIndex = 8;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[8]
      {
        (BaseLayoutItem) this.lciid,
        (BaseLayoutItem) this.lciPhone,
        (BaseLayoutItem) this.lciSum_card,
        (BaseLayoutItem) this.lciUserName,
        (BaseLayoutItem) this.lciCash,
        (BaseLayoutItem) this.lciUserId,
        (BaseLayoutItem) this.lciPassword,
        (BaseLayoutItem) this.lciEmail
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 121);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciid.Control = (Control) this.txtid;
      this.lciid.CustomizationFormText = "lciid";
      this.lciid.Location = new Point(0, 0);
      this.lciid.Name = "lciid";
      this.lciid.Size = new Size(342, 24);
      this.lciid.Text = "id";
      this.lciid.TextSize = new Size(49, 13);
      this.lciPhone.Control = (Control) this.txtPhone;
      this.lciPhone.CustomizationFormText = "lciPhone";
      this.lciPhone.Location = new Point(0, 48);
      this.lciPhone.Name = "lciPhone";
      this.lciPhone.Size = new Size(342, 24);
      this.lciPhone.Text = "Phone";
      this.lciPhone.TextSize = new Size(49, 13);
      this.lciSum_card.Control = (Control) this.txtSum_card;
      this.lciSum_card.CustomizationFormText = "lciSum_card";
      this.lciSum_card.Location = new Point(0, 24);
      this.lciSum_card.Name = "lciSum_card";
      this.lciSum_card.Size = new Size(342, 24);
      this.lciSum_card.Text = "Sum_card";
      this.lciSum_card.TextSize = new Size(49, 13);
      this.lciUserName.Control = (Control) this.txtUserName;
      this.lciUserName.CustomizationFormText = "lciUserName";
      this.lciUserName.Location = new Point(342, 0);
      this.lciUserName.Name = "lciUserName";
      this.lciUserName.Size = new Size(341, 24);
      this.lciUserName.Text = "UserName";
      this.lciUserName.TextSize = new Size(49, 13);
      this.lciEmail.Control = (Control) this.txtEmail;
      this.lciEmail.CustomizationFormText = "lciEmail";
      this.lciEmail.Location = new Point(0, 72);
      this.lciEmail.Name = "lciEmail";
      this.lciEmail.Size = new Size(342, 29);
      this.lciEmail.Text = "Email";
      this.lciEmail.TextSize = new Size(49, 13);
      this.lciCash.Control = (Control) this.txtCash;
      this.lciCash.CustomizationFormText = "lciCash";
      this.lciCash.Location = new Point(342, 48);
      this.lciCash.Name = "lciCash";
      this.lciCash.Size = new Size(341, 24);
      this.lciCash.Text = "Cash";
      this.lciCash.TextSize = new Size(49, 13);
      this.lciUserId.Control = (Control) this.txtUserId;
      this.lciUserId.CustomizationFormText = "lciUserId";
      this.lciUserId.Location = new Point(342, 72);
      this.lciUserId.Name = "lciUserId";
      this.lciUserId.Size = new Size(341, 29);
      this.lciUserId.Text = "UserId";
      this.lciUserId.TextSize = new Size(49, 13);
      this.lciPassword.Control = (Control) this.txtPassword;
      this.lciPassword.CustomizationFormText = "lciPassword";
      this.lciPassword.Location = new Point(342, 24);
      this.lciPassword.Name = "lciPassword";
      this.lciPassword.Size = new Size(341, 24);
      this.lciPassword.Text = "Password";
      this.lciPassword.TextSize = new Size(49, 13);
      this.btnCancel.Location = new Point(622, 202);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(509, 202);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.simpleButton1.Location = new Point(12, 151);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(108, 23);
      this.simpleButton1.TabIndex = 100;
      this.simpleButton1.Text = "Gerar Nova Senha";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.txtpw.Location = new Point(126, 154);
      this.txtpw.Name = "txtpw";
      this.txtpw.Size = new Size(208, 20);
      this.txtpw.TabIndex = 101;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 234);
      this.Controls.Add((Control) this.txtpw);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmWs_user);
      this.Text = "Ws_user";
      this.Load += new EventHandler(this.FrmWs_user_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtid.Properties.EndInit();
      this.txtUserName.Properties.EndInit();
      this.txtPassword.Properties.EndInit();
      this.txtUserId.Properties.EndInit();
      this.txtEmail.Properties.EndInit();
      this.txtPhone.Properties.EndInit();
      this.txtCash.Properties.EndInit();
      this.txtSum_card.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciid.EndInit();
      this.lciPhone.EndInit();
      this.lciSum_card.EndInit();
      this.lciUserName.EndInit();
      this.lciEmail.EndInit();
      this.lciCash.EndInit();
      this.lciUserId.EndInit();
      this.lciPassword.EndInit();
      this.txtpw.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
