// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Info.about
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.Info
{
  public class about : XtraForm
  {
    private IContainer components = (IContainer) null;
    private LabelControl labelControl1;
    private LabelControl labelControl2;
    private LabelControl labelControl3;
    private LabelControl labelControl4;
    private LabelControl labelControl5;
    private LabelControl labelControl6;
    private LinkLabel linkLabel1;

    public about() => this.InitializeComponent();

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => Process.Start("http://forum.yeubxa.com/");

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.labelControl1 = new LabelControl();
      this.labelControl2 = new LabelControl();
      this.labelControl3 = new LabelControl();
      this.labelControl4 = new LabelControl();
      this.labelControl5 = new LabelControl();
      this.labelControl6 = new LabelControl();
      this.linkLabel1 = new LinkLabel();
      this.SuspendLayout();
      this.labelControl1.Location = new Point(12, 12);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(161, 13);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Product Name: DDTANK - HELPER";
      this.labelControl2.Location = new Point(12, 31);
      this.labelControl2.Name = "labelControl2";
      this.labelControl2.Size = new Size(58, 13);
      this.labelControl2.TabIndex = 1;
      this.labelControl2.Text = "Version: 0.9";
      this.labelControl3.Location = new Point(12, 50);
      this.labelControl3.Name = "labelControl3";
      this.labelControl3.Size = new Size(62, 13);
      this.labelControl3.TabIndex = 2;
      this.labelControl3.Text = "Author: bt90";
      this.labelControl4.Location = new Point(12, 88);
      this.labelControl4.Name = "labelControl4";
      this.labelControl4.Size = new Size(34, 13);
      this.labelControl4.TabIndex = 3;
      this.labelControl4.Text = "Forum:";
      this.labelControl5.Location = new Point(12, 69);
      this.labelControl5.Name = "labelControl5";
      this.labelControl5.Size = new Size(142, 13);
      this.labelControl5.TabIndex = 4;
      this.labelControl5.Text = "Contact: admin@yeubxa.com";
      this.labelControl6.Location = new Point(12, 107);
      this.labelControl6.Name = "labelControl6";
      this.labelControl6.Size = new Size(236, 13);
      this.labelControl6.TabIndex = 5;
      this.labelControl6.Text = "Copyright 2014 Yeubxa.Com. All rights reserved!\r\n";
      this.linkLabel1.AutoSize = true;
      this.linkLabel1.Location = new Point(52, 88);
      this.linkLabel1.Name = "linkLabel1";
      this.linkLabel1.Size = new Size(130, 13);
      this.linkLabel1.TabIndex = 6;
      this.linkLabel1.TabStop = true;
      this.linkLabel1.Text = "http://forum.yeubxa.com";
      this.linkLabel1.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(366, 129);
      this.Controls.Add((Control) this.linkLabel1);
      this.Controls.Add((Control) this.labelControl6);
      this.Controls.Add((Control) this.labelControl5);
      this.Controls.Add((Control) this.labelControl4);
      this.Controls.Add((Control) this.labelControl3);
      this.Controls.Add((Control) this.labelControl2);
      this.Controls.Add((Control) this.labelControl1);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (about);
      this.ShowIcon = false;
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "About";
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
