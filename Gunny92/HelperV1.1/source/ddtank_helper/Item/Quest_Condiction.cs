// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.Quest_Condiction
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
  public class Quest_Condiction : XtraForm
  {
    private int m_id;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private BarManager barManager1;
    private Bar bar2;
    private BarButtonItem barButtonItem1;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private GridColumn QuestID;
    private GridColumn CondictionID;
    private GridColumn CondictionType;
    private GridColumn CondictionTitle;
    private GridColumn Para1;
    private GridColumn Para2;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;

    public Quest_Condiction() => this.InitializeComponent();

    public Quest_Condiction(int ID)
    {
      this.InitializeComponent();
      this.m_id = ID;
    }

    private void Quest_Condiction_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Quest_Condiction_Data.GetListByQuestID(this.m_id);
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Add";
      this.barButtonItem2.Caption = "Edit";
      this.barButtonItem3.Caption = "Delete";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.QuestID) != null)
      {
        int num = (int) new FrmQuest_Condiction(this.gridView1.GetFocusedRowCellValue(this.QuestID).ToInt(), this.gridView1.GetFocusedRowCellValue(this.CondictionID).ToInt()).ShowDialog();
        this.gridControl1.DataSource = (object) Quest_Condiction_Data.GetListByQuestID(this.m_id);
      }
      else
      {
        int num = (int) new FrmQuest_Condiction(this.m_id, 0).ShowDialog();
        this.gridControl1.DataSource = (object) Quest_Condiction_Data.GetListByQuestID(this.m_id);
      }
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.QuestID) == null)
        return;
      int num = (int) new FrmQuest_Condiction(this.gridView1.GetFocusedRowCellValue(this.QuestID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Quest_Condiction_Data.GetListByQuestID(this.m_id);
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.QuestID) == null)
        return;
      Quest_Condiction_Info questCondictionInfo = new Quest_Condiction_Info(this.gridView1.GetFocusedRowCellValue(this.QuestID).ToInt());
      if (!questCondictionInfo.Delete())
      {
        int num = (int) MessageBox.Show(questCondictionInfo.Message);
      }
      this.gridControl1.DataSource = (object) Quest_Condiction_Data.GetListByQuestID(this.m_id);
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
      this.QuestID = new GridColumn();
      this.CondictionID = new GridColumn();
      this.CondictionType = new GridColumn();
      this.CondictionTitle = new GridColumn();
      this.Para1 = new GridColumn();
      this.Para2 = new GridColumn();
      this.barManager1 = new BarManager(this.components);
      this.bar2 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.barButtonItem3 = new BarButtonItem();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 24);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(986, 286);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[6]
      {
        this.QuestID,
        this.CondictionID,
        this.CondictionType,
        this.CondictionTitle,
        this.Para1,
        this.Para2
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.QuestID.Caption = "QuestID";
      this.QuestID.FieldName = "QuestID";
      this.QuestID.Name = "QuestID";
      this.QuestID.Visible = true;
      this.QuestID.VisibleIndex = 0;
      this.QuestID.Width = 128;
      this.CondictionID.Caption = "CondictionID";
      this.CondictionID.FieldName = "CondictionID";
      this.CondictionID.Name = "CondictionID";
      this.CondictionID.Visible = true;
      this.CondictionID.VisibleIndex = 1;
      this.CondictionID.Width = 111;
      this.CondictionType.Caption = "CondictionType";
      this.CondictionType.FieldName = "CondictionType";
      this.CondictionType.Name = "CondictionType";
      this.CondictionType.Visible = true;
      this.CondictionType.VisibleIndex = 2;
      this.CondictionType.Width = 121;
      this.CondictionTitle.Caption = "CondictionTitle";
      this.CondictionTitle.FieldName = "CondictionTitle";
      this.CondictionTitle.Name = "CondictionTitle";
      this.CondictionTitle.Visible = true;
      this.CondictionTitle.VisibleIndex = 3;
      this.CondictionTitle.Width = 473;
      this.Para1.Caption = "Para1";
      this.Para1.FieldName = "Para1";
      this.Para1.Name = "Para1";
      this.Para1.Visible = true;
      this.Para1.VisibleIndex = 4;
      this.Para1.Width = 163;
      this.Para2.Caption = "Para2";
      this.Para2.FieldName = "Para2";
      this.Para2.Name = "Para2";
      this.Para2.Visible = true;
      this.Para2.VisibleIndex = 5;
      this.Para2.Width = 168;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar2 });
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
      this.barManager1.MainMenu = this.bar2;
      this.barManager1.MaxItemId = 3;
      this.bar2.BarName = "Main menu";
      this.bar2.DockCol = 0;
      this.bar2.DockRow = 0;
      this.bar2.DockStyle = BarDockStyle.Top;
      this.bar2.LinksPersistInfo.AddRange(new LinkPersistInfo[3]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar2.OptionsBar.MultiLine = true;
      this.bar2.OptionsBar.UseWholeRow = true;
      this.bar2.Text = "Main menu";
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
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(986, 24);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 310);
      this.barDockControlBottom.Size = new Size(986, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 24);
      this.barDockControlLeft.Size = new Size(0, 286);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(986, 24);
      this.barDockControlRight.Size = new Size(0, 286);
      this.barButtonItem3.Caption = "Excluir";
      this.barButtonItem3.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem3.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(986, 310);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.Name = nameof (Quest_Condiction);
      this.Text = nameof (Quest_Condiction);
      this.Load += new EventHandler(this.Quest_Condiction_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
