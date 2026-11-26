// Decompiled with JetBrains decompiler
// Type: ddtank_helper.User.FormUser
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Properties;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using GunnyAdmin.Goods;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.User
{
  public class FormUser : XtraForm
  {
    private bool Is30;
    private bool chinhxac;
    private string _tankdb;
    private string _memberdb;
    private string _pw;
    private string _email;
    private DataTable dt;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private SimpleButton simpleButton1;
    private TextEdit txtContent;
    private LabelControl labelControl1;
    private GroupControl groupControl2;
    private GridControl gctList;
    private GridView gridView1;
    private CheckBox checkBox1;
    private BarManager barManager1;
    private Bar bar1;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private GridColumn UserID;
    private GridColumn UserName;
    private GridColumn IsExist;
    private GridColumn UserEmail;
    private GridColumn NickName;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;
    private BarButtonItem barButtonItem4;
    private BarButtonItem barButtonItem5;

    public FormUser() => this.InitializeComponent();

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.chinhxac = this.checkBox1.Checked;
      if (this.Is30)
      {
        this.gctList.DataSource = (object) Sys_Users_Detail_Data.GetListByContens(this.txtContent.Text, this.chinhxac);
      }
      else
      {
        ham ham = new ham();
        this.dt = !(this._memberdb == "me") ? ham.SelectUserInfo(this.txtContent.Text, this._tankdb, this._memberdb, this.chinhxac) : ham.SelectUserInfo(this.txtContent.Text, this._tankdb, this.chinhxac);
        this.gctList.DataSource = (object) this.dt;
      }
    }

    private void UserInfo_Load(object sender, EventArgs e)
    {
      if (ConfigurationSettings.AppSettings["member"] == null)
      {
        this.Is30 = true;
      }
      else
      {
        this._memberdb = ConfigurationSettings.AppSettings["member"].Explode("Initial Catalog=", ";");
        this._tankdb = ConfigurationSettings.AppSettings["conString"].Explode("Initial Catalog=", ";");
      }
      if (!(Form1.Lang == "eng"))
        return;
      this.checkBox1.Text = "Find accuracy";
      this.simpleButton1.Text = "Find";
      this.labelControl1.Text = "Enter UserName or NickName";
      this.groupControl2.Text = "List result";
      this.barButtonItem1.Caption = "Edit";
      this.barButtonItem2.Caption = "Bag";
      this.barButtonItem3.Caption = "Send mail";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.Is30)
      {
        ham ham = new ham();
        if (this.gridView1.GetFocusedRowCellValue(this.UserID) == null)
          return;
        this._email = ham.SelectEmail(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt());
        int num = (int) new FrmSys_Users_Detail(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt(), this._email).ShowDialog();
        this.gctList.DataSource = (object) Sys_Users_Detail_Data.GetListByContens(this.txtContent.Text, this.chinhxac);
      }
      else
      {
        if (this.gridView1.GetFocusedRowCellValue(this.UserID) == null)
          return;
        for (int index = 0; index < this.dt.Rows.Count; ++index)
        {
          if ((this.dt.Rows[index][0].ToString() == this.gridView1.GetFocusedRowCellValue(this.UserName).ToString() ? 0 : (!(this.dt.Rows[index][1].ToString() == this.gridView1.GetFocusedRowCellValue(this.NickName).ToString()) ? 1 : 0)) == 0)
          {
            this._pw = this.dt.Rows[index][4].ToString();
            this._email = this.dt.Rows[index][5].ToString();
          }
        }
        int num = (int) new FrmSys_Users_Detail(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt(), this.Is30, this._pw, this._email).ShowDialog();
        this.dt = new ham().SelectUserInfo(this.txtContent.Text, this._tankdb, this._memberdb, this.chinhxac);
        this.gctList.DataSource = (object) this.dt;
      }
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt();
      int num = (int) new User_Goods(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt()).ShowDialog();
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.UserID) == null)
        return;
      int num = (int) new FrmSendGoods(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt()).ShowDialog();
    }

    private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.UserID) == null)
        return;
      int num = (int) new UserPet(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt()).ShowDialog();
    }

    private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.UserID) == null)
        return;
      int num = (int) new Frm_Ws_User(this.gridView1.GetFocusedRowCellValue(this.UserName).ToString()).ShowDialog();
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.groupControl1 = new GroupControl();
      this.checkBox1 = new CheckBox();
      this.simpleButton1 = new SimpleButton();
      this.txtContent = new TextEdit();
      this.labelControl1 = new LabelControl();
      this.groupControl2 = new GroupControl();
      this.gctList = new GridControl();
      this.gridView1 = new GridView();
      this.UserID = new GridColumn();
      this.UserName = new GridColumn();
      this.IsExist = new GridColumn();
      this.UserEmail = new GridColumn();
      this.NickName = new GridColumn();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barButtonItem3 = new BarButtonItem();
      this.barButtonItem4 = new BarButtonItem();
      this.barButtonItem5 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.txtContent.Properties.BeginInit();
      this.groupControl2.BeginInit();
      this.groupControl2.SuspendLayout();
      this.gctList.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.checkBox1);
      this.groupControl1.Controls.Add((Control) this.simpleButton1);
      this.groupControl1.Controls.Add((Control) this.txtContent);
      this.groupControl1.Controls.Add((Control) this.labelControl1);
      this.groupControl1.Location = new Point(12, 34);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(645, 100);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.checkBox1.AutoSize = true;
      this.checkBox1.Location = new Point(284, 58);
      this.checkBox1.Name = "checkBox1";
      this.checkBox1.Size = new Size(90, 17);
      this.checkBox1.TabIndex = 3;
      this.checkBox1.Text = "Busca Exata";
      this.checkBox1.UseVisualStyleBackColor = true;
      this.simpleButton1.Location = new Point(380, 54);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(104, 23);
      this.simpleButton1.TabIndex = 2;
      this.simpleButton1.Text = "Buscar";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.txtContent.Location = new Point(19, 56);
      this.txtContent.Name = "txtContent";
      this.txtContent.Size = new Size(258, 20);
      this.txtContent.TabIndex = 1;
      this.labelControl1.Location = new Point(19, 37);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(170, 13);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Informe o Nome de Usuário ou Apelido";
      this.groupControl2.Controls.Add((Control) this.gctList);
      this.groupControl2.Location = new Point(12, 140);
      this.groupControl2.Name = "groupControl2";
      this.groupControl2.Size = new Size(645, 347);
      this.groupControl2.TabIndex = 1;
      this.groupControl2.Text = "Lista de Resultados";
      this.gctList.Dock = DockStyle.Fill;
      this.gctList.Location = new Point(2, 22);
      this.gctList.MainView = (BaseView) this.gridView1;
      this.gctList.Name = "gctList";
      this.gctList.Size = new Size(641, 323);
      this.gctList.TabIndex = 0;
      this.gctList.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[5]
      {
        this.UserID,
        this.UserName,
        this.IsExist,
        this.UserEmail,
        this.NickName
      });
      this.gridView1.GridControl = this.gctList;
      this.gridView1.Name = "gridView1";
      this.UserID.Caption = "UserID";
      this.UserID.FieldName = "UserID";
      this.UserID.Name = "UserID";
      this.UserID.Visible = true;
      this.UserID.VisibleIndex = 0;
      this.UserID.Width = 122;
      this.UserName.Caption = "UserName";
      this.UserName.FieldName = "UserName";
      this.UserName.Name = "UserName";
      this.UserName.Visible = true;
      this.UserName.VisibleIndex = 1;
      this.UserName.Width = 227;
      this.IsExist.Caption = "IsExist";
      this.IsExist.FieldName = "IsExist";
      this.IsExist.Name = "IsExist";
      this.IsExist.Visible = true;
      this.IsExist.VisibleIndex = 4;
      this.IsExist.Width = 89;
      this.UserEmail.Caption = "UserEmail";
      this.UserEmail.FieldName = "UserEmail";
      this.UserEmail.Name = "UserEmail";
      this.UserEmail.Visible = true;
      this.UserEmail.VisibleIndex = 3;
      this.UserEmail.Width = 406;
      this.NickName.Caption = "NickName";
      this.NickName.FieldName = "NickName";
      this.NickName.Name = "NickName";
      this.NickName.Visible = true;
      this.NickName.VisibleIndex = 2;
      this.NickName.Width = 312;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[5]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2,
        (BarItem) this.barButtonItem3,
        (BarItem) this.barButtonItem4,
        (BarItem) this.barButtonItem5
      });
      this.barManager1.MaxItemId = 5;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[5]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem4, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem5, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Editar";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Pertences";
      this.barButtonItem2.Glyph = (Image) Resources._58_Newspaper_16;
      this.barButtonItem2.GlyphDisabled = (Image) Resources._58_Newspaper_16;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barButtonItem3.Caption = "Enviar Carta";
      this.barButtonItem3.Glyph = (Image) Resources._1403048983_mail;
      this.barButtonItem3.GlyphDisabled = (Image) Resources._1403048983_mail;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.barButtonItem4.Caption = "Pet";
      this.barButtonItem4.Glyph = (Image) Resources.Footmark_16;
      this.barButtonItem4.GlyphDisabled = (Image) Resources.Footmark_16;
      this.barButtonItem4.Id = 3;
      this.barButtonItem4.Name = "barButtonItem4";
      this.barButtonItem4.ItemClick += new ItemClickEventHandler(this.barButtonItem4_ItemClick);
      this.barButtonItem5.Caption = "Coin";
      this.barButtonItem5.Glyph = (Image) Resources.coin_stack_gold;
      this.barButtonItem5.GlyphDisabled = (Image) Resources.coin_stack_gold;
      this.barButtonItem5.Id = 4;
      this.barButtonItem5.Name = "barButtonItem5";
      this.barButtonItem5.ItemClick += new ItemClickEventHandler(this.barButtonItem5_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(674, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 499);
      this.barDockControlBottom.Size = new Size(674, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 468);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(674, 31);
      this.barDockControlRight.Size = new Size(0, 468);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(674, 499);
      this.Controls.Add((Control) this.groupControl2);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (FormUser);
      this.Text = "UserInfo";
      this.Load += new EventHandler(this.UserInfo_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.txtContent.Properties.EndInit();
      this.groupControl2.EndInit();
      this.groupControl2.ResumeLayout(false);
      this.gctList.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
