// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.Yahoo
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using Nhok.YMSG;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper.Khac
{
  public class Yahoo : XtraForm
  {
    private YMSGClient m_ymsgClient = new YMSGClient();
    private bool m_bBusy = false;
    private string[] noidungfilecuphap;
    private ham h = new ham();
    private IContainer components = (IContainer) null;
    private Button button1;
    private Label label1;
    private TextBox txtaccount;
    private TextBox txtpw;
    private Label label2;
    private GroupBox groupBox1;
    private Panel panel2;
    private Panel panel1;
    private Button button2;
    private TextBox txtpath;
    private Label label4;
    private Button button3;
    private System.Windows.Forms.Timer timer2;
    private System.Windows.Forms.Timer timer1;
    private Button button4;
    private GroupControl groupControl2;
    private GroupControl groupControl1;
    private Button button5;
    private System.Windows.Forms.Timer timer3;

    public Yahoo()
    {
      this.InitializeComponent();
      this.m_ymsgClient.onSent += new YMSGClient.OnSentEventHandler(this.Sent);
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
    }

    private void button2_Click(object sender, EventArgs e) => this.txtpath.Text = this.h.timfiletxt();

    private void Sent(string _strMesseger, string _strTargetUser)
    {
    }

    private void button1_Click(object sender, EventArgs e)
    {
      try
      {
        this.m_ymsgClient.Login(this.txtaccount.Text, this.txtpw.Text);
        this.timer2.Enabled = true;
        this.panel1.Enabled = false;
        this.panel2.Enabled = true;
        this.timer3.Enabled = true;
      }
      catch
      {
        int num = (int) MessageBox.Show("Erro, tente novamente");
        this.Close();
      }
    }

    private void timer2_Tick(object sender, EventArgs e) => this.m_ymsgClient.Ping();

    private void button3_Click(object sender, EventArgs e)
    {
      if (this.txtpath.Text != "")
      {
        this.noidungfilecuphap = Regex.Split(this.h.docfile(this.txtpath.Text), "\r\n");
        this.timer1.Enabled = true;
        this.button3.Enabled = false;
        this.button5.Enabled = true;
      }
      else
      {
        int num = (int) XtraMessageBox.Show("Selecione primeiro o arquivo com o conteúdo da sintaxe!");
      }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      try
      {
        string[] lastMessger = this.m_ymsgClient.LastMessger;
        if (lastMessger == null)
          return;
        string str1 = lastMessger[0];
        bool flag = true;
        for (int index = 0; index < this.noidungfilecuphap.Length; ++index)
        {
          string str2 = this.noidungfilecuphap[index].Split('|')[0];
          int num = this.noidungfilecuphap[index].Split('|')[1].ToInt();
          if (lastMessger[1].IndexOf(str2) > -1)
          {
            flag = false;
            DataTable awardIdAndNickName = Yahoo_Data.GetListByAwardIDAndNickName(num, str1);
            if (awardIdAndNickName.Rows.Count == 0)
            {
              DataTable listSendYahoo = Active_Number_Data30.GetListSendYahoo(false, num);
              if (listSendYahoo.Rows.Count > 0)
              {
                string str3 = listSendYahoo.Rows[0]["AwardID"].ToString();
                new Yahoo_Info()
                {
                  AwardID = num,
                  Code = str3,
                  NickName = str1
                }.Create();
                this.m_ymsgClient.Send(str1, "Olá " + str1 + ", este é o seu código: <b>" + str3 + "</b>, atenção: cada pessoa só pode pegar 1 código, por favor não peça outro por PM. Obrigado por jogar o nosso Gunny!");
                break;
              }
              this.m_ymsgClient.Send(str1, "Olá " + str1 + ", desculpe, no momento os códigos acabaram, envie um PM mais tarde. Obrigado por jogar o nosso Gunny!");
              break;
            }
            this.m_ymsgClient.Send(str1, "Você já recebeu este código, seu código é: <b>" + awardIdAndNickName.Rows[0]["Code"].ToString() + "</b>");
            break;
          }
        }
        if (!flag)
          return;
        this.m_ymsgClient.Send(str1, "Olá! Parece que você digitou o comando errado e por isso não foi possível gerar o código. Se você não conhece a sintaxe para receber o código, acesse http://forum.gun30.net para mais detalhes. Obrigado! :)");
      }
      catch
      {
      }
    }

    private void button4_Click(object sender, EventArgs e)
    {
      this.m_ymsgClient.Logout();
      this.timer1.Enabled = false;
      this.timer2.Enabled = false;
      this.panel2.Enabled = false;
      this.panel1.Enabled = true;
    }

    private void button5_Click(object sender, EventArgs e)
    {
      this.timer1.Enabled = false;
      this.button5.Enabled = false;
      this.button3.Enabled = true;
    }

    private void timer3_Tick(object sender, EventArgs e)
    {
      try
      {
        this.timer1.Enabled = false;
        this.timer2.Enabled = false;
        this.m_ymsgClient.Logout();
        this.m_ymsgClient.Login(this.txtaccount.Text, this.txtpw.Text);
        this.timer2.Enabled = true;
        if (!(this.txtpath.Text != ""))
          return;
        this.noidungfilecuphap = Regex.Split(this.h.docfile(this.txtpath.Text), "\r\n");
        this.timer1.Enabled = true;
      }
      catch
      {
        Thread.Sleep(30000);
        this.m_ymsgClient.Login(this.txtaccount.Text, this.txtpw.Text);
        this.timer2.Enabled = true;
        if (!(this.txtpath.Text != ""))
          return;
        this.noidungfilecuphap = Regex.Split(this.h.docfile(this.txtpath.Text), "\r\n");
        this.timer1.Enabled = true;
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
      this.button1 = new Button();
      this.label1 = new Label();
      this.txtaccount = new TextBox();
      this.txtpw = new TextBox();
      this.label2 = new Label();
      this.groupBox1 = new GroupBox();
      this.groupControl2 = new GroupControl();
      this.panel2 = new Panel();
      this.button5 = new Button();
      this.button4 = new Button();
      this.button3 = new Button();
      this.button2 = new Button();
      this.txtpath = new TextBox();
      this.label4 = new Label();
      this.panel1 = new Panel();
      this.groupControl1 = new GroupControl();
      this.timer2 = new System.Windows.Forms.Timer(this.components);
      this.timer1 = new System.Windows.Forms.Timer(this.components);
      this.timer3 = new System.Windows.Forms.Timer(this.components);
      this.groupBox1.SuspendLayout();
      this.groupControl2.BeginInit();
      this.groupControl2.SuspendLayout();
      this.panel2.SuspendLayout();
      this.panel1.SuspendLayout();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.SuspendLayout();
      this.button1.Location = new Point(83, 90);
      this.button1.Name = "button1";
      this.button1.Size = new Size(75, 23);
      this.button1.TabIndex = 0;
      this.button1.Text = "Entrar";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new EventHandler(this.button1_Click);
      this.label1.AutoSize = true;
      this.label1.Location = new Point(13, 22);
      this.label1.Name = "label1";
      this.label1.Size = new Size(53, 13);
      this.label1.TabIndex = 1;
      this.label1.Text = "Conta";
      this.txtaccount.Location = new Point(83, 19);
      this.txtaccount.Name = "txtaccount";
      this.txtaccount.Size = new Size(159, 21);
      this.txtaccount.TabIndex = 2;
      this.txtpw.Location = new Point(83, 54);
      this.txtpw.Name = "txtpw";
      this.txtpw.Size = new Size(159, 21);
      this.txtpw.TabIndex = 4;
      this.txtpw.UseSystemPasswordChar = true;
      this.label2.AutoSize = true;
      this.label2.Location = new Point(13, 62);
      this.label2.Name = "label2";
      this.label2.Size = new Size(51, 13);
      this.label2.TabIndex = 3;
      this.label2.Text = "Senha";
      this.groupBox1.Controls.Add((Control) this.groupControl2);
      this.groupBox1.Controls.Add((Control) this.panel1);
      this.groupBox1.Dock = DockStyle.Fill;
      this.groupBox1.Location = new Point(0, 0);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new Size(557, 334);
      this.groupBox1.TabIndex = 5;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Informações";
      this.groupControl2.Controls.Add((Control) this.panel2);
      this.groupControl2.Location = new Point(12, 160);
      this.groupControl2.Name = "groupControl2";
      this.groupControl2.Size = new Size(515, 158);
      this.groupControl2.TabIndex = 7;
      this.groupControl2.Text = "Responder Automaticamente no Yahoo";
      this.panel2.Controls.Add((Control) this.button5);
      this.panel2.Controls.Add((Control) this.button4);
      this.panel2.Controls.Add((Control) this.button3);
      this.panel2.Controls.Add((Control) this.button2);
      this.panel2.Controls.Add((Control) this.txtpath);
      this.panel2.Controls.Add((Control) this.label4);
      this.panel2.Enabled = false;
      this.panel2.Location = new Point(22, 25);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(472, 100);
      this.panel2.TabIndex = 6;
      this.button5.Enabled = false;
      this.button5.Location = new Point(158, 51);
      this.button5.Name = "button5";
      this.button5.Size = new Size(75, 23);
      this.button5.TabIndex = 12;
      this.button5.Text = "Parar";
      this.button5.UseVisualStyleBackColor = true;
      this.button5.Click += new EventHandler(this.button5_Click);
      this.button4.Location = new Point(248, 51);
      this.button4.Name = "button4";
      this.button4.Size = new Size(123, 23);
      this.button4.TabIndex = 11;
      this.button4.Text = "Sair do Yahoo";
      this.button4.UseVisualStyleBackColor = true;
      this.button4.Click += new EventHandler(this.button4_Click);
      this.button3.Location = new Point(76, 52);
      this.button3.Name = "button3";
      this.button3.Size = new Size(75, 23);
      this.button3.TabIndex = 10;
      this.button3.Text = "Iniciar Bot";
      this.button3.UseVisualStyleBackColor = true;
      this.button3.Click += new EventHandler(this.button3_Click);
      this.button2.Location = new Point(395, 22);
      this.button2.Name = "button2";
      this.button2.Size = new Size(38, 23);
      this.button2.TabIndex = 9;
      this.button2.Text = "...";
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Click += new EventHandler(this.button2_Click);
      this.txtpath.Location = new Point(76, 24);
      this.txtpath.Name = "txtpath";
      this.txtpath.Size = new Size(313, 21);
      this.txtpath.TabIndex = 8;
      this.label4.AutoSize = true;
      this.label4.Location = new Point(3, 27);
      this.label4.Name = "label4";
      this.label4.Size = new Size(67, 13);
      this.label4.TabIndex = 7;
      this.label4.Text = "Arquivo de Conteúdo";
      this.panel1.Controls.Add((Control) this.groupControl1);
      this.panel1.Location = new Point(12, 20);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(270, 134);
      this.panel1.TabIndex = 5;
      this.groupControl1.Controls.Add((Control) this.label2);
      this.groupControl1.Controls.Add((Control) this.button1);
      this.groupControl1.Controls.Add((Control) this.label1);
      this.groupControl1.Controls.Add((Control) this.txtaccount);
      this.groupControl1.Controls.Add((Control) this.txtpw);
      this.groupControl1.Location = new Point(7, 3);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(248, 128);
      this.groupControl1.TabIndex = 7;
      this.groupControl1.Text = "Login";
      this.timer2.Interval = 5000;
      this.timer2.Tick += new EventHandler(this.timer2_Tick);
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.timer3.Interval = 1800000;
      this.timer3.Tick += new EventHandler(this.timer3_Tick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(557, 334);
      this.Controls.Add((Control) this.groupBox1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (Yahoo);
      this.Text = nameof (Yahoo);
      this.groupBox1.ResumeLayout(false);
      this.groupControl2.EndInit();
      this.groupControl2.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.panel2.PerformLayout();
      this.panel1.ResumeLayout(false);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.ResumeLayout(false);
    }
  }
}
