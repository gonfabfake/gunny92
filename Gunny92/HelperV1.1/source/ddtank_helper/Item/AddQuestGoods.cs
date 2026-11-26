// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.AddQuestGoods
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
  public class AddQuestGoods : XtraForm
  {
    private int m_id;
    private IContainer components = (IContainer) null;
    private CheckBox checkBox1;
    private SimpleButton simpleButton5;
    private SimpleButton simpleButton3;
    private SimpleButton simpleButton4;
    private GroupControl groupControl1;
    private Label label2;
    private TextEdit textEdit1;
    private Label label1;
    private TextEdit txtDropID;
    private SimpleButton simpleButton2;
    private SimpleButton simpleButton1;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn TemplateID;
    private GridColumn Name;
    private GridControl gridControl2;
    private GridView gridView2;
    private GridColumn RewardItemID;
    private GridColumn RewardItemValid;
    private GridColumn IsBind;
    private SimpleButton simpleButton6;
    private GridColumn RewardItemCount1;
    private GridColumn QuestID;

    public AddQuestGoods() => this.InitializeComponent();

    public AddQuestGoods(int _ID)
    {
      this.InitializeComponent();
      this.m_id = _ID;
    }

    private void AddQuestGoods_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      if (!(Form1.Lang == "eng"))
        return;
      this.simpleButton5.Text = "Save";
      this.simpleButton4.Text = "Add";
      this.groupControl1.Text = "Info";
      this.label2.Text = "Validay";
      this.label1.Text = "Count";
      this.simpleButton1.Text = "Quick add";
    }

    public void LoadInfo()
    {
      Quest_Goods_Info questGoodsInfo = new Quest_Goods_Info(this.m_id);
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInDropByDropID(questGoodsInfo.QuestID);
      this.gridControl2.DataSource = (object) Quest_Goods_Data.GetListByQuestID(questGoodsInfo.QuestID);
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Quest_Goods_Info questGoodsInfo1 = new Quest_Goods_Info();
        questGoodsInfo1.QuestID = this.m_id;
        questGoodsInfo1.IsBind = true;
        questGoodsInfo1.IsCount = true;
        questGoodsInfo1.RewardItemID = num1;
        questGoodsInfo1.RewardItemValid = 0;
        Quest_Goods_Info questGoodsInfo2 = questGoodsInfo1;
        Quest_Goods_Info questGoodsInfo3 = questGoodsInfo1;
        Quest_Goods_Info questGoodsInfo4 = questGoodsInfo1;
        Quest_Goods_Info questGoodsInfo5 = questGoodsInfo1;
        questGoodsInfo1.RewardItemCount5 = 1;
        questGoodsInfo5.RewardItemCount4 = 1;
        questGoodsInfo4.RewardItemCount3 = 1;
        questGoodsInfo3.RewardItemCount2 = 1;
        questGoodsInfo2.RewardItemCount1 = 1;
        if (!questGoodsInfo1.Create())
        {
          int num2 = (int) MessageBox.Show(questGoodsInfo1.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInQuestGoodsByQuestID(this.m_id);
      this.gridControl2.DataSource = (object) Quest_Goods_Data.GetListByQuestID(this.m_id);
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      int[] selectedRows = this.gridView2.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        Quest_Goods_Info questGoodsInfo = new Quest_Goods_Info(this.gridView2.GetRowCellValue(selectedRows[index], this.RewardItemID).ToInt(), this.gridView2.GetRowCellValue(selectedRows[index], this.QuestID).ToInt());
        if (!questGoodsInfo.Delete())
        {
          int num = (int) MessageBox.Show(questGoodsInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInQuestGoodsByQuestID(this.m_id);
      this.gridControl2.DataSource = (object) Quest_Goods_Data.GetListByQuestID(this.m_id);
    }

    private void simpleButton4_Click(object sender, EventArgs e) => this.groupControl1.Enabled = true;

    private void simpleButton3_Click(object sender, EventArgs e)
    {
      this.groupControl1.Enabled = false;
      int[] selectedRows = this.gridView1.GetSelectedRows();
      for (int index = 0; (long) index < selectedRows.LongLength; ++index)
      {
        int num1 = this.gridView1.GetRowCellValue(selectedRows[index], this.TemplateID).ToInt();
        Quest_Goods_Info questGoodsInfo = new Quest_Goods_Info()
        {
          QuestID = this.m_id,
          IsBind = this.checkBox1.Checked,
          IsCount = true,
          RewardItemID = num1,
          RewardItemValid = this.textEdit1.Text.ToInt()
        };
        questGoodsInfo.RewardItemCount1 = questGoodsInfo.RewardItemCount2 = questGoodsInfo.RewardItemCount3 = questGoodsInfo.RewardItemCount4 = questGoodsInfo.RewardItemCount5 = this.txtDropID.Text.ToInt();
        if (!questGoodsInfo.Create())
        {
          int num2 = (int) MessageBox.Show(questGoodsInfo.Message);
        }
      }
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetListNotInQuestGoodsByQuestID(this.m_id);
      this.gridControl2.DataSource = (object) Quest_Goods_Data.GetListByQuestID(this.m_id);
    }

    private void simpleButton6_Click(object sender, EventArgs e) => this.Close();

    private void simpleButton5_Click(object sender, EventArgs e)
    {
      for (int rowHandle = 0; rowHandle < this.gridView2.RowCount; ++rowHandle)
      {
        int _ItemID = this.gridView2.GetRowCellValue(rowHandle, this.RewardItemID).ToInt();
        int _QuestID = this.gridView2.GetRowCellValue(rowHandle, this.QuestID).ToInt();
        int num1 = this.gridView2.GetRowCellValue(rowHandle, this.RewardItemValid).ToInt();
        bool rowCellValue = (bool) this.gridView2.GetRowCellValue(rowHandle, this.IsBind);
        int num2 = this.gridView2.GetRowCellValue(rowHandle, this.RewardItemCount1).ToInt();
        Quest_Goods_Info questGoodsInfo = new Quest_Goods_Info(_ItemID, _QuestID)
        {
          IsBind = rowCellValue,
          RewardItemValid = num1
        };
        questGoodsInfo.RewardItemCount1 = questGoodsInfo.RewardItemCount3 = questGoodsInfo.RewardItemCount2 = questGoodsInfo.RewardItemCount4 = questGoodsInfo.RewardItemCount5 = num2;
        if (!questGoodsInfo.Update())
        {
          int num3 = (int) MessageBox.Show(questGoodsInfo.Message);
        }
      }
      this.gridControl2.DataSource = (object) Quest_Goods_Data.GetListByQuestID(this.m_id);
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.checkBox1 = new CheckBox();
      this.simpleButton5 = new SimpleButton();
      this.simpleButton3 = new SimpleButton();
      this.simpleButton4 = new SimpleButton();
      this.groupControl1 = new GroupControl();
      this.label2 = new Label();
      this.textEdit1 = new TextEdit();
      this.label1 = new Label();
      this.txtDropID = new TextEdit();
      this.simpleButton2 = new SimpleButton();
      this.simpleButton1 = new SimpleButton();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.TemplateID = new GridColumn();
      this.Name = new GridColumn();
      this.gridControl2 = new GridControl();
      this.gridView2 = new GridView();
      this.RewardItemID = new GridColumn();
      this.RewardItemValid = new GridColumn();
      this.IsBind = new GridColumn();
      this.RewardItemCount1 = new GridColumn();
      this.simpleButton6 = new SimpleButton();
      this.QuestID = new GridColumn();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.textEdit1.Properties.BeginInit();
      this.txtDropID.Properties.BeginInit();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.gridControl2.BeginInit();
      this.gridView2.BeginInit();
      this.SuspendLayout();
      this.checkBox1.AutoSize = true;
      this.checkBox1.Location = new Point(17, 32);
      this.checkBox1.Name = "checkBox1";
      this.checkBox1.Size = new Size(55, 17);
      this.checkBox1.TabIndex = 5;
      this.checkBox1.Text = "IsBind";
      this.checkBox1.UseVisualStyleBackColor = true;
      this.simpleButton5.Location = new Point(867, 439);
      this.simpleButton5.Name = "simpleButton5";
      this.simpleButton5.Size = new Size(75, 23);
      this.simpleButton5.TabIndex = 18;
      this.simpleButton5.Text = "Salvar";
      this.simpleButton5.Click += new EventHandler(this.simpleButton5_Click);
      this.simpleButton3.Location = new Point(36, 116);
      this.simpleButton3.Name = "simpleButton3";
      this.simpleButton3.Size = new Size(75, 23);
      this.simpleButton3.TabIndex = 4;
      this.simpleButton3.Text = ">>>>";
      this.simpleButton3.Click += new EventHandler(this.simpleButton3_Click);
      this.simpleButton4.Location = new Point(355, 66);
      this.simpleButton4.Name = "simpleButton4";
      this.simpleButton4.Size = new Size(75, 23);
      this.simpleButton4.TabIndex = 17;
      this.simpleButton4.Text = "Adicionar";
      this.simpleButton4.Click += new EventHandler(this.simpleButton4_Click);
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
      this.groupControl1.TabIndex = 16;
      this.groupControl1.Text = "Informações";
      this.label2.AutoSize = true;
      this.label2.Location = new Point(26, 93);
      this.label2.Name = "label2";
      this.label2.Size = new Size(32, 13);
      this.label2.TabIndex = 8;
      this.label2.Text = "Data";
      this.textEdit1.EditValue = (object) "0";
      this.textEdit1.Location = new Point(67, 90);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Size = new Size(65, 20);
      this.textEdit1.TabIndex = 9;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(14, 58);
      this.label1.Name = "label1";
      this.label1.Size = new Size(44, 13);
      this.label1.TabIndex = 6;
      this.label1.Text = "Qtd.";
      this.txtDropID.EditValue = (object) "0";
      this.txtDropID.Location = new Point(67, 55);
      this.txtDropID.Name = "txtDropID";
      this.txtDropID.Size = new Size(65, 20);
      this.txtDropID.TabIndex = 7;
      this.simpleButton2.Location = new Point(355, 287);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 15;
      this.simpleButton2.Text = "<<<<";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.simpleButton1.Location = new Point(355, 27);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 14;
      this.simpleButton1.Text = "Adição Rápida";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.gridControl1.Location = new Point(12, 12);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(301, 449);
      this.gridControl1.TabIndex = 12;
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
      this.gridControl2.Size = new Size(543, 421);
      this.gridControl2.TabIndex = 13;
      this.gridControl2.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView2
      });
      this.gridView2.Columns.AddRange(new GridColumn[5]
      {
        this.QuestID,
        this.RewardItemID,
        this.RewardItemValid,
        this.IsBind,
        this.RewardItemCount1
      });
      this.gridView2.GridControl = this.gridControl2;
      this.gridView2.Name = "gridView2";
      this.gridView2.OptionsSelection.MultiSelect = true;
      this.gridView2.OptionsView.ShowAutoFilterRow = true;
      this.RewardItemID.Caption = "RewardItemID";
      this.RewardItemID.FieldName = "RewardItemID";
      this.RewardItemID.Name = "RewardItemID";
      this.RewardItemID.Visible = true;
      this.RewardItemID.VisibleIndex = 1;
      this.RewardItemID.Width = 178;
      this.RewardItemValid.Caption = "RewardItemValid";
      this.RewardItemValid.FieldName = "RewardItemValid";
      this.RewardItemValid.Name = "RewardItemValid";
      this.RewardItemValid.Visible = true;
      this.RewardItemValid.VisibleIndex = 3;
      this.RewardItemValid.Width = 212;
      this.IsBind.Caption = "IsBind";
      this.IsBind.FieldName = "IsBind";
      this.IsBind.Name = "IsBind";
      this.IsBind.Visible = true;
      this.IsBind.VisibleIndex = 2;
      this.IsBind.Width = 129;
      this.RewardItemCount1.Caption = "RewardItemCount1";
      this.RewardItemCount1.FieldName = "RewardItemCount1";
      this.RewardItemCount1.Name = "RewardItemCount1";
      this.RewardItemCount1.Visible = true;
      this.RewardItemCount1.VisibleIndex = 4;
      this.RewardItemCount1.Width = 223;
      this.simpleButton6.Location = new Point(948, 438);
      this.simpleButton6.Name = "simpleButton6";
      this.simpleButton6.Size = new Size(75, 23);
      this.simpleButton6.TabIndex = 19;
      this.simpleButton6.Text = "Sair";
      this.simpleButton6.Click += new EventHandler(this.simpleButton6_Click);
      this.QuestID.Caption = "QuestID";
      this.QuestID.FieldName = "QuestID";
      this.QuestID.Name = "QuestID";
      this.QuestID.Visible = true;
      this.QuestID.VisibleIndex = 0;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1033, 469);
      this.Controls.Add((Control) this.simpleButton5);
      this.Controls.Add((Control) this.simpleButton4);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.simpleButton2);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.gridControl2);
      this.Controls.Add((Control) this.simpleButton6);
      this.Text = nameof (AddQuestGoods);
      this.Load += new EventHandler(this.AddQuestGoods_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.textEdit1.Properties.EndInit();
      this.txtDropID.Properties.EndInit();
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.gridControl2.EndInit();
      this.gridView2.EndInit();
      this.ResumeLayout(false);
    }
  }
}
