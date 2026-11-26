// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.FrmSpin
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
  public class FrmSpin : Form
  {
    private IContainer components = (IContainer) null;
    private SimpleButton simpleButton2;
    private SimpleButton simpleButton1;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn TemplateID;
    private GridColumn Name;
    private SimpleButton simpleButton5;
    private GridView gridView2;
    private GridControl gridControl2;
    private SimpleButton simpleButton4;
    private SimpleButton simpleButton6;
    private GridColumn SpinID;
    private GridColumn Name_;
    private GridColumn TemplateID_;
    private GridColumn Strengthen;
    private GridColumn Option;
    private GridColumn Count;
    private GridColumn Valid;
    private GroupControl groupControl1;
    private Label label5;
    private TextEdit tvalid;
    private Label label4;
    private TextEdit tcount;
    private Label label3;
    private TextEdit toption;
    private Label label1;
    private TextEdit tcong;
    private SimpleButton simpleButton3;

    public FrmSpin() => this.InitializeComponent();

    private void FrmSpin_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInSpin_item();
      this.gridControl2.DataSource = (object) Spin_Item_Data.GetList();
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int _SpinID = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Spin_Item_Info spinItemInfo = new Spin_Item_Info(_SpinID);
        spinItemInfo.TemplateID = _SpinID;
        spinItemInfo.Strengthen = 0;
        spinItemInfo.Option = 0;
        spinItemInfo.Count = 1;
        spinItemInfo.Valid = 7;
        if (!spinItemInfo.Create())
        {
          int num = (int) MessageBox.Show(spinItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInSpin_item();
      this.gridControl2.DataSource = (object) Spin_Item_Data.GetList();
    }

    private void simpleButton4_Click(object sender, EventArgs e) => this.groupControl1.Enabled = true;

    private void simpleButton3_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int _SpinID = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Spin_Item_Info spinItemInfo = new Spin_Item_Info(_SpinID);
        spinItemInfo.TemplateID = _SpinID;
        spinItemInfo.Strengthen = this.tcong.Text.ToInt();
        spinItemInfo.Option = this.toption.Text.ToInt();
        spinItemInfo.Count = this.tcount.Text.ToInt();
        spinItemInfo.Valid = this.tvalid.Text.ToInt();
        if (!spinItemInfo.Create())
        {
          int num = (int) MessageBox.Show(spinItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInSpin_item();
      this.gridControl2.DataSource = (object) Spin_Item_Data.GetList();
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView2.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int _SpinID = this.gridView2.GetRowCellValue(selectedRows[index], this.SpinID).ToInt();
        Spin_Item_Info spinItemInfo = new Spin_Item_Info(_SpinID);
        spinItemInfo.SpinID = _SpinID;
        if (!spinItemInfo.Delete())
        {
          int num = (int) MessageBox.Show(spinItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInSpin_item();
      this.gridControl2.DataSource = (object) Spin_Item_Data.GetList();
    }

    private void simpleButton5_Click(object sender, EventArgs e)
    {
      for (int rowHandle = 0; rowHandle < this.gridView2.RowCount; ++rowHandle)
      {
        Spin_Item_Info spinItemInfo = new Spin_Item_Info(this.gridView2.GetRowCellValue(rowHandle, this.SpinID).ToInt());
        spinItemInfo.TemplateID = this.gridView2.GetRowCellValue(rowHandle, this.TemplateID_).ToInt();
        spinItemInfo.Option = this.gridView2.GetRowCellValue(rowHandle, this.Option).ToInt();
        spinItemInfo.Count = this.gridView2.GetRowCellValue(rowHandle, this.Count).ToInt();
        spinItemInfo.Valid = this.gridView2.GetRowCellValue(rowHandle, this.Valid).ToInt();
        spinItemInfo.Strengthen = this.gridView2.GetRowCellValue(rowHandle, this.Strengthen).ToInt();
        if (!spinItemInfo.Update())
        {
          int num = (int) MessageBox.Show(spinItemInfo.Message);
          return;
        }
      }
      int num1 = (int) MessageBox.Show("Sucesso");
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInSpin_item();
      this.gridControl2.DataSource = (object) Spin_Item_Data.GetList();
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.simpleButton2 = new SimpleButton();
      this.simpleButton1 = new SimpleButton();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.simpleButton5 = new SimpleButton();
      this.gridView2 = new GridView();
      this.SpinID = new GridColumn();
      this.Name_ = new GridColumn();
      this.TemplateID_ = new GridColumn();
      this.Strengthen = new GridColumn();
      this.Option = new GridColumn();
      this.Count = new GridColumn();
      this.Valid = new GridColumn();
      this.gridControl2 = new GridControl();
      this.simpleButton4 = new SimpleButton();
      this.simpleButton6 = new SimpleButton();
      this.groupControl1 = new GroupControl();
      this.label5 = new Label();
      this.tvalid = new TextEdit();
      this.label4 = new Label();
      this.tcount = new TextEdit();
      this.label3 = new Label();
      this.toption = new TextEdit();
      this.label1 = new Label();
      this.tcong = new TextEdit();
      this.simpleButton3 = new SimpleButton();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.gridView2.BeginInit();
      this.gridControl2.BeginInit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.tvalid.Properties.BeginInit();
      this.tcount.Properties.BeginInit();
      this.toption.Properties.BeginInit();
      this.tcong.Properties.BeginInit();
      this.SuspendLayout();
      this.simpleButton2.Location = new Point(350, 369);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 31;
      this.simpleButton2.Text = "<<<<";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.simpleButton1.Location = new Point(350, 27);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 30;
      this.simpleButton1.Text = "Adição Rápida";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.gridControl1.Location = new Point(7, 12);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(301, 449);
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
      this.TemplateID.Width = 216;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 948;
      this.simpleButton5.Location = new Point(912, 473);
      this.simpleButton5.Name = "simpleButton5";
      this.simpleButton5.Size = new Size(75, 23);
      this.simpleButton5.TabIndex = 34;
      this.simpleButton5.Text = "Salvar";
      this.simpleButton5.Click += new EventHandler(this.simpleButton5_Click);
      this.gridView2.Columns.AddRange(new GridColumn[7]
      {
        this.SpinID,
        this.Name_,
        this.TemplateID_,
        this.Strengthen,
        this.Option,
        this.Count,
        this.Valid
      });
      this.gridView2.GridControl = this.gridControl2;
      this.gridView2.Name = "gridView2";
      this.gridView2.OptionsSelection.MultiSelect = true;
      this.gridView2.OptionsView.ShowAutoFilterRow = true;
      this.SpinID.Caption = "SpinID";
      this.SpinID.FieldName = "SpinID";
      this.SpinID.Name = "SpinID";
      this.SpinID.Visible = true;
      this.SpinID.VisibleIndex = 0;
      this.SpinID.Width = 134;
      this.Name_.Caption = "Name";
      this.Name_.FieldName = "Name";
      this.Name_.Name = "Name_";
      this.Name_.Visible = true;
      this.Name_.VisibleIndex = 2;
      this.Name_.Width = 348;
      this.TemplateID_.Caption = "TemplateID";
      this.TemplateID_.FieldName = "TemplateID";
      this.TemplateID_.Name = "TemplateID_";
      this.TemplateID_.Visible = true;
      this.TemplateID_.VisibleIndex = 1;
      this.TemplateID_.Width = 173;
      this.Strengthen.Caption = "Strengthen";
      this.Strengthen.FieldName = "Strengthen";
      this.Strengthen.Name = "Strengthen";
      this.Strengthen.Visible = true;
      this.Strengthen.VisibleIndex = 3;
      this.Strengthen.Width = 129;
      this.Option.Caption = "Option";
      this.Option.FieldName = "Option";
      this.Option.Name = "Option";
      this.Option.Visible = true;
      this.Option.VisibleIndex = 4;
      this.Option.Width = 129;
      this.Count.Caption = "Count";
      this.Count.FieldName = "Count";
      this.Count.Name = "Count";
      this.Count.Visible = true;
      this.Count.VisibleIndex = 5;
      this.Count.Width = 129;
      this.Valid.Caption = "Valid";
      this.Valid.FieldName = "Valid";
      this.Valid.Name = "Valid";
      this.Valid.Visible = true;
      this.Valid.VisibleIndex = 6;
      this.Valid.Width = 138;
      this.gridControl2.Location = new Point(475, 12);
      this.gridControl2.MainView = (BaseView) this.gridView2;
      this.gridControl2.Name = "gridControl2";
      this.gridControl2.Size = new Size(593, 449);
      this.gridControl2.TabIndex = 29;
      this.gridControl2.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView2
      });
      this.simpleButton4.Location = new Point(350, 66);
      this.simpleButton4.Name = "simpleButton4";
      this.simpleButton4.Size = new Size(75, 23);
      this.simpleButton4.TabIndex = 33;
      this.simpleButton4.Text = "Adicionar";
      this.simpleButton4.Click += new EventHandler(this.simpleButton4_Click);
      this.simpleButton6.Location = new Point(993, 472);
      this.simpleButton6.Name = "simpleButton6";
      this.simpleButton6.Size = new Size(75, 23);
      this.simpleButton6.TabIndex = 35;
      this.simpleButton6.Text = "Sair";
      this.groupControl1.Controls.Add((Control) this.label5);
      this.groupControl1.Controls.Add((Control) this.tvalid);
      this.groupControl1.Controls.Add((Control) this.label4);
      this.groupControl1.Controls.Add((Control) this.tcount);
      this.groupControl1.Controls.Add((Control) this.label3);
      this.groupControl1.Controls.Add((Control) this.toption);
      this.groupControl1.Controls.Add((Control) this.label1);
      this.groupControl1.Controls.Add((Control) this.tcong);
      this.groupControl1.Controls.Add((Control) this.simpleButton3);
      this.groupControl1.Enabled = false;
      this.groupControl1.Location = new Point(333, 114);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(124, 229);
      this.groupControl1.TabIndex = 36;
      this.groupControl1.Text = "Informações";
      this.label5.AutoSize = true;
      this.label5.Location = new Point(5, 119);
      this.label5.Name = "label5";
      this.label5.Size = new Size(30, 13);
      this.label5.TabIndex = 14;
      this.label5.Text = "Vaild";
      this.tvalid.EditValue = (object) "7";
      this.tvalid.Location = new Point(43, 116);
      this.tvalid.Name = "tvalid";
      this.tvalid.Size = new Size(76, 20);
      this.tvalid.TabIndex = 15;
      this.label4.AutoSize = true;
      this.label4.Location = new Point(5, 93);
      this.label4.Name = "label4";
      this.label4.Size = new Size(35, 13);
      this.label4.TabIndex = 12;
      this.label4.Text = "Count";
      this.tcount.EditValue = (object) "1";
      this.tcount.Location = new Point(43, 90);
      this.tcount.Name = "tcount";
      this.tcount.Size = new Size(76, 20);
      this.tcount.TabIndex = 13;
      this.label3.AutoSize = true;
      this.label3.Location = new Point(2, 68);
      this.label3.Name = "label3";
      this.label3.Size = new Size(38, 13);
      this.label3.TabIndex = 10;
      this.label3.Text = "Option";
      this.toption.EditValue = (object) "0";
      this.toption.Location = new Point(43, 65);
      this.toption.Name = "toption";
      this.toption.Size = new Size(76, 20);
      this.toption.TabIndex = 11;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(5, 40);
      this.label1.Name = "label1";
      this.label1.Size = new Size(32, 13);
      this.label1.TabIndex = 6;
      this.label1.Text = "Bônus";
      this.tcong.EditValue = (object) "0";
      this.tcong.Location = new Point(43, 37);
      this.tcong.Name = "tcong";
      this.tcong.Size = new Size(76, 20);
      this.tcong.TabIndex = 7;
      this.simpleButton3.Location = new Point(17, 159);
      this.simpleButton3.Name = "simpleButton3";
      this.simpleButton3.Size = new Size(75, 23);
      this.simpleButton3.TabIndex = 4;
      this.simpleButton3.Text = ">>>>";
      this.simpleButton3.Click += new EventHandler(this.simpleButton3_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1087, 498);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.simpleButton2);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.simpleButton5);
      this.Controls.Add((Control) this.simpleButton4);
      this.Controls.Add((Control) this.gridControl2);
      this.Controls.Add((Control) this.simpleButton6);
      this.Text = nameof (FrmSpin);
      this.Load += new EventHandler(this.FrmSpin_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.gridView2.EndInit();
      this.gridControl2.EndInit();
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.tvalid.Properties.EndInit();
      this.tcount.Properties.EndInit();
      this.toption.Properties.EndInit();
      this.tcong.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
