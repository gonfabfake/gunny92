// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmSys_Users_Detail
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.WebService;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmSys_Users_Detail : XtraForm
  {
    private Sys_Users_Detail_Info m_info;
    private bool m_bAddNew = false;
    private int m_iUserID;
    private bool _is30;
    private string _pw;
    private string _email;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtUserID;
    private LayoutControlItem lciUserID;
    private TextEdit txtUserName;
    private LayoutControlItem lciUserName;
    private TextEdit txtPassword;
    private LayoutControlItem lciPassword;
    private TextEdit txtNickName;
    private LayoutControlItem lciNickName;
    private CheckEdit ckeIsConsortia;
    private LayoutControlItem lciIsConsortia;
    private TextEdit txtConsortiaID;
    private LayoutControlItem lciConsortiaID;
    private CheckEdit ckeSex;
    private LayoutControlItem lciSex;
    private TextEdit txtWin;
    private LayoutControlItem lciWin;
    private TextEdit txtTotal;
    private LayoutControlItem lciTotal;
    private TextEdit txtGP;
    private LayoutControlItem lciGP;
    private TextEdit txtGold;
    private LayoutControlItem lciGold;
    private TextEdit txtMoney;
    private LayoutControlItem lciMoney;
    private TextEdit txtGrade;
    private LayoutControlItem lciGrade;
    private TextEdit txtState;
    private LayoutControlItem lciState;
    private TextEdit txtActiveIP;
    private LayoutControlItem lciActiveIP;
    private TextEdit txtSkin;
    private LayoutControlItem lciSkin;
    private CheckEdit ckeIsExist;
    private LayoutControlItem lciIsExist;
    private CheckEdit ckeIsMarried;
    private LayoutControlItem lciIsMarried;
    private TextEdit txtSpouseID;
    private LayoutControlItem lciSpouseID;
    private TextEdit txtSpouseName;
    private LayoutControlItem lciSpouseName;
    private TextEdit txtMarryInfoID;
    private LayoutControlItem lciMarryInfoID;
    private CheckEdit ckeIsCreatedMarryRoom;
    private LayoutControlItem lciIsCreatedMarryRoom;
    private TextEdit txtPasswordTwo;
    private LayoutControlItem lciPasswordTwo;
    private TextEdit txtSelfMarryRoomID;
    private LayoutControlItem lciSelfMarryRoomID;
    private TextEdit txtGiftToken;
    private LayoutControlItem lciGiftToken;
    private TextEdit txtPvePermission;
    private LayoutControlItem lciPvePermission;
    private TextEdit Email;
    private LayoutControlItem layoutControlItem1;
    private GroupControl groupControl2;
    private TextEdit textEdit2;
    private LabelControl labelControl2;
    private SimpleButton simpleButton1;
    private TextEdit textEdit1;
    private LabelControl labelControl1;

    public FrmSys_Users_Detail()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmSys_Users_Detail(int _iUserID, string Email)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iUserID = _iUserID;
      this._email = Email;
      this._is30 = true;
    }

    public FrmSys_Users_Detail(int _iUserID, bool Is30, string Pw, string Email)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iUserID = _iUserID;
      this._is30 = Is30;
      this._pw = Pw;
      this._email = Email;
    }

    private void FrmSys_Users_Detail_Load(object sender, EventArgs e)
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
      this.m_info = !this.m_bAddNew ? (this._is30 ? new Sys_Users_Detail_Info(this.m_iUserID, this._email) : new Sys_Users_Detail_Info(this.m_iUserID, this._pw, this._email)) : new Sys_Users_Detail_Info();
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Sys_Users_Detail_Info>(this.m_info);
      this.Email.Text = this._email;
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

    private void FrmSys_Users_Detail_Load_2(object sender, EventArgs e)
    {
      this.LoadInfo();
      if (!(Form1.Lang == "eng"))
        return;
      this.btnCancel.Text = "Close";
      this.btnSave.Text = "Save";
    }

    private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

    private void btnSave_Click_1(object sender, EventArgs e)
    {
      if (this.m_info.State == 1)
      {
        if (XtraMessageBox.Show("O jogador ainda está online, é necessário desconectá-lo para salvar as informações. Deseja desconectar?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
          CenterServiceClient centerServiceClient = new CenterServiceClient();
          if (this.ckeIsExist.Checked)
            centerServiceClient.KitoffUser(this.m_info.UserID, "You had been banned by Administrator");
          else
            centerServiceClient.KitoffUser(this.m_info.UserID, "You had been kicked by Administrator");
        }
        Thread.Sleep(3000);
        if (this.m_info.Update(this._is30, this.txtPassword.Text, this.Email.Text))
        {
          this.Close();
        }
        else
        {
          int num = (int) MessageBox.Show(this.m_info.Message);
        }
      }
      else if (this.m_info.Update(this._is30, this.txtPassword.Text, this.Email.Text))
      {
        this.Close();
      }
      else
      {
        int num1 = (int) MessageBox.Show(this.m_info.Message);
      }
    }

    private void simpleButton1_Click(object sender, EventArgs e) => this.textEdit2.Text = this.textEdit1.Text.MD5(Encoding.ASCII).ToUpper();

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
      this.Email = new TextEdit();
      this.txtUserID = new TextEdit();
      this.txtUserName = new TextEdit();
      this.txtPassword = new TextEdit();
      this.txtNickName = new TextEdit();
      this.ckeIsConsortia = new CheckEdit();
      this.txtConsortiaID = new TextEdit();
      this.ckeSex = new CheckEdit();
      this.txtWin = new TextEdit();
      this.txtTotal = new TextEdit();
      this.txtGP = new TextEdit();
      this.txtGold = new TextEdit();
      this.txtMoney = new TextEdit();
      this.txtGrade = new TextEdit();
      this.txtState = new TextEdit();
      this.txtActiveIP = new TextEdit();
      this.txtSkin = new TextEdit();
      this.ckeIsExist = new CheckEdit();
      this.ckeIsMarried = new CheckEdit();
      this.txtSpouseID = new TextEdit();
      this.txtSpouseName = new TextEdit();
      this.txtMarryInfoID = new TextEdit();
      this.ckeIsCreatedMarryRoom = new CheckEdit();
      this.txtPasswordTwo = new TextEdit();
      this.txtSelfMarryRoomID = new TextEdit();
      this.txtGiftToken = new TextEdit();
      this.txtPvePermission = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciUserID = new LayoutControlItem();
      this.lciNickName = new LayoutControlItem();
      this.lciIsConsortia = new LayoutControlItem();
      this.lciWin = new LayoutControlItem();
      this.lciGP = new LayoutControlItem();
      this.lciMoney = new LayoutControlItem();
      this.lciState = new LayoutControlItem();
      this.lciSkin = new LayoutControlItem();
      this.lciIsMarried = new LayoutControlItem();
      this.lciSpouseID = new LayoutControlItem();
      this.lciMarryInfoID = new LayoutControlItem();
      this.lciIsCreatedMarryRoom = new LayoutControlItem();
      this.lciPasswordTwo = new LayoutControlItem();
      this.lciGiftToken = new LayoutControlItem();
      this.lciPvePermission = new LayoutControlItem();
      this.lciSelfMarryRoomID = new LayoutControlItem();
      this.lciIsExist = new LayoutControlItem();
      this.lciSpouseName = new LayoutControlItem();
      this.lciActiveIP = new LayoutControlItem();
      this.lciGrade = new LayoutControlItem();
      this.lciGold = new LayoutControlItem();
      this.lciTotal = new LayoutControlItem();
      this.lciSex = new LayoutControlItem();
      this.lciConsortiaID = new LayoutControlItem();
      this.lciPassword = new LayoutControlItem();
      this.lciUserName = new LayoutControlItem();
      this.layoutControlItem1 = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl2 = new GroupControl();
      this.labelControl1 = new LabelControl();
      this.textEdit1 = new TextEdit();
      this.simpleButton1 = new SimpleButton();
      this.textEdit2 = new TextEdit();
      this.labelControl2 = new LabelControl();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.Email.Properties.BeginInit();
      this.txtUserID.Properties.BeginInit();
      this.txtUserName.Properties.BeginInit();
      this.txtPassword.Properties.BeginInit();
      this.txtNickName.Properties.BeginInit();
      this.ckeIsConsortia.Properties.BeginInit();
      this.txtConsortiaID.Properties.BeginInit();
      this.ckeSex.Properties.BeginInit();
      this.txtWin.Properties.BeginInit();
      this.txtTotal.Properties.BeginInit();
      this.txtGP.Properties.BeginInit();
      this.txtGold.Properties.BeginInit();
      this.txtMoney.Properties.BeginInit();
      this.txtGrade.Properties.BeginInit();
      this.txtState.Properties.BeginInit();
      this.txtActiveIP.Properties.BeginInit();
      this.txtSkin.Properties.BeginInit();
      this.ckeIsExist.Properties.BeginInit();
      this.ckeIsMarried.Properties.BeginInit();
      this.txtSpouseID.Properties.BeginInit();
      this.txtSpouseName.Properties.BeginInit();
      this.txtMarryInfoID.Properties.BeginInit();
      this.ckeIsCreatedMarryRoom.Properties.BeginInit();
      this.txtPasswordTwo.Properties.BeginInit();
      this.txtSelfMarryRoomID.Properties.BeginInit();
      this.txtGiftToken.Properties.BeginInit();
      this.txtPvePermission.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciUserID.BeginInit();
      this.lciNickName.BeginInit();
      this.lciIsConsortia.BeginInit();
      this.lciWin.BeginInit();
      this.lciGP.BeginInit();
      this.lciMoney.BeginInit();
      this.lciState.BeginInit();
      this.lciSkin.BeginInit();
      this.lciIsMarried.BeginInit();
      this.lciSpouseID.BeginInit();
      this.lciMarryInfoID.BeginInit();
      this.lciIsCreatedMarryRoom.BeginInit();
      this.lciPasswordTwo.BeginInit();
      this.lciGiftToken.BeginInit();
      this.lciPvePermission.BeginInit();
      this.lciSelfMarryRoomID.BeginInit();
      this.lciIsExist.BeginInit();
      this.lciSpouseName.BeginInit();
      this.lciActiveIP.BeginInit();
      this.lciGrade.BeginInit();
      this.lciGold.BeginInit();
      this.lciTotal.BeginInit();
      this.lciSex.BeginInit();
      this.lciConsortiaID.BeginInit();
      this.lciPassword.BeginInit();
      this.lciUserName.BeginInit();
      this.layoutControlItem1.BeginInit();
      this.groupControl2.BeginInit();
      this.groupControl2.SuspendLayout();
      this.textEdit1.Properties.BeginInit();
      this.textEdit2.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(711, 388);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Editar";
      this.layoutControl1.Controls.Add((Control) this.Email);
      this.layoutControl1.Controls.Add((Control) this.txtUserID);
      this.layoutControl1.Controls.Add((Control) this.txtUserName);
      this.layoutControl1.Controls.Add((Control) this.txtPassword);
      this.layoutControl1.Controls.Add((Control) this.txtNickName);
      this.layoutControl1.Controls.Add((Control) this.ckeIsConsortia);
      this.layoutControl1.Controls.Add((Control) this.txtConsortiaID);
      this.layoutControl1.Controls.Add((Control) this.ckeSex);
      this.layoutControl1.Controls.Add((Control) this.txtWin);
      this.layoutControl1.Controls.Add((Control) this.txtTotal);
      this.layoutControl1.Controls.Add((Control) this.txtGP);
      this.layoutControl1.Controls.Add((Control) this.txtGold);
      this.layoutControl1.Controls.Add((Control) this.txtMoney);
      this.layoutControl1.Controls.Add((Control) this.txtGrade);
      this.layoutControl1.Controls.Add((Control) this.txtState);
      this.layoutControl1.Controls.Add((Control) this.txtActiveIP);
      this.layoutControl1.Controls.Add((Control) this.txtSkin);
      this.layoutControl1.Controls.Add((Control) this.ckeIsExist);
      this.layoutControl1.Controls.Add((Control) this.ckeIsMarried);
      this.layoutControl1.Controls.Add((Control) this.txtSpouseID);
      this.layoutControl1.Controls.Add((Control) this.txtSpouseName);
      this.layoutControl1.Controls.Add((Control) this.txtMarryInfoID);
      this.layoutControl1.Controls.Add((Control) this.ckeIsCreatedMarryRoom);
      this.layoutControl1.Controls.Add((Control) this.txtPasswordTwo);
      this.layoutControl1.Controls.Add((Control) this.txtSelfMarryRoomID);
      this.layoutControl1.Controls.Add((Control) this.txtGiftToken);
      this.layoutControl1.Controls.Add((Control) this.txtPvePermission);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new Rectangle?(new Rectangle(663, 249, 250, 350));
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(707, 364);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.Email.Location = new Point(461, 131);
      this.Email.Name = "Email";
      this.Email.Size = new Size(234, 20);
      this.Email.StyleController = (IStyleController) this.layoutControl1;
      this.Email.TabIndex = 100;
      this.txtUserID.Location = new Point(118, 12);
      this.txtUserID.Name = "txtUserID";
      this.txtUserID.Size = new Size(234, 20);
      this.txtUserID.StyleController = (IStyleController) this.layoutControl1;
      this.txtUserID.TabIndex = 1;
      this.txtUserName.Location = new Point(461, 298);
      this.txtUserName.Name = "txtUserName";
      this.txtUserName.Size = new Size(234, 20);
      this.txtUserName.StyleController = (IStyleController) this.layoutControl1;
      this.txtUserName.TabIndex = 2;
      this.txtPassword.Location = new Point(462, 322);
      this.txtPassword.Name = "txtPassword";
      this.txtPassword.Size = new Size(233, 20);
      this.txtPassword.StyleController = (IStyleController) this.layoutControl1;
      this.txtPassword.TabIndex = 3;
      this.txtNickName.Location = new Point(118, 322);
      this.txtNickName.Name = "txtNickName";
      this.txtNickName.Size = new Size(234, 20);
      this.txtNickName.StyleController = (IStyleController) this.layoutControl1;
      this.txtNickName.TabIndex = 4;
      this.ckeIsConsortia.Location = new Point(118, 298);
      this.ckeIsConsortia.Name = "ckeIsConsortia";
      this.ckeIsConsortia.Properties.Caption = "IsConsortia";
      this.ckeIsConsortia.Size = new Size(233, 19);
      this.ckeIsConsortia.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsConsortia.TabIndex = 6;
      this.txtConsortiaID.Location = new Point(462, 274);
      this.txtConsortiaID.Name = "txtConsortiaID";
      this.txtConsortiaID.Size = new Size(233, 20);
      this.txtConsortiaID.StyleController = (IStyleController) this.layoutControl1;
      this.txtConsortiaID.TabIndex = 7;
      this.ckeSex.Location = new Point(462, 84);
      this.ckeSex.Name = "ckeSex";
      this.ckeSex.Properties.Caption = "Sex";
      this.ckeSex.Size = new Size(233, 19);
      this.ckeSex.StyleController = (IStyleController) this.layoutControl1;
      this.ckeSex.TabIndex = 8;
      this.txtWin.Location = new Point(118, 274);
      this.txtWin.Name = "txtWin";
      this.txtWin.Size = new Size(234, 20);
      this.txtWin.StyleController = (IStyleController) this.layoutControl1;
      this.txtWin.TabIndex = 9;
      this.txtTotal.Location = new Point(462, 250);
      this.txtTotal.Name = "txtTotal";
      this.txtTotal.Size = new Size(233, 20);
      this.txtTotal.StyleController = (IStyleController) this.layoutControl1;
      this.txtTotal.TabIndex = 10;
      this.txtGP.Location = new Point(118, 250);
      this.txtGP.Name = "txtGP";
      this.txtGP.Size = new Size(234, 20);
      this.txtGP.StyleController = (IStyleController) this.layoutControl1;
      this.txtGP.TabIndex = 12;
      this.txtGold.Location = new Point(462, 226);
      this.txtGold.Name = "txtGold";
      this.txtGold.Size = new Size(233, 20);
      this.txtGold.StyleController = (IStyleController) this.layoutControl1;
      this.txtGold.TabIndex = 14;
      this.txtMoney.Location = new Point(118, 226);
      this.txtMoney.Name = "txtMoney";
      this.txtMoney.Size = new Size(234, 20);
      this.txtMoney.StyleController = (IStyleController) this.layoutControl1;
      this.txtMoney.TabIndex = 15;
      this.txtGrade.Location = new Point(462, 202);
      this.txtGrade.Name = "txtGrade";
      this.txtGrade.Size = new Size(233, 20);
      this.txtGrade.StyleController = (IStyleController) this.layoutControl1;
      this.txtGrade.TabIndex = 19;
      this.txtState.Location = new Point(118, 202);
      this.txtState.Name = "txtState";
      this.txtState.Size = new Size(234, 20);
      this.txtState.StyleController = (IStyleController) this.layoutControl1;
      this.txtState.TabIndex = 20;
      this.txtActiveIP.Location = new Point(462, 178);
      this.txtActiveIP.Name = "txtActiveIP";
      this.txtActiveIP.Size = new Size(233, 20);
      this.txtActiveIP.StyleController = (IStyleController) this.layoutControl1;
      this.txtActiveIP.TabIndex = 26;
      this.txtSkin.Location = new Point(118, 178);
      this.txtSkin.Name = "txtSkin";
      this.txtSkin.Size = new Size(234, 20);
      this.txtSkin.StyleController = (IStyleController) this.layoutControl1;
      this.txtSkin.TabIndex = 28;
      this.ckeIsExist.Location = new Point(462, 155);
      this.ckeIsExist.Name = "ckeIsExist";
      this.ckeIsExist.Properties.Caption = "IsExist";
      this.ckeIsExist.Size = new Size(233, 19);
      this.ckeIsExist.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsExist.TabIndex = 30;
      this.ckeIsMarried.Location = new Point(118, 155);
      this.ckeIsMarried.Name = "ckeIsMarried";
      this.ckeIsMarried.Properties.Caption = "IsMarried";
      this.ckeIsMarried.Size = new Size(234, 19);
      this.ckeIsMarried.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsMarried.TabIndex = 50;
      this.txtSpouseID.Location = new Point(118, 131);
      this.txtSpouseID.Name = "txtSpouseID";
      this.txtSpouseID.Size = new Size(233, 20);
      this.txtSpouseID.StyleController = (IStyleController) this.layoutControl1;
      this.txtSpouseID.TabIndex = 51;
      this.txtSpouseName.Location = new Point(462, 107);
      this.txtSpouseName.Name = "txtSpouseName";
      this.txtSpouseName.Size = new Size(233, 20);
      this.txtSpouseName.StyleController = (IStyleController) this.layoutControl1;
      this.txtSpouseName.TabIndex = 52;
      this.txtMarryInfoID.Location = new Point(118, 107);
      this.txtMarryInfoID.Name = "txtMarryInfoID";
      this.txtMarryInfoID.Size = new Size(234, 20);
      this.txtMarryInfoID.StyleController = (IStyleController) this.layoutControl1;
      this.txtMarryInfoID.TabIndex = 53;
      this.ckeIsCreatedMarryRoom.Location = new Point(118, 84);
      this.ckeIsCreatedMarryRoom.Name = "ckeIsCreatedMarryRoom";
      this.ckeIsCreatedMarryRoom.Properties.Caption = "IsCreatedMarryRoom";
      this.ckeIsCreatedMarryRoom.Size = new Size(234, 19);
      this.ckeIsCreatedMarryRoom.StyleController = (IStyleController) this.layoutControl1;
      this.ckeIsCreatedMarryRoom.TabIndex = 56;
      this.txtPasswordTwo.Location = new Point(118, 60);
      this.txtPasswordTwo.Name = "txtPasswordTwo";
      this.txtPasswordTwo.Size = new Size(577, 20);
      this.txtPasswordTwo.StyleController = (IStyleController) this.layoutControl1;
      this.txtPasswordTwo.TabIndex = 57;
      this.txtSelfMarryRoomID.Location = new Point(462, 36);
      this.txtSelfMarryRoomID.Name = "txtSelfMarryRoomID";
      this.txtSelfMarryRoomID.Size = new Size(233, 20);
      this.txtSelfMarryRoomID.StyleController = (IStyleController) this.layoutControl1;
      this.txtSelfMarryRoomID.TabIndex = 58;
      this.txtGiftToken.Location = new Point(118, 36);
      this.txtGiftToken.Name = "txtGiftToken";
      this.txtGiftToken.Size = new Size(234, 20);
      this.txtGiftToken.StyleController = (IStyleController) this.layoutControl1;
      this.txtGiftToken.TabIndex = 64;
      this.txtPvePermission.Location = new Point(462, 12);
      this.txtPvePermission.Name = "txtPvePermission";
      this.txtPvePermission.Size = new Size(233, 20);
      this.txtPvePermission.StyleController = (IStyleController) this.layoutControl1;
      this.txtPvePermission.TabIndex = 65;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[27]
      {
        (BaseLayoutItem) this.lciUserID,
        (BaseLayoutItem) this.lciNickName,
        (BaseLayoutItem) this.lciIsConsortia,
        (BaseLayoutItem) this.lciWin,
        (BaseLayoutItem) this.lciGP,
        (BaseLayoutItem) this.lciMoney,
        (BaseLayoutItem) this.lciState,
        (BaseLayoutItem) this.lciSkin,
        (BaseLayoutItem) this.lciIsMarried,
        (BaseLayoutItem) this.lciSpouseID,
        (BaseLayoutItem) this.lciMarryInfoID,
        (BaseLayoutItem) this.lciIsCreatedMarryRoom,
        (BaseLayoutItem) this.lciPasswordTwo,
        (BaseLayoutItem) this.lciGiftToken,
        (BaseLayoutItem) this.lciPvePermission,
        (BaseLayoutItem) this.lciSelfMarryRoomID,
        (BaseLayoutItem) this.lciIsExist,
        (BaseLayoutItem) this.lciSpouseName,
        (BaseLayoutItem) this.lciActiveIP,
        (BaseLayoutItem) this.lciGrade,
        (BaseLayoutItem) this.lciGold,
        (BaseLayoutItem) this.lciTotal,
        (BaseLayoutItem) this.lciSex,
        (BaseLayoutItem) this.lciConsortiaID,
        (BaseLayoutItem) this.lciPassword,
        (BaseLayoutItem) this.lciUserName,
        (BaseLayoutItem) this.layoutControlItem1
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(707, 364);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciUserID.Control = (Control) this.txtUserID;
      this.lciUserID.CustomizationFormText = "lciUserID";
      this.lciUserID.Location = new Point(0, 0);
      this.lciUserID.Name = "lciUserID";
      this.lciUserID.Size = new Size(344, 24);
      this.lciUserID.Text = "UserID";
      this.lciUserID.TextSize = new Size(103, 13);
      this.lciNickName.Control = (Control) this.txtNickName;
      this.lciNickName.CustomizationFormText = "lciNickName";
      this.lciNickName.Location = new Point(0, 310);
      this.lciNickName.Name = "lciNickName";
      this.lciNickName.Size = new Size(344, 34);
      this.lciNickName.Text = "NickName";
      this.lciNickName.TextSize = new Size(103, 13);
      this.lciIsConsortia.Control = (Control) this.ckeIsConsortia;
      this.lciIsConsortia.CustomizationFormText = "lciIsConsortia";
      this.lciIsConsortia.Location = new Point(0, 286);
      this.lciIsConsortia.Name = "lciIsConsortia";
      this.lciIsConsortia.Size = new Size(343, 24);
      this.lciIsConsortia.Text = "IsConsortia";
      this.lciIsConsortia.TextSize = new Size(103, 13);
      this.lciWin.Control = (Control) this.txtWin;
      this.lciWin.CustomizationFormText = "lciWin";
      this.lciWin.Location = new Point(0, 262);
      this.lciWin.Name = "lciWin";
      this.lciWin.Size = new Size(344, 24);
      this.lciWin.Text = "Win";
      this.lciWin.TextSize = new Size(103, 13);
      this.lciGP.Control = (Control) this.txtGP;
      this.lciGP.CustomizationFormText = "lciGP";
      this.lciGP.Location = new Point(0, 238);
      this.lciGP.Name = "lciGP";
      this.lciGP.Size = new Size(344, 24);
      this.lciGP.Text = "GP";
      this.lciGP.TextSize = new Size(103, 13);
      this.lciMoney.Control = (Control) this.txtMoney;
      this.lciMoney.CustomizationFormText = "lciMoney";
      this.lciMoney.Location = new Point(0, 214);
      this.lciMoney.Name = "lciMoney";
      this.lciMoney.Size = new Size(344, 24);
      this.lciMoney.Text = "Money";
      this.lciMoney.TextSize = new Size(103, 13);
      this.lciState.Control = (Control) this.txtState;
      this.lciState.CustomizationFormText = "lciState";
      this.lciState.Location = new Point(0, 190);
      this.lciState.Name = "lciState";
      this.lciState.Size = new Size(344, 24);
      this.lciState.Text = "State";
      this.lciState.TextSize = new Size(103, 13);
      this.lciSkin.Control = (Control) this.txtSkin;
      this.lciSkin.CustomizationFormText = "lciSkin";
      this.lciSkin.Location = new Point(0, 166);
      this.lciSkin.Name = "lciSkin";
      this.lciSkin.Size = new Size(344, 24);
      this.lciSkin.Text = "Skin";
      this.lciSkin.TextSize = new Size(103, 13);
      this.lciIsMarried.Control = (Control) this.ckeIsMarried;
      this.lciIsMarried.CustomizationFormText = "lciIsMarried";
      this.lciIsMarried.Location = new Point(0, 143);
      this.lciIsMarried.Name = "lciIsMarried";
      this.lciIsMarried.Size = new Size(344, 23);
      this.lciIsMarried.Text = "IsMarried";
      this.lciIsMarried.TextSize = new Size(103, 13);
      this.lciSpouseID.Control = (Control) this.txtSpouseID;
      this.lciSpouseID.CustomizationFormText = "lciSpouseID";
      this.lciSpouseID.Location = new Point(0, 119);
      this.lciSpouseID.Name = "lciSpouseID";
      this.lciSpouseID.Size = new Size(343, 24);
      this.lciSpouseID.Text = "SpouseID";
      this.lciSpouseID.TextSize = new Size(103, 13);
      this.lciMarryInfoID.Control = (Control) this.txtMarryInfoID;
      this.lciMarryInfoID.CustomizationFormText = "lciMarryInfoID";
      this.lciMarryInfoID.Location = new Point(0, 95);
      this.lciMarryInfoID.Name = "lciMarryInfoID";
      this.lciMarryInfoID.Size = new Size(344, 24);
      this.lciMarryInfoID.Text = "MarryInfoID";
      this.lciMarryInfoID.TextSize = new Size(103, 13);
      this.lciIsCreatedMarryRoom.Control = (Control) this.ckeIsCreatedMarryRoom;
      this.lciIsCreatedMarryRoom.CustomizationFormText = "lciIsCreatedMarryRoom";
      this.lciIsCreatedMarryRoom.Location = new Point(0, 72);
      this.lciIsCreatedMarryRoom.Name = "lciIsCreatedMarryRoom";
      this.lciIsCreatedMarryRoom.Size = new Size(344, 23);
      this.lciIsCreatedMarryRoom.Text = "IsCreatedMarryRoom";
      this.lciIsCreatedMarryRoom.TextSize = new Size(103, 13);
      this.lciPasswordTwo.Control = (Control) this.txtPasswordTwo;
      this.lciPasswordTwo.CustomizationFormText = "lciPasswordTwo";
      this.lciPasswordTwo.Location = new Point(0, 48);
      this.lciPasswordTwo.Name = "lciPasswordTwo";
      this.lciPasswordTwo.Size = new Size(687, 24);
      this.lciPasswordTwo.Text = "PasswordTwo";
      this.lciPasswordTwo.TextSize = new Size(103, 13);
      this.lciGiftToken.Control = (Control) this.txtGiftToken;
      this.lciGiftToken.CustomizationFormText = "lciGiftToken";
      this.lciGiftToken.Location = new Point(0, 24);
      this.lciGiftToken.Name = "lciGiftToken";
      this.lciGiftToken.Size = new Size(344, 24);
      this.lciGiftToken.Text = "GiftToken";
      this.lciGiftToken.TextSize = new Size(103, 13);
      this.lciPvePermission.Control = (Control) this.txtPvePermission;
      this.lciPvePermission.CustomizationFormText = "lciPvePermission";
      this.lciPvePermission.Location = new Point(344, 0);
      this.lciPvePermission.Name = "lciPvePermission";
      this.lciPvePermission.Size = new Size(343, 24);
      this.lciPvePermission.Text = "PvePermission";
      this.lciPvePermission.TextSize = new Size(103, 13);
      this.lciSelfMarryRoomID.Control = (Control) this.txtSelfMarryRoomID;
      this.lciSelfMarryRoomID.CustomizationFormText = "lciSelfMarryRoomID";
      this.lciSelfMarryRoomID.Location = new Point(344, 24);
      this.lciSelfMarryRoomID.Name = "lciSelfMarryRoomID";
      this.lciSelfMarryRoomID.Size = new Size(343, 24);
      this.lciSelfMarryRoomID.Text = "SelfMarryRoomID";
      this.lciSelfMarryRoomID.TextSize = new Size(103, 13);
      this.lciIsExist.Control = (Control) this.ckeIsExist;
      this.lciIsExist.CustomizationFormText = "lciIsExist";
      this.lciIsExist.Location = new Point(344, 143);
      this.lciIsExist.Name = "lciIsExist";
      this.lciIsExist.Size = new Size(343, 23);
      this.lciIsExist.Text = "IsExist";
      this.lciIsExist.TextSize = new Size(103, 13);
      this.lciSpouseName.Control = (Control) this.txtSpouseName;
      this.lciSpouseName.CustomizationFormText = "lciSpouseName";
      this.lciSpouseName.Location = new Point(344, 95);
      this.lciSpouseName.Name = "lciSpouseName";
      this.lciSpouseName.Size = new Size(343, 24);
      this.lciSpouseName.Text = "SpouseName";
      this.lciSpouseName.TextSize = new Size(103, 13);
      this.lciActiveIP.Control = (Control) this.txtActiveIP;
      this.lciActiveIP.CustomizationFormText = "lciActiveIP";
      this.lciActiveIP.Location = new Point(344, 166);
      this.lciActiveIP.Name = "lciActiveIP";
      this.lciActiveIP.Size = new Size(343, 24);
      this.lciActiveIP.Text = "ActiveIP";
      this.lciActiveIP.TextSize = new Size(103, 13);
      this.lciGrade.Control = (Control) this.txtGrade;
      this.lciGrade.CustomizationFormText = "lciGrade";
      this.lciGrade.Location = new Point(344, 190);
      this.lciGrade.Name = "lciGrade";
      this.lciGrade.Size = new Size(343, 24);
      this.lciGrade.Text = "Grade";
      this.lciGrade.TextSize = new Size(103, 13);
      this.lciGold.Control = (Control) this.txtGold;
      this.lciGold.CustomizationFormText = "lciGold";
      this.lciGold.Location = new Point(344, 214);
      this.lciGold.Name = "lciGold";
      this.lciGold.Size = new Size(343, 24);
      this.lciGold.Text = "Gold";
      this.lciGold.TextSize = new Size(103, 13);
      this.lciTotal.Control = (Control) this.txtTotal;
      this.lciTotal.CustomizationFormText = "lciTotal";
      this.lciTotal.Location = new Point(344, 238);
      this.lciTotal.Name = "lciTotal";
      this.lciTotal.Size = new Size(343, 24);
      this.lciTotal.Text = "Total";
      this.lciTotal.TextSize = new Size(103, 13);
      this.lciSex.Control = (Control) this.ckeSex;
      this.lciSex.CustomizationFormText = "lciSex";
      this.lciSex.Location = new Point(344, 72);
      this.lciSex.Name = "lciSex";
      this.lciSex.Size = new Size(343, 23);
      this.lciSex.Text = "Sex";
      this.lciSex.TextSize = new Size(103, 13);
      this.lciConsortiaID.Control = (Control) this.txtConsortiaID;
      this.lciConsortiaID.CustomizationFormText = "lciConsortiaID";
      this.lciConsortiaID.Location = new Point(344, 262);
      this.lciConsortiaID.Name = "lciConsortiaID";
      this.lciConsortiaID.Size = new Size(343, 24);
      this.lciConsortiaID.Text = "ConsortiaID";
      this.lciConsortiaID.TextSize = new Size(103, 13);
      this.lciPassword.Control = (Control) this.txtPassword;
      this.lciPassword.CustomizationFormText = "lciPassword";
      this.lciPassword.Location = new Point(344, 310);
      this.lciPassword.Name = "lciPassword";
      this.lciPassword.Size = new Size(343, 34);
      this.lciPassword.Text = "Password";
      this.lciPassword.TextSize = new Size(103, 13);
      this.lciUserName.Control = (Control) this.txtUserName;
      this.lciUserName.CustomizationFormText = "lciUserName";
      this.lciUserName.Location = new Point(343, 286);
      this.lciUserName.Name = "lciUserName";
      this.lciUserName.Size = new Size(344, 24);
      this.lciUserName.Text = "UserName";
      this.lciUserName.TextSize = new Size(103, 13);
      this.layoutControlItem1.Control = (Control) this.Email;
      this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
      this.layoutControlItem1.Location = new Point(343, 119);
      this.layoutControlItem1.Name = "layoutControlItem1";
      this.layoutControlItem1.Size = new Size(344, 24);
      this.layoutControlItem1.Text = "Email";
      this.layoutControlItem1.TextSize = new Size(103, 13);
      this.btnCancel.Location = new Point(622, 479);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click_1);
      this.btnSave.Location = new Point(509, 479);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click_1);
      this.groupControl2.Controls.Add((Control) this.textEdit2);
      this.groupControl2.Controls.Add((Control) this.labelControl2);
      this.groupControl2.Controls.Add((Control) this.simpleButton1);
      this.groupControl2.Controls.Add((Control) this.textEdit1);
      this.groupControl2.Controls.Add((Control) this.labelControl1);
      this.groupControl2.Location = new Point(12, 395);
      this.groupControl2.Name = "groupControl2";
      this.groupControl2.Size = new Size(454, 107);
      this.groupControl2.TabIndex = 100;
      this.groupControl2.Text = "Create MD5";
      this.labelControl1.Location = new Point(21, 32);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(22, 13);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Text";
      this.textEdit1.Location = new Point(61, 28);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Size = new Size(191, 20);
      this.textEdit1.TabIndex = 1;
      this.simpleButton1.Location = new Point(258, 25);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 2;
      this.simpleButton1.Text = "Create";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.textEdit2.Location = new Point(61, 67);
      this.textEdit2.Name = "textEdit2";
      this.textEdit2.Size = new Size(272, 20);
      this.textEdit2.TabIndex = 4;
      this.labelControl2.Location = new Point(21, 71);
      this.labelControl2.Name = "labelControl2";
      this.labelControl2.Size = new Size(20, 13);
      this.labelControl2.TabIndex = 3;
      this.labelControl2.Text = "Md5";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(711, 514);
      this.Controls.Add((Control) this.groupControl2);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmSys_Users_Detail);
      this.Text = "Editar Informações do Jogador";
      this.Load += new EventHandler(this.FrmSys_Users_Detail_Load_2);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.Email.Properties.EndInit();
      this.txtUserID.Properties.EndInit();
      this.txtUserName.Properties.EndInit();
      this.txtPassword.Properties.EndInit();
      this.txtNickName.Properties.EndInit();
      this.ckeIsConsortia.Properties.EndInit();
      this.txtConsortiaID.Properties.EndInit();
      this.ckeSex.Properties.EndInit();
      this.txtWin.Properties.EndInit();
      this.txtTotal.Properties.EndInit();
      this.txtGP.Properties.EndInit();
      this.txtGold.Properties.EndInit();
      this.txtMoney.Properties.EndInit();
      this.txtGrade.Properties.EndInit();
      this.txtState.Properties.EndInit();
      this.txtActiveIP.Properties.EndInit();
      this.txtSkin.Properties.EndInit();
      this.ckeIsExist.Properties.EndInit();
      this.ckeIsMarried.Properties.EndInit();
      this.txtSpouseID.Properties.EndInit();
      this.txtSpouseName.Properties.EndInit();
      this.txtMarryInfoID.Properties.EndInit();
      this.ckeIsCreatedMarryRoom.Properties.EndInit();
      this.txtPasswordTwo.Properties.EndInit();
      this.txtSelfMarryRoomID.Properties.EndInit();
      this.txtGiftToken.Properties.EndInit();
      this.txtPvePermission.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciUserID.EndInit();
      this.lciNickName.EndInit();
      this.lciIsConsortia.EndInit();
      this.lciWin.EndInit();
      this.lciGP.EndInit();
      this.lciMoney.EndInit();
      this.lciState.EndInit();
      this.lciSkin.EndInit();
      this.lciIsMarried.EndInit();
      this.lciSpouseID.EndInit();
      this.lciMarryInfoID.EndInit();
      this.lciIsCreatedMarryRoom.EndInit();
      this.lciPasswordTwo.EndInit();
      this.lciGiftToken.EndInit();
      this.lciPvePermission.EndInit();
      this.lciSelfMarryRoomID.EndInit();
      this.lciIsExist.EndInit();
      this.lciSpouseName.EndInit();
      this.lciActiveIP.EndInit();
      this.lciGrade.EndInit();
      this.lciGold.EndInit();
      this.lciTotal.EndInit();
      this.lciSex.EndInit();
      this.lciConsortiaID.EndInit();
      this.lciPassword.EndInit();
      this.lciUserName.EndInit();
      this.layoutControlItem1.EndInit();
      this.groupControl2.EndInit();
      this.groupControl2.ResumeLayout(false);
      this.groupControl2.PerformLayout();
      this.textEdit1.Properties.EndInit();
      this.textEdit2.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
