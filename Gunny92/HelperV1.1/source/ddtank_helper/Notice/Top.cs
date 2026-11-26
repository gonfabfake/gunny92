// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Notice.Top
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace ddtank_helper.Notice
{
  public class Top : XtraForm
  {
    private string req = ConfigurationManager.AppSettings["request"] + "CelebList/CreateAllCeleb.ashx";
    private IContainer components = (IContainer) null;
    private SimpleButton simpleButton1;
    private GroupControl groupControl1;
    private RadioButton radioButton2;
    private RadioButton radioButton1;
    private GroupControl groupControl3;
    private SimpleButton simpleButton2;
    private GroupControl groupControl2;
    private TextBox textBox1;
    private Label label1;
    private System.Windows.Forms.Timer timer1;

    public Top() => this.InitializeComponent();

    private void radioButton2_CheckedChanged(object sender, EventArgs e)
    {
      this.groupControl2.Enabled = false;
      this.groupControl3.Enabled = true;
    }

    private void radioButton1_CheckedChanged(object sender, EventArgs e)
    {
      this.groupControl2.Enabled = true;
      this.groupControl3.Enabled = false;
    }

    private void groupControl1_Paint(object sender, PaintEventArgs e)
    {
    }

    private void Top_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.simpleButton1.Text = "Update";
      this.groupControl1.Text = "Info";
      this.groupControl2.Text = "Auto update";
      this.groupControl3.Text = "Manual update";
      this.simpleButton2.Text = "Update";
      this.radioButton1.Text = "Auto";
      this.radioButton2.Text = "Manual update";
      this.label1.Text = "Repeat time (by second)";
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      try
      {
        if (new WebClient().DownloadString(this.req).IndexOf("Success!Build") > -1)
        {
          int num1 = (int) MessageBox.Show("Ranking de campeões atualizado com sucesso");
        }
        else
        {
          int num2 = (int) MessageBox.Show("Falha ao atualizar, verifique a configuração");
        }
      }
      catch
      {
        int num = (int) MessageBox.Show("Falha ao atualizar, verifique a configuração");
      }
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.timer1.Enabled = true;
      this.timer1.Interval = (this.textBox1.Text.ToDouble() * 1000.0).ToInt();
      this.simpleButton1.Text = "Em execução";
      this.simpleButton1.Enabled = false;
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      try
      {
        if (new WebClient().DownloadString(this.req).IndexOf("Success!Build") > -1)
          return;
        int num = (int) MessageBox.Show("Falha ao atualizar, verifique a configuração");
        this.timer1.Enabled = false;
      }
      catch
      {
        int num = (int) MessageBox.Show("Falha ao atualizar, verifique a configuração");
        this.timer1.Enabled = false;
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
      this.simpleButton1 = new SimpleButton();
      this.groupControl1 = new GroupControl();
      this.groupControl2 = new GroupControl();
      this.groupControl3 = new GroupControl();
      this.simpleButton2 = new SimpleButton();
      this.radioButton1 = new RadioButton();
      this.radioButton2 = new RadioButton();
      this.label1 = new Label();
      this.textBox1 = new TextBox();
      this.timer1 = new System.Windows.Forms.Timer(this.components);
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.groupControl2.BeginInit();
      this.groupControl2.SuspendLayout();
      this.groupControl3.BeginInit();
      this.groupControl3.SuspendLayout();
      this.SuspendLayout();
      this.simpleButton1.Location = new Point(10, 66);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(114, 23);
      this.simpleButton1.TabIndex = 0;
      this.simpleButton1.Text = "Atualizar";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.groupControl1.Controls.Add((Control) this.radioButton2);
      this.groupControl1.Controls.Add((Control) this.radioButton1);
      this.groupControl1.Controls.Add((Control) this.groupControl3);
      this.groupControl1.Controls.Add((Control) this.groupControl2);
      this.groupControl1.Dock = DockStyle.Fill;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(611, 276);
      this.groupControl1.TabIndex = 1;
      this.groupControl1.Text = "Informações";
      this.groupControl1.Paint += new PaintEventHandler(this.groupControl1_Paint);
      this.groupControl2.Controls.Add((Control) this.textBox1);
      this.groupControl2.Controls.Add((Control) this.label1);
      this.groupControl2.Controls.Add((Control) this.simpleButton1);
      this.groupControl2.Location = new Point(12, 81);
      this.groupControl2.Name = "groupControl2";
      this.groupControl2.Size = new Size(200, 100);
      this.groupControl2.TabIndex = 2;
      this.groupControl2.Text = "Atualização Automática";
      this.groupControl3.Controls.Add((Control) this.simpleButton2);
      this.groupControl3.Enabled = false;
      this.groupControl3.Location = new Point(245, 81);
      this.groupControl3.Name = "groupControl3";
      this.groupControl3.Size = new Size(200, 100);
      this.groupControl3.TabIndex = 3;
      this.groupControl3.Text = "Atualização Manual";
      this.simpleButton2.Location = new Point(40, 39);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(114, 23);
      this.simpleButton2.TabIndex = 1;
      this.simpleButton2.Text = "Atualizar";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.radioButton1.AutoSize = true;
      this.radioButton1.Checked = true;
      this.radioButton1.Location = new Point(22, 40);
      this.radioButton1.Name = "radioButton1";
      this.radioButton1.Size = new Size(65, 17);
      this.radioButton1.TabIndex = 4;
      this.radioButton1.TabStop = true;
      this.radioButton1.Text = "Automático";
      this.radioButton1.UseVisualStyleBackColor = true;
      this.radioButton1.CheckedChanged += new EventHandler(this.radioButton1_CheckedChanged);
      this.radioButton2.AutoSize = true;
      this.radioButton2.Location = new Point(140, 40);
      this.radioButton2.Name = "radioButton2";
      this.radioButton2.Size = new Size(88, 17);
      this.radioButton2.TabIndex = 5;
      this.radioButton2.TabStop = true;
      this.radioButton2.Text = "Atualização Manual";
      this.radioButton2.UseVisualStyleBackColor = true;
      this.radioButton2.CheckedChanged += new EventHandler(this.radioButton2_CheckedChanged);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(7, 22);
      this.label1.Name = "label1";
      this.label1.Size = new Size(161, 13);
      this.label1.TabIndex = 1;
      this.label1.Text = "Intervalo de repetição (em segundos)";
      this.textBox1.Location = new Point(10, 39);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new Size(43, 21);
      this.textBox1.TabIndex = 2;
      this.textBox1.Text = "10";
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(611, 276);
      this.Controls.Add((Control) this.groupControl1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (Top);
      this.Text = nameof (Top);
      this.Load += new EventHandler(this.Top_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.groupControl2.EndInit();
      this.groupControl2.ResumeLayout(false);
      this.groupControl2.PerformLayout();
      this.groupControl3.EndInit();
      this.groupControl3.ResumeLayout(false);
      this.ResumeLayout(false);
    }
  }
}
