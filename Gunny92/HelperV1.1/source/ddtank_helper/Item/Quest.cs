// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.Quest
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
  public class Quest : XtraForm
  {
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn ID;
    private GridColumn QuestID;
    private GridColumn Title;
    private GridColumn Detail;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private BarButtonItem barButtonItem4;
    private BarButtonItem barButtonItem5;
    private BarButtonItem barButtonItem6;

    public Quest() => this.InitializeComponent();

    private void Quest_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Add";
      this.barButtonItem1.Caption = "Edit";
      this.barButtonItem3.Caption = "Delete";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      int num = (int) new FrmQuest(new ham().SelectSQL("ID", nameof (Quest)) + 1, "").ShowDialog();
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new FrmQuest(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null || XtraMessageBox.Show("Você realmente deseja excluir?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        return;
      new Quest_Info(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).Delete();
      new Quest_Condiction_Info(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).DeleteAll();
      new Quest_Goods_Info(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).DeleteAll();
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
    }

    private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new Quest_Condiction(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
    }

    private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new AddQuestGoods(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Quest_Data.GetList();
    }

    private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
    {
      string address = ConfigurationManager.AppSettings["request"] + "QuestList.ashx";
      try
      {
        string text = new WebClient().DownloadString(address);
        if (text == "Build:QuestList.xml,Success!")
        {
          int num1 = (int) MessageBox.Show("Atualização de Missões concluída");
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
      this.QuestID = new GridColumn();
      this.Title = new GridColumn();
      this.Detail = new GridColumn();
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
      this.barButtonItem6 = new BarButtonItem();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(792, 337);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[4]
      {
        this.ID,
        this.QuestID,
        this.Title,
        this.Detail
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.ID.Caption = "ID";
      this.ID.FieldName = "ID";
      this.ID.Name = "ID";
      this.ID.Visible = true;
      this.ID.VisibleIndex = 0;
      this.ID.Width = 80;
      this.QuestID.Caption = "QuestID";
      this.QuestID.FieldName = "QuestID";
      this.QuestID.Name = "QuestID";
      this.QuestID.Visible = true;
      this.QuestID.VisibleIndex = 1;
      this.QuestID.Width = 101;
      this.Title.Caption = "Title";
      this.Title.FieldName = "Title";
      this.Title.Name = "Title";
      this.Title.Visible = true;
      this.Title.VisibleIndex = 2;
      this.Title.Width = 488;
      this.Detail.Caption = "Detail";
      this.Detail.FieldName = "Detail";
      this.Detail.Name = "Detail";
      this.Detail.Visible = true;
      this.Detail.VisibleIndex = 3;
      this.Detail.Width = 495;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[6]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2,
        (BarItem) this.barButtonItem3,
        (BarItem) this.barButtonItem4,
        (BarItem) this.barButtonItem5,
        (BarItem) this.barButtonItem6
      });
      this.barManager1.MaxItemId = 6;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[6]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem4, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem5, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem6, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Adicionar";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem1_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem1_Glyph;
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
      this.barButtonItem4.Caption = "Quest_Condiction";
      this.barButtonItem4.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem4.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem4.Id = 3;
      this.barButtonItem4.Name = "barButtonItem4";
      this.barButtonItem4.ItemClick += new ItemClickEventHandler(this.barButtonItem4_ItemClick);
      this.barButtonItem5.Caption = "QuestGoods";
      this.barButtonItem5.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem5.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem5.Id = 4;
      this.barButtonItem5.Name = "barButtonItem5";
      this.barButtonItem5.ItemClick += new ItemClickEventHandler(this.barButtonItem5_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(792, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 368);
      this.barDockControlBottom.Size = new Size(792, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 337);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(792, 31);
      this.barDockControlRight.Size = new Size(0, 337);
      this.barButtonItem6.Caption = "Build Request";
      this.barButtonItem6.Glyph = (Image) Resources.world_link;
      this.barButtonItem6.GlyphDisabled = (Image) Resources.world_link;
      this.barButtonItem6.Id = 5;
      this.barButtonItem6.Name = "barButtonItem6";
      this.barButtonItem6.ItemClick += new ItemClickEventHandler(this.barButtonItem6_ItemClick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(792, 368);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (Quest);
      this.Text = nameof (Quest);
      this.Load += new EventHandler(this.Quest_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
