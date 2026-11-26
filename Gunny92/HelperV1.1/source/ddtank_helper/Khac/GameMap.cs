// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.GameMap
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
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.Khac
{
  public class GameMap : XtraForm
  {
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private BarManager barManager1;
    private Bar bar1;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private GridColumn ID;
    private GridColumn Name;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;

    public GameMap()
    {
      this.InitializeComponent();
      this.gridControl1.DataSource = (object) Game_Map_Data.GetList();
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new FrmGame_Map(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Game_Map_Data.GetList();
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new imgmap(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
    }

    private void GameMap_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Edit";
      this.barButtonItem2.Caption = "Set coordinates";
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
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.ID = new GridColumn();
      this.Name = new GridColumn();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(757, 342);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[2]
      {
        this.ID,
        this.Name
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.ID.Caption = "ID";
      this.ID.FieldName = "ID";
      this.ID.Name = "ID";
      this.ID.Visible = true;
      this.ID.VisibleIndex = 0;
      this.ID.Width = 176;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 818;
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
      this.barButtonItem1.Caption = "Editar";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Definir Coordenada";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(757, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 373);
      this.barDockControlBottom.Size = new Size(757, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 342);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(757, 31);
      this.barDockControlRight.Size = new Size(0, 342);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(757, 373);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Text = nameof (GameMap);
      this.Load += new EventHandler(this.GameMap_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
