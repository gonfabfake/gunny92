// Decompiled with JetBrains decompiler
// Type: ddtank_helper.User.UserPet
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Properties;
using ddtank_helper.WebService;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper.User
{
  public class UserPet : XtraForm
  {
    private int _mID;
    private IContainer components = (IContainer) null;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn ID;
    private GridColumn TemplateID;
    private GridColumn Name;
    private GridColumn Level;
    private GridColumn Place;
    private GridColumn UserID;
    private GridColumn IsExit;

    public UserPet() => this.InitializeComponent();

    public UserPet(int ID)
    {
      this.InitializeComponent();
      this._mID = ID;
    }

    private void UserPet_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Sys_Users_Pet_Data.GetListByUserID(this._mID);
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Delete";
      this.barButtonItem2.Caption = "Corrigir Pet Perdido";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      string text = "O jogador ainda está online. Para realizar esta ação é necessário desconectá-lo do servidor. Deseja desconectar?";
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      Sys_Users_Pet_Info sysUsersPetInfo = new Sys_Users_Pet_Info(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt());
      sysUsersPetInfo.IsExit = false;
      sysUsersPetInfo.Place = -1;
      if (new Sys_Users_Detail_Info(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt(), "").State == 1)
      {
        if (XtraMessageBox.Show(text, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
          new CenterServiceClient().KitoffUser(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt(), "Você foi desconectado pelo administrador porque um item do seu inventário foi alterado. Faça login novamente");
          Thread.Sleep(5000);
          if (sysUsersPetInfo.Update())
          {
            int num1 = (int) MessageBox.Show("OK");
          }
          else
          {
            int num2 = (int) MessageBox.Show(sysUsersPetInfo.Message);
          }
        }
      }
      else if (sysUsersPetInfo.Update())
      {
        int num3 = (int) MessageBox.Show("OK");
      }
      else
      {
        int num4 = (int) MessageBox.Show(sysUsersPetInfo.Message);
      }
      this.gridControl1.DataSource = (object) Sys_Users_Pet_Data.GetListByUserID(this._mID);
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      string text = "Não há mais espaço; exclua outro pet antes para liberar espaço.";
      DataTable listPlaceByUserId = Sys_Users_Pet_Data.GetListPlaceByUserID(this.gridView1.GetFocusedRowCellValue(this.UserID).ToInt());
      if (listPlaceByUserId == null)
        return;
      if (listPlaceByUserId.Rows.Count > 0)
      {
        if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
          return;
        int num = (int) new FixPET(listPlaceByUserId, this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
        this.gridControl1.DataSource = (object) Sys_Users_Pet_Data.GetListByUserID(this._mID);
      }
      else
      {
        int num1 = (int) XtraMessageBox.Show(text);
      }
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
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.gridView1 = new GridView();
      this.ID = new GridColumn();
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.Level = new GridColumn();
      this.Place = new GridColumn();
      this.UserID = new GridColumn();
      this.IsExit = new GridColumn();
      this.gridControl1 = new GridControl();
      this.barManager1.BeginInit();
      this.gridView1.BeginInit();
      this.gridControl1.BeginInit();
      this.SuspendLayout();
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
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[2]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Excluir";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Fix mất PET";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(850, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 301);
      this.barDockControlBottom.Size = new Size(850, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 270);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(850, 31);
      this.barDockControlRight.Size = new Size(0, 270);
      this.gridView1.Columns.AddRange(new GridColumn[7]
      {
        this.ID,
        this.TemplateID,
        this.Name,
        this.Level,
        this.Place,
        this.UserID,
        this.IsExit
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.ID.Caption = "ID";
      this.ID.FieldName = "ID";
      this.ID.Name = "ID";
      this.ID.Visible = true;
      this.ID.VisibleIndex = 0;
      this.ID.Width = 143;
      this.TemplateID.Caption = "TemplateID";
      this.TemplateID.FieldName = "TemplateID";
      this.TemplateID.Name = "TemplateID";
      this.TemplateID.Visible = true;
      this.TemplateID.VisibleIndex = 2;
      this.TemplateID.Width = 189;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 3;
      this.Name.Width = 376;
      this.Level.Caption = "Level";
      this.Level.FieldName = "Level";
      this.Level.Name = "Level";
      this.Level.Visible = true;
      this.Level.VisibleIndex = 4;
      this.Level.Width = 162;
      this.Place.Caption = "Place";
      this.Place.FieldName = "Place";
      this.Place.Name = "Place";
      this.Place.Visible = true;
      this.Place.VisibleIndex = 5;
      this.Place.Width = 137;
      this.UserID.Caption = "UserID";
      this.UserID.FieldName = "UserID";
      this.UserID.Name = "UserID";
      this.UserID.Visible = true;
      this.UserID.VisibleIndex = 1;
      this.UserID.Width = 149;
      this.IsExit.Caption = "IsExit";
      this.IsExit.FieldName = "IsExit";
      this.IsExit.Name = "IsExit";
      this.IsExit.Visible = true;
      this.IsExit.VisibleIndex = 6;
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(850, 270);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(850, 301);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.ShowIcon = false;
      this.Text = nameof (UserPet);
      this.Load += new EventHandler(this.UserPet_Load);
      this.barManager1.EndInit();
      this.gridView1.EndInit();
      this.gridControl1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
