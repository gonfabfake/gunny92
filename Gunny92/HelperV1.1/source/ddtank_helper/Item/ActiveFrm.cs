// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.ActiveFrm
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
  public class ActiveFrm : XtraForm
  {
    private bool Is30;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn ActiveID;
    private GridColumn Title;
    private GridColumn Description;
    private GridColumn Content;
    private GridColumn AwardContent;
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
    private BarButtonItem barButtonItem7;

    public ActiveFrm() => this.InitializeComponent();

    private void ActiveFrm_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Active_Data30.GetList();
      if (ConfigurationSettings.AppSettings["member"] == null)
        this.Is30 = true;
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Add";
      this.barButtonItem2.Caption = "Edit";
      this.barButtonItem3.Caption = "Delete";
      this.barButtonItem4.Caption = "Gift";
      this.barButtonItem6.Caption = "Make new  giftcodes";
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt();
      int num = (int) new FrmActive(this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Active_Data30.GetList();
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt();
      int num = (int) new FrmActive().ShowDialog();
      this.gridControl1.DataSource = (object) Active_Data30.GetList();
    }

    private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt();
      int num = (int) new FrmActive_Award(this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Active_Data30.GetList();
    }

    private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt();
      int num = (int) new frmListCode(this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Active_Data30.GetList();
    }

    private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt();
      int num = (int) new MadeCode(this.gridView1.GetFocusedRowCellValue(this.ActiveID).ToInt(), this.gridView1.GetFocusedRowCellValue(this.Title).ToString()).ShowDialog();
    }

    private void barButtonItem7_ItemClick(object sender, ItemClickEventArgs e)
    {
      string address = ConfigurationManager.AppSettings["request"] + "ActiveList.ashx";
      try
      {
        string text = new WebClient().DownloadString(address);
        if (text == "Build:ActiveList.xml,Success!")
        {
          int num1 = (int) MessageBox.Show("Atualização da ActiveList concluída");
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
      this.ActiveID = new GridColumn();
      this.Title = new GridColumn();
      this.Description = new GridColumn();
      this.Content = new GridColumn();
      this.AwardContent = new GridColumn();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barButtonItem3 = new BarButtonItem();
      this.barButtonItem4 = new BarButtonItem();
      this.barButtonItem5 = new BarButtonItem();
      this.barButtonItem6 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.barButtonItem7 = new BarButtonItem();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(801, 322);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[5]
      {
        this.ActiveID,
        this.Title,
        this.Description,
        this.Content,
        this.AwardContent
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.ActiveID.Caption = "ActiveID";
      this.ActiveID.FieldName = "ActiveID";
      this.ActiveID.Name = "ActiveID";
      this.ActiveID.Visible = true;
      this.ActiveID.VisibleIndex = 0;
      this.ActiveID.Width = 79;
      this.Title.Caption = "Title";
      this.Title.FieldName = "Title";
      this.Title.Name = "Title";
      this.Title.Visible = true;
      this.Title.VisibleIndex = 1;
      this.Title.Width = 268;
      this.Description.Caption = "Description";
      this.Description.FieldName = "Description";
      this.Description.Name = "Description";
      this.Description.Visible = true;
      this.Description.VisibleIndex = 2;
      this.Description.Width = 268;
      this.Content.Caption = "Content";
      this.Content.FieldName = "Content";
      this.Content.Name = "Content";
      this.Content.Visible = true;
      this.Content.VisibleIndex = 3;
      this.Content.Width = 268;
      this.AwardContent.Caption = "AwardContent";
      this.AwardContent.FieldName = "AwardContent";
      this.AwardContent.Name = "AwardContent";
      this.AwardContent.Visible = true;
      this.AwardContent.VisibleIndex = 4;
      this.AwardContent.Width = 273;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[7]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2,
        (BarItem) this.barButtonItem3,
        (BarItem) this.barButtonItem4,
        (BarItem) this.barButtonItem5,
        (BarItem) this.barButtonItem6,
        (BarItem) this.barButtonItem7
      });
      this.barManager1.MaxItemId = 7;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[7]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem4, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem5, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem6, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem7, BarItemPaintStyle.CaptionGlyph)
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
      this.barButtonItem4.Caption = "Recompensa";
      this.barButtonItem4.Glyph = (Image) Resources._1403159613_Gift;
      this.barButtonItem4.GlyphDisabled = (Image) Resources._1403159613_Gift;
      this.barButtonItem4.Id = 3;
      this.barButtonItem4.Name = "barButtonItem4";
      this.barButtonItem4.ItemClick += new ItemClickEventHandler(this.barButtonItem4_ItemClick);
      this.barButtonItem5.Caption = "List Giftcode";
      this.barButtonItem5.Glyph = (Image) Resources._1403159703_blue_document_code;
      this.barButtonItem5.GlyphDisabled = (Image) Resources._1403159703_blue_document_code;
      this.barButtonItem5.Id = 4;
      this.barButtonItem5.Name = "barButtonItem5";
      this.barButtonItem5.ItemClick += new ItemClickEventHandler(this.barButtonItem5_ItemClick);
      this.barButtonItem6.Caption = "Gerar Novo Código-Presente";
      this.barButtonItem6.Glyph = (Image) Resources._1403159703_blue_document_code;
      this.barButtonItem6.GlyphDisabled = (Image) Resources._1403159703_blue_document_code;
      this.barButtonItem6.Id = 5;
      this.barButtonItem6.Name = "barButtonItem6";
      this.barButtonItem6.ItemClick += new ItemClickEventHandler(this.barButtonItem6_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(801, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 353);
      this.barDockControlBottom.Size = new Size(801, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 322);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(801, 31);
      this.barDockControlRight.Size = new Size(0, 322);
      this.barButtonItem7.Caption = "Build Request";
      this.barButtonItem7.Glyph = (Image) Resources.world_link;
      this.barButtonItem7.GlyphDisabled = (Image) Resources.world_link;
      this.barButtonItem7.Id = 6;
      this.barButtonItem7.Name = "barButtonItem7";
      this.barButtonItem7.ItemClick += new ItemClickEventHandler(this.barButtonItem7_ItemClick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(801, 353);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (ActiveFrm);
      this.Text = nameof (ActiveFrm);
      this.Load += new EventHandler(this.ActiveFrm_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
