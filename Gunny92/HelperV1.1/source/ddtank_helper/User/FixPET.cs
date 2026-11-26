// Decompiled with JetBrains decompiler
// Type: ddtank_helper.User.FixPET
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.User
{
  public class FixPET : XtraForm
  {
    private int _mID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LabelControl labelControl1;
    private ComboBoxEdit lookUpEdit1;
    private SimpleButton simpleButton1;
    private SimpleButton simpleButton2;

    public FixPET() => this.InitializeComponent();

    public FixPET(DataTable dt, int ID)
    {
      this.InitializeComponent();
      string[] strArray = new string[dt.Rows.Count];
      for (int index = 0; index < dt.Rows.Count; ++index)
      {
        this.lookUpEdit1.Properties.Items.Add((object) dt.Rows[index][0].ToString());
        this.lookUpEdit1.Text = dt.Rows[index][0].ToString();
      }
      this._mID = ID;
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      Sys_Users_Pet_Info sysUsersPetInfo = new Sys_Users_Pet_Info(this._mID);
      if (sysUsersPetInfo.ExistInDatabase)
      {
        sysUsersPetInfo.Place = this.lookUpEdit1.EditValue.ToInt();
        sysUsersPetInfo.IsExit = true;
        if (sysUsersPetInfo.Update())
        {
          if (Form1.Lang == "eng")
          {
            int num1 = (int) XtraMessageBox.Show("Success");
          }
          else
          {
            int num2 = (int) XtraMessageBox.Show("Correção realizada com sucesso");
          }
          this.DialogResult = DialogResult.OK;
        }
        else if (Form1.Lang == "eng")
        {
          int num3 = (int) XtraMessageBox.Show("Err: " + sysUsersPetInfo.Message);
        }
        else
        {
          int num4 = (int) XtraMessageBox.Show("Erro: " + sysUsersPetInfo.Message);
        }
      }
      else
      {
        int num = (int) XtraMessageBox.Show("ERROR");
      }
    }

    private void simpleButton2_Click(object sender, EventArgs e) => this.Close();

    private void FixPET_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.groupControl1.Text = "Fix loss pet";
      this.labelControl1.Text = "Choose place";
      this.simpleButton1.Text = "Agree";
      this.simpleButton2.Text = "Close";
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupControl1 = new GroupControl();
      this.labelControl1 = new LabelControl();
      this.lookUpEdit1 = new ComboBoxEdit();
      this.simpleButton1 = new SimpleButton();
      this.simpleButton2 = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.lookUpEdit1.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.labelControl1);
      this.groupControl1.Controls.Add((Control) this.lookUpEdit1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(261, 80);
      this.groupControl1.TabIndex = 3;
      this.groupControl1.Text = "Corrigir Pet Perdido";
      this.labelControl1.Location = new Point(12, 35);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(49, 13);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Selecionar Posição";
      this.lookUpEdit1.Location = new Point(85, 32);
      this.lookUpEdit1.Name = "lookUpEdit1";
      this.lookUpEdit1.Properties.Buttons.AddRange(new EditorButton[1]
      {
        new EditorButton(ButtonPredefines.Combo)
      });
      this.lookUpEdit1.Properties.NullText = "[EditValue is null]";
      this.lookUpEdit1.Properties.PopupSizeable = true;
      this.lookUpEdit1.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
      this.lookUpEdit1.Size = new Size(168, 20);
      this.lookUpEdit1.TabIndex = 1;
      this.simpleButton1.Location = new Point(85, 101);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 4;
      this.simpleButton1.Text = "Confirmar";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.simpleButton2.Location = new Point(178, 101);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 5;
      this.simpleButton2.Text = "Fechar";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(261, 133);
      this.Controls.Add((Control) this.groupControl1);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.simpleButton2);
      this.Name = nameof (FixPET);
      this.Text = nameof (FixPET);
      this.Load += new EventHandler(this.FixPET_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.lookUpEdit1.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
