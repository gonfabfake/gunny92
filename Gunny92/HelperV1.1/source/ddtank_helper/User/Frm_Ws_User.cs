// Decompiled with JetBrains decompiler
// Type: ddtank_helper.User.Frm_Ws_User
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Properties;
using DevExpress.XtraBars;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.User
{
  public class Frm_Ws_User : Form
  {
    private string m_uid;
    private IContainer components = (IContainer) null;
    private GridView gridView1;
    private GridControl gridControl1;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    protected GridColumn UserName;
    private GridColumn UserId;
    private GridColumn Password;
    private GridColumn Email;
    private GridColumn Phone;
    private GridColumn Cash;
    private GridColumn Sum_card;
    private GridColumn Lastlogin;

    public Frm_Ws_User() => this.InitializeComponent();

    public Frm_Ws_User(string ID)
    {
      this.m_uid = ID;
      this.InitializeComponent();
    }

    private void Frm_Ws_User_Load(object sender, EventArgs e) => this.gridControl1.DataSource = (object) Ws_user_Data.GetListByUserName(this.m_uid);

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      int num = (int) new FrmWs_user(this.gridView1.GetFocusedRowCellValue(this.UserName).ToString()).ShowDialog();
      this.gridControl1.DataSource = (object) Ws_user_Data.GetListByUserName(this.m_uid);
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
      this.gridView1 = new GridView();
      this.UserName = new GridColumn();
      this.UserId = new GridColumn();
      this.Password = CHANGE_ME;
      this.Email = new GridColumn();
      this.Phone = new GridColumn();
      this.Cash = new GridColumn();
      this.Sum_card = new GridColumn();
      this.Lastlogin = new GridColumn();
      this.gridControl1 = new GridControl();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem2 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.barButtonItem1 = new BarButtonItem();
      this.gridView1.BeginInit();
      this.gridControl1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridView1.Columns.AddRange(new GridColumn[8]
      {
        this.UserName,
        this.UserId,
        this.Password,
        this.Email,
        this.Phone,
        this.Cash,
        this.Sum_card,
        this.Lastlogin
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.UserName.Caption = "UserName";
      this.UserName.FieldName = "UserName";
      this.UserName.Name = "UserName";
      this.UserName.Visible = true;
      this.UserName.VisibleIndex = 1;
      this.UserName.Width = 170;
      this.UserId.Caption = "UserId";
      this.UserId.FieldName = "UserId";
      this.UserId.Name = "UserId";
      this.UserId.Visible = true;
      this.UserId.VisibleIndex = 0;
      this.UserId.Width = 60;
      this.Password.Caption = "Password";
      this.Password.FieldName = "Password";
      this.Password.Name = "Password";
      this.Password.Visible = true;
      this.Password.VisibleIndex = 2;
      this.Password.Width = 217;
      this.Email.Caption = "Email";
      this.Email.FieldName = "Email";
      this.Email.Name = "Email";
      this.Email.Visible = true;
      this.Email.VisibleIndex = 3;
      this.Email.Width = 206;
      this.Phone.Caption = "Phone";
      this.Phone.FieldName = "Phone";
      this.Phone.Name = "Phone";
      this.Phone.Visible = true;
      this.Phone.VisibleIndex = 4;
      this.Phone.Width = 128;
      this.Cash.Caption = "Cash";
      this.Cash.FieldName = "Cash";
      this.Cash.Name = "Cash";
      this.Cash.Visible = true;
      this.Cash.VisibleIndex = 5;
      this.Cash.Width = 85;
      this.Sum_card.Caption = "Sum_card";
      this.Sum_card.FieldName = "Sum_card";
      this.Sum_card.Name = "Sum_card";
      this.Sum_card.Visible = true;
      this.Sum_card.VisibleIndex = 6;
      this.Sum_card.Width = 125;
      this.Lastlogin.Caption = "Lastlogin";
      this.Lastlogin.FieldName = "Lastlogin";
      this.Lastlogin.Name = "Lastlogin";
      this.Lastlogin.Visible = true;
      this.Lastlogin.VisibleIndex = 7;
      this.Lastlogin.Width = 189;
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(1072, 252);
      this.gridControl1.TabIndex = 4;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[2]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2
      });
      this.barManager1.MaxItemId = 2;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[1]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem2.Caption = "Editar";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(1072, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 283);
      this.barDockControlBottom.Size = new Size(1072, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 252);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(1072, 31);
      this.barDockControlRight.Size = new Size(0, 252);
      this.barButtonItem1.Caption = "Excluir";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1072, 283);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.Name = nameof (Frm_Ws_User);
      this.Text = nameof (Frm_Ws_User);
      this.Load += new EventHandler(this.Frm_Ws_User_Load);
      this.gridView1.EndInit();
      this.gridControl1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
