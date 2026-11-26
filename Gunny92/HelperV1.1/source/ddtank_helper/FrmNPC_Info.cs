// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmNPC_Info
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
  public class FrmNPC_Info : XtraForm
  {
    private NPC_Info_Info m_info;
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
    private TextEdit txtLevel;
    private LayoutControlItem lciLevel;
    private TextEdit txtCamp;
    private LayoutControlItem lciCamp;
    private TextEdit txtType;
    private LayoutControlItem lciType;
    private TextEdit txtX;
    private LayoutControlItem lciX;
    private TextEdit txtY;
    private LayoutControlItem lciY;
    private TextEdit txtWidth;
    private LayoutControlItem lciWidth;
    private TextEdit txtHeight;
    private LayoutControlItem lciHeight;
    private TextEdit txtBlood;
    private LayoutControlItem lciBlood;
    private TextEdit txtMoveMin;
    private LayoutControlItem lciMoveMin;
    private TextEdit txtMoveMax;
    private LayoutControlItem lciMoveMax;
    private TextEdit txtBaseDamage;
    private LayoutControlItem lciBaseDamage;
    private TextEdit txtBaseGuard;
    private LayoutControlItem lciBaseGuard;
    private TextEdit txtDefence;
    private LayoutControlItem lciDefence;
    private TextEdit txtAgility;
    private LayoutControlItem lciAgility;
    private TextEdit txtLucky;
    private LayoutControlItem lciLucky;
    private TextEdit txtAttack;
    private LayoutControlItem lciAttack;
    private TextEdit txtModelID;
    private LayoutControlItem lciModelID;
    private TextEdit txtResourcesPath;
    private LayoutControlItem lciResourcesPath;
    private TextEdit txtDropRate;
    private LayoutControlItem lciDropRate;
    private TextEdit txtExperience;
    private LayoutControlItem lciExperience;
    private TextEdit txtDelay;
    private LayoutControlItem lciDelay;
    private TextEdit txtImmunity;
    private LayoutControlItem lciImmunity;
    private TextEdit txtAlert;
    private LayoutControlItem lciAlert;
    private TextEdit txtRange;
    private LayoutControlItem lciRange;
    private TextEdit txtPreserve;
    private LayoutControlItem lciPreserve;
    private TextEdit txtScript;
    private LayoutControlItem lciScript;
    private TextEdit txtFireX;
    private LayoutControlItem lciFireX;
    private TextEdit txtFireY;
    private LayoutControlItem lciFireY;
    private TextEdit txtDropId;
    private LayoutControlItem lciDropId;
    private TextEdit txtCurrentBallId;
    private LayoutControlItem lciCurrentBallId;
    private TextEdit txtspeed;
    private LayoutControlItem lcispeed;

    public FrmNPC_Info()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmNPC_Info(int _iID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iID = _iID;
    }

    private void FrmNPC_Info_Load(object sender, EventArgs e)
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
        this.m_info = new NPC_Info_Info();
        this.m_info.ID = ham.SelectSQL("ID", "NPC_Info") + 1;
        this.m_info.Camp = 2;
        this.m_info.Type = 1;
        this.m_info.X = -10;
        this.m_info.Y = -20;
        this.m_info.Height = 200;
        this.m_info.Width = 190;
        this.m_info.Range = 200;
        this.m_info.Alert = 800;
        this.m_info.Preserve = 10;
        this.m_info.speed = 3;
        this.m_info.Delay = 2400;
      }
      else
        this.m_info = new NPC_Info_Info(this.m_iID);
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<NPC_Info_Info>(this.m_info);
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
      this.txtLevel = new TextEdit();
      this.txtCamp = new TextEdit();
      this.txtType = new TextEdit();
      this.txtX = new TextEdit();
      this.txtY = new TextEdit();
      this.txtWidth = new TextEdit();
      this.txtHeight = new TextEdit();
      this.txtBlood = new TextEdit();
      this.txtMoveMin = new TextEdit();
      this.txtMoveMax = new TextEdit();
      this.txtBaseDamage = new TextEdit();
      this.txtBaseGuard = new TextEdit();
      this.txtDefence = new TextEdit();
      this.txtAgility = new TextEdit();
      this.txtLucky = new TextEdit();
      this.txtAttack = new TextEdit();
      this.txtModelID = new TextEdit();
      this.txtResourcesPath = new TextEdit();
      this.txtDropRate = new TextEdit();
      this.txtExperience = new TextEdit();
      this.txtDelay = new TextEdit();
      this.txtImmunity = new TextEdit();
      this.txtAlert = new TextEdit();
      this.txtRange = new TextEdit();
      this.txtPreserve = new TextEdit();
      this.txtScript = new TextEdit();
      this.txtFireX = new TextEdit();
      this.txtFireY = new TextEdit();
      this.txtDropId = new TextEdit();
      this.txtCurrentBallId = new TextEdit();
      this.txtspeed = new TextEdit();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciID = new LayoutControlItem();
      this.lciLevel = new LayoutControlItem();
      this.lciWidth = new LayoutControlItem();
      this.lciBlood = new LayoutControlItem();
      this.lciMoveMax = new LayoutControlItem();
      this.lciBaseGuard = new LayoutControlItem();
      this.lciAgility = new LayoutControlItem();
      this.lciAttack = new LayoutControlItem();
      this.lciResourcesPath = new LayoutControlItem();
      this.lciExperience = new LayoutControlItem();
      this.lciImmunity = new LayoutControlItem();
      this.lciRange = new LayoutControlItem();
      this.lciScript = new LayoutControlItem();
      this.lciFireY = new LayoutControlItem();
      this.lciCurrentBallId = new LayoutControlItem();
      this.lcispeed = new LayoutControlItem();
      this.lciDropId = new LayoutControlItem();
      this.lciFireX = new LayoutControlItem();
      this.lciPreserve = new LayoutControlItem();
      this.lciAlert = new LayoutControlItem();
      this.lciDelay = new LayoutControlItem();
      this.lciDropRate = new LayoutControlItem();
      this.lciModelID = new LayoutControlItem();
      this.lciLucky = new LayoutControlItem();
      this.lciDefence = new LayoutControlItem();
      this.lciBaseDamage = new LayoutControlItem();
      this.lciMoveMin = new LayoutControlItem();
      this.lciX = new LayoutControlItem();
      this.lciType = new LayoutControlItem();
      this.lciY = new LayoutControlItem();
      this.lciCamp = new LayoutControlItem();
      this.lciHeight = new LayoutControlItem();
      this.lciName = new LayoutControlItem();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.txtID.Properties.BeginInit();
      this.txtName.Properties.BeginInit();
      this.txtLevel.Properties.BeginInit();
      this.txtCamp.Properties.BeginInit();
      this.txtType.Properties.BeginInit();
      this.txtX.Properties.BeginInit();
      this.txtY.Properties.BeginInit();
      this.txtWidth.Properties.BeginInit();
      this.txtHeight.Properties.BeginInit();
      this.txtBlood.Properties.BeginInit();
      this.txtMoveMin.Properties.BeginInit();
      this.txtMoveMax.Properties.BeginInit();
      this.txtBaseDamage.Properties.BeginInit();
      this.txtBaseGuard.Properties.BeginInit();
      this.txtDefence.Properties.BeginInit();
      this.txtAgility.Properties.BeginInit();
      this.txtLucky.Properties.BeginInit();
      this.txtAttack.Properties.BeginInit();
      this.txtModelID.Properties.BeginInit();
      this.txtResourcesPath.Properties.BeginInit();
      this.txtDropRate.Properties.BeginInit();
      this.txtExperience.Properties.BeginInit();
      this.txtDelay.Properties.BeginInit();
      this.txtImmunity.Properties.BeginInit();
      this.txtAlert.Properties.BeginInit();
      this.txtRange.Properties.BeginInit();
      this.txtPreserve.Properties.BeginInit();
      this.txtScript.Properties.BeginInit();
      this.txtFireX.Properties.BeginInit();
      this.txtFireY.Properties.BeginInit();
      this.txtDropId.Properties.BeginInit();
      this.txtCurrentBallId.Properties.BeginInit();
      this.txtspeed.Properties.BeginInit();
      this.layoutControlGroup1.BeginInit();
      this.lciID.BeginInit();
      this.lciLevel.BeginInit();
      this.lciWidth.BeginInit();
      this.lciBlood.BeginInit();
      this.lciMoveMax.BeginInit();
      this.lciBaseGuard.BeginInit();
      this.lciAgility.BeginInit();
      this.lciAttack.BeginInit();
      this.lciResourcesPath.BeginInit();
      this.lciExperience.BeginInit();
      this.lciImmunity.BeginInit();
      this.lciRange.BeginInit();
      this.lciScript.BeginInit();
      this.lciFireY.BeginInit();
      this.lciCurrentBallId.BeginInit();
      this.lcispeed.BeginInit();
      this.lciDropId.BeginInit();
      this.lciFireX.BeginInit();
      this.lciPreserve.BeginInit();
      this.lciAlert.BeginInit();
      this.lciDelay.BeginInit();
      this.lciDropRate.BeginInit();
      this.lciModelID.BeginInit();
      this.lciLucky.BeginInit();
      this.lciDefence.BeginInit();
      this.lciBaseDamage.BeginInit();
      this.lciMoveMin.BeginInit();
      this.lciX.BeginInit();
      this.lciType.BeginInit();
      this.lciY.BeginInit();
      this.lciCamp.BeginInit();
      this.lciHeight.BeginInit();
      this.lciName.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(792, 462);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "groupControl1";
      this.layoutControl1.Controls.Add((Control) this.txtID);
      this.layoutControl1.Controls.Add((Control) this.txtName);
      this.layoutControl1.Controls.Add((Control) this.txtLevel);
      this.layoutControl1.Controls.Add((Control) this.txtCamp);
      this.layoutControl1.Controls.Add((Control) this.txtType);
      this.layoutControl1.Controls.Add((Control) this.txtX);
      this.layoutControl1.Controls.Add((Control) this.txtY);
      this.layoutControl1.Controls.Add((Control) this.txtWidth);
      this.layoutControl1.Controls.Add((Control) this.txtHeight);
      this.layoutControl1.Controls.Add((Control) this.txtBlood);
      this.layoutControl1.Controls.Add((Control) this.txtMoveMin);
      this.layoutControl1.Controls.Add((Control) this.txtMoveMax);
      this.layoutControl1.Controls.Add((Control) this.txtBaseDamage);
      this.layoutControl1.Controls.Add((Control) this.txtBaseGuard);
      this.layoutControl1.Controls.Add((Control) this.txtDefence);
      this.layoutControl1.Controls.Add((Control) this.txtAgility);
      this.layoutControl1.Controls.Add((Control) this.txtLucky);
      this.layoutControl1.Controls.Add((Control) this.txtAttack);
      this.layoutControl1.Controls.Add((Control) this.txtModelID);
      this.layoutControl1.Controls.Add((Control) this.txtResourcesPath);
      this.layoutControl1.Controls.Add((Control) this.txtDropRate);
      this.layoutControl1.Controls.Add((Control) this.txtExperience);
      this.layoutControl1.Controls.Add((Control) this.txtDelay);
      this.layoutControl1.Controls.Add((Control) this.txtImmunity);
      this.layoutControl1.Controls.Add((Control) this.txtAlert);
      this.layoutControl1.Controls.Add((Control) this.txtRange);
      this.layoutControl1.Controls.Add((Control) this.txtPreserve);
      this.layoutControl1.Controls.Add((Control) this.txtScript);
      this.layoutControl1.Controls.Add((Control) this.txtFireX);
      this.layoutControl1.Controls.Add((Control) this.txtFireY);
      this.layoutControl1.Controls.Add((Control) this.txtDropId);
      this.layoutControl1.Controls.Add((Control) this.txtCurrentBallId);
      this.layoutControl1.Controls.Add((Control) this.txtspeed);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(788, 438);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.txtID.Location = new Point(87, 12);
      this.txtID.Name = "txtID";
      this.txtID.Size = new Size(305, 20);
      this.txtID.StyleController = (IStyleController) this.layoutControl1;
      this.txtID.TabIndex = 1;
      this.txtName.Location = new Point(471, 396);
      this.txtName.Name = "txtName";
      this.txtName.Size = new Size(305, 20);
      this.txtName.StyleController = (IStyleController) this.layoutControl1;
      this.txtName.TabIndex = 2;
      this.txtLevel.Location = new Point(87, 396);
      this.txtLevel.Name = "txtLevel";
      this.txtLevel.Size = new Size(305, 20);
      this.txtLevel.StyleController = (IStyleController) this.layoutControl1;
      this.txtLevel.TabIndex = 3;
      this.txtCamp.Location = new Point(471, 372);
      this.txtCamp.Name = "txtCamp";
      this.txtCamp.Size = new Size(305, 20);
      this.txtCamp.StyleController = (IStyleController) this.layoutControl1;
      this.txtCamp.TabIndex = 4;
      this.txtType.Location = new Point(87, 372);
      this.txtType.Name = "txtType";
      this.txtType.Size = new Size(305, 20);
      this.txtType.StyleController = (IStyleController) this.layoutControl1;
      this.txtType.TabIndex = 5;
      this.txtX.Location = new Point(662, 300);
      this.txtX.Name = "txtX";
      this.txtX.Size = new Size(114, 20);
      this.txtX.StyleController = (IStyleController) this.layoutControl1;
      this.txtX.TabIndex = 6;
      this.txtY.Location = new Point(471, 300);
      this.txtY.Name = "txtY";
      this.txtY.Size = new Size(112, 20);
      this.txtY.StyleController = (IStyleController) this.layoutControl1;
      this.txtY.TabIndex = 7;
      this.txtWidth.Location = new Point(87, 324);
      this.txtWidth.Name = "txtWidth";
      this.txtWidth.Size = new Size(305, 20);
      this.txtWidth.StyleController = (IStyleController) this.layoutControl1;
      this.txtWidth.TabIndex = 8;
      this.txtHeight.Location = new Point(87, 348);
      this.txtHeight.Name = "txtHeight";
      this.txtHeight.Size = new Size(689, 20);
      this.txtHeight.StyleController = (IStyleController) this.layoutControl1;
      this.txtHeight.TabIndex = 9;
      this.txtBlood.Location = new Point(87, 300);
      this.txtBlood.Name = "txtBlood";
      this.txtBlood.Size = new Size(305, 20);
      this.txtBlood.StyleController = (IStyleController) this.layoutControl1;
      this.txtBlood.TabIndex = 10;
      this.txtMoveMin.Location = new Point(471, 276);
      this.txtMoveMin.Name = "txtMoveMin";
      this.txtMoveMin.Size = new Size(305, 20);
      this.txtMoveMin.StyleController = (IStyleController) this.layoutControl1;
      this.txtMoveMin.TabIndex = 11;
      this.txtMoveMax.Location = new Point(87, 276);
      this.txtMoveMax.Name = "txtMoveMax";
      this.txtMoveMax.Size = new Size(305, 20);
      this.txtMoveMax.StyleController = (IStyleController) this.layoutControl1;
      this.txtMoveMax.TabIndex = 12;
      this.txtBaseDamage.Location = new Point(471, 252);
      this.txtBaseDamage.Name = "txtBaseDamage";
      this.txtBaseDamage.Size = new Size(305, 20);
      this.txtBaseDamage.StyleController = (IStyleController) this.layoutControl1;
      this.txtBaseDamage.TabIndex = 13;
      this.txtBaseGuard.Location = new Point(87, 252);
      this.txtBaseGuard.Name = "txtBaseGuard";
      this.txtBaseGuard.Size = new Size(305, 20);
      this.txtBaseGuard.StyleController = (IStyleController) this.layoutControl1;
      this.txtBaseGuard.TabIndex = 14;
      this.txtDefence.Location = new Point(471, 228);
      this.txtDefence.Name = "txtDefence";
      this.txtDefence.Size = new Size(305, 20);
      this.txtDefence.StyleController = (IStyleController) this.layoutControl1;
      this.txtDefence.TabIndex = 15;
      this.txtAgility.Location = new Point(87, 228);
      this.txtAgility.Name = "txtAgility";
      this.txtAgility.Size = new Size(305, 20);
      this.txtAgility.StyleController = (IStyleController) this.layoutControl1;
      this.txtAgility.TabIndex = 16;
      this.txtLucky.Location = new Point(471, 204);
      this.txtLucky.Name = "txtLucky";
      this.txtLucky.Size = new Size(305, 20);
      this.txtLucky.StyleController = (IStyleController) this.layoutControl1;
      this.txtLucky.TabIndex = 17;
      this.txtAttack.Location = new Point(87, 204);
      this.txtAttack.Name = "txtAttack";
      this.txtAttack.Size = new Size(305, 20);
      this.txtAttack.StyleController = (IStyleController) this.layoutControl1;
      this.txtAttack.TabIndex = 18;
      this.txtModelID.Location = new Point(471, 180);
      this.txtModelID.Name = "txtModelID";
      this.txtModelID.Size = new Size(305, 20);
      this.txtModelID.StyleController = (IStyleController) this.layoutControl1;
      this.txtModelID.TabIndex = 19;
      this.txtResourcesPath.Location = new Point(87, 180);
      this.txtResourcesPath.Name = "txtResourcesPath";
      this.txtResourcesPath.Size = new Size(305, 20);
      this.txtResourcesPath.StyleController = (IStyleController) this.layoutControl1;
      this.txtResourcesPath.TabIndex = 20;
      this.txtDropRate.Location = new Point(471, 156);
      this.txtDropRate.Name = "txtDropRate";
      this.txtDropRate.Size = new Size(305, 20);
      this.txtDropRate.StyleController = (IStyleController) this.layoutControl1;
      this.txtDropRate.TabIndex = 21;
      this.txtExperience.Location = new Point(87, 156);
      this.txtExperience.Name = "txtExperience";
      this.txtExperience.Size = new Size(305, 20);
      this.txtExperience.StyleController = (IStyleController) this.layoutControl1;
      this.txtExperience.TabIndex = 22;
      this.txtDelay.Location = new Point(471, 132);
      this.txtDelay.Name = "txtDelay";
      this.txtDelay.Size = new Size(305, 20);
      this.txtDelay.StyleController = (IStyleController) this.layoutControl1;
      this.txtDelay.TabIndex = 23;
      this.txtImmunity.Location = new Point(87, 132);
      this.txtImmunity.Name = "txtImmunity";
      this.txtImmunity.Size = new Size(305, 20);
      this.txtImmunity.StyleController = (IStyleController) this.layoutControl1;
      this.txtImmunity.TabIndex = 24;
      this.txtAlert.Location = new Point(471, 108);
      this.txtAlert.Name = "txtAlert";
      this.txtAlert.Size = new Size(305, 20);
      this.txtAlert.StyleController = (IStyleController) this.layoutControl1;
      this.txtAlert.TabIndex = 25;
      this.txtRange.Location = new Point(87, 108);
      this.txtRange.Name = "txtRange";
      this.txtRange.Size = new Size(305, 20);
      this.txtRange.StyleController = (IStyleController) this.layoutControl1;
      this.txtRange.TabIndex = 26;
      this.txtPreserve.Location = new Point(471, 84);
      this.txtPreserve.Name = "txtPreserve";
      this.txtPreserve.Size = new Size(305, 20);
      this.txtPreserve.StyleController = (IStyleController) this.layoutControl1;
      this.txtPreserve.TabIndex = 27;
      this.txtScript.Location = new Point(87, 84);
      this.txtScript.Name = "txtScript";
      this.txtScript.Size = new Size(305, 20);
      this.txtScript.StyleController = (IStyleController) this.layoutControl1;
      this.txtScript.TabIndex = 28;
      this.txtFireX.Location = new Point(471, 60);
      this.txtFireX.Name = "txtFireX";
      this.txtFireX.Size = new Size(305, 20);
      this.txtFireX.StyleController = (IStyleController) this.layoutControl1;
      this.txtFireX.TabIndex = 29;
      this.txtFireY.Location = new Point(87, 60);
      this.txtFireY.Name = "txtFireY";
      this.txtFireY.Size = new Size(305, 20);
      this.txtFireY.StyleController = (IStyleController) this.layoutControl1;
      this.txtFireY.TabIndex = 30;
      this.txtDropId.Location = new Point(471, 36);
      this.txtDropId.Name = "txtDropId";
      this.txtDropId.Size = new Size(305, 20);
      this.txtDropId.StyleController = (IStyleController) this.layoutControl1;
      this.txtDropId.TabIndex = 31;
      this.txtCurrentBallId.Location = new Point(87, 36);
      this.txtCurrentBallId.Name = "txtCurrentBallId";
      this.txtCurrentBallId.Size = new Size(305, 20);
      this.txtCurrentBallId.StyleController = (IStyleController) this.layoutControl1;
      this.txtCurrentBallId.TabIndex = 32;
      this.txtspeed.Location = new Point(471, 12);
      this.txtspeed.Name = "txtspeed";
      this.txtspeed.Size = new Size(305, 20);
      this.txtspeed.StyleController = (IStyleController) this.layoutControl1;
      this.txtspeed.TabIndex = 33;
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[33]
      {
        (BaseLayoutItem) this.lciID,
        (BaseLayoutItem) this.lciLevel,
        (BaseLayoutItem) this.lciWidth,
        (BaseLayoutItem) this.lciBlood,
        (BaseLayoutItem) this.lciMoveMax,
        (BaseLayoutItem) this.lciBaseGuard,
        (BaseLayoutItem) this.lciAgility,
        (BaseLayoutItem) this.lciAttack,
        (BaseLayoutItem) this.lciResourcesPath,
        (BaseLayoutItem) this.lciExperience,
        (BaseLayoutItem) this.lciImmunity,
        (BaseLayoutItem) this.lciRange,
        (BaseLayoutItem) this.lciScript,
        (BaseLayoutItem) this.lciFireY,
        (BaseLayoutItem) this.lciCurrentBallId,
        (BaseLayoutItem) this.lcispeed,
        (BaseLayoutItem) this.lciDropId,
        (BaseLayoutItem) this.lciFireX,
        (BaseLayoutItem) this.lciPreserve,
        (BaseLayoutItem) this.lciAlert,
        (BaseLayoutItem) this.lciDelay,
        (BaseLayoutItem) this.lciDropRate,
        (BaseLayoutItem) this.lciModelID,
        (BaseLayoutItem) this.lciLucky,
        (BaseLayoutItem) this.lciDefence,
        (BaseLayoutItem) this.lciBaseDamage,
        (BaseLayoutItem) this.lciMoveMin,
        (BaseLayoutItem) this.lciX,
        (BaseLayoutItem) this.lciType,
        (BaseLayoutItem) this.lciY,
        (BaseLayoutItem) this.lciCamp,
        (BaseLayoutItem) this.lciHeight,
        (BaseLayoutItem) this.lciName
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(788, 438);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciID.Control = (Control) this.txtID;
      this.lciID.CustomizationFormText = "lciID";
      this.lciID.Location = new Point(0, 0);
      this.lciID.Name = "lciID";
      this.lciID.Size = new Size(384, 24);
      this.lciID.Text = "ID";
      this.lciID.TextSize = new Size(72, 13);
      this.lciLevel.Control = (Control) this.txtLevel;
      this.lciLevel.CustomizationFormText = "lciLevel";
      this.lciLevel.Location = new Point(0, 384);
      this.lciLevel.Name = "lciLevel";
      this.lciLevel.Size = new Size(384, 34);
      this.lciLevel.Text = "Level";
      this.lciLevel.TextSize = new Size(72, 13);
      this.lciWidth.Control = (Control) this.txtWidth;
      this.lciWidth.CustomizationFormText = "lciWidth";
      this.lciWidth.Location = new Point(0, 312);
      this.lciWidth.Name = "lciWidth";
      this.lciWidth.Size = new Size(384, 24);
      this.lciWidth.Text = "Width";
      this.lciWidth.TextSize = new Size(72, 13);
      this.lciBlood.Control = (Control) this.txtBlood;
      this.lciBlood.CustomizationFormText = "lciBlood";
      this.lciBlood.Location = new Point(0, 288);
      this.lciBlood.Name = "lciBlood";
      this.lciBlood.Size = new Size(384, 24);
      this.lciBlood.Text = "Blood";
      this.lciBlood.TextSize = new Size(72, 13);
      this.lciMoveMax.Control = (Control) this.txtMoveMax;
      this.lciMoveMax.CustomizationFormText = "lciMoveMax";
      this.lciMoveMax.Location = new Point(0, 264);
      this.lciMoveMax.Name = "lciMoveMax";
      this.lciMoveMax.Size = new Size(384, 24);
      this.lciMoveMax.Text = "MoveMax";
      this.lciMoveMax.TextSize = new Size(72, 13);
      this.lciBaseGuard.Control = (Control) this.txtBaseGuard;
      this.lciBaseGuard.CustomizationFormText = "lciBaseGuard";
      this.lciBaseGuard.Location = new Point(0, 240);
      this.lciBaseGuard.Name = "lciBaseGuard";
      this.lciBaseGuard.Size = new Size(384, 24);
      this.lciBaseGuard.Text = "BaseGuard";
      this.lciBaseGuard.TextSize = new Size(72, 13);
      this.lciAgility.Control = (Control) this.txtAgility;
      this.lciAgility.CustomizationFormText = "lciAgility";
      this.lciAgility.Location = new Point(0, 216);
      this.lciAgility.Name = "lciAgility";
      this.lciAgility.Size = new Size(384, 24);
      this.lciAgility.Text = "Agility";
      this.lciAgility.TextSize = new Size(72, 13);
      this.lciAttack.Control = (Control) this.txtAttack;
      this.lciAttack.CustomizationFormText = "lciAttack";
      this.lciAttack.Location = new Point(0, 192);
      this.lciAttack.Name = "lciAttack";
      this.lciAttack.Size = new Size(384, 24);
      this.lciAttack.Text = "Attack";
      this.lciAttack.TextSize = new Size(72, 13);
      this.lciResourcesPath.Control = (Control) this.txtResourcesPath;
      this.lciResourcesPath.CustomizationFormText = "lciResourcesPath";
      this.lciResourcesPath.Location = new Point(0, 168);
      this.lciResourcesPath.Name = "lciResourcesPath";
      this.lciResourcesPath.Size = new Size(384, 24);
      this.lciResourcesPath.Text = "ResourcesPath";
      this.lciResourcesPath.TextSize = new Size(72, 13);
      this.lciExperience.Control = (Control) this.txtExperience;
      this.lciExperience.CustomizationFormText = "lciExperience";
      this.lciExperience.Location = new Point(0, 144);
      this.lciExperience.Name = "lciExperience";
      this.lciExperience.Size = new Size(384, 24);
      this.lciExperience.Text = "Experience";
      this.lciExperience.TextSize = new Size(72, 13);
      this.lciImmunity.Control = (Control) this.txtImmunity;
      this.lciImmunity.CustomizationFormText = "lciImmunity";
      this.lciImmunity.Location = new Point(0, 120);
      this.lciImmunity.Name = "lciImmunity";
      this.lciImmunity.Size = new Size(384, 24);
      this.lciImmunity.Text = "Immunity";
      this.lciImmunity.TextSize = new Size(72, 13);
      this.lciRange.Control = (Control) this.txtRange;
      this.lciRange.CustomizationFormText = "lciRange";
      this.lciRange.Location = new Point(0, 96);
      this.lciRange.Name = "lciRange";
      this.lciRange.Size = new Size(384, 24);
      this.lciRange.Text = "Range";
      this.lciRange.TextSize = new Size(72, 13);
      this.lciScript.Control = (Control) this.txtScript;
      this.lciScript.CustomizationFormText = "lciScript";
      this.lciScript.Location = new Point(0, 72);
      this.lciScript.Name = "lciScript";
      this.lciScript.Size = new Size(384, 24);
      this.lciScript.Text = "Script";
      this.lciScript.TextSize = new Size(72, 13);
      this.lciFireY.Control = (Control) this.txtFireY;
      this.lciFireY.CustomizationFormText = "lciFireY";
      this.lciFireY.Location = new Point(0, 48);
      this.lciFireY.Name = "lciFireY";
      this.lciFireY.Size = new Size(384, 24);
      this.lciFireY.Text = "FireY";
      this.lciFireY.TextSize = new Size(72, 13);
      this.lciCurrentBallId.Control = (Control) this.txtCurrentBallId;
      this.lciCurrentBallId.CustomizationFormText = "lciCurrentBallId";
      this.lciCurrentBallId.Location = new Point(0, 24);
      this.lciCurrentBallId.Name = "lciCurrentBallId";
      this.lciCurrentBallId.Size = new Size(384, 24);
      this.lciCurrentBallId.Text = "CurrentBallId";
      this.lciCurrentBallId.TextSize = new Size(72, 13);
      this.lcispeed.Control = (Control) this.txtspeed;
      this.lcispeed.CustomizationFormText = "lcispeed";
      this.lcispeed.Location = new Point(384, 0);
      this.lcispeed.Name = "lcispeed";
      this.lcispeed.Size = new Size(384, 24);
      this.lcispeed.Text = "speed";
      this.lcispeed.TextSize = new Size(72, 13);
      this.lciDropId.Control = (Control) this.txtDropId;
      this.lciDropId.CustomizationFormText = "lciDropId";
      this.lciDropId.Location = new Point(384, 24);
      this.lciDropId.Name = "lciDropId";
      this.lciDropId.Size = new Size(384, 24);
      this.lciDropId.Text = "DropId";
      this.lciDropId.TextSize = new Size(72, 13);
      this.lciFireX.Control = (Control) this.txtFireX;
      this.lciFireX.CustomizationFormText = "lciFireX";
      this.lciFireX.Location = new Point(384, 48);
      this.lciFireX.Name = "lciFireX";
      this.lciFireX.Size = new Size(384, 24);
      this.lciFireX.Text = "FireX";
      this.lciFireX.TextSize = new Size(72, 13);
      this.lciPreserve.Control = (Control) this.txtPreserve;
      this.lciPreserve.CustomizationFormText = "lciPreserve";
      this.lciPreserve.Location = new Point(384, 72);
      this.lciPreserve.Name = "lciPreserve";
      this.lciPreserve.Size = new Size(384, 24);
      this.lciPreserve.Text = "Preserve";
      this.lciPreserve.TextSize = new Size(72, 13);
      this.lciAlert.Control = (Control) this.txtAlert;
      this.lciAlert.CustomizationFormText = "lciAlert";
      this.lciAlert.Location = new Point(384, 96);
      this.lciAlert.Name = "lciAlert";
      this.lciAlert.Size = new Size(384, 24);
      this.lciAlert.Text = "Alert";
      this.lciAlert.TextSize = new Size(72, 13);
      this.lciDelay.Control = (Control) this.txtDelay;
      this.lciDelay.CustomizationFormText = "lciDelay";
      this.lciDelay.Location = new Point(384, 120);
      this.lciDelay.Name = "lciDelay";
      this.lciDelay.Size = new Size(384, 24);
      this.lciDelay.Text = "Delay";
      this.lciDelay.TextSize = new Size(72, 13);
      this.lciDropRate.Control = (Control) this.txtDropRate;
      this.lciDropRate.CustomizationFormText = "lciDropRate";
      this.lciDropRate.Location = new Point(384, 144);
      this.lciDropRate.Name = "lciDropRate";
      this.lciDropRate.Size = new Size(384, 24);
      this.lciDropRate.Text = "DropRate";
      this.lciDropRate.TextSize = new Size(72, 13);
      this.lciModelID.Control = (Control) this.txtModelID;
      this.lciModelID.CustomizationFormText = "lciModelID";
      this.lciModelID.Location = new Point(384, 168);
      this.lciModelID.Name = "lciModelID";
      this.lciModelID.Size = new Size(384, 24);
      this.lciModelID.Text = "ModelID";
      this.lciModelID.TextSize = new Size(72, 13);
      this.lciLucky.Control = (Control) this.txtLucky;
      this.lciLucky.CustomizationFormText = "lciLucky";
      this.lciLucky.Location = new Point(384, 192);
      this.lciLucky.Name = "lciLucky";
      this.lciLucky.Size = new Size(384, 24);
      this.lciLucky.Text = "Lucky";
      this.lciLucky.TextSize = new Size(72, 13);
      this.lciDefence.Control = (Control) this.txtDefence;
      this.lciDefence.CustomizationFormText = "lciDefence";
      this.lciDefence.Location = new Point(384, 216);
      this.lciDefence.Name = "lciDefence";
      this.lciDefence.Size = new Size(384, 24);
      this.lciDefence.Text = "Defence";
      this.lciDefence.TextSize = new Size(72, 13);
      this.lciBaseDamage.Control = (Control) this.txtBaseDamage;
      this.lciBaseDamage.CustomizationFormText = "lciBaseDamage";
      this.lciBaseDamage.Location = new Point(384, 240);
      this.lciBaseDamage.Name = "lciBaseDamage";
      this.lciBaseDamage.Size = new Size(384, 24);
      this.lciBaseDamage.Text = "BaseDamage";
      this.lciBaseDamage.TextSize = new Size(72, 13);
      this.lciMoveMin.Control = (Control) this.txtMoveMin;
      this.lciMoveMin.CustomizationFormText = "lciMoveMin";
      this.lciMoveMin.Location = new Point(384, 264);
      this.lciMoveMin.Name = "lciMoveMin";
      this.lciMoveMin.Size = new Size(384, 24);
      this.lciMoveMin.Text = "MoveMin";
      this.lciMoveMin.TextSize = new Size(72, 13);
      this.lciX.Control = (Control) this.txtX;
      this.lciX.CustomizationFormText = "lciX";
      this.lciX.Location = new Point(575, 288);
      this.lciX.Name = "lciX";
      this.lciX.Size = new Size(193, 48);
      this.lciX.Text = "X";
      this.lciX.TextSize = new Size(72, 13);
      this.lciType.Control = (Control) this.txtType;
      this.lciType.CustomizationFormText = "lciType";
      this.lciType.Location = new Point(0, 360);
      this.lciType.Name = "lciType";
      this.lciType.Size = new Size(384, 24);
      this.lciType.Text = "Type";
      this.lciType.TextSize = new Size(72, 13);
      this.lciY.Control = (Control) this.txtY;
      this.lciY.CustomizationFormText = "lciY";
      this.lciY.Location = new Point(384, 288);
      this.lciY.Name = "lciY";
      this.lciY.Size = new Size(191, 48);
      this.lciY.Text = "Y";
      this.lciY.TextSize = new Size(72, 13);
      this.lciCamp.Control = (Control) this.txtCamp;
      this.lciCamp.CustomizationFormText = "lciCamp";
      this.lciCamp.Location = new Point(384, 360);
      this.lciCamp.Name = "lciCamp";
      this.lciCamp.Size = new Size(384, 24);
      this.lciCamp.Text = "Camp";
      this.lciCamp.TextSize = new Size(72, 13);
      this.lciHeight.Control = (Control) this.txtHeight;
      this.lciHeight.CustomizationFormText = "lciHeight";
      this.lciHeight.Location = new Point(0, 336);
      this.lciHeight.Name = "lciHeight";
      this.lciHeight.Size = new Size(768, 24);
      this.lciHeight.Text = "Height";
      this.lciHeight.TextSize = new Size(72, 13);
      this.lciName.Control = (Control) this.txtName;
      this.lciName.CustomizationFormText = "lciName";
      this.lciName.Location = new Point(384, 384);
      this.lciName.Name = "lciName";
      this.lciName.Size = new Size(384, 34);
      this.lciName.Text = "Name";
      this.lciName.TextSize = new Size(72, 13);
      this.btnCancel.Location = new Point(703, 468);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
      this.btnSave.Location = new Point(597, 468);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(792, 497);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmNPC_Info);
      this.Text = "NPC_Info";
      this.Load += new EventHandler(this.FrmNPC_Info_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.txtID.Properties.EndInit();
      this.txtName.Properties.EndInit();
      this.txtLevel.Properties.EndInit();
      this.txtCamp.Properties.EndInit();
      this.txtType.Properties.EndInit();
      this.txtX.Properties.EndInit();
      this.txtY.Properties.EndInit();
      this.txtWidth.Properties.EndInit();
      this.txtHeight.Properties.EndInit();
      this.txtBlood.Properties.EndInit();
      this.txtMoveMin.Properties.EndInit();
      this.txtMoveMax.Properties.EndInit();
      this.txtBaseDamage.Properties.EndInit();
      this.txtBaseGuard.Properties.EndInit();
      this.txtDefence.Properties.EndInit();
      this.txtAgility.Properties.EndInit();
      this.txtLucky.Properties.EndInit();
      this.txtAttack.Properties.EndInit();
      this.txtModelID.Properties.EndInit();
      this.txtResourcesPath.Properties.EndInit();
      this.txtDropRate.Properties.EndInit();
      this.txtExperience.Properties.EndInit();
      this.txtDelay.Properties.EndInit();
      this.txtImmunity.Properties.EndInit();
      this.txtAlert.Properties.EndInit();
      this.txtRange.Properties.EndInit();
      this.txtPreserve.Properties.EndInit();
      this.txtScript.Properties.EndInit();
      this.txtFireX.Properties.EndInit();
      this.txtFireY.Properties.EndInit();
      this.txtDropId.Properties.EndInit();
      this.txtCurrentBallId.Properties.EndInit();
      this.txtspeed.Properties.EndInit();
      this.layoutControlGroup1.EndInit();
      this.lciID.EndInit();
      this.lciLevel.EndInit();
      this.lciWidth.EndInit();
      this.lciBlood.EndInit();
      this.lciMoveMax.EndInit();
      this.lciBaseGuard.EndInit();
      this.lciAgility.EndInit();
      this.lciAttack.EndInit();
      this.lciResourcesPath.EndInit();
      this.lciExperience.EndInit();
      this.lciImmunity.EndInit();
      this.lciRange.EndInit();
      this.lciScript.EndInit();
      this.lciFireY.EndInit();
      this.lciCurrentBallId.EndInit();
      this.lcispeed.EndInit();
      this.lciDropId.EndInit();
      this.lciFireX.EndInit();
      this.lciPreserve.EndInit();
      this.lciAlert.EndInit();
      this.lciDelay.EndInit();
      this.lciDropRate.EndInit();
      this.lciModelID.EndInit();
      this.lciLucky.EndInit();
      this.lciDefence.EndInit();
      this.lciBaseDamage.EndInit();
      this.lciMoveMin.EndInit();
      this.lciX.EndInit();
      this.lciType.EndInit();
      this.lciY.EndInit();
      this.lciCamp.EndInit();
      this.lciHeight.EndInit();
      this.lciName.EndInit();
      this.ResumeLayout(false);
    }
  }
}
