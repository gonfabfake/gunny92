// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.FrmWebShop
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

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
  public class FrmWebShop : Form
  {
    private IContainer components = (IContainer) null;
    private SimpleButton simpleButton2;
    private SimpleButton simpleButton1;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn TemplateID;
    private GridColumn Name;
    private SimpleButton simpleButton5;
    private SimpleButton simpleButton4;
    private GroupControl groupControl1;
    private Label label5;
    private TextEdit txtcong;
    private Label label4;
    private TextEdit txtIssell;
    private Label label3;
    private TextEdit txtnotice;
    private Label label1;
    private TextEdit txtGia;
    private SimpleButton simpleButton3;
    private GridColumn CategoryID;
    private GridView gridView2;
    private GridColumn id;
    private GridColumn notice;
    private GridColumn Issell;
    private GridControl gridControl2;
    private SimpleButton simpleButton6;
    private GridColumn gridColumn1;
    private GridColumn Price;
    private GridColumn StrengThenlevel;

    public FrmWebShop() => this.InitializeComponent();

    private void FrmWebShop_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInShop_item();
      this.gridControl2.DataSource = (object) shop_item_Data.GetList();
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        shop_item_Info shopItemInfo = new shop_item_Info(num1);
        Shop_Goods_Info shopGoodsInfo = new Shop_Goods_Info(num1);
        shopItemInfo.id = num1;
        shopItemInfo.CategoryID = shopGoodsInfo.CategoryID;
        shopItemInfo.Price = 500;
        shopItemInfo.Issell = 1;
        shopItemInfo.StrengThenlevel = 0;
        if (!shopItemInfo.Create())
        {
          int num2 = (int) MessageBox.Show(shopItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInShop_item();
      this.gridControl2.DataSource = (object) shop_item_Data.GetList();
    }

    private void simpleButton3_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Shop_Goods_Info shopGoodsInfo = new Shop_Goods_Info(num1);
        shop_item_Info shopItemInfo = new shop_item_Info(num1);
        shopItemInfo.id = num1;
        shopItemInfo.CategoryID = shopGoodsInfo.CategoryID;
        shopItemInfo.Price = this.txtGia.Text.ToInt();
        shopItemInfo.notice = this.txtnotice.Text;
        shopItemInfo.Issell = this.txtIssell.Text.ToInt();
        shopItemInfo.StrengThenlevel = this.txtcong.Text.ToInt();
        if (!shopItemInfo.Create())
        {
          int num2 = (int) MessageBox.Show(shopItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInShop_item();
      this.gridControl2.DataSource = (object) shop_item_Data.GetList();
    }

    private void simpleButton4_Click(object sender, EventArgs e) => this.groupControl1.Enabled = true;

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView2.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView2.GetRowCellValue(selectedRows[index], this.id).ToInt();
        Shop_Goods_Info shopGoodsInfo = new Shop_Goods_Info(num1);
        shop_item_Info shopItemInfo = new shop_item_Info(num1);
        shopItemInfo.id = num1;
        if (!shopItemInfo.Delete())
        {
          int num2 = (int) MessageBox.Show(shopItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInShop_item();
      this.gridControl2.DataSource = (object) shop_item_Data.GetList();
    }

    private void simpleButton5_Click(object sender, EventArgs e)
    {
      for (int rowHandle = 0; rowHandle < this.gridView2.RowCount; ++rowHandle)
      {
        shop_item_Info shopItemInfo = new shop_item_Info(this.gridView2.GetRowCellValue(rowHandle, this.id).ToInt());
        shopItemInfo.id = this.gridView2.GetRowCellValue(rowHandle, this.id).ToInt();
        shopItemInfo.Price = this.gridView2.GetRowCellValue(rowHandle, this.Price).ToInt();
        shopItemInfo.Issell = this.gridView2.GetRowCellValue(rowHandle, this.Issell).ToInt();
        shopItemInfo.notice = this.gridView2.GetRowCellValue(rowHandle, this.notice).ToString();
        shopItemInfo.StrengThenlevel = this.gridView2.GetRowCellValue(rowHandle, this.StrengThenlevel).ToInt();
        if (!shopItemInfo.Update())
        {
          int num = (int) MessageBox.Show(shopItemInfo.Message);
          return;
        }
      }
      int num1 = (int) MessageBox.Show("Sucesso");
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInShop_item();
      this.gridControl2.DataSource = (object) shop_item_Data.GetList();
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FrmWebShop));
      this.simpleButton2 = new SimpleButton();
      this.simpleButton1 = new SimpleButton();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.simpleButton5 = new SimpleButton();
      this.simpleButton4 = new SimpleButton();
      this.groupControl1 = new GroupControl();
      this.label5 = new Label();
      this.txtcong = new TextEdit();
      this.label4 = new Label();
      this.txtIssell = new TextEdit();
      this.label3 = new Label();
      this.txtnotice = new TextEdit();
      this.label1 = new Label();
      this.txtGia = new TextEdit();
      this.simpleButton3 = new SimpleButton();
      this.CategoryID = new GridColumn();
      this.gridView2 = new GridView();
      this.id = new GridColumn();
      this.gridColumn1 = new GridColumn();
      this.Price = new GridColumn();
      this.notice = new GridColumn();
      this.Issell = new GridColumn();
      this.StrengThenlevel = new GridColumn();
      this.gridControl2 = new GridControl();
      this.simpleButton6 = new SimpleButton();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.txtcong.Properties.BeginInit();
      this.txtIssell.Properties.BeginInit();
      this.txtnotice.Properties.BeginInit();
      this.txtGia.Properties.BeginInit();
      this.gridView2.BeginInit();
      this.gridControl2.BeginInit();
      this.SuspendLayout();
      this.simpleButton2.Location = new Point(304, 347);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 31;
      this.simpleButton2.Text = "<<<<";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.simpleButton1.Location = new Point(304, 30);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 30;
      this.simpleButton1.Text = "Adição Rápida";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.gridControl1.Location = new Point(12, 12);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(257, 449);
      this.gridControl1.TabIndex = 28;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[2]
      {
        this.TemplateID,
        this.Name
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsSelection.MultiSelect = true;
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.TemplateID.Caption = "TemplateID";
      this.TemplateID.FieldName = "TemplateID";
      this.TemplateID.Name = "TemplateID";
      this.TemplateID.Visible = true;
      this.TemplateID.VisibleIndex = 0;
      this.TemplateID.Width = 387;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 793;
      this.simpleButton5.Location = new Point(914, 471);
      this.simpleButton5.Name = "simpleButton5";
      this.simpleButton5.Size = new Size(75, 23);
      this.simpleButton5.TabIndex = 34;
      this.simpleButton5.Text = "Salvar";
      this.simpleButton5.Click += new EventHandler(this.simpleButton5_Click);
      this.simpleButton4.Location = new Point(304, 69);
      this.simpleButton4.Name = "simpleButton4";
      this.simpleButton4.Size = new Size(75, 23);
      this.simpleButton4.TabIndex = 33;
      this.simpleButton4.Text = "Adicionar";
      this.simpleButton4.Click += new EventHandler(this.simpleButton4_Click);
      this.groupControl1.Controls.Add((Control) this.label5);
      this.groupControl1.Controls.Add((Control) this.txtcong);
      this.groupControl1.Controls.Add((Control) this.label4);
      this.groupControl1.Controls.Add((Control) this.txtIssell);
      this.groupControl1.Controls.Add((Control) this.label3);
      this.groupControl1.Controls.Add((Control) this.txtnotice);
      this.groupControl1.Controls.Add((Control) this.label1);
      this.groupControl1.Controls.Add((Control) this.txtGia);
      this.groupControl1.Controls.Add((Control) this.simpleButton3);
      this.groupControl1.Enabled = false;
      this.groupControl1.Location = new Point(290, 98);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(124, 229);
      this.groupControl1.TabIndex = 32;
      this.groupControl1.Text = "Informações";
      this.label5.AutoSize = true;
      this.label5.Location = new Point(5, 119);
      this.label5.Name = "label5";
      this.label5.Size = new Size(32, 13);
      this.label5.TabIndex = 14;
      this.label5.Text = "Bônus";
      this.txtcong.EditValue = (object) "0";
      this.txtcong.Location = new Point(43, 116);
      this.txtcong.Name = "txtcong";
      this.txtcong.Size = new Size(76, 20);
      this.txtcong.TabIndex = 15;
      this.label4.AutoSize = true;
      this.label4.Location = new Point(5, 93);
      this.label4.Name = "label4";
      this.label4.Size = new Size(30, 13);
      this.label4.TabIndex = 12;
      this.label4.Text = "Issell";
      this.txtIssell.EditValue = (object) "1";
      this.txtIssell.Location = new Point(43, 90);
      this.txtIssell.Name = "txtIssell";
      this.txtIssell.Size = new Size(76, 20);
      this.txtIssell.TabIndex = 13;
      this.label3.AutoSize = true;
      this.label3.Location = new Point(5, 68);
      this.label3.Name = "label3";
      this.label3.Size = new Size(38, 13);
      this.label3.TabIndex = 10;
      this.label3.Text = "Notice";
      this.txtnotice.EditValue = (object) "0";
      this.txtnotice.Location = new Point(43, 65);
      this.txtnotice.Name = "txtnotice";
      this.txtnotice.Size = new Size(76, 20);
      this.txtnotice.TabIndex = 11;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(5, 40);
      this.label1.Name = "label1";
      this.label1.Size = new Size(23, 13);
      this.label1.TabIndex = 6;
      this.label1.Text = "Preço";
      this.txtGia.EditValue = (object) "0";
      this.txtGia.Location = new Point(43, 37);
      this.txtGia.Name = "txtGia";
      this.txtGia.Size = new Size(76, 20);
      this.txtGia.TabIndex = 7;
      this.simpleButton3.Location = new Point(14, 142);
      this.simpleButton3.Name = "simpleButton3";
      this.simpleButton3.Size = new Size(75, 23);
      this.simpleButton3.TabIndex = 4;
      this.simpleButton3.Text = ">>>>";
      this.simpleButton3.Click += new EventHandler(this.simpleButton3_Click);
      this.CategoryID.Caption = "CategoryID";
      this.CategoryID.FieldName = "CategoryID";
      this.CategoryID.Name = "CategoryID";
      this.CategoryID.Visible = true;
      this.CategoryID.VisibleIndex = 3;
      this.CategoryID.Width = 76;
      this.gridView2.Columns.AddRange(new GridColumn[7]
      {
        this.id,
        this.gridColumn1,
        this.Price,
        this.CategoryID,
        this.notice,
        this.Issell,
        this.StrengThenlevel
      });
      this.gridView2.GridControl = this.gridControl2;
      this.gridView2.Name = "gridView2";
      this.gridView2.OptionsSelection.MultiSelect = true;
      this.gridView2.OptionsView.ShowAutoFilterRow = true;
      this.id.Caption = "id";
      this.id.FieldName = "id";
      this.id.Name = "id";
      this.id.Visible = true;
      this.id.VisibleIndex = 0;
      this.id.Width = 191;
      this.gridColumn1.Caption = "Name";
      this.gridColumn1.FieldName = "Name";
      this.gridColumn1.Name = "gridColumn1";
      this.gridColumn1.Visible = true;
      this.gridColumn1.VisibleIndex = 1;
      this.gridColumn1.Width = 352;
      this.Price.Caption = "Price";
      this.Price.FieldName = "Price";
      this.Price.Name = "Price";
      this.Price.Visible = true;
      this.Price.VisibleIndex = 2;
      this.Price.Width = 95;
      this.notice.Caption = "notice";
      this.notice.FieldName = "notice";
      this.notice.Name = "notice";
      this.notice.Visible = true;
      this.notice.VisibleIndex = 4;
      this.notice.Width = 291;
      this.Issell.Caption = "Issell";
      this.Issell.FieldName = "Issell";
      this.Issell.Name = "Issell";
      this.Issell.Visible = true;
      this.Issell.VisibleIndex = 6;
      this.Issell.Width = 69;
      this.StrengThenlevel.Caption = "StrengThenlevel";
      this.StrengThenlevel.FieldName = "StrengThenlevel";
      this.StrengThenlevel.Name = "StrengThenlevel";
      this.StrengThenlevel.Visible = true;
      this.StrengThenlevel.VisibleIndex = 5;
      this.StrengThenlevel.Width = 106;
      this.gridControl2.Location = new Point(420, 15);
      this.gridControl2.MainView = (BaseView) this.gridView2;
      this.gridControl2.Name = "gridControl2";
      this.gridControl2.Size = new Size(650, 449);
      this.gridControl2.TabIndex = 29;
      this.gridControl2.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView2
      });
      this.simpleButton6.Location = new Point(995, 470);
      this.simpleButton6.Name = "simpleButton6";
      this.simpleButton6.Size = new Size(75, 23);
      this.simpleButton6.TabIndex = 35;
      this.simpleButton6.Text = "Sair";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1082, 505);
      this.Controls.Add((Control) this.simpleButton2);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.simpleButton5);
      this.Controls.Add((Control) this.simpleButton4);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.gridControl2);
      this.Controls.Add((Control) this.simpleButton6);
      this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
      this.Text = nameof (FrmWebShop);
      this.Load += new EventHandler(this.FrmWebShop_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.txtcong.Properties.EndInit();
      this.txtIssell.Properties.EndInit();
      this.txtnotice.Properties.EndInit();
      this.txtGia.Properties.EndInit();
      this.gridView2.EndInit();
      this.gridControl2.EndInit();
      this.ResumeLayout(false);
    }
  }
}
