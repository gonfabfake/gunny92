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
    public class FrmActive : XtraForm
    {
        private Active_Info30 m_info;
        private bool m_bAddNew = false;
        private int m_iActiveID;
        private IContainer components = (IContainer)null;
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
        private LayoutControlItem lciContent;
        private LayoutControlItem lciAwardContent;
        private LayoutControlItem lciHasKey;
        private DateEdit dteStartDate;
        private LayoutControlItem lciStartDate;
        private DateEdit dteEndDate;
        private LayoutControlItem lciEndDate;
        private CheckEdit ckeIsOnly;
        private LayoutControlItem lciIsOnly;
        private TextEdit txtType;
        private LayoutControlItem lciType;
        private TextEdit txtActionTimeContent;
        private LayoutControlItem lciActionTimeContent;
        private ComboBoxEdit cbHasKey;
        private TextEdit txtContent;
        private MemoEdit txtAwardContent;

        public FrmActive()
        {
            this.InitializeComponent();
            this.m_bAddNew = true;
        }

        public FrmActive(int _iActiveID)
        {
            this.InitializeComponent();
            this.m_bAddNew = false;
            this.m_iActiveID = _iActiveID;
        }

        private void FrmActive_Load(object sender, EventArgs e)
        {
            if (Form1.Lang == "eng")
            {
                this.lciActionTimeContent.Text = "Start time";
                this.lciTitle.Text = "Title";
                this.lciDescription.Text = "About for event";
                this.lciHasKey.Text = "Event type";
                this.lciContent.Text = "Gift receive method";
                this.lciAwardContent.Text = "Gift";
                this.btnCancel.Text = "Close";
                this.btnSave.Text = "Save";
            }
            this.LoadInfo();
            this.LoadData();
            this.LoadHaskey();
        }

        private void LoadHaskey()
        {
            Utils.InitUtils();
            for (int index = 0; index < Utils.Haskey.Rows.Count; ++index)
                this.cbHasKey.Properties.Items.Add((object)Utils.Haskey.Rows[index][1].ToString());
            switch (this.m_info.HasKey)
            {
                case 1:
                    this.cbHasKey.Text = Utils.Haskey.Rows[0][1].ToString();
                    break;
                case 3:
                    this.cbHasKey.Text = Utils.Haskey.Rows[1][1].ToString();
                    break;
                default:
                    this.cbHasKey.Text = Utils.Haskey.Rows[0][1].ToString();
                    break;
            }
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
                int num = (int)XtraMessageBox.Show("Error: " + this.m_info.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();

        private void LoadInfo()
        {
            if (this.m_bAddNew)
            {
                this.m_iActiveID = new ham().SelectSQL("ActiveID", "Active") + 1;
                this.m_info = new Active_Info30();
                this.m_info.ActiveID = this.m_iActiveID;
                this.m_info.Type = 1;
                this.m_info.StartDate = DateTime.Now;
                this.m_info.EndDate = DateTime.Now.AddDays(30.0);
            }
            else
            {
                this.m_info = new Active_Info30(this.m_iActiveID);
                this.m_info.AwardContent = this.m_info.AwardContent.Replace("\\r", string.Concat((object)'\r')).Replace("\\n", string.Concat((object)'\n'));
            }
            if (this.m_info.ExistInDatabase)
                ;
            this.layoutControlGroup1.LoadInfo<Active_Info30>(this.m_info);
        }

        private void LoadData()
        {
        }

        private bool CheckSaveInfo() => true;

        private bool SaveInfo()
        {
            this.m_info.AwardContent = this.m_info.AwardContent.Replace("\r\n", "\\r\\n");
            if (Form1.Lang == "eng")
            {
                switch (this.cbHasKey.Text)
                {
                    case "Enter code to receive gift":
                        this.m_info.HasKey = 1;
                        break;
                    case "Login game to receive gift":
                        this.m_info.HasKey = 3;
                        break;
                }
            }
            else
            {
                switch (this.cbHasKey.Text)
                {
                    case "Inserir código para receber presente":
                        this.m_info.HasKey = 1;
                        break;
                    case "Entrar no jogo para receber o presente":
                        this.m_info.HasKey = 3;
                        break;
                }
            }
            return this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());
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
            this.txtActiveID = new TextEdit();
            this.txtTitle = new TextEdit();
            this.txtDescription = new TextEdit();
            this.dteStartDate = new DateEdit();
            this.dteEndDate = new DateEdit();
            this.ckeIsOnly = new CheckEdit();
            this.txtType = new TextEdit();
            this.txtActionTimeContent = new TextEdit();
            this.cbHasKey = new ComboBoxEdit();
            this.layoutControlGroup1 = new LayoutControlGroup();
            this.lciActiveID = new LayoutControlItem();
            this.lciEndDate = new LayoutControlItem();
            this.lciIsOnly = new LayoutControlItem();
            this.lciType = new LayoutControlItem();
            this.lciActionTimeContent = new LayoutControlItem();
            this.lciStartDate = new LayoutControlItem();
            this.lciTitle = new LayoutControlItem();
            this.lciDescription = new LayoutControlItem();
            this.lciHasKey = new LayoutControlItem();
            this.lciContent = new LayoutControlItem();
            this.lciAwardContent = new LayoutControlItem();
            this.btnCancel = new SimpleButton();
            this.btnSave = new SimpleButton();
            this.txtContent = new TextEdit();
            this.txtAwardContent = new MemoEdit();
            this.groupControl1.BeginInit();
            this.groupControl1.SuspendLayout();
            this.layoutControl1.BeginInit();
            this.layoutControl1.SuspendLayout();
            this.txtActiveID.Properties.BeginInit();
            this.txtTitle.Properties.BeginInit();
            this.txtDescription.Properties.BeginInit();
            this.dteStartDate.Properties.VistaTimeProperties.BeginInit();
            this.dteStartDate.Properties.BeginInit();
            this.dteEndDate.Properties.VistaTimeProperties.BeginInit();
            this.dteEndDate.Properties.BeginInit();
            this.ckeIsOnly.Properties.BeginInit();
            this.txtType.Properties.BeginInit();
            this.txtActionTimeContent.Properties.BeginInit();
            this.cbHasKey.Properties.BeginInit();
            this.layoutControlGroup1.BeginInit();
            this.lciActiveID.BeginInit();
            this.lciEndDate.BeginInit();
            this.lciIsOnly.BeginInit();
            this.lciType.BeginInit();
            this.lciActionTimeContent.BeginInit();
            this.lciStartDate.BeginInit();
            this.lciTitle.BeginInit();
            this.lciDescription.BeginInit();
            this.lciHasKey.BeginInit();
            this.lciContent.BeginInit();
            this.lciAwardContent.BeginInit();
            this.txtContent.Properties.BeginInit();
            this.txtAwardContent.Properties.BeginInit();
            this.SuspendLayout();
            this.groupControl1.Controls.Add((Control)this.layoutControl1);
            this.groupControl1.Dock = DockStyle.Top;
            this.groupControl1.Location = new Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new Size(906, 395);
            this.groupControl1.TabIndex = 0;
            this.groupControl1.Text = "groupControl1";
            this.layoutControl1.Controls.Add((Control)this.txtActiveID);
            this.layoutControl1.Controls.Add((Control)this.txtTitle);
            this.layoutControl1.Controls.Add((Control)this.txtDescription);
            this.layoutControl1.Controls.Add((Control)this.dteStartDate);
            this.layoutControl1.Controls.Add((Control)this.dteEndDate);
            this.layoutControl1.Controls.Add((Control)this.ckeIsOnly);
            this.layoutControl1.Controls.Add((Control)this.txtType);
            this.layoutControl1.Controls.Add((Control)this.txtActionTimeContent);
            this.layoutControl1.Controls.Add((Control)this.cbHasKey);
            this.layoutControl1.Controls.Add((Control)this.txtContent);
            this.layoutControl1.Controls.Add((Control)this.txtAwardContent);
            this.layoutControl1.Dock = DockStyle.Fill;
            this.layoutControl1.Location = new Point(2, 22);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new Size(902, 371);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            this.txtActiveID.Location = new Point(104, 12);
            this.txtActiveID.Name = "txtActiveID";
            this.txtActiveID.Size = new Size(786, 20);
            this.txtActiveID.StyleController = (IStyleController)this.layoutControl1;
            this.txtActiveID.TabIndex = 1;
            this.txtTitle.Location = new Point(104, 36);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new Size(786, 20);
            this.txtTitle.StyleController = (IStyleController)this.layoutControl1;
            this.txtTitle.TabIndex = 2;
            this.txtDescription.Location = new Point(104, 60);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new Size(786, 20);
            this.txtDescription.StyleController = (IStyleController)this.layoutControl1;
            this.txtDescription.TabIndex = 3;
            this.dteStartDate.EditValue = (object)null;
            this.dteStartDate.Location = new Point(104, 315);
            this.dteStartDate.Name = "dteStartDate";
            this.dteStartDate.Properties.Buttons.AddRange(new EditorButton[1]
            {
        new EditorButton(ButtonPredefines.Combo)
            });
            this.dteStartDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
            {
        new EditorButton()
            });
            this.dteStartDate.Size = new Size(786, 20);
            this.dteStartDate.StyleController = (IStyleController)this.layoutControl1;
            this.dteStartDate.TabIndex = 7;
            this.dteEndDate.EditValue = (object)null;
            this.dteEndDate.Location = new Point(104, 339);
            this.dteEndDate.Name = "dteEndDate";
            this.dteEndDate.Properties.Buttons.AddRange(new EditorButton[1]
            {
        new EditorButton(ButtonPredefines.Combo)
            });
            this.dteEndDate.Properties.VistaTimeProperties.Buttons.AddRange(new EditorButton[1]
            {
        new EditorButton()
            });
            this.dteEndDate.Size = new Size(786, 20);
            this.dteEndDate.StyleController = (IStyleController)this.layoutControl1;
            this.dteEndDate.TabIndex = 8;
            this.ckeIsOnly.Location = new Point(104, 292);
            this.ckeIsOnly.Name = "ckeIsOnly";
            this.ckeIsOnly.Properties.Caption = "IsOnly";
            this.ckeIsOnly.Size = new Size(786, 19);
            this.ckeIsOnly.StyleController = (IStyleController)this.layoutControl1;
            this.ckeIsOnly.TabIndex = 9;
            this.txtType.Location = new Point(104, 268);
            this.txtType.Name = "txtType";
            this.txtType.Size = new Size(786, 20);
            this.txtType.StyleController = (IStyleController)this.layoutControl1;
            this.txtType.TabIndex = 10;
            this.txtActionTimeContent.Location = new Point(104, 244);
            this.txtActionTimeContent.Name = "txtActionTimeContent";
            this.txtActionTimeContent.Size = new Size(786, 20);
            this.txtActionTimeContent.StyleController = (IStyleController)this.layoutControl1;
            this.txtActionTimeContent.TabIndex = 11;
            this.cbHasKey.Location = new Point(104, 220);
            this.cbHasKey.Name = "cbHasKey";
            this.cbHasKey.Properties.Buttons.AddRange(new EditorButton[1]
            {
        new EditorButton(ButtonPredefines.Combo)
            });
            this.cbHasKey.Properties.NullText = "[EditValue is null]";
            this.cbHasKey.Properties.PopupSizeable = true;
            this.cbHasKey.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            this.cbHasKey.Size = new Size(786, 20);
            this.cbHasKey.StyleController = (IStyleController)this.layoutControl1;
            this.cbHasKey.TabIndex = 6;
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[11]
            {
        (BaseLayoutItem) this.lciActiveID,
        (BaseLayoutItem) this.lciEndDate,
        (BaseLayoutItem) this.lciIsOnly,
        (BaseLayoutItem) this.lciType,
        (BaseLayoutItem) this.lciActionTimeContent,
        (BaseLayoutItem) this.lciStartDate,
        (BaseLayoutItem) this.lciTitle,
        (BaseLayoutItem) this.lciDescription,
        (BaseLayoutItem) this.lciHasKey,
        (BaseLayoutItem) this.lciContent,
        (BaseLayoutItem) this.lciAwardContent
            });
            this.layoutControlGroup1.Location = new Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new Size(902, 371);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            this.lciActiveID.Control = (Control)this.txtActiveID;
            this.lciActiveID.CustomizationFormText = "lciActiveID";
            this.lciActiveID.Location = new Point(0, 0);
            this.lciActiveID.Name = "lciActiveID";
            this.lciActiveID.Size = new Size(882, 24);
            this.lciActiveID.Text = "ActiveID";
            this.lciActiveID.TextSize = new Size(89, 13);
            this.lciEndDate.Control = (Control)this.dteEndDate;
            this.lciEndDate.CustomizationFormText = "lciEndDate";
            this.lciEndDate.Location = new Point(0, 327);
            this.lciEndDate.Name = "lciEndDate";
            this.lciEndDate.Size = new Size(882, 24);
            this.lciEndDate.Text = "EndDate";
            this.lciEndDate.TextSize = new Size(89, 13);
            this.lciIsOnly.Control = (Control)this.ckeIsOnly;
            this.lciIsOnly.CustomizationFormText = "lciIsOnly";
            this.lciIsOnly.Location = new Point(0, 280);
            this.lciIsOnly.Name = "lciIsOnly";
            this.lciIsOnly.Size = new Size(882, 23);
            this.lciIsOnly.Text = "IsOnly";
            this.lciIsOnly.TextSize = new Size(89, 13);
            this.lciType.Control = (Control)this.txtType;
            this.lciType.CustomizationFormText = "lciType";
            this.lciType.Location = new Point(0, 256);
            this.lciType.Name = "lciType";
            this.lciType.Size = new Size(882, 24);
            this.lciType.Text = "Type";
            this.lciType.TextSize = new Size(89, 13);
            this.lciActionTimeContent.Control = (Control)this.txtActionTimeContent;
            this.lciActionTimeContent.CustomizationFormText = "lciActionTimeContent";
            this.lciActionTimeContent.Location = new Point(0, 232);
            this.lciActionTimeContent.Name = "lciActionTimeContent";
            this.lciActionTimeContent.Size = new Size(882, 24);
            this.lciActionTimeContent.Text = "Data de Início";
            this.lciActionTimeContent.TextSize = new Size(89, 13);
            this.lciStartDate.Control = (Control)this.dteStartDate;
            this.lciStartDate.CustomizationFormText = "lciStartDate";
            this.lciStartDate.Location = new Point(0, 303);
            this.lciStartDate.Name = "lciStartDate";
            this.lciStartDate.Size = new Size(882, 24);
            this.lciStartDate.Text = "StartDate";
            this.lciStartDate.TextSize = new Size(89, 13);
            this.lciTitle.Control = (Control)this.txtTitle;
            this.lciTitle.CustomizationFormText = "lciTitle";
            this.lciTitle.Location = new Point(0, 24);
            this.lciTitle.Name = "lciTitle";
            this.lciTitle.Size = new Size(882, 24);
            this.lciTitle.Text = "Título";
            this.lciTitle.TextSize = new Size(89, 13);
            this.lciDescription.Control = (Control)this.txtDescription;
            this.lciDescription.CustomizationFormText = "lciDescription";
            this.lciDescription.Location = new Point(0, 48);
            this.lciDescription.Name = "lciDescription";
            this.lciDescription.Size = new Size(882, 24);
            this.lciDescription.Text = "Descrição do Evento";
            this.lciDescription.TextSize = new Size(89, 13);
            this.lciHasKey.Control = (Control)this.cbHasKey;
            this.lciHasKey.CustomizationFormText = "lciHasKey";
            this.lciHasKey.Location = new Point(0, 208);
            this.lciHasKey.Name = "lciHasKey";
            this.lciHasKey.Size = new Size(882, 24);
            this.lciHasKey.Text = "Tipo de Evento";
            this.lciHasKey.TextSize = new Size(89, 13);
            this.lciContent.Control = (Control)this.txtContent;
            this.lciContent.CustomizationFormText = "lciContent";
            this.lciContent.Location = new Point(0, 72);
            this.lciContent.Name = "lciContent";
            this.lciContent.Size = new Size(882, 24);
            this.lciContent.Text = "Como Receber a Recompensa";
            this.lciContent.TextSize = new Size(89, 13);
            this.lciAwardContent.Control = (Control)this.txtAwardContent;
            this.lciAwardContent.CustomizationFormText = "lciAwardContent";
            this.lciAwardContent.Location = new Point(0, 96);
            this.lciAwardContent.Name = "lciAwardContent";
            this.lciAwardContent.Size = new Size(882, 112);
            this.lciAwardContent.Text = "Recompensa";
            this.lciAwardContent.TextSize = new Size(89, 13);
            this.btnCancel.Location = new Point(819, 401);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(75, 23);
            this.btnCancel.TabIndex = 98;
            this.btnCancel.Text = "Sair";
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            this.btnSave.Location = new Point(706, 401);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(75, 23);
            this.btnSave.TabIndex = 99;
            this.btnSave.Text = "Salvar";
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            this.txtContent.Location = new Point(104, 84);
            this.txtContent.Name = "txtContent";
            this.txtContent.Size = new Size(786, 20);
            this.txtContent.StyleController = (IStyleController)this.layoutControl1;
            this.txtContent.TabIndex = 4;
            this.txtAwardContent.Location = new Point(104, 108);
            this.txtAwardContent.Name = "txtAwardContent";
            this.txtAwardContent.Size = new Size(786, 108);
            this.txtAwardContent.StyleController = (IStyleController)this.layoutControl1;
            this.txtAwardContent.TabIndex = 5;
            this.AutoScaleDimensions = new SizeF(6f, 13f);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(906, 436);
            this.Controls.Add((Control)this.btnSave);
            this.Controls.Add((Control)this.btnCancel);
            this.Controls.Add((Control)this.groupControl1);
            this.Name = nameof(FrmActive);
            this.Text = "Active";
            this.Load += new EventHandler(this.FrmActive_Load);
            this.groupControl1.EndInit();
            this.groupControl1.ResumeLayout(false);
            this.layoutControl1.EndInit();
            this.layoutControl1.ResumeLayout(false);
            this.txtActiveID.Properties.EndInit();
            this.txtTitle.Properties.EndInit();
            this.txtDescription.Properties.EndInit();
            this.dteStartDate.Properties.VistaTimeProperties.EndInit();
            this.dteStartDate.Properties.EndInit();
            this.dteEndDate.Properties.VistaTimeProperties.EndInit();
            this.dteEndDate.Properties.EndInit();
            this.ckeIsOnly.Properties.EndInit();
            this.txtType.Properties.EndInit();
            this.txtActionTimeContent.Properties.EndInit();
            this.cbHasKey.Properties.EndInit();
            this.layoutControlGroup1.EndInit();
            this.lciActiveID.EndInit();
            this.lciEndDate.EndInit();
            this.lciIsOnly.EndInit();
            this.lciType.EndInit();
            this.lciActionTimeContent.EndInit();
            this.lciStartDate.EndInit();
            this.lciTitle.EndInit();
            this.lciDescription.EndInit();
            this.lciHasKey.EndInit();
            this.lciContent.EndInit();
            this.lciAwardContent.EndInit();
            this.txtContent.Properties.EndInit();
            this.txtAwardContent.Properties.EndInit();
            this.ResumeLayout(false);
        }
    }
}
