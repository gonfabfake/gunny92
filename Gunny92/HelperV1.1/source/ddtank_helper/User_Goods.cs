// Decompiled with JetBrains decompiler
// Type: ddtank_helper.User_Goods
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Properties;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class User_Goods : XtraForm
  {
    private int iUserID = 0;
    private IContainer components = (IContainer) null;
    private GridControl gctList;
    private GridView grvList;
    private GridColumn colItemID;
    private GridColumn gridColumn2;
    private GridColumn gridColumn3;
    private GridColumn gridColumn4;
    private GridColumn gridColumn1;
    private GridColumn gridColumn5;
    private GridColumn gridColumn6;
    private GridColumn gridColumn7;
    private GridColumn gridColumn8;
    private GridColumn gridColumn9;
    private GridColumn gridColumn10;
    private GridColumn gridColumn11;
    private GridColumn gridColumn12;
    private RepositoryItemLookUpEdit rsyCategoryID;
    private RepositoryItemLookUpEdit rsyPlace;
    private GridColumn colIsExist;
    private GridColumn gridColumn14;
    private BarManager barManager1;
    private Bar bar1;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private BarButtonItem barButtonItem1;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;

    public User_Goods(int iUserID)
    {
      this.InitializeComponent();
      this.iUserID = iUserID;
    }

    private void User_Goods_Load(object sender, EventArgs e)
    {
      this.LoadDataToGrid();
      this.LoadDataToRSY();
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Fix loss item";
      this.barButtonItem2.Caption = "Delete item";
    }

    private void grvList_OnAddNew()
    {
    }

    private void grvList_OnDelete()
    {
    }

    private void grvList_OnEdit()
    {
    }

    private void grvList_OnExport()
    {
    }

    private void grvList_OnPrint()
    {
    }

    private void LoadDataToGrid()
    {
      if (this.iUserID == 0)
        return;
      this.gctList.DataSource = (object) Sys_Users_Goods_Data.GetListByUserIDAndBagType(this.iUserID);
    }

    private void LoadDataToRSY()
    {
      if (this.iUserID == 0)
        return;
      this.rsyCategoryID.DataSource = (object) Shop_Goods_Categorys_Data.GetList();
      this.rsyPlace.DataSource = (object) Utils.ListPlace;
    }

    private void gctList_Click(object sender, EventArgs e)
    {
    }

    private void test(int a = 0, params int[] e)
    {
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.grvList.GetFocusedRowCellValue(this.colItemID).ToInt();
      Sys_Users_Goods_Info sysUsersGoodsInfo = new Sys_Users_Goods_Info(this.grvList.GetFocusedRowCellValue(this.colItemID).ToInt());
      if (sysUsersGoodsInfo.Delete())
      {
        this.gctList.DataSource = (object) Sys_Users_Goods_Data.GetListByUserIDAndBagType(this.iUserID);
      }
      else
      {
        int num = (int) MessageBox.Show(sysUsersGoodsInfo.Message);
      }
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      DataTable listPlaceByUserId = Sys_Users_Goods_Data.GetListPlaceByUserID(this.iUserID, this.grvList.GetFocusedRowCellValue(this.gridColumn12).ToInt());
      if (listPlaceByUserId == null)
        return;
      if (listPlaceByUserId.Rows.Count > 0)
      {
        if (this.grvList.GetFocusedRowCellValue(this.colItemID) == null || new FixUser_Goods(listPlaceByUserId, this.grvList.GetFocusedRowCellValue(this.colItemID).ToInt(), this.grvList.GetFocusedRowCellValue(this.gridColumn12).ToInt()).ShowDialog() != DialogResult.OK)
          return;
        this.LoadDataToGrid();
      }
      else
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) XtraMessageBox.Show("No free place, please notify to player rearranged the bag.");
        }
        else
        {
          int num2 = (int) XtraMessageBox.Show("Não há mais espaço; avise o jogador para organizar o inventário.");
        }
        this.test(0, 2, 3, 4, 5, 6, 3, 4, 5, 6, 4);
      }
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      this.grvList.GetFocusedRowCellValue(this.colItemID).ToInt();
      int num = (int) new FrmSys_Users_Goods(this.grvList.GetFocusedRowCellValue(this.colItemID).ToInt()).ShowDialog();
      this.gctList.DataSource = (object) Sys_Users_Goods_Data.GetListByUserIDAndBagType(this.iUserID);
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
      GridLevelNode gridLevelNode1 = new GridLevelNode();
      GridLevelNode gridLevelNode2 = new GridLevelNode();
      this.gctList = new GridControl();
      this.grvList = new GridView();
      this.colItemID = new GridColumn();
      this.gridColumn2 = new GridColumn();
      this.gridColumn3 = new GridColumn();
      this.gridColumn4 = new GridColumn();
      this.gridColumn1 = new GridColumn();
      this.gridColumn5 = new GridColumn();
      this.gridColumn6 = new GridColumn();
      this.gridColumn7 = new GridColumn();
      this.gridColumn8 = new GridColumn();
      this.gridColumn9 = new GridColumn();
      this.gridColumn10 = new GridColumn();
      this.gridColumn11 = new GridColumn();
      this.gridColumn12 = new GridColumn();
      this.rsyCategoryID = new RepositoryItemLookUpEdit();
      this.colIsExist = new GridColumn();
      this.gridColumn14 = new GridColumn();
      this.rsyPlace = new RepositoryItemLookUpEdit();
      this.barManager1 = new BarManager(this.components);
      this.bar1 = new Bar();
      this.barButtonItem1 = new BarButtonItem();
      this.barButtonItem3 = new BarButtonItem();
      this.barButtonItem2 = new BarButtonItem();
      this.barDockControlTop = new BarDockControl();
      this.barDockControlBottom = new BarDockControl();
      this.barDockControlLeft = new BarDockControl();
      this.barDockControlRight = new BarDockControl();
      this.gctList.BeginInit();
      this.grvList.BeginInit();
      this.rsyCategoryID.BeginInit();
      this.rsyPlace.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gctList.Dock = DockStyle.Fill;
      gridLevelNode1.RelationName = "Level1";
      gridLevelNode2.RelationName = "Level2";
      this.gctList.LevelTree.Nodes.AddRange(new GridLevelNode[2]
      {
        gridLevelNode1,
        gridLevelNode2
      });
      this.gctList.Location = new Point(0, 31);
      this.gctList.MainView = (BaseView) this.grvList;
      this.gctList.Name = "gctList";
      this.gctList.RepositoryItems.AddRange(new RepositoryItem[2]
      {
        (RepositoryItem) this.rsyCategoryID,
        (RepositoryItem) this.rsyPlace
      });
      this.gctList.Size = new Size(1072, 365);
      this.gctList.TabIndex = 1;
      this.gctList.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.grvList
      });
      this.gctList.Click += new EventHandler(this.gctList_Click);
      this.grvList.Columns.AddRange(new GridColumn[15]
      {
        this.colItemID,
        this.gridColumn2,
        this.gridColumn3,
        this.gridColumn4,
        this.gridColumn1,
        this.gridColumn5,
        this.gridColumn6,
        this.gridColumn7,
        this.gridColumn8,
        this.gridColumn9,
        this.gridColumn10,
        this.gridColumn11,
        this.gridColumn12,
        this.colIsExist,
        this.gridColumn14
      });
      this.grvList.GridControl = this.gctList;
      this.grvList.Name = "grvList";
      this.grvList.OptionsBehavior.Editable = false;
      this.grvList.OptionsView.ShowAutoFilterRow = true;
      this.colItemID.Caption = "ItemID";
      this.colItemID.FieldName = "ItemID";
      this.colItemID.Name = "colItemID";
      this.colItemID.Visible = true;
      this.colItemID.VisibleIndex = 0;
      this.colItemID.Width = 82;
      this.gridColumn2.Caption = "Name";
      this.gridColumn2.FieldName = "Name";
      this.gridColumn2.Name = "gridColumn2";
      this.gridColumn2.Visible = true;
      this.gridColumn2.VisibleIndex = 2;
      this.gridColumn2.Width = 156;
      this.gridColumn3.Caption = "StrengthenLevel";
      this.gridColumn3.FieldName = "StrengthenLevel";
      this.gridColumn3.Name = "gridColumn3";
      this.gridColumn3.Visible = true;
      this.gridColumn3.VisibleIndex = 6;
      this.gridColumn3.Width = 134;
      this.gridColumn4.Caption = "BeginDate";
      this.gridColumn4.FieldName = "BeginDate";
      this.gridColumn4.Name = "gridColumn4";
      this.gridColumn4.Width = 66;
      this.gridColumn1.Caption = "ValidDate";
      this.gridColumn1.FieldName = "ValidDate";
      this.gridColumn1.Name = "gridColumn1";
      this.gridColumn1.Width = 103;
      this.gridColumn5.Caption = "TemplateID";
      this.gridColumn5.FieldName = "TemplateID";
      this.gridColumn5.Name = "gridColumn5";
      this.gridColumn5.Visible = true;
      this.gridColumn5.VisibleIndex = 1;
      this.gridColumn5.Width = 89;
      this.gridColumn6.Caption = "BagType";
      this.gridColumn6.FieldName = "BagType";
      this.gridColumn6.Name = "gridColumn6";
      this.gridColumn6.Visible = true;
      this.gridColumn6.VisibleIndex = 3;
      this.gridColumn6.Width = 128;
      this.gridColumn7.Caption = "Place";
      this.gridColumn7.FieldName = "Place1";
      this.gridColumn7.Name = "gridColumn7";
      this.gridColumn7.Visible = true;
      this.gridColumn7.VisibleIndex = 4;
      this.gridColumn7.Width = 106;
      this.gridColumn8.Caption = "AttackCompose";
      this.gridColumn8.FieldName = "AttackCompose";
      this.gridColumn8.Name = "gridColumn8";
      this.gridColumn8.Visible = true;
      this.gridColumn8.VisibleIndex = 7;
      this.gridColumn8.Width = 128;
      this.gridColumn9.Caption = "DefendCompose";
      this.gridColumn9.FieldName = "DefendCompose";
      this.gridColumn9.Name = "gridColumn9";
      this.gridColumn9.Visible = true;
      this.gridColumn9.VisibleIndex = 8;
      this.gridColumn9.Width = 114;
      this.gridColumn10.Caption = "LuckCompose";
      this.gridColumn10.FieldName = "LuckCompose";
      this.gridColumn10.Name = "gridColumn10";
      this.gridColumn10.Visible = true;
      this.gridColumn10.VisibleIndex = 9;
      this.gridColumn10.Width = 113;
      this.gridColumn11.Caption = "AgilityCompose";
      this.gridColumn11.FieldName = "AgilityCompose";
      this.gridColumn11.Name = "gridColumn11";
      this.gridColumn11.Visible = true;
      this.gridColumn11.VisibleIndex = 10;
      this.gridColumn11.Width = 130;
      this.gridColumn12.Caption = "CategoryID";
      this.gridColumn12.ColumnEdit = (RepositoryItem) this.rsyCategoryID;
      this.gridColumn12.FieldName = "CategoryID";
      this.gridColumn12.Name = "gridColumn12";
      this.gridColumn12.Visible = true;
      this.gridColumn12.VisibleIndex = 5;
      this.rsyCategoryID.AutoHeight = false;
      this.rsyCategoryID.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.rsyCategoryID.DisplayMember = "Name";
      this.rsyCategoryID.Name = "rsyCategoryID";
      this.rsyCategoryID.ValueMember = "ID";
      this.colIsExist.Caption = "IsExist";
      this.colIsExist.FieldName = "IsExist";
      this.colIsExist.Name = "colIsExist";
      this.colIsExist.Visible = true;
      this.colIsExist.VisibleIndex = 11;
      this.gridColumn14.Caption = "Count";
      this.gridColumn14.FieldName = "Count";
      this.gridColumn14.Name = "gridColumn14";
      this.gridColumn14.Visible = true;
      this.gridColumn14.VisibleIndex = 12;
      this.rsyPlace.AutoHeight = false;
      this.rsyPlace.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.rsyPlace.DisplayMember = "Name";
      this.rsyPlace.Name = "rsyPlace";
      this.rsyPlace.ValueMember = "ID";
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
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Corrigir Itens Perdidos";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem3.Caption = "Editar";
      this.barButtonItem3.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem3.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.barButtonItem2.Caption = "Excluir Item";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem3_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(1072, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 396);
      this.barDockControlBottom.Size = new Size(1072, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 365);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(1072, 31);
      this.barDockControlRight.Size = new Size(0, 365);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1072, 396);
      this.Controls.Add((Control) this.gctList);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.Name = nameof (User_Goods);
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = nameof (User_Goods);
      this.Load += new EventHandler(this.User_Goods_Load);
      this.gctList.EndInit();
      this.grvList.EndInit();
      this.rsyCategoryID.EndInit();
      this.rsyPlace.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
