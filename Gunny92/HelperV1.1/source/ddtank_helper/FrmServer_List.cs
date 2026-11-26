// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmServer_List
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
  public class FrmServer_List : XtraForm
  {
    private Server_List_Info m_info;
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
    private TextEdit txtIP;
    private LayoutControlItem lciIP;
    private TextEdit txtPort;
    private LayoutControlItem lciPort;
    private TextEdit txtState;
    private LayoutControlItem lciState;
    private TextEdit txtOnline;
    private LayoutControlItem lciOnline;
    private TextEdit txtTotal;
    private LayoutControlItem lciTotal;
    private TextEdit txtRoom;
    private LayoutControlItem lciRoom;
    private TextEdit txtRemark;
    private LayoutControlItem lciRemark;
    private TextEdit txtRSA;
    private LayoutControlItem lciRSA;
    private TextEdit txtMustLevel;
    private LayoutControlItem lciMustLevel;
    private TextEdit txtLowestLevel;
    private LayoutControlItem lciLowestLevel;
    private CheckEdit ckeNewerServer;
    private LayoutControlItem lciNewerServer;

    public FrmServer_List()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmServer_List(int _iID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iID = _iID;
    }

    private void FrmServer_List_Load(object sender, EventArgs e)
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
      ham ham = new ham();
      if (this.m_bAddNew)
      {
        this.m_info = new Server_List_Info();
        this.m_info.ID = ham.SelectSQL("ID", "Server_List") + 1;
        this.m_info.Room = 1000;
      }
      else
        this.m_info = new Server_List_Info(this.m_iID);
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Server_List_Info>(this.m_info);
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
      this.txtIP = new TextEdit();
      this.txtPort = new TextEdit();
      this.txtState = new TextEdit();
      this.txtOnline = new TextEdit();
      this.txtTotal = new TextEdit();
      this.txtRoom = new TextEdit();
      this.txtRemark = new TextEdit();
      this.txtRSA = new TextEdit();
      this.txtMustLevel = new TextEdit();
      this.txtLowestLevel = new TextEdit();
      this.ckeNewerServer = new CheckEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciName = new LayoutControlItem();
      this.lciIP = new LayoutControlItem();
      this.lciPort = new LayoutControlItem();
      this.lciState = new LayoutControlItem();
      this.lciOnline = new LayoutControlItem();
      this.lciTotal = new LayoutControlItem();
      this.lciRoom = new LayoutControlItem();
      this.lciRemark = new LayoutControlItem();
      this.lciRSA = new LayoutControlItem();
      this.lciMustLevel = new LayoutControlItem();
      this.lciLowestLevel = new LayoutControlItem();
      this.lciNewerServer = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtName.Properties.BeginInit();
      this.txtIP.Properties.BeginInit();
      this.txtPort.Properties.BeginInit();
      this.txtState.Properties.BeginInit();
      this.txtOnline.Properties.BeginInit();
      this.txtTotal.Properties.BeginInit();
      this.txtRoom.Properties.BeginInit();
      this.txtRemark.Properties.BeginInit();
      this.txtRSA.Properties.BeginInit();
      this.txtMustLevel.Properties.BeginInit();
      this.txtLowestLevel.Properties.BeginInit();
      this.ckeNewerServer.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciName.BeginInit();
      this.lciIP.BeginInit();
      this.lciPort.BeginInit();
      this.lciState.BeginInit();
      this.lciOnline.BeginInit();
      this.lciTotal.BeginInit();
      this.lciRoom.BeginInit();
      this.lciRemark.BeginInit();
      this.lciRSA.BeginInit();
      this.lciMustLevel.BeginInit();
      this.lciLowestLevel.BeginInit();
      this.lciNewerServer.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 217);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtName);
      this.layoutControl1.Controls.Add((Control) this.txtIP);
      this.layoutControl1.Controls.Add((Control) this.txtPort);
      this.layoutControl1.Controls.Add((Control) this.txtState);
      this.layoutControl1.Controls.Add((Control) this.txtOnline);
      this.layoutControl1.Controls.Add((Control) this.txtTotal);
      this.layoutControl1.Controls.Add((Control) this.txtRoom);
      this.layoutControl1.Controls.Add((Control) this.txtRemark);
      this.layoutControl1.Controls.Add((Control) this.txtRSA);
      this.layoutControl1.Controls.Add((Control) this.txtMustLevel);
      this.layoutControl1.Controls.Add((Control) this.txtLowestLevel);
      this.layoutControl1.Controls.Add((Control) this.ckeNewerServer);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 193);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(78, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(272, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtName.Location = new Point(419, 155);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(272, 20);
      this.txtName.StyleController = (IStyleController) this.layoutControl1;
      this.txtName.TabIndex = 2;
      this.txtIP.Location = new Point(78, 155);
      this.txtIP.Name = "txtIP";
      this.txtIP.Size = new Size(271, 20);
      this.txtIP.StyleController = (IStyleController) this.layoutControl1;
      this.txtIP.TabIndex = 3;
      this.txtPort.Location = new Point(420, 131);
      this.txtPort.Name = "txtPort";
      this.txtPort.Size = new Size(271, 20);
      this.txtPort.StyleController = (IStyleController) this.layoutControl1;
      this.txtPort.TabIndex = 4;
      this.txtState.Location = new Point(78, 131);
      this.txtState.Name = "txtState";
      this.txtState.Size = new Size(272, 20);
      this.txtState.StyleController = (IStyleController) this.layoutControl1;
      this.txtState.TabIndex = 5;
      this.txtOnline.Location = new Point(420, 107);
      this.txtOnline.Name = "txtOnline";
      this.txtOnline.Size = new Size(271, 20);
      this.txtOnline.StyleController = (IStyleController) this.layoutControl1;
      this.txtOnline.TabIndex = 6;
      this.txtTotal.Location = new Point(78, 107);
      this.txtTotal.Name = "txtTotal";
      this.txtTotal.Size = new Size(272, 20);
      this.txtTotal.StyleController = (IStyleController) this.layoutControl1;
      this.txtTotal.TabIndex = 7;
      this.txtRoom.Location = new Point(420, 83);
      this.txtRoom.Name = "txtRoom";
      this.txtRoom.Size = new Size(271, 20);
      this.txtRoom.StyleController = (IStyleController) this.layoutControl1;
      this.txtRoom.TabIndex = 8;
      this.txtRemark.Location = new Point(78, 83);
      this.txtRemark.Name = "txtRemark";
      this.txtRemark.Size = new Size(272, 20);
      this.txtRemark.StyleController = (IStyleController) this.layoutControl1;
      this.txtRemark.TabIndex = 9;
      this.txtRSA.Location = new Point(420, 59);
      this.txtRSA.Name = "txtRSA";
      this.txtRSA.Size = new Size(271, 20);
      this.txtRSA.StyleController = (IStyleController) this.layoutControl1;
      this.txtRSA.TabIndex = 10;
      this.txtMustLevel.Location = new Point(78, 59);
      this.txtMustLevel.Name = "txtMustLevel";
      this.txtMustLevel.Size = new Size(272, 20);
      this.txtMustLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtMustLevel.TabIndex = 11;
      this.txtLowestLevel.Location = new Point(420, 12);
      this.txtLowestLevel.Name = "txtLowestLevel";
      this.txtLowestLevel.Size = new Size(271, 20);
      this.txtLowestLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtLowestLevel.TabIndex = 12;
      this.ckeNewerServer.Location = new Point(78, 36);
      this.ckeNewerServer.Name = "ckeNewerServer";
      this.ckeNewerServer.Properties.Caption = "NewerServer";
      this.ckeNewerServer.Size = new Size(613, 19);
      this.ckeNewerServer.StyleController = (IStyleController) this.layoutControl1;
      this.ckeNewerServer.TabIndex = 13;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[13]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciIP,
        (BaseLayoutItem) this.lciState,
        (BaseLayoutItem) this.lciTotal,
        (BaseLayoutItem) this.lciRemark,
        (BaseLayoutItem) this.lciMustLevel,
        (BaseLayoutItem) this.lciNewerServer,
        (BaseLayoutItem) this.lciLowestLevel,
        (BaseLayoutItem) this.lciRSA,
        (BaseLayoutItem) this.lciRoom,
        (BaseLayoutItem) this.lciOnline,
        (BaseLayoutItem) this.lciPort,
        (BaseLayoutItem) this.lciName
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 193);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(342, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(63, 13);
      this.lciName.Control = (Control) this.txtName;
      this.lciName.CustomizationFormText = "lciName";
      this.lciName.Location = new Point(341, 143);
      this.lciName.Name = "lciName";
      this.lciName.Size = new Size(342, 30);
      this.lciName.Text = "Name";
      this.lciName.TextSize = new Size(63, 13);
      this.lciIP.Control = (Control) this.txtIP;
      this.lciIP.CustomizationFormText = "lciIP";
      this.lciIP.Location = new Point(0, 143);
      this.lciIP.Name = "lciIP";
      this.lciIP.Size = new Size(341, 30);
      this.lciIP.Text = "IP";
      this.lciIP.TextSize = new Size(63, 13);
      this.lciPort.Control = (Control) this.txtPort;
      this.lciPort.CustomizationFormText = "lciPort";
      this.lciPort.Location = new Point(342, 119);
      this.lciPort.Name = "lciPort";
      this.lciPort.Size = new Size(341, 24);
      this.lciPort.Text = "Port";
      this.lciPort.TextSize = new Size(63, 13);
      this.lciState.Control = (Control) this.txtState;
      this.lciState.CustomizationFormText = "lciState";
      this.lciState.Location = new Point(0, 119);
      this.lciState.Name = "lciState";
      this.lciState.Size = new Size(342, 24);
      this.lciState.Text = "State";
      this.lciState.TextSize = new Size(63, 13);
      this.lciOnline.Control = (Control) this.txtOnline;
      this.lciOnline.CustomizationFormText = "lciOnline";
      this.lciOnline.Location = new Point(342, 95);
      this.lciOnline.Name = "lciOnline";
      this.lciOnline.Size = new Size(341, 24);
      this.lciOnline.Text = "Online";
      this.lciOnline.TextSize = new Size(63, 13);
      this.lciTotal.Control = (Control) this.txtTotal;
      this.lciTotal.CustomizationFormText = "lciTotal";
      this.lciTotal.Location = new Point(0, 95);
      this.lciTotal.Name = "lciTotal";
      this.lciTotal.Size = new Size(342, 24);
      this.lciTotal.Text = "Total";
      this.lciTotal.TextSize = new Size(63, 13);
      this.lciRoom.Control = (Control) this.txtRoom;
      this.lciRoom.CustomizationFormText = "lciRoom";
      this.lciRoom.Location = new Point(342, 71);
      this.lciRoom.Name = "lciRoom";
      this.lciRoom.Size = new Size(341, 24);
      this.lciRoom.Text = "Room";
      this.lciRoom.TextSize = new Size(63, 13);
      this.lciRemark.Control = (Control) this.txtRemark;
      this.lciRemark.CustomizationFormText = "lciRemark";
      this.lciRemark.Location = new Point(0, 71);
      this.lciRemark.Name = "lciRemark";
      this.lciRemark.Size = new Size(342, 24);
      this.lciRemark.Text = "Remark";
      this.lciRemark.TextSize = new Size(63, 13);
      this.lciRSA.Control = (Control) this.txtRSA;
      this.lciRSA.CustomizationFormText = "lciRSA";
      this.lciRSA.Location = new Point(342, 47);
      this.lciRSA.Name = "lciRSA";
      this.lciRSA.Size = new Size(341, 24);
      this.lciRSA.Text = "RSA";
      this.lciRSA.TextSize = new Size(63, 13);
      this.lciMustLevel.Control = (Control) this.txtMustLevel;
      this.lciMustLevel.CustomizationFormText = "lciMustLevel";
      this.lciMustLevel.Location = new Point(0, 47);
      this.lciMustLevel.Name = "lciMustLevel";
      this.lciMustLevel.Size = new Size(342, 24);
      this.lciMustLevel.Text = "MustLevel";
      this.lciMustLevel.TextSize = new Size(63, 13);
      this.lciLowestLevel.Control = (Control) this.txtLowestLevel;
      this.lciLowestLevel.CustomizationFormText = "lciLowestLevel";
      this.lciLowestLevel.Location = new Point(342, 0);
      this.lciLowestLevel.Name = "lciLowestLevel";
      this.lciLowestLevel.Size = new Size(341, 24);
      this.lciLowestLevel.Text = "LowestLevel";
      this.lciLowestLevel.TextSize = new Size(63, 13);
      this.lciNewerServer.Control = (Control) this.ckeNewerServer;
      this.lciNewerServer.CustomizationFormText = "lciNewerServer";
      this.lciNewerServer.Location = new Point(0, 24);
      this.lciNewerServer.Name = "lciNewerServer";
      this.lciNewerServer.Size = new Size(683, 23);
      this.lciNewerServer.Text = "NewerServer";
      this.lciNewerServer.TextSize = new Size(63, 13);
      this.btnCancel.Location = new Point(618, 223);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(505, 223);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 254);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmServer_List);
      this.Text = "Server_List";
      this.Load += new EventHandler(this.FrmServer_List_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtName.Properties.EndInit();
      this.txtIP.Properties.EndInit();
      this.txtPort.Properties.EndInit();
      this.txtState.Properties.EndInit();
      this.txtOnline.Properties.EndInit();
      this.txtTotal.Properties.EndInit();
      this.txtRoom.Properties.EndInit();
      this.txtRemark.Properties.EndInit();
      this.txtRSA.Properties.EndInit();
      this.txtMustLevel.Properties.EndInit();
      this.txtLowestLevel.Properties.EndInit();
      this.ckeNewerServer.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciName.EndInit();
      this.lciIP.EndInit();
      this.lciPort.EndInit();
      this.lciState.EndInit();
      this.lciOnline.EndInit();
      this.lciTotal.EndInit();
      this.lciRoom.EndInit();
      this.lciRemark.EndInit();
      this.lciRSA.EndInit();
      this.lciMustLevel.EndInit();
      this.lciLowestLevel.EndInit();
      this.lciNewerServer.EndInit();
      this.ResumeLayout(false);
    }
  }
}
