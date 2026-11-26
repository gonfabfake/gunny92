// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Info.trangthai
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace ddtank_helper.Info
{
  public class trangthai : XtraForm
  {
    private IContainer components = (IContainer) null;
    private Label label5;
    private Label label4;
    private Label label3;
    private Label label2;
    private Label label1;

    public trangthai() => this.InitializeComponent();

    private void trangthai_Load(object sender, EventArgs e)
    {
      if (Form1.Lang == "eng")
      {
        this.label5.Text = "Status: ";
        this.label3.Text = "The license to subscribe for:";
        this.label1.Text = "Status:";
        this.Text = "Status";
      }
      if ((!Form1.IsActived ? 1 : (!(Form1.tenngguoidung != "") ? 1 : 0)) == 0)
      {
        this.label2.ForeColor = Color.Blue;
        if (Form1.Lang == "eng")
          this.label2.Text = "Activated";
        else
          this.label2.Text = "Ativado";
        this.label4.ForeColor = Color.Blue;
        if (Form1.tenngguoidung == "chuaco")
          this.label4.Text = "Trial status";
        else
          this.label4.Text = Form1.tenngguoidung;
      }
      else
      {
        this.label2.ForeColor = Color.Red;
        if (Form1.Lang == "eng")
          this.label2.Text = "Not activated";
        else
          this.label2.Text = "Não ativado";
        this.label4.ForeColor = Color.Red;
        this.label4.Text = "Guest";
      }
      this.label5.Text = ham.Utf8ToUtf16(new WebClient().DownloadString("http://active.yeubxa.com/info2.aspx?UserName=" + Form1.tenngguoidung + "&Pw=" + Form1.publickey).Split('<')[0]);
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.label5 = new Label();
      this.label4 = new Label();
      this.label3 = new Label();
      this.label2 = new Label();
      this.label1 = new Label();
      this.SuspendLayout();
      this.label5.AutoSize = true;
      this.label5.Font = new Font("Sitka Banner", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label5.Location = new Point(12, 79);
      this.label5.Name = "label5";
      this.label5.Size = new Size(98, 28);
      this.label5.TabIndex = 9;
      this.label5.Text = "Status:";
      this.label4.AutoSize = true;
      this.label4.Font = new Font("Sitka Banner", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label4.Location = new Point(287, 40);
      this.label4.Name = "label4";
      this.label4.Size = new Size(32, 28);
      this.label4.TabIndex = 8;
      this.label4.Text = "....";
      this.label3.AutoSize = true;
      this.label3.Font = new Font("Sitka Banner", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label3.Location = new Point(12, 40);
      this.label3.Name = "label3";
      this.label3.Size = new Size(241, 28);
      this.label3.TabIndex = 7;
      this.label3.Text = "Licença registrada para:";
      this.label2.AutoSize = true;
      this.label2.Font = new Font("Sitka Banner", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label2.Location = new Point(135, 5);
      this.label2.Name = "label2";
      this.label2.Size = new Size(32, 28);
      this.label2.TabIndex = 6;
      this.label2.Text = "....";
      this.label1.AutoSize = true;
      this.label1.Font = new Font("Sitka Banner", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label1.Location = new Point(12, 5);
      this.label1.Name = "label1";
      this.label1.Size = new Size(98, 28);
      this.label1.TabIndex = 5;
      this.label1.Text = "Status:";
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(711, 131);
      this.Controls.Add((Control) this.label5);
      this.Controls.Add((Control) this.label4);
      this.Controls.Add((Control) this.label3);
      this.Controls.Add((Control) this.label2);
      this.Controls.Add((Control) this.label1);
      this.Name = nameof (trangthai);
      this.ShowIcon = false;
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "Status";
      this.Load += new EventHandler(this.trangthai_Load);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
