// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Item.MadeCode
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ddtank_helper.Item
{
  public class MadeCode : XtraForm
  {
    private int _mActiveID;
    private string[] _mTitle;
    private int x;
    private bool xong;
    private Thread t;
    private IContainer components = (IContainer) null;
    private LabelControl labelControl1;
    private TextEdit textEdit1;
    private TextEdit textEdit2;
    private LabelControl labelControl2;
    private SimpleButton simpleButton1;
    private ProgressBarControl progressBarControl1;
    private LabelControl labelControl3;
    private System.Windows.Forms.Timer timer1;

    public MadeCode() => this.InitializeComponent();

    public MadeCode(int ID, string Title)
    {
      this.InitializeComponent();
      this._mActiveID = ID;
      this._mTitle = Title.Trim().Split(' ');
    }

    private void MadeCode_Load(object sender, EventArgs e)
    {
      foreach (string str in this._mTitle)
        this.textEdit1.Text += this.ASCII(str[0].ToString()).ToUpper();
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      this.t = new Thread(new ThreadStart(this.Madecode));
      this.t.Start();
      this.timer1.Enabled = true;
      this.simpleButton1.Enabled = false;
    }

    public string ASCII(string value) => value.Replace("ß", "ss").Replace("Ä", "Ae").Replace("ä", "ae").Replace("Ö", "Oe").Replace("ö", "oe").Replace("Ü", "Ue").Replace("ü", "ue").Replace("à", "a").Replace("ả", "a").Replace("ã", "a").Replace("á", "a").Replace("ạ", "a").Replace("â", "a").Replace("ầ", "a").Replace("ẩ", "a").Replace("ẫ", "a").Replace("ấ", "a").Replace("ậ", "a").Replace("ă", "a").Replace("ằ", "a").Replace("ẳ", "a").Replace("ẵ", "a").Replace("ắ", "a").Replace("ặ", "a").Replace("À", "A").Replace("Ả", "A").Replace("Ã", "A").Replace("Á", "A").Replace("Ạ", "A").Replace("Â", "A").Replace("Ầ", "A").Replace("Ẩ", "A").Replace("Ẫ", "A").Replace("Ấ", "A").Replace("Ậ", "A").Replace("Ă", "A").Replace("Ằ", "A").Replace("Ẳ", "A").Replace("Ẵ", "A").Replace("Ắ", "A").Replace("Ặ", "A").Replace("A", "a").Replace("đ", "d").Replace("Đ", "D").Replace("D", "d").Replace("è", "e").Replace("ẻ", "e").Replace("ẽ", "e").Replace("é", "e").Replace("ẹ", "e").Replace("ê", "e").Replace("ề", "e").Replace("ể", "e").Replace("ễ", "e").Replace("ế", "e").Replace("ệ", "e").Replace("È", "E").Replace("Ẻ", "E").Replace("Ẽ", "E").Replace("É", "E").Replace("Ẹ", "E").Replace("Ê", "E").Replace("Ề", "E").Replace("Ể", "E").Replace("Ễ", "E").Replace("Ế", "E").Replace("Ệ", "E").Replace("E", "e").Replace("ì", "i").Replace("ỉ", "i").Replace("ĩ", "i").Replace("í", "i").Replace("ị", "i").Replace("Ì", "I").Replace("Ỉ", "I").Replace("Ĩ", "I").Replace("Í", "I").Replace("Ị", "I").Replace("I", "i").Replace("ò", "o").Replace("ỏ", "o").Replace("õ", "o").Replace("ó", "o").Replace("ọ", "o").Replace("ô", "o").Replace("ồ", "o").Replace("ổ", "o").Replace("ỗ", "o").Replace("ố", "o").Replace("ộ", "o").Replace("ơ", "o").Replace("ờ", "o").Replace("ở", "o").Replace("ỡ", "o").Replace("ớ", "o").Replace("ợ", "o").Replace("Ò", "O").Replace("Ỏ", "O").Replace("Õ", "O").Replace("Ó", "O").Replace("Ọ", "O").Replace("Ô", "O").Replace("Ồ", "O").Replace("Ổ", "O").Replace("Ỗ", "O").Replace("Ố", "O").Replace("Ộ", "O").Replace("Ơ", "O").Replace("Ờ", "O").Replace("Ở", "O").Replace("Ỡ", "O").Replace("Ớ", "O").Replace("Ợ", "O").Replace("O", "o").Replace("ù", "u").Replace("ủ", "u").Replace("ũ", "u").Replace("ú", "u").Replace("ụ", "u").Replace("ư", "u").Replace("ừ", "u").Replace("ử", "u").Replace("ữ", "u").Replace("ứ", "u").Replace("ự", "u").Replace("Ù", "U").Replace("Ủ", "U").Replace("Ũ", "U").Replace("Ú", "U").Replace("Ụ", "U").Replace("Ư", "U").Replace("Ừ", "U").Replace("Ử", "U").Replace("Ữ", "U").Replace("Ứ", "U").Replace("Ự", "U").Replace("U", "u").Replace("ỳ", "y").Replace("ỷ", "y").Replace("ỹ", "y").Replace("ý", "y").Replace("ỵ", "y").Replace("Ỳ", "Y").Replace("Ỷ", "Y").Replace("Ỹ", "Y").Replace("Ý", "Y").Replace("Ỵ", "Y").Replace("Y", "y");

    private void Madecode()
    {
      Active_Number_Info30 activeNumberInfo30 = new Active_Number_Info30(this._mActiveID);
      for (int index = 0; index < (int) Convert.ToInt16(this.textEdit2.Text); ++index)
      {
        Thread.Sleep(50);
        string str = this.madecode();
        this.makefile(str);
        activeNumberInfo30.AwardID = str;
        activeNumberInfo30.ActiveID = this._mActiveID;
        activeNumberInfo30.GetDate = DateTime.Now;
        activeNumberInfo30.Create();
        ++this.x;
      }
      this.xong = true;
      int num1 = (int) MessageBox.Show("Códigos-presente gerados. Pegue a lista de códigos na pasta Code\\code" + this.textEdit1.Text + ".txt");
    }

    private string RandomString(int size)
    {
      StringBuilder stringBuilder = new StringBuilder();
      Random random = new Random();
      for (int index = 0; index < size; ++index)
      {
        char ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26.0 * random.NextDouble() + 65.0)));
        stringBuilder.Append(ch);
      }
      return stringBuilder.ToString();
    }

    public void makefile(string value)
    {
      ham ham = new ham();
      if (!Directory.Exists("Code"))
        ham.taothumuc("Code");
      FileStream fileStream = new FileStream("Code\\code" + this.textEdit1.Text + ".txt", FileMode.Append, FileAccess.Write, FileShare.None);
      StreamWriter streamWriter = new StreamWriter((Stream) fileStream);
      streamWriter.WriteLine(value);
      streamWriter.Flush();
      streamWriter.Close();
      fileStream.Close();
    }

    public string madecode()
    {
      Random random = new Random();
      return this.ASCII(this.textEdit1.Text + this.RandomString(6) + random.Next(10000000, 99999999).ToString()).ToUpper();
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      this.progressBarControl1.Properties.Minimum = 0;
      this.progressBarControl1.Properties.Maximum = this.textEdit2.Text.ToInt();
      this.progressBarControl1.EditValue = (object) this.x;
      this.labelControl3.Text = (this.x * 100 / this.textEdit2.Text.ToInt()).ToString() + " %";
      if (!this.xong)
        return;
      this.timer1.Enabled = false;
      this.Close();
    }

    private void MadeCode_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (this.t == null)
        return;
      this.t.Abort();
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
      this.labelControl1 = new LabelControl();
      this.textEdit1 = new TextEdit();
      this.textEdit2 = new TextEdit();
      this.labelControl2 = new LabelControl();
      this.simpleButton1 = new SimpleButton();
      this.progressBarControl1 = new ProgressBarControl();
      this.labelControl3 = new LabelControl();
      this.timer1 = new System.Windows.Forms.Timer(this.components);
      this.textEdit1.Properties.BeginInit();
      this.textEdit2.Properties.BeginInit();
      this.progressBarControl1.Properties.BeginInit();
      this.SuspendLayout();
      this.labelControl1.Location = new Point(105, 16);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(33, 13);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Prefixo";
      this.textEdit1.Location = new Point(144, 13);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Size = new Size(119, 20);
      this.textEdit1.TabIndex = 1;
      this.textEdit2.EditValue = (object) "1";
      this.textEdit2.Location = new Point(218, 39);
      this.textEdit2.Name = "textEdit2";
      this.textEdit2.Size = new Size(45, 20);
      this.textEdit2.TabIndex = 3;
      this.labelControl2.Location = new Point(135, 42);
      this.labelControl2.Name = "labelControl2";
      this.labelControl2.Size = new Size(77, 13);
      this.labelControl2.TabIndex = 2;
      this.labelControl2.Text = "Quantidade de códigos a gerar";
      this.simpleButton1.Location = new Point(188, 80);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 4;
      this.simpleButton1.Text = "Gerar Código";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.progressBarControl1.Location = new Point(12, 122);
      this.progressBarControl1.Name = "progressBarControl1";
      this.progressBarControl1.Size = new Size(206, 18);
      this.progressBarControl1.TabIndex = 5;
      this.labelControl3.Location = new Point(226, 125);
      this.labelControl3.Name = "labelControl3";
      this.labelControl3.Size = new Size(17, 13);
      this.labelControl3.TabIndex = 6;
      this.labelControl3.Text = "0%";
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(275, 145);
      this.Controls.Add((Control) this.labelControl3);
      this.Controls.Add((Control) this.progressBarControl1);
      this.Controls.Add((Control) this.simpleButton1);
      this.Controls.Add((Control) this.textEdit2);
      this.Controls.Add((Control) this.labelControl2);
      this.Controls.Add((Control) this.textEdit1);
      this.Controls.Add((Control) this.labelControl1);
      this.Name = nameof (MadeCode);
      this.Text = nameof (MadeCode);
      this.FormClosing += new FormClosingEventHandler(this.MadeCode_FormClosing);
      this.Load += new EventHandler(this.MadeCode_Load);
      this.textEdit1.Properties.EndInit();
      this.textEdit2.Properties.EndInit();
      this.progressBarControl1.Properties.EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
