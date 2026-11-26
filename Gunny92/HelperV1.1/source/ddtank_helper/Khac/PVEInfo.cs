// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.PVEInfo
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
using System.IO;
using System.Windows.Forms;

namespace ddtank_helper.Khac
{
  public class PVEInfo : XtraForm
  {
    private ham h = new ham();
    private string thumucSV;
    private IContainer components = (IContainer) null;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn ID;
    private GridColumn Name;
    private GridColumn SimpleGameScript;
    private GridColumn NormalGameScript;
    private GridColumn HardGameScript;
    private GridColumn TerrorGameScript;
    private BarManager barManager1;
    private Bar bar1;
    private BarButtonItem barButtonItem1;
    private BarDockControl barDockControlTop;
    private BarDockControl barDockControlBottom;
    private BarDockControl barDockControlLeft;
    private BarDockControl barDockControlRight;
    private BarButtonItem barButtonItem2;
    private BarButtonItem barButtonItem3;
    private BarButtonItem barButtonItem4;
    private BarButtonItem barButtonItem5;

    public PVEInfo() => this.InitializeComponent();

    private void PVEInfo_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Pve_Info_Data.GetList();
      if (Directory.Exists(ConfigurationManager.AppSettings["roadpath"]))
        this.thumucSV = ConfigurationManager.AppSettings["roadpath"];
      if (!(Form1.Lang == "eng"))
        return;
      this.barButtonItem1.Caption = "Edit";
      this.barButtonItem2.Caption = "SimpleGame";
      this.barButtonItem3.Caption = "NormalGame";
      this.barButtonItem4.Caption = "HardGame";
      this.barButtonItem5.Caption = "TerrorGame";
    }

    private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.ID) == null)
        return;
      int num = (int) new FrmPve_Info(this.gridView1.GetFocusedRowCellValue(this.ID).ToInt()).ShowDialog();
      this.gridControl1.DataSource = (object) Pve_Info_Data.GetList();
    }

    private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.SimpleGameScript) == null)
        return;
      if (this.thumucSV == null)
        return;
      try
      {
        string ID = this.h.docfile(this.thumucSV + "\\" + this.gridView1.GetFocusedRowCellValue(this.SimpleGameScript).ToString().Replace("GameServer", "").Replace(".", "\\").Replace("Script", "scripts") + ".cs").Explode("Game.SetupMissions(\"", "\");");
        if (ID != "")
        {
          int num1 = (int) new MissionInfo(ID).ShowDialog();
        }
        else if (Form1.Lang == "eng")
        {
          int num2 = (int) MessageBox.Show("Can not read the Mission List from Game.SetupMissions");
        }
        else
        {
          int num3 = (int) MessageBox.Show("Não foi possível ler a Lista de Missões pela função Game.SetupMissions, verifique novamente");
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Script folder does not exist, please check your config");
        }
        else
        {
          int num2 = (int) MessageBox.Show("O arquivo Script não existe, verifique na pasta do Servidor");
        }
      }
    }

    private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.NormalGameScript) == null)
        return;
      if (this.thumucSV == null)
        return;
      try
      {
        string ID = this.h.docfile(this.thumucSV + "\\" + this.gridView1.GetFocusedRowCellValue(this.NormalGameScript).ToString().Replace("GameServer", "").Replace(".", "\\").Replace("Script", "scripts") + ".cs").Explode("Game.SetupMissions(\"", "\");");
        if (ID != "")
        {
          int num1 = (int) new MissionInfo(ID).ShowDialog();
        }
        else if (Form1.Lang == "eng")
        {
          int num2 = (int) MessageBox.Show("Can not read the Mission List from Game.SetupMissions");
        }
        else
        {
          int num3 = (int) MessageBox.Show("Não foi possível ler a Lista de Missões pela função Game.SetupMissions, verifique novamente");
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Script folder does not exist, please check your config");
        }
        else
        {
          int num2 = (int) MessageBox.Show("O arquivo Script não existe, verifique na pasta do Servidor");
        }
      }
    }

    private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.HardGameScript) == null)
        return;
      if (this.thumucSV == null)
        return;
      try
      {
        string ID = this.h.docfile(this.thumucSV + "\\" + this.gridView1.GetFocusedRowCellValue(this.HardGameScript).ToString().Replace("GameServer", "").Replace(".", "\\").Replace("Script", "scripts") + ".cs").Explode("Game.SetupMissions(\"", "\");");
        if (ID != "")
        {
          int num1 = (int) new MissionInfo(ID).ShowDialog();
        }
        else if (Form1.Lang == "eng")
        {
          int num2 = (int) MessageBox.Show("Can not read the Mission List from Game.SetupMissions");
        }
        else
        {
          int num3 = (int) MessageBox.Show("Não foi possível ler a Lista de Missões pela função Game.SetupMissions, verifique novamente");
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Script folder does not exist, please check your config");
        }
        else
        {
          int num2 = (int) MessageBox.Show("O arquivo Script não existe, verifique na pasta do Servidor");
        }
      }
    }

    private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
    {
      if (this.gridView1.GetFocusedRowCellValue(this.TerrorGameScript) == null)
        return;
      if (this.thumucSV == null)
        return;
      try
      {
        string ID = this.h.docfile(this.thumucSV + "\\" + this.gridView1.GetFocusedRowCellValue(this.TerrorGameScript).ToString().Replace("GameServer", "").Replace(".", "\\").Replace("Script", "scripts") + ".cs").Explode("Game.SetupMissions(\"", "\");");
        if (ID != "")
        {
          int num1 = (int) new MissionInfo(ID).ShowDialog();
        }
        else if (Form1.Lang == "eng")
        {
          int num2 = (int) MessageBox.Show("Can not read the Mission List from Game.SetupMissions");
        }
        else
        {
          int num3 = (int) MessageBox.Show("Não foi possível ler a Lista de Missões pela função Game.SetupMissions, verifique novamente");
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Script folder does not exist, please check your config");
        }
        else
        {
          int num2 = (int) MessageBox.Show("O arquivo Script não existe, verifique na pasta do Servidor");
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
      this.components = (IContainer) new Container();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.ID = new GridColumn();
      this.Name = new GridColumn();
      this.SimpleGameScript = new GridColumn();
      this.NormalGameScript = new GridColumn();
      this.HardGameScript = new GridColumn();
      this.TerrorGameScript = new GridColumn();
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
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.barManager1.BeginInit();
      this.SuspendLayout();
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(0, 31);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(790, 314);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[6]
      {
        this.ID,
        this.Name,
        this.SimpleGameScript,
        this.NormalGameScript,
        this.HardGameScript,
        this.TerrorGameScript
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.ID.Caption = "ID";
      this.ID.FieldName = "ID";
      this.ID.Name = "ID";
      this.ID.Visible = true;
      this.ID.VisibleIndex = 0;
      this.ID.Width = 117;
      this.Name.Caption = "Name";
      this.Name.FieldName = "Name";
      this.Name.Name = "Name";
      this.Name.Visible = true;
      this.Name.VisibleIndex = 1;
      this.Name.Width = 206;
      this.SimpleGameScript.Caption = "SimpleGameScript";
      this.SimpleGameScript.FieldName = "SimpleGameScript";
      this.SimpleGameScript.Name = "SimpleGameScript";
      this.SimpleGameScript.Visible = true;
      this.SimpleGameScript.VisibleIndex = 2;
      this.SimpleGameScript.Width = 206;
      this.NormalGameScript.Caption = "NormalGameScript";
      this.NormalGameScript.FieldName = "NormalGameScript";
      this.NormalGameScript.Name = "NormalGameScript";
      this.NormalGameScript.Visible = true;
      this.NormalGameScript.VisibleIndex = 3;
      this.NormalGameScript.Width = 206;
      this.HardGameScript.Caption = "HardGameScript";
      this.HardGameScript.FieldName = "HardGameScript";
      this.HardGameScript.Name = "HardGameScript";
      this.HardGameScript.Visible = true;
      this.HardGameScript.VisibleIndex = 4;
      this.HardGameScript.Width = 206;
      this.TerrorGameScript.Caption = "TerrorGameScript";
      this.TerrorGameScript.FieldName = "TerrorGameScript";
      this.TerrorGameScript.Name = "TerrorGameScript";
      this.TerrorGameScript.Visible = true;
      this.TerrorGameScript.VisibleIndex = 5;
      this.TerrorGameScript.Width = 215;
      this.barManager1.Bars.AddRange(new Bar[1]{ this.bar1 });
      this.barManager1.DockControls.Add(this.barDockControlTop);
      this.barManager1.DockControls.Add(this.barDockControlBottom);
      this.barManager1.DockControls.Add(this.barDockControlLeft);
      this.barManager1.DockControls.Add(this.barDockControlRight);
      this.barManager1.Form = (Control) this;
      this.barManager1.Items.AddRange(new BarItem[5]
      {
        (BarItem) this.barButtonItem1,
        (BarItem) this.barButtonItem2,
        (BarItem) this.barButtonItem3,
        (BarItem) this.barButtonItem4,
        (BarItem) this.barButtonItem5
      });
      this.barManager1.MaxItemId = 5;
      this.bar1.BarName = "Tools";
      this.bar1.DockCol = 0;
      this.bar1.DockRow = 0;
      this.bar1.DockStyle = BarDockStyle.Top;
      this.bar1.LinksPersistInfo.AddRange(new LinkPersistInfo[5]
      {
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem1, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem2, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem3, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem4, BarItemPaintStyle.CaptionGlyph),
        new LinkPersistInfo(BarLinkUserDefines.PaintStyle, (BarItem) this.barButtonItem5, BarItemPaintStyle.CaptionGlyph)
      });
      this.bar1.Text = "Tools";
      this.barButtonItem1.Caption = "Editar";
      this.barButtonItem1.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem1.Id = 0;
      this.barButtonItem1.Name = "barButtonItem1";
      this.barButtonItem1.ItemClick += new ItemClickEventHandler(this.barButtonItem1_ItemClick);
      this.barButtonItem2.Caption = "Fase Fácil";
      this.barButtonItem2.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem2.Id = 1;
      this.barButtonItem2.Name = "barButtonItem2";
      this.barButtonItem2.ItemClick += new ItemClickEventHandler(this.barButtonItem2_ItemClick);
      this.barButtonItem3.Caption = "Fase Normal";
      this.barButtonItem3.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem3.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem3.Id = 2;
      this.barButtonItem3.Name = "barButtonItem3";
      this.barButtonItem3.ItemClick += new ItemClickEventHandler(this.barButtonItem3_ItemClick);
      this.barButtonItem4.Caption = "Fase Difícil";
      this.barButtonItem4.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem4.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem4.Id = 3;
      this.barButtonItem4.Name = "barButtonItem4";
      this.barButtonItem4.ItemClick += new ItemClickEventHandler(this.barButtonItem4_ItemClick);
      this.barButtonItem5.Caption = "Fase Heroica";
      this.barButtonItem5.Glyph = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem5.GlyphDisabled = (Image) Resources.barButtonItem2_Glyph;
      this.barButtonItem5.Id = 4;
      this.barButtonItem5.Name = "barButtonItem5";
      this.barButtonItem5.ItemClick += new ItemClickEventHandler(this.barButtonItem5_ItemClick);
      this.barDockControlTop.CausesValidation = false;
      this.barDockControlTop.Dock = DockStyle.Top;
      this.barDockControlTop.Location = new Point(0, 0);
      this.barDockControlTop.Size = new Size(790, 31);
      this.barDockControlBottom.CausesValidation = false;
      this.barDockControlBottom.Dock = DockStyle.Bottom;
      this.barDockControlBottom.Location = new Point(0, 345);
      this.barDockControlBottom.Size = new Size(790, 0);
      this.barDockControlLeft.CausesValidation = false;
      this.barDockControlLeft.Dock = DockStyle.Left;
      this.barDockControlLeft.Location = new Point(0, 31);
      this.barDockControlLeft.Size = new Size(0, 314);
      this.barDockControlRight.CausesValidation = false;
      this.barDockControlRight.Dock = DockStyle.Right;
      this.barDockControlRight.Location = new Point(790, 31);
      this.barDockControlRight.Size = new Size(0, 314);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(790, 345);
      this.Controls.Add((Control) this.gridControl1);
      this.Controls.Add((Control) this.barDockControlLeft);
      this.Controls.Add((Control) this.barDockControlRight);
      this.Controls.Add((Control) this.barDockControlBottom);
      this.Controls.Add((Control) this.barDockControlTop);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Text = nameof (PVEInfo);
      this.Load += new EventHandler(this.PVEInfo_Load);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.barManager1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
