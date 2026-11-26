// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.imgmap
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

namespace ddtank_helper.Khac
{
  public class imgmap : Form
  {
    private int m_id;
    private setpoint frm;
    private WebClient client = new WebClient();
    private IContainer components = (IContainer) null;
    private PictureBox pictureBox1;
    private XtraScrollableControl xtraScrollableControl1;

    public imgmap() => this.InitializeComponent();

    public imgmap(int ID)
    {
      this.InitializeComponent();
      this.m_id = ID;
      try
      {
        try
        {
          this.pictureBox1.Image = this.client.DownloadData(ConfigurationSettings.AppSettings["resource"] + "/image/map/" + (object) ID + "/fore.png").ToImage();
        }
        catch
        {
          this.pictureBox1.Image = this.client.DownloadData(ConfigurationSettings.AppSettings["resource"] + "/image/map/" + (object) ID + "/dead.png").ToImage();
        }
      }
      catch
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Could not find resource links, please check your config");
        }
        else
        {
          int num2 = (int) MessageBox.Show("Link de resource não encontrado, verifique novamente");
        }
      }
    }

    private void imgmap_Load(object sender, EventArgs e)
    {
      try
      {
        this.pictureBox1.Width = this.pictureBox1.Image.Width;
        this.pictureBox1.Height = this.pictureBox1.Image.Height;
        this.frm = new setpoint(this.m_id);
        this.frm.Show();
      }
      catch
      {
      }
    }

    private void pictureBox1_MouseClick(object sender, MouseEventArgs e) => this.frm.SetValue(e.Location);

    private void imgmap_FormClosing(object sender, FormClosingEventArgs e) => this.frm.Close();

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.pictureBox1 = new PictureBox();
      this.xtraScrollableControl1 = new XtraScrollableControl();
      ((ISupportInitialize) this.pictureBox1).BeginInit();
      this.xtraScrollableControl1.SuspendLayout();
      this.SuspendLayout();
      this.pictureBox1.Location = new Point(0, 0);
      this.pictureBox1.Name = "pictureBox1";
      this.pictureBox1.Size = new Size(1206, 446);
      this.pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
      this.pictureBox1.TabIndex = 0;
      this.pictureBox1.TabStop = false;
      this.pictureBox1.MouseClick += new MouseEventHandler(this.pictureBox1_MouseClick);
      this.xtraScrollableControl1.Controls.Add((Control) this.pictureBox1);
      this.xtraScrollableControl1.Dock = DockStyle.Fill;
      this.xtraScrollableControl1.Location = new Point(0, 0);
      this.xtraScrollableControl1.Name = "xtraScrollableControl1";
      this.xtraScrollableControl1.Size = new Size(679, 449);
      this.xtraScrollableControl1.TabIndex = 2;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(679, 449);
      this.Controls.Add((Control) this.xtraScrollableControl1);
      this.Name = nameof (imgmap);
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = "Set Map Point";
      this.FormClosing += new FormClosingEventHandler(this.imgmap_FormClosing);
      this.Load += new EventHandler(this.imgmap_Load);
      ((ISupportInitialize) this.pictureBox1).EndInit();
      this.xtraScrollableControl1.ResumeLayout(false);
      this.xtraScrollableControl1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
