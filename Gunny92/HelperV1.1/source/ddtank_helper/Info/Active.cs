// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Info.Active
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.Language;
using ddtank_helper.Properties;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper.Info
{
  public class Active : XtraForm
  {
    private ham ham = new ham();
    private Thread t;
    private IContainer components = (IContainer) null;
    private GroupBox groupBox1;
    private SimpleButton simpleButton1;
    private Panel panel1;
    private Label label3;
    private Label label2;
    private PictureBox pictureBox1;
    private Label label1;
    private TextBox textBox1;

    public Active() => this.InitializeComponent();

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.panel1.Visible = true;
      this.t = new Thread(new ThreadStart(this.kickhoat));
      this.t.Start();
    }

    private void kickhoat()
    {
      string KQ = "";
      Check.KiemTra(this.textBox1.Text, Form1.publickey, ref KQ);
      if (KQ == "")
      {
        if (Form1.Lang == "eng")
        {
          int num1 = (int) MessageBox.Show("Tool has been activated, thank you for using!");
        }
        else
        {
          int num2 = (int) MessageBox.Show("Ativado com sucesso, obrigado por usar minha ferramenta");
        }
        if (this.InvokeRequired)
          this.Invoke((Delegate) new Active.memay(this.thanhcong));
        else
          this.thanhcong();
      }
      else
      {
        int num = (int) MessageBox.Show(KQ);
        if (this.panel1.InvokeRequired)
          this.Invoke((Delegate) new Active.memay(this.an));
        else
          this.an();
      }
      this.t.Abort();
    }

    public void an() => this.panel1.Visible = false;

    public void thanhcong()
    {
      new ham().Write("NguoiDung", (object) this.textBox1.Text);
      Form1.IsActived = true;
      Form1.tenngguoidung = this.textBox1.Text;
      this.Close();
    }

    private void Active_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.groupBox1.Text = eng.ResourceManager.GetString("enteractivecode");
      this.simpleButton1.Text = eng.ResourceManager.GetString("activenow");
      this.label3.Text = "Please wait...";
      this.label2.Text = "Checking....";
      this.label1.Text = "Code";
      this.Text = "Activate tool";
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupBox1 = new GroupBox();
      this.simpleButton1 = new SimpleButton();
      this.panel1 = new Panel();
      this.label3 = new Label();
      this.label2 = new Label();
      this.pictureBox1 = new PictureBox();
      this.label1 = new Label();
      this.textBox1 = new TextBox();
      this.groupBox1.SuspendLayout();
      this.panel1.SuspendLayout();
      ((ISupportInitialize) this.pictureBox1).BeginInit();
      this.SuspendLayout();
      this.groupBox1.Controls.Add((Control) this.simpleButton1);
      this.groupBox1.Controls.Add((Control) this.panel1);
      this.groupBox1.Controls.Add((Control) this.label1);
      this.groupBox1.Controls.Add((Control) this.textBox1);
      this.groupBox1.Location = new Point(1, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new Size(332, 126);
      this.groupBox1.TabIndex = 2;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Por favor, insira o código de ativação";
      this.simpleButton1.Location = new Point(9, 53);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(84, 23);
      this.simpleButton1.TabIndex = 4;
      this.simpleButton1.Text = "Ativar Agora";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.panel1.Controls.Add((Control) this.label3);
      this.panel1.Controls.Add((Control) this.label2);
      this.panel1.Controls.Add((Control) this.pictureBox1);
      this.panel1.Location = new Point(99, 44);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(225, 73);
      this.panel1.TabIndex = 3;
      this.panel1.Visible = false;
      this.label3.AutoSize = true;
      this.label3.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label3.ForeColor = Color.Maroon;
      this.label3.Location = new Point(70, 40);
      this.label3.Name = "label3";
      this.label3.Size = new Size(147, 24);
      this.label3.TabIndex = 2;
      this.label3.Text = "Aguarde...";
      this.label2.AutoSize = true;
      this.label2.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.label2.ForeColor = Color.Maroon;
      this.label2.Location = new Point(70, 9);
      this.label2.Name = "label2";
      this.label2.Size = new Size(138, 24);
      this.label2.TabIndex = 1;
      this.label2.Text = "Verificando";
      this.pictureBox1.Image = (Image) Resources.loading25;
      this.pictureBox1.Location = new Point(12, 9);
      this.pictureBox1.Name = "pictureBox1";
      this.pictureBox1.Size = new Size(52, 50);
      this.pictureBox1.TabIndex = 0;
      this.pictureBox1.TabStop = false;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(6, 22);
      this.label1.Name = "label1";
      this.label1.Size = new Size(21, 13);
      this.label1.TabIndex = 2;
      this.label1.Text = "Código";
      this.textBox1.Location = new Point(45, 19);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new Size(279, 21);
      this.textBox1.TabIndex = 1;
      this.Appearance.BackColor = Color.White;
      this.Appearance.Options.UseBackColor = true;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(339, 146);
      this.Controls.Add((Control) this.groupBox1);
      this.Name = nameof (Active);
      this.ShowIcon = false;
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "Ativar Ferramenta";
      this.Load += new EventHandler(this.Active_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      ((ISupportInitialize) this.pictureBox1).EndInit();
      this.ResumeLayout(false);
    }

    private delegate void memay();
  }
}
