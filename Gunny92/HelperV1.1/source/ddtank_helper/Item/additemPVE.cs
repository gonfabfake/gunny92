// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.additemPVE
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

namespace ddtank_helper.Item
{
  public class additemPVE : XtraForm
  {
    public int m_id;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridControl gridControl2;
    private GridView gridView2;
    private GridColumn TemplateID;
    private GridColumn Name;
    private GridColumn DropId;
    private GridColumn ItemId;
    private GridColumn ValueDate;
    private GridColumn IsBind;
    private GridColumn Random;
    private GridColumn BeginData;
    private GridColumn EndData;
    private SimpleButton simpleButton1;
    private SimpleButton simpleButton2;
    private SimpleButton simpleButton3;
    private CheckBox checkBox1;
    private Label label1;
    private TextEdit txtDropID;
    private GroupControl groupControl1;
    private SimpleButton simpleButton4;
    private SimpleButton simpleButton5;
    private SimpleButton simpleButton6;
    private Label label2;
    private TextEdit textEdit1;
    private GridColumn Ten;

    public additemPVE() => this.InitializeComponent();

    public additemPVE(int ID)
    {
      this.InitializeComponent();
      this.m_id = ID;
    }

    public void LoadInfo()
    {
      Drop_Condiction_Info dropCondictionInfo = new Drop_Condiction_Info(this.m_id);
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInDropByDropID(dropCondictionInfo.DropID);
      this.gridControl2.DataSource = (object) Drop_Item_Data.GetListByDropId(dropCondictionInfo.DropID);
    }

    private void additemPVE_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      if (!(Form1.Lang == "eng"))
        return;
      this.simpleButton1.Text = "Quick Add";
      this.groupControl1.Text = "Info";
      this.simpleButton4.Text = "Add";
      this.simpleButton5.Text = "Save";
      this.simpleButton6.Text = "Close";
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Drop_Item_Info dropItemInfo = new Drop_Item_Info();
        dropItemInfo.DropId = this.m_id;
        dropItemInfo.ItemId = num1;
        dropItemInfo.IsTips = false;
        dropItemInfo.IsLogs = false;
        dropItemInfo.BeginData = 1;
        dropItemInfo.EndData = 1;
        dropItemInfo.IsBind = true;
        dropItemInfo.Random = 0;
        if (!dropItemInfo.Create())
        {
          int num2 = (int) MessageBox.Show(dropItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInDropByDropID(this.m_id);
      this.gridControl2.DataSource = (object) Drop_Item_Data.GetListByDropId(this.m_id);
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView2.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        Drop_Item_Info dropItemInfo = new Drop_Item_Info(this.gridView2.GetRowCellValue(selectedRows[index], this.ItemId).ToInt(), this.gridView2.GetRowCellValue(selectedRows[index], this.DropId).ToInt());
        if (!dropItemInfo.Delete())
        {
          int num = (int) MessageBox.Show(dropItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInDropByDropID(this.m_id);
      this.gridControl2.DataSource = (object) Drop_Item_Data.GetListByDropId(this.m_id);
    }

    private void simpleButton3_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Drop_Item_Info dropItemInfo = new Drop_Item_Info();
        dropItemInfo.DropId = this.m_id;
        dropItemInfo.ItemId = num1;
        dropItemInfo.IsTips = false;
        dropItemInfo.IsLogs = false;
        dropItemInfo.BeginData = 1;
        dropItemInfo.EndData = 1;
        dropItemInfo.IsBind = this.checkBox1.Checked;
        dropItemInfo.Random = this.txtDropID.Text.ToInt();
        dropItemInfo.ValueDate = this.textEdit1.Text.ToInt();
        if (!dropItemInfo.Create())
        {
          int num2 = (int) MessageBox.Show(dropItemInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInDropByDropID(this.m_id);
      this.gridControl2.DataSource = (object) Drop_Item_Data.GetListByDropId(this.m_id);
    }

    private void simpleButton4_Click(object sender, EventArgs e) => this.groupControl1.Enabled = true;

    private void simpleButton6_Click(object sender, EventArgs e) => this.Close();

    private void simpleButton5_Click(object sender, EventArgs e)
    {
      for (int rowHandle = 0; rowHandle < this.gridView2.RowCount; ++rowHandle)
      {
        int _TemplateID = this.gridView2.GetRowCellValue(rowHandle, this.ItemId).ToInt();
        int _DropID = this.gridView2.GetRowCellValue(rowHandle, this.DropId).ToInt();
        int num1 = this.gridView2.GetRowCellValue(rowHandle, this.ValueDate).ToInt();
        bool rowCellValue = (bool) this.gridView2.GetRowCellValue(rowHandle, this.IsBind);
        int num2 = this.gridView2.GetRowCellValue(rowHandle, this.Random).ToInt();
        Drop_Item_Info dropItemInfo = new Drop_Item_Info(_TemplateID, _DropID);
        dropItemInfo.ValueDate = num1;
        dropItemInfo.IsBind = rowCellValue;
        dropItemInfo.Random = num2;
        dropItemInfo.BeginData = (int) this.gridView2.GetRowCellValue(rowHandle, this.BeginData);
        dropItemInfo.EndData = (int) this.gridView2.GetRowCellValue(rowHandle, this.EndData);
        if (!dropItemInfo.Update())
        {
          int num3 = (int) MessageBox.Show(dropItemInfo.Message);
        }
      }
      this.gridControl2.DataSource = (object) Drop_Item_Data.GetListByDropId(this.m_id);
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.gridControl2 = new GridControl();
      this.gridView2 = new GridView();
      this.Ten = new GridColumn();
      this.DropId = new GridColumn();
      this.ItemId = new GridColumn();
      this.ValueDate = new GridColumn();
      this.IsBind = new GridColumn();
      this.Random = new GridColumn();
      this.BeginData = new GridColumn();
      this.EndData = new GridColumn();
      this.simpleButton1 = new SimpleButton();
      this.simpleButton2 = new SimpleButton();
      this.simpleButton3 = new SimpleButton();
      this.checkBox1 = new CheckBox();
      this.label1 = new Label();
      this.txtDropID = new TextEdit();
      this.groupControl1 = new GroupControl();
      this.label2 = new Label();
      this.textEdit1 = new TextEdit();
      this.simpleButton4 = new SimpleButton();
      this.simpleButton5 = new SimpleButton();
      this.simpleButton6 = new SimpleButton();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.gridControl2.BeginInit();
      this.gridView2.BeginInit();
      this.txtDropID.Properties.BeginInit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.textEdit1.Properties.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Location = new Point(12, 12);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(301, 449);
      this.gridControl1.TabIndex = 0;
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
      this.gridControl2.Location = new Point(480, 12);
      this.gridControl2.MainView = (BaseView) this.gridView2;
      this.gridControl2.Name = "gridControl2";
      this.gridControl2.Size = new Size(688, 421);
      this.gridControl2.TabIndex = 1;
      this.gridControl2.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView2
      });
      this.gridView2.Columns.AddRange(new GridColumn[8]
      {
        this.Ten,
        this.DropId,
        this.ItemId,
        this.ValueDate,
        this.IsBind,
        this.Random,
        this.BeginData,
        this.EndData
      });
      this.gridView2.GridControl = this.gridControl2;
      this.gridView2.Name = "gridView2";
      this.gridView2.OptionsSelection.MultiSelect = true;
      this.gridView2.OptionsView.ShowAutoFilterRow = true;
      this.Ten.Caption = "Name";
      this.Ten.FieldName = "Ten";
      this.Ten.Name = "Ten";
      this.Ten.Visible = true;
      this.Ten.VisibleIndex = 1;
      this.Ten.Width = 561;
      this.DropId.Caption = "DropId";
      this.DropId.FieldName = "DropId";
      this.DropId.Name = "DropId";
      this.DropId.Visible = true;
      this.DropId.VisibleIndex = 0;
      this.DropId.Width = 112;
      this.ItemId.Caption = "ItemId";
      this.ItemId.FieldName = "ItemId";
      this.ItemId.Name = "ItemId";
      this.ItemId.Visible = true;
      this.ItemId.VisibleIndex = 2;
      this.ItemId.Width = 64;
      this.ValueDate.Caption = "ValueDate";
      this.ValueDate.FieldName = "ValueDate";
      this.ValueDate.Name = "ValueDate";
      this.ValueDate.Visible = true;
      this.ValueDate.VisibleIndex = 4;
      this.ValueDate.Width = 91;
      this.IsBind.Caption = "IsBind";
      this.IsBind.FieldName = "IsBind";
      this.IsBind.Name = "IsBind";
      this.IsBind.Visible = true;
      this.IsBind.VisibleIndex = 3;
      this.IsBind.Width = 89;
      this.Random.Caption = "Random";
      this.Random.FieldName = "Random";
      this.Random.Name = "Random";
      this.Random.Visible = true;
      this.Random.VisibleIndex = 5;
      this.Random.Width = 76;
      this.BeginData.Caption = "BeginData";
      this.BeginData.FieldName = "BeginData";
      this.BeginData.Name = "BeginData";
      this.BeginData.Visible = true;
      this.BeginData.VisibleIndex = 6;
      this.BeginData.Width = 98;
      this.EndData.Caption = "EndData";
      this.EndData.FieldName = "EndData";
      this.EndData.Name = "EndData";
      this.EndData.Visible = true;
      this.EndData.VisibleIndex = 7;
      this.EndData.Width = 65;
      this.simpleButton1.Location = new Point(355, 27);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 2;
      this.simpleButton1.Text = "Adição Rápida";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.simpleButton2.Location = new Point(355, 287);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 3;
      this.simpleButton2.Text = "<<<<";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.simpleButton3.Location = new Point(36, 116);
      this.simpleButton3.Name = "simpleButton3";
      this.simpleButton3.Size = new Size(75, 23);
      this.simpleButton3.TabIndex = 4;
      this.simpleButton3.Text = ">>>>";
      this.simpleButton3.Click += new EventHandler(this.simpleButton3_Click);
      this.checkBox1.AutoSize = true;
      this.checkBox1.Location = new Point(17, 32);
      this.checkBox1.Name = "checkBox1";
      this.checkBox1.Size = new Size(55, 17);
      this.checkBox1.TabIndex = 5;
      this.checkBox1.Text = "IsBind";
      this.checkBox1.UseVisualStyleBackColor = true;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(14, 58);
      this.label1.Name = "label1";
      this.label1.Size = new Size(46, 13);
      this.label1.TabIndex = 6;
      this.label1.Text = "Random";
      this.txtDropID.EditValue = (object) "0";
      this.txtDropID.Location = new Point(67, 55);
      this.txtDropID.Name = "txtDropID";
      this.txtDropID.Size = new Size(65, 20);
      this.txtDropID.TabIndex = 7;
      this.groupControl1.Controls.Add((Control) this.label2);
      this.groupControl1.Controls.Add((Control) this.textEdit1);
      this.groupControl1.Controls.Add((Control) this.label1);
      this.groupControl1.Controls.Add((Control) this.txtDropID);
      this.groupControl1.Controls.Add((Control) this.simpleButton3);
      this.groupControl1.Controls.Add((Control) this.checkBox1);
      this.groupControl1.Enabled = false;
      this.groupControl1.Location = new Point(319, 95);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(155, 168);
      this.groupControl1.TabIndex = 8;
      this.groupControl1.Text = "Informações";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(5, 93);
      this.label2.Name = "label2";
      this.label2.Size = new Size(56, 13);
      this.label2.TabIndex = 8;
      this.label2.Text = "ValueData";
      this.textEdit1.EditValue = (object) "0";
      this.textEdit1.Location = new Point(67, 90);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Size = new Size(65, 20);
      this.textEdit1.TabIndex = 9;
      this.simpleButton4.Location = new Point(355, 66);
      this.simpleButton4.Name = "simpleButton4";
      this.simpleButton4.Size = new Size(75, 23);
      this.simpleButton4.TabIndex = 9;
      this.simpleButton4.Text = "Adicionar";
      this.simpleButton4.Click += new EventHandler(this.simpleButton4_Click);
      this.simpleButton5.Location = new Point(867, 439);
      this.simpleButton5.Name = "simpleButton5";
      this.simpleButton5.Size = new Size(75, 23);
      this.simpleButton5.TabIndex = 10;
      this.simpleButton5.Text = "Salvar";
      this.simpleButton5.Click += new EventHandler(this.simpleButton5_Click);
      this.simpleButton6.Location = new Point(948, 438);
      this.simpleButton6.Name = "simpleButton6";
      this.simpleButton6.Size = new Size(75, 23);
      this.simpleButton6.TabIndex = 11;
      this.simpleButton6.Text = "Sair";
      this.simpleButton6.Click += new EventHandler(this.simpleButton6_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1180, 473);
      this.Controls.Add((Control) this.simpleButton6);
      this.Controls.Add((Control) this.simpleButton5);
      this.Controls.Add((Control) this.simpleButton4);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.simpleButton2);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.gridControl2);
      this.Controls.Add((Control) this.gridControl1);
      this.Text = nameof (additemPVE);
      this.Load += new EventHandler(this.additemPVE_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.gridControl2.EndInit();
      this.gridView2.EndInit();
      this.txtDropID.Properties.EndInit();
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.textEdit1.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
