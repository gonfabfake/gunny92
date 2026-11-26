// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.Gi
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
using System.Configuration;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace ddtank_helper.Item
{
  public class Gi : Form
  {
    private IContainer components = (IContainer) null;
    private GridView gridView1;
    private GridColumn TemplateID;
    private GridColumn Name;
    private GridColumn Description;
    private GridColumn Pic;
    private GridColumn Attack;
    private GridColumn Defence;
    private GridColumn Agility;
    private GridColumn Luck;
    private GridControl gctList;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private Bar bar3;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;

    public Gi()
    {
      this.InitializeComponent();
      this.gctList.DataSource = (object) Shop_Goods_Data.GetList();
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.TemplateID) == null)
        return;
      int num = (int) new FrmShop_Goods(this.gridView1.GetFocusedRowCellValue(this.TemplateID).ToInt()).ShowDialog();
      this.LoadDataToGrid();
    }

    private void LoadDataToGrid() => this.gctList.DataSource = (object) Shop_Goods_Data.GetList();

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.TemplateID) == null)
        return;
      Shop_Goods_Info shopGoodsInfo = new Shop_Goods_Info(this.gridView1.GetFocusedRowCellValue(this.TemplateID).ToInt());
      if (XtraMessageBox.Show("Você realmente deseja excluir?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        return;
      shopGoodsInfo.Delete();
      this.LoadDataToGrid();
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      string address = ConfigurationManager.AppSettings["request"] + "TemplateAlllist.ashx";
      try
      {
        string text = new WebClient().DownloadString(address);
        if (text == "Build:TemplateAlllist.xml,Success!")
        {
          int num1 = (int) MessageBox.Show("Atualização de request concluída");
        }
        else
        {
          int num2 = (int) MessageBox.Show(text);
        }
      }
      catch
      {
        int num = (int) MessageBox.Show("Falha ao atualizar, verifique a configuração");
      }
    }

    private void Gi_Load_1(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Edit";
      this.barButtonItem2.Caption = "Delete";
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
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.Description = new GridColumn();
      this.Pic = new GridColumn();
      this.Attack = new GridColumn();
      this.Defence = new GridColumn();
      this.Agility = new GridColumn();
      this.Luck = new GridColumn();
      this.gctList = new GridControl();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barButtonItem3 = new BarButtonItem();
      this.bar3 = new Bar();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.gridView1.BeginInit();
      this.gctList.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridView1.Columns.AddRange(new GridColumn[8]
      {
        this.TemplateID,
        this.Name,
        this.Description,
        this.Pic,
        this.Attack,
        this.Defence,
        this.Agility,
        this.Luck
      });
      this.gridView1.GridControl = this.gctList;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.TemplateID.Caption = "TemplateID";
      this.TemplateID.FieldName = "TemplateID";
      this.TemplateID.Name = "TemplateID";
      this.TemplateID.Visible = true;
      this.TemplateID.VisibleIndex = 0;
      this.TemplateID.Width = 92;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 196;
      this.Description.Caption = "Description";
      this.Description.FieldName = "Description";
      this.Description.Name = "Description";
      this.Description.Visible = true;
      this.Description.VisibleIndex = 3;
      this.Description.Width = 376;
      this.Pic.Caption = "Pic";
      this.Pic.FieldName = "Pic";
      this.Pic.Name = "Pic";
      this.Pic.Visible = true;
      this.Pic.VisibleIndex = 2;
      this.Pic.Width = 111;
      this.Attack.Caption = "Attack";
      this.Attack.FieldName = "Attack";
      this.Attack.Name = "Attack";
      this.Attack.Visible = true;
      this.Attack.VisibleIndex = 4;
      this.Attack.Width = 87;
      this.Defence.Caption = "Defence";
      this.Defence.FieldName = "Defence";
      this.Defence.Name = "Defence";
      this.Defence.Visible = true;
      this.Defence.VisibleIndex = 5;
      this.Defence.Width = 125;
      this.Agility.Caption = "Agility";
      this.Agility.FieldName = "Agility";
      this.Agility.Name = "Agility";
      this.Agility.Visible = true;
      this.Agility.VisibleIndex = 6;
      this.Agility.Width = 92;
      this.Luck.Caption = "Luck";
      this.Luck.FieldName = "Luck";
      this.Luck.Name = "Luck";
      this.Luck.Visible = true;
      this.Luck.VisibleIndex = 7;
      this.Luck.Width = 101;
      this.gctList.Dock = DockStyle.Fill;
      this.gctList.Location = new Point(0, 31);
      this.gctList.MainView = (BaseView) this.gridView1;
      this.gctList.Name = "gctList";
      this.gctList.Size = new Size(960, 309);
      this.gctList.TabIndex = 0;
      this.gctList.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.barManager1.Bars.AddRange(new Bar[2]
      {
        this.bar1,
        this.bar3
      });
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
      this.barManager1.StatusBar = this.bar3;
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
      this.barButtonItem1.Caption = "Editar";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Excluir";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barButtonItem3.Caption = "Build request";
      this.barButtonItem3.Glyph = (Image) Resources.world_link;
      this.barButtonItem3.GlyphDisabled = (Image) Resources.world_link;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.bar3.BarName = "Status bar";
      this.bar3.CanDockStyle = BarCanDockStyle.Bottom;
      this.bar3.DockCol = 0;
      this.bar3.DockRow = 0;
      this.bar3.DockStyle = BarDockStyle.Bottom;
      this.bar3.OptionsBar.AllowQuickCustomization = false;
      this.bar3.OptionsBar.DrawDragBorder = false;
      this.bar3.OptionsBar.UseWholeRow = true;
      this.bar3.Text = "Status bar";
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(960, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 340);
      this.barDockControlBottom.Size = new Size(960, 23);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 309);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(960, 31);
      this.barDockControlRight.Size = new Size(0, 309);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(960, 363);
      this.Controls.Add((Control) this.gctList);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Text = "editItem";
      this.Load += new EventHandler(this.Gi_Load_1);
      this.gridView1.EndInit();
      this.gctList.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
