// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.DropItemPve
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

namespace ddtank_helper.Item
{
  public class DropItemPve : XtraForm
  {
    public int mID;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private GridColumn DropID;
    private GridColumn CondictionType;
    private GridColumn Para1;
    private GridColumn Para2;

    public DropItemPve() => this.InitializeComponent();

    public DropItemPve(int ID)
    {
      this.InitializeComponent();
      this.mID = ID;
    }

    private void DropItemPve_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Drop_Condiction_Data.GetListByPara1(this.mID.ToString());
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Add item";
      this.barButtonItem2.Caption = "Edit";
      this.barButtonItem3.Caption = "Delete";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.DropID) != null)
      {
        int num = (int) new additemPVE(this.gridView1.GetFocusedRowCellValue(this.DropID).ToInt()).ShowDialog();
        this.gridControl1.DataSource = (object) Drop_Condiction_Data.GetListByPara1(this.mID.ToString());
      }
      else
      {
        int num = (int) new FrmDrop_Condiction(this.mID.ToString()).ShowDialog();
        this.gridControl1.DataSource = (object) Drop_Condiction_Data.GetListByPara1(this.mID.ToString());
      }
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.DropID) == null)
        return;
      int num = (int) new FrmDrop_Condiction(this.gridView1.GetFocusedRowCellValue(this.DropID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Drop_Condiction_Data.GetListByPara1(this.mID.ToString());
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.DropID) == null || XtraMessageBox.Show("Você realmente deseja excluir?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        return;
      Drop_Condiction_Info dropCondictionInfo = new Drop_Condiction_Info(this.gridView1.GetFocusedRowCellValue(this.DropID).ToInt());
      if (dropCondictionInfo.Delete())
      {
        new Drop_Item_Info(this.gridView1.GetFocusedRowCellValue(this.DropID).ToInt()).DeleteAll();
      }
      else
      {
        int num = (int) MessageBox.Show(dropCondictionInfo.Message);
      }
      this.gridControl1.DataSource = (object) Drop_Condiction_Data.GetListByPara1(this.mID.ToString());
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
      this.DropID = new GridColumn();
      this.CondictionType = new GridColumn();
      this.Para1 = new GridColumn();
      this.Para2 = new GridColumn();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barButtonItem3 = new BarButtonItem();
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
      this.gridControl1.Size = new Size(740, 186);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[4]
      {
        this.DropID,
        this.CondictionType,
        this.Para1,
        this.Para2
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.DropID.Caption = "DropID";
      this.DropID.FieldName = "DropID";
      this.DropID.Name = "DropID";
      this.DropID.Visible = true;
      this.DropID.VisibleIndex = 0;
      this.DropID.Width = 138;
      this.CondictionType.Caption = "CondictionType";
      this.CondictionType.FieldName = "CondictionType";
      this.CondictionType.Name = "CondictionType";
      this.CondictionType.Visible = true;
      this.CondictionType.VisibleIndex = 1;
      this.CondictionType.Width = 130;
      this.Para1.Caption = "Para1";
      this.Para1.FieldName = "Para1";
      this.Para1.Name = "Para1";
      this.Para1.Visible = true;
      this.Para1.VisibleIndex = 2;
      this.Para1.Width = 656;
      this.Para2.Caption = "Para2";
      this.Para2.FieldName = "Para2";
      this.Para2.Name = "Para2";
      this.Para2.Visible = true;
      this.Para2.VisibleIndex = 3;
      this.Para2.Width = 240;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[3]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2,
        (BarItem) this.barButtonItem3
      });
      this.barManager1.MaxItemId = 3;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[3]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Adicionar Item";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem1_GlyphDisabled;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem1_GlyphDisabled;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Editar";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barButtonItem3.Caption = "Excluir";
      this.barButtonItem3.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem3.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(740, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 217);
      this.barDockControlBottom.Size = new Size(740, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 186);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(740, 31);
      this.barDockControlRight.Size = new Size(0, 186);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(740, 217);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.Name = nameof (DropItemPve);
      this.Text = nameof (DropItemPve);
      this.Load += new EventHandler(this.DropItemPve_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
