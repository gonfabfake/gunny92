// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Notice.GS
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.WebService;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper.Notice
{
  public class GS : XtraForm
  {
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private DateTimePicker dateTimePicker1;
    private CheckBox checkBox1;
    private RadioButton radioButton2;
    private RadioButton radioButton1;
    private Button button1;
    private System.Windows.Forms.Timer timer1;

    public GS() => this.InitializeComponent();

    private void GS_Load(object sender, EventArgs e)
    {
      this.dateTimePicker1.CustomFormat = "dd-MM-yyyy  hh:mm:ss";
      this.dateTimePicker1.Format = DateTimePickerFormat.Custom;
      this.dateTimePicker1.ShowUpDown = true;
      if (!(Form1.Lang == "eng"))
        return;
      this.groupControl1.Text = "Info";
      this.checkBox1.Text = "Set time";
      this.radioButton2.Text = "Start / Restart";
      this.radioButton1.Text = "Shutdown";
      this.button1.Text = "Start";
    }

    public void SetMyCustomFormat()
    {
      this.dateTimePicker1.Format = DateTimePickerFormat.Custom;
      this.dateTimePicker1.CustomFormat = "MMMM dd, yyyy - dddd, HH";
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
      if (!this.checkBox1.Checked)
        this.dateTimePicker1.Enabled = false;
      else
        this.dateTimePicker1.Enabled = true;
    }

    private void button1_Click(object sender, EventArgs e)
    {
      if (this.checkBox1.Checked)
      {
        this.timer1.Enabled = true;
        this.dateTimePicker1.Enabled = false;
        this.button1.Enabled = false;
        this.button1.Text = "Agendado";
        this.checkBox1.Enabled = false;
      }
      else
      {
        this.timer1.Enabled = false;
        this.thuchien();
      }
    }

    private void Shutdown()
    {
      CenterServiceClient centerServiceClient = new CenterServiceClient();
      DataTable listByState = Sys_Users_Detail_Data.GetListByState(1);
      for (int index = 0; index < listByState.Rows.Count; ++index)
        centerServiceClient.KitoffUser(listByState.Rows[index]["UserID"].ToInt(), "Servidor em manutenção, tente novamente mais tarde");
    }

    private void thuchien()
    {
      this.Shutdown();
      Thread.Sleep(5000);
      foreach (Process process in Process.GetProcessesByName("Road.Service"))
        process.Kill();
      if (this.radioButton1.Checked)
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) XtraMessageBox.Show("Server was shutdown");
        }
        else
        {
          int num2 = (int) XtraMessageBox.Show("Servidor desligado");
        }
      }
      if (!this.radioButton2.Checked)
        return;
      try
      {
        Process.Start(ConfigurationManager.AppSettings["roadpath"] + "\\Road.Service.exe");
        if (Form1.Lang == "eng")
        {
          int num3 = (int) XtraMessageBox.Show("Restart Server success");
        }
        else
        {
          int num4 = (int) XtraMessageBox.Show("reinicialização concluída");
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num3 = (int) XtraMessageBox.Show("Can't find Road.Service.exe file,please check your config");
        }
        else
        {
          int num4 = (int) XtraMessageBox.Show("Arquivo Road.Service.exe não encontrado, verifique a configuração");
        }
      }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      if (!(DateTime.Now >= this.dateTimePicker1.Value))
        return;
      this.timer1.Enabled = false;
      this.thuchien();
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
      this.groupControl1 = new GroupControl();
      this.button1 = new Button();
      this.dateTimePicker1 = new DateTimePicker();
      this.checkBox1 = new CheckBox();
      this.radioButton2 = new RadioButton();
      this.radioButton1 = new RadioButton();
      this.timer1 = new System.Windows.Forms.Timer(this.components);
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.button1);
      this.groupControl1.Controls.Add((Control) this.dateTimePicker1);
      this.groupControl1.Controls.Add((Control) this.checkBox1);
      this.groupControl1.Controls.Add((Control) this.radioButton2);
      this.groupControl1.Controls.Add((Control) this.radioButton1);
      this.groupControl1.Dock = DockStyle.Fill;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(607, 307);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.button1.Location = new Point(21, 86);
      this.button1.Name = "button1";
      this.button1.Size = new Size(75, 23);
      this.button1.TabIndex = 4;
      this.button1.Text = "Executar";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new EventHandler(this.button1_Click);
      this.dateTimePicker1.CustomFormat = "yyyy";
      this.dateTimePicker1.Enabled = false;
      this.dateTimePicker1.Location = new Point(89, 44);
      this.dateTimePicker1.Name = "dateTimePicker1";
      this.dateTimePicker1.Size = new Size(200, 21);
      this.dateTimePicker1.TabIndex = 3;
      this.checkBox1.AutoSize = true;
      this.checkBox1.Location = new Point(21, 49);
      this.checkBox1.Name = "checkBox1";
      this.checkBox1.Size = new Size(62, 17);
      this.checkBox1.TabIndex = 2;
      this.checkBox1.Text = "Agendar";
      this.checkBox1.UseVisualStyleBackColor = true;
      this.checkBox1.CheckedChanged += new EventHandler(this.checkBox1_CheckedChanged);
      this.radioButton2.AutoSize = true;
      this.radioButton2.Location = new Point(88, 25);
      this.radioButton2.Name = "radioButton2";
      this.radioButton2.Size = new Size(111, 17);
      this.radioButton2.TabIndex = 1;
      this.radioButton2.Text = "Ligar / Reiniciar";
      this.radioButton2.UseVisualStyleBackColor = true;
      this.radioButton1.AutoSize = true;
      this.radioButton1.Checked = true;
      this.radioButton1.Location = new Point(21, 26);
      this.radioButton1.Name = "radioButton1";
      this.radioButton1.Size = new Size(41, 17);
      this.radioButton1.TabIndex = 0;
      this.radioButton1.TabStop = true;
      this.radioButton1.Text = "Desligar";
      this.radioButton1.UseVisualStyleBackColor = true;
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(607, 307);
      this.Controls.Add((Control) this.groupControl1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (GS);
      this.Text = nameof (GS);
      this.Load += new EventHandler(this.GS_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
