// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.frmListCode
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
  public class frmListCode : XtraForm
  {
    private int _mActiveID;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn AwardID;
    private GridColumn ActiveID;
    private GridColumn GetDate;
    private GridColumn UserID;
    private GridColumn PullDown;

    public frmListCode() => this.InitializeComponent();

    public frmListCode(int ID)
    {
      this.InitializeComponent();
      this._mActiveID = ID;
    }

    private void frmListCode_Load(object sender, EventArgs e) => this.gridControl1.DataSource = (object) Active_Number_Data30.GetListByActiveID(this._mActiveID);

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
      this.AwardID = new GridColumn();
      this.ActiveID = new GridColumn();
      this.GetDate = new GridColumn();
      this.UserID = new GridColumn();
      this.PullDown = new GridColumn();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 0);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(767, 334);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[5]
      {
        this.AwardID,
        this.ActiveID,
        this.GetDate,
        this.UserID,
        this.PullDown
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.AwardID.Caption = "AwardID";
      this.AwardID.FieldName = "AwardID";
      this.AwardID.Name = "AwardID";
      this.AwardID.Visible = true;
      this.AwardID.VisibleIndex = 1;
      this.AwardID.Width = 488;
      this.ActiveID.Caption = "ActiveID";
      this.ActiveID.FieldName = "ActiveID";
      this.ActiveID.Name = "ActiveID";
      this.ActiveID.Visible = true;
      this.ActiveID.VisibleIndex = 0;
      this.ActiveID.Width = 107;
      this.GetDate.Caption = "GetDate";
      this.GetDate.FieldName = "GetDate";
      this.GetDate.Name = "GetDate";
      this.GetDate.Visible = true;
      this.GetDate.VisibleIndex = 4;
      this.GetDate.Width = 182;
      this.UserID.Caption = "UserID";
      this.UserID.FieldName = "UserID";
      this.UserID.Name = "UserID";
      this.UserID.Visible = true;
      this.UserID.VisibleIndex = 3;
      this.UserID.Width = 306;
      this.PullDown.Caption = "PullDown";
      this.PullDown.FieldName = "PullDown";
      this.PullDown.Name = "PullDown";
      this.PullDown.Visible = true;
      this.PullDown.VisibleIndex = 2;
      this.PullDown.Width = 73;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(767, 334);
      this.Controls.Add((Control) this.gridControl1);
      this.Name = nameof (frmListCode);
      this.Text = nameof (frmListCode);
      this.Load += new EventHandler(this.frmListCode_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
