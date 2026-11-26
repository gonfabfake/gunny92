// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.FrmActive_Award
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
  public class FrmActive_Award : XtraForm
  {
    private int _mActiveID;
    private IContainer components = (IContainer) null;
    private GridView gridView2;
    private GridColumn ID;
    private GridColumn ActiveID;
    private GridColumn ItemID;
    private GridColumn Count;
    private GridColumn ValidDate;
    private GridColumn StrengthenLevel;
    private GridColumn AttackCompose;
    private GridColumn DefendCompose;
    private GridColumn LuckCompose;
    private GridColumn AgilityCompose;
    private GridColumn Gold;
    private GridColumn Money;
    private GridControl gridControl2;
    private SimpleButton simpleButton2;
    private GridColumn Name;
    private SimpleButton simpleButton1;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn TemplateID;
    private SimpleButton simpleButton5;
    private SimpleButton simpleButton4;
    private GroupControl groupControl1;
    private Label label2;
    private TextEdit textEdit1;
    private Label label1;
    private TextEdit txtDropID;
    private SimpleButton simpleButton3;
    private SimpleButton simpleButton6;
    private Label label10;
    private TextEdit textEdit8;
    private Label label9;
    private TextEdit textEdit7;
    private Label label8;
    private TextEdit textEdit6;
    private Label label7;
    private TextEdit textEdit5;
    private Label label5;
    private TextEdit textEdit4;
    private Label label4;
    private TextEdit textEdit3;
    private Label label3;
    private TextEdit textEdit2;

    public FrmActive_Award() => this.InitializeComponent();

    public FrmActive_Award(int ID)
    {
      this.InitializeComponent();
      this._mActiveID = ID;
    }

    private void FrmActive_Award_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInActiveAwardByActiveID(this._mActiveID);
      this.gridControl2.DataSource = (object) Active_Award_Data30.GetListByActiveID(this._mActiveID);
      if (!(Form1.Lang == "eng"))
        return;
      this.simpleButton5.Text = "Save";
      this.simpleButton4.Text = "Add";
      this.groupControl1.Text = "Info";
      this.label10.Text = "Coin";
      this.label8.Text = "Luck";
      this.label7.Text = "Agility";
      this.label5.Text = "Defend";
      this.label4.Text = "Attack";
      this.label3.Text = "Streng";
      this.label1.Text = "Count";
      this.simpleButton6.Text = "Close";
      this.label2.Text = "ValidDate";
      this.simpleButton1.Text = "Quick Add";
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Active_Award_Info30 activeAwardInfo30 = new Active_Award_Info30();
        activeAwardInfo30.ActiveID = this._mActiveID;
        activeAwardInfo30.ItemID = num1;
        if (!activeAwardInfo30.Create())
        {
          int num2 = (int) MessageBox.Show(activeAwardInfo30.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInActiveAwardByActiveID(this._mActiveID);
      this.gridControl2.DataSource = (object) Active_Award_Data30.GetListByActiveID(this._mActiveID);
    }

    private void simpleButton4_Click(object sender, EventArgs e) => this.groupControl1.Enabled = true;

    private void simpleButton3_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Active_Award_Info30 activeAwardInfo30 = new Active_Award_Info30();
        activeAwardInfo30.ActiveID = this._mActiveID;
        activeAwardInfo30.ItemID = num1;
        activeAwardInfo30.Count = this.txtDropID.Text.ToInt();
        activeAwardInfo30.ValidDate = this.textEdit1.Text.ToInt();
        activeAwardInfo30.StrengthenLevel = this.textEdit2.Text.ToInt();
        activeAwardInfo30.AttackCompose = this.textEdit3.Text.ToInt();
        activeAwardInfo30.DefendCompose = this.textEdit4.Text.ToInt();
        activeAwardInfo30.AgilityCompose = this.textEdit5.Text.ToInt();
        activeAwardInfo30.LuckCompose = this.textEdit6.Text.ToInt();
        activeAwardInfo30.Gold = this.textEdit7.Text.ToInt();
        activeAwardInfo30.Money = this.textEdit8.Text.ToInt();
        if (!activeAwardInfo30.Create())
        {
          int num2 = (int) MessageBox.Show(activeAwardInfo30.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInActiveAwardByActiveID(this._mActiveID);
      this.gridControl2.DataSource = (object) Active_Award_Data30.GetListByActiveID(this._mActiveID);
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView2.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        Active_Award_Info30 activeAwardInfo30 = new Active_Award_Info30(this.gridView2.GetRowCellValue(selectedRows[index], this.ID).ToInt());
        if (!activeAwardInfo30.Delete())
        {
          int num = (int) MessageBox.Show(activeAwardInfo30.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInActiveAwardByActiveID(this._mActiveID);
      this.gridControl2.DataSource = (object) Active_Award_Data30.GetListByActiveID(this._mActiveID);
    }

    private void simpleButton6_Click(object sender, EventArgs e) => this.Close();

    private void simpleButton5_Click(object sender, EventArgs e)
    {
      for (int rowHandle = 0; rowHandle < this.gridView2.RowCount; ++rowHandle)
      {
        Active_Award_Info30 activeAwardInfo30 = new Active_Award_Info30(this.gridView2.GetRowCellValue(rowHandle, this.ID).ToInt());
        activeAwardInfo30.ItemID = this.gridView2.GetRowCellValue(rowHandle, this.ItemID).ToInt();
        activeAwardInfo30.Count = this.gridView2.GetRowCellValue(rowHandle, this.Count).ToInt();
        activeAwardInfo30.ValidDate = this.gridView2.GetRowCellValue(rowHandle, this.ValidDate).ToInt();
        activeAwardInfo30.StrengthenLevel = this.gridView2.GetRowCellValue(rowHandle, this.StrengthenLevel).ToInt();
        activeAwardInfo30.AttackCompose = this.gridView2.GetRowCellValue(rowHandle, this.AttackCompose).ToInt();
        activeAwardInfo30.DefendCompose = this.gridView2.GetRowCellValue(rowHandle, this.DefendCompose).ToInt();
        activeAwardInfo30.AgilityCompose = this.gridView2.GetRowCellValue(rowHandle, this.AgilityCompose).ToInt();
        activeAwardInfo30.LuckCompose = this.gridView2.GetRowCellValue(rowHandle, this.LuckCompose).ToInt();
        activeAwardInfo30.Gold = this.gridView2.GetRowCellValue(rowHandle, this.Gold).ToInt();
        activeAwardInfo30.Money = this.gridView2.GetRowCellValue(rowHandle, this.Money).ToInt();
        if (!activeAwardInfo30.Update())
        {
          int num = (int) MessageBox.Show(activeAwardInfo30.Message);
        }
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
      this.gridView2 = new GridView();
      this.ID = new GridColumn();
      this.ActiveID = new GridColumn();
      this.ItemID = new GridColumn();
      this.Count = new GridColumn();
      this.ValidDate = new GridColumn();
      this.StrengthenLevel = new GridColumn();
      this.AttackCompose = new GridColumn();
      this.DefendCompose = new GridColumn();
      this.LuckCompose = new GridColumn();
      this.AgilityCompose = new GridColumn();
      this.Gold = new GridColumn();
      this.Money = new GridColumn();
      this.gridControl2 = new GridControl();
      this.simpleButton2 = new SimpleButton();
      this.Name = new GridColumn();
      this.simpleButton1 = new SimpleButton();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.TemplateID = new GridColumn();
      this.simpleButton5 = new SimpleButton();
      this.simpleButton4 = new SimpleButton();
      this.groupControl1 = new GroupControl();
      this.label10 = new Label();
      this.textEdit8 = new TextEdit();
      this.label9 = new Label();
      this.textEdit7 = new TextEdit();
      this.label8 = new Label();
      this.textEdit6 = new TextEdit();
      this.label7 = new Label();
      this.textEdit5 = new TextEdit();
      this.label5 = new Label();
      this.textEdit4 = new TextEdit();
      this.label4 = new Label();
      this.textEdit3 = new TextEdit();
      this.label3 = new Label();
      this.textEdit2 = new TextEdit();
      this.label2 = new Label();
      this.textEdit1 = new TextEdit();
      this.label1 = new Label();
      this.txtDropID = new TextEdit();
      this.simpleButton3 = new SimpleButton();
      this.simpleButton6 = new SimpleButton();
      this.gridView2.BeginInit();
      this.gridControl2.BeginInit();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.textEdit8.Properties.BeginInit();
      this.textEdit7.Properties.BeginInit();
      this.textEdit6.Properties.BeginInit();
      this.textEdit5.Properties.BeginInit();
      this.textEdit4.Properties.BeginInit();
      this.textEdit3.Properties.BeginInit();
      this.textEdit2.Properties.BeginInit();
      this.textEdit1.Properties.BeginInit();
      this.txtDropID.Properties.BeginInit();
      this.SuspendLayout();
      this.gridView2.Columns.AddRange(new GridColumn[12]
      {
        this.ID,
        this.ActiveID,
        this.ItemID,
        this.Count,
        this.ValidDate,
        this.StrengthenLevel,
        this.AttackCompose,
        this.DefendCompose,
        this.LuckCompose,
        this.AgilityCompose,
        this.Gold,
        this.Money
      });
      this.gridView2.GridControl = this.gridControl2;
      this.gridView2.Name = "gridView2";
      this.gridView2.OptionsSelection.MultiSelect = true;
      this.gridView2.OptionsView.ShowAutoFilterRow = true;
      this.ID.Caption = "ID";
      this.ID.FieldName = "ID";
      this.ID.Name = "ID";
      this.ID.Visible = true;
      this.ID.VisibleIndex = 0;
      this.ActiveID.Caption = "ActiveID";
      this.ActiveID.FieldName = "ActiveID";
      this.ActiveID.Name = "ActiveID";
      this.ActiveID.Visible = true;
      this.ActiveID.VisibleIndex = 1;
      this.ItemID.Caption = "ItemID";
      this.ItemID.FieldName = "ItemID";
      this.ItemID.Name = "ItemID";
      this.ItemID.Visible = true;
      this.ItemID.VisibleIndex = 2;
      this.Count.Caption = "Count";
      this.Count.FieldName = "Count";
      this.Count.Name = "Count";
      this.Count.Visible = true;
      this.Count.VisibleIndex = 3;
      this.ValidDate.Caption = "ValidDate";
      this.ValidDate.FieldName = "ValidDate";
      this.ValidDate.Name = "ValidDate";
      this.ValidDate.Visible = true;
      this.ValidDate.VisibleIndex = 4;
      this.StrengthenLevel.Caption = "StrengthenLevel";
      this.StrengthenLevel.FieldName = "StrengthenLevel";
      this.StrengthenLevel.Name = "StrengthenLevel";
      this.StrengthenLevel.Visible = true;
      this.StrengthenLevel.VisibleIndex = 5;
      this.AttackCompose.Caption = "AttackCompose";
      this.AttackCompose.FieldName = "AttackCompose";
      this.AttackCompose.Name = "AttackCompose";
      this.AttackCompose.Visible = true;
      this.AttackCompose.VisibleIndex = 8;
      this.DefendCompose.Caption = "DefendCompose";
      this.DefendCompose.FieldName = "DefendCompose";
      this.DefendCompose.Name = "DefendCompose";
      this.DefendCompose.Visible = true;
      this.DefendCompose.VisibleIndex = 6;
      this.LuckCompose.Caption = "LuckCompose";
      this.LuckCompose.FieldName = "LuckCompose";
      this.LuckCompose.Name = "LuckCompose";
      this.LuckCompose.Visible = true;
      this.LuckCompose.VisibleIndex = 7;
      this.AgilityCompose.Caption = "AgilityCompose";
      this.AgilityCompose.FieldName = "AgilityCompose";
      this.AgilityCompose.Name = "AgilityCompose";
      this.AgilityCompose.Visible = true;
      this.AgilityCompose.VisibleIndex = 9;
      this.Gold.Caption = "Gold";
      this.Gold.FieldName = "Gold";
      this.Gold.Name = "Gold";
      this.Gold.Visible = true;
      this.Gold.VisibleIndex = 10;
      this.Money.Caption = "Money";
      this.Money.FieldName = "Money";
      this.Money.Name = "Money";
      this.Money.Visible = true;
      this.Money.VisibleIndex = 11;
      this.gridControl2.Location = new Point(469, 12);
      this.gridControl2.MainView = (BaseView) this.gridView2;
      this.gridControl2.Name = "gridControl2";
      this.gridControl2.Size = new Size(593, 449);
      this.gridControl2.TabIndex = 21;
      this.gridControl2.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView2
      });
      this.simpleButton2.Location = new Point(344, 438);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 23;
      this.simpleButton2.Text = "<<<<";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 948;
      this.simpleButton1.Location = new Point(344, 27);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 22;
      this.simpleButton1.Text = "Adição Rápida";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.gridControl1.Location = new Point(1, 12);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(301, 449);
      this.gridControl1.TabIndex = 20;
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
      this.simpleButton5.Location = new Point(906, 473);
      this.simpleButton5.Name = "simpleButton5";
      this.simpleButton5.Size = new Size(75, 23);
      this.simpleButton5.TabIndex = 26;
      this.simpleButton5.Text = "Salvar";
      this.simpleButton5.Click += new EventHandler(this.simpleButton5_Click);
      this.simpleButton4.Location = new Point(344, 66);
      this.simpleButton4.Name = "simpleButton4";
      this.simpleButton4.Size = new Size(75, 23);
      this.simpleButton4.TabIndex = 25;
      this.simpleButton4.Text = "Adicionar";
      this.simpleButton4.Click += new EventHandler(this.simpleButton4_Click);
      this.groupControl1.Controls.Add((Control) this.label10);
      this.groupControl1.Controls.Add((Control) this.textEdit8);
      this.groupControl1.Controls.Add((Control) this.label9);
      this.groupControl1.Controls.Add((Control) this.textEdit7);
      this.groupControl1.Controls.Add((Control) this.label8);
      this.groupControl1.Controls.Add((Control) this.textEdit6);
      this.groupControl1.Controls.Add((Control) this.label7);
      this.groupControl1.Controls.Add((Control) this.textEdit5);
      this.groupControl1.Controls.Add((Control) this.label5);
      this.groupControl1.Controls.Add((Control) this.textEdit4);
      this.groupControl1.Controls.Add((Control) this.label4);
      this.groupControl1.Controls.Add((Control) this.textEdit3);
      this.groupControl1.Controls.Add((Control) this.label3);
      this.groupControl1.Controls.Add((Control) this.textEdit2);
      this.groupControl1.Controls.Add((Control) this.label2);
      this.groupControl1.Controls.Add((Control) this.textEdit1);
      this.groupControl1.Controls.Add((Control) this.label1);
      this.groupControl1.Controls.Add((Control) this.txtDropID);
      this.groupControl1.Controls.Add((Control) this.simpleButton3);
      this.groupControl1.Enabled = false;
      this.groupControl1.Location = new Point(308, 95);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(155, 327);
      this.groupControl1.TabIndex = 24;
      this.groupControl1.Text = "Informações";
      this.label10.AutoSize = true;
      this.label10.Location = new Point(37, 247);
      this.label10.Name = "label10";
      this.label10.Size = new Size(19, 13);
      this.label10.TabIndex = 23;
      this.label10.Text = "Xu";
      this.textEdit8.EditValue = (object) "0";
      this.textEdit8.Location = new Point(65, 244);
      this.textEdit8.Name = "textEdit8";
      this.textEdit8.Size = new Size(65, 20);
      this.textEdit8.TabIndex = 24;
      this.label9.AutoSize = true;
      this.label9.Location = new Point(28, 221);
      this.label9.Name = "label9";
      this.label9.Size = new Size(28, 13);
      this.label9.TabIndex = 21;
      this.label9.Text = "Gold";
      this.textEdit7.EditValue = (object) "0";
      this.textEdit7.Location = new Point(65, 218);
      this.textEdit7.Name = "textEdit7";
      this.textEdit7.Size = new Size(65, 20);
      this.textEdit7.TabIndex = 22;
      this.label8.AutoSize = true;
      this.label8.Location = new Point(17, 195);
      this.label8.Name = "label8";
      this.label8.Size = new Size(39, 13);
      this.label8.TabIndex = 19;
      this.label8.Text = "Sorte";
      this.textEdit6.EditValue = (object) "0";
      this.textEdit6.Location = new Point(65, 192);
      this.textEdit6.Name = "textEdit6";
      this.textEdit6.Size = new Size(65, 20);
      this.textEdit6.TabIndex = 20;
      this.label7.AutoSize = true;
      this.label7.Location = new Point(12, 169);
      this.label7.Name = "label7";
      this.label7.Size = new Size(48, 13);
      this.label7.TabIndex = 17;
      this.label7.Text = "Agilidade";
      this.textEdit5.EditValue = (object) "0";
      this.textEdit5.Location = new Point(65, 166);
      this.textEdit5.Name = "textEdit5";
      this.textEdit5.Size = new Size(65, 20);
      this.textEdit5.TabIndex = 18;
      this.label5.AutoSize = true;
      this.label5.Location = new Point(19, 143);
      this.label5.Name = "label5";
      this.label5.Size = new Size(25, 13);
      this.label5.TabIndex = 14;
      this.label5.Text = "Defesa";
      this.textEdit4.EditValue = (object) "0";
      this.textEdit4.Location = new Point(65, 140);
      this.textEdit4.Name = "textEdit4";
      this.textEdit4.Size = new Size(65, 20);
      this.textEdit4.TabIndex = 15;
      this.label4.AutoSize = true;
      this.label4.Location = new Point(24, 117);
      this.label4.Name = "label4";
      this.label4.Size = new Size(32, 13);
      this.label4.TabIndex = 12;
      this.label4.Text = "Ataque";
      this.textEdit3.EditValue = (object) "0";
      this.textEdit3.Location = new Point(65, 114);
      this.textEdit3.Name = "textEdit3";
      this.textEdit3.Size = new Size(65, 20);
      this.textEdit3.TabIndex = 13;
      this.label3.AutoSize = true;
      this.label3.Location = new Point(13, 92);
      this.label3.Name = "label3";
      this.label3.Size = new Size(36, 13);
      this.label3.TabIndex = 10;
      this.label3.Text = "Aprim.";
      this.textEdit2.EditValue = (object) "0";
      this.textEdit2.Location = new Point(65, 89);
      this.textEdit2.Name = "textEdit2";
      this.textEdit2.Size = new Size(65, 20);
      this.textEdit2.TabIndex = 11;
      this.label2.AutoSize = true;
      this.label2.Location = new Point(12, 66);
      this.label2.Name = "label2";
      this.label2.Size = new Size(32, 13);
      this.label2.TabIndex = 8;
      this.label2.Text = "Data";
      this.textEdit1.EditValue = (object) "0";
      this.textEdit1.Location = new Point(65, 63);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Size = new Size(65, 20);
      this.textEdit1.TabIndex = 9;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(12, 40);
      this.label1.Name = "label1";
      this.label1.Size = new Size(44, 13);
      this.label1.TabIndex = 6;
      this.label1.Text = "Qtd.";
      this.txtDropID.EditValue = (object) "0";
      this.txtDropID.Location = new Point(65, 37);
      this.txtDropID.Name = "txtDropID";
      this.txtDropID.Size = new Size(65, 20);
      this.txtDropID.TabIndex = 7;
      this.simpleButton3.Location = new Point(36, 276);
      this.simpleButton3.Name = "simpleButton3";
      this.simpleButton3.Size = new Size(75, 23);
      this.simpleButton3.TabIndex = 4;
      this.simpleButton3.Text = ">>>>";
      this.simpleButton3.Click += new EventHandler(this.simpleButton3_Click);
      this.simpleButton6.Location = new Point(987, 472);
      this.simpleButton6.Name = "simpleButton6";
      this.simpleButton6.Size = new Size(75, 23);
      this.simpleButton6.TabIndex = 27;
      this.simpleButton6.Text = "Sair";
      this.simpleButton6.Click += new EventHandler(this.simpleButton6_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1074, 507);
      this.Controls.Add((Control) this.simpleButton2);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.simpleButton5);
      this.Controls.Add((Control) this.simpleButton4);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.gridControl2);
      this.Controls.Add((Control) this.simpleButton6);
      this.Text = nameof (FrmActive_Award);
      this.Load += new EventHandler(this.FrmActive_Award_Load);
      this.gridView2.EndInit();
      this.gridControl2.EndInit();
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.textEdit8.Properties.EndInit();
      this.textEdit7.Properties.EndInit();
      this.textEdit6.Properties.EndInit();
      this.textEdit5.Properties.EndInit();
      this.textEdit4.Properties.EndInit();
      this.textEdit3.Properties.EndInit();
      this.textEdit2.Properties.EndInit();
      this.textEdit1.Properties.EndInit();
      this.txtDropID.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
