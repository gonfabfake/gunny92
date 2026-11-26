// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Notice.ToServer
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtank_helper.WebService;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.Notice
{
  public class ToServer : XtraForm
  {
    private CenterServiceClient client = new CenterServiceClient();
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LabelControl labelControl1;
    private SimpleButton simpleButton1;
    private TextEdit textEdit1;
    private CheckEdit checkEdit1;
    private PanelControl panelControl1;
    private SimpleButton simpleButton2;
    private TextEdit textEdit2;
    private LabelControl labelControl3;
    private LabelControl labelControl2;
    private TextEdit textEdit3;
    private LabelControl labelControl4;
    private Timer timer1;

    public ToServer() => this.InitializeComponent();

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      if (!this.checkEdit1.Checked)
      {
        try
        {
          this.client.SystemNotice("[Sistema]" + this.textEdit1.Text);
          this.client.KitoffUser(2046, "dqwd");
          this.timer1.Enabled = false;
        }
        catch
        {
          int num = (int) MessageBox.Show("Não foi possível enviar, verifique a configuração");
        }
      }
      else
      {
        this.timer1.Enabled = true;
        this.timer1.Interval = (this.textEdit3.Text.ToDouble() * 1000.0).ToInt();
      }
    }

    private void simpleButton2_Click(object sender, EventArgs e) => this.textEdit2.Text = new ham().timfiletxt();

    private void checkEdit1_CheckedChanged(object sender, EventArgs e)
    {
      if (this.checkEdit1.Checked)
      {
        this.panelControl1.Enabled = true;
      }
      else
      {
        this.panelControl1.Enabled = false;
        this.timer1.Enabled = false;
      }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      string[] strArray = new ham().docfile(this.textEdit2.Text).Split('\r');
      int index = new Random().Next(0, strArray.Length);
      this.client.SystemNotice("[Sistema]" + strArray[index].Replace("\n", ""));
    }

    private void ToServer_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.groupControl1.Text = "Info";
      this.checkEdit1.Properties.Caption = "Auto send notification";
      this.labelControl4.Text = "(by second)";
      this.simpleButton2.Text = "Find";
      this.labelControl3.Text = "Repeat time";
      this.labelControl2.Text = "Notification file path";
      this.simpleButton1.Text = "Send";
      this.labelControl1.Text = "Notification";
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
      this.checkEdit1 = new CheckEdit();
      this.panelControl1 = new PanelControl();
      this.labelControl4 = new LabelControl();
      this.textEdit3 = new TextEdit();
      this.simpleButton2 = new SimpleButton();
      this.textEdit2 = new TextEdit();
      this.labelControl3 = new LabelControl();
      this.labelControl2 = new LabelControl();
      this.simpleButton1 = new SimpleButton();
      this.textEdit1 = new TextEdit();
      this.labelControl1 = new LabelControl();
      this.timer1 = new Timer(this.components);
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.checkEdit1.Properties.BeginInit();
      this.panelControl1.BeginInit();
      this.panelControl1.SuspendLayout();
      this.textEdit3.Properties.BeginInit();
      this.textEdit2.Properties.BeginInit();
      this.textEdit1.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.checkEdit1);
      this.groupControl1.Controls.Add((Control) this.panelControl1);
      this.groupControl1.Controls.Add((Control) this.simpleButton1);
      this.groupControl1.Controls.Add((Control) this.textEdit1);
      this.groupControl1.Controls.Add((Control) this.labelControl1);
      this.groupControl1.Dock = DockStyle.Fill;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(678, 333);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.checkEdit1.Location = new Point(125, 82);
      this.checkEdit1.Name = "checkEdit1";
      this.checkEdit1.Properties.Caption = "Enviar Aviso Automaticamente";
      this.checkEdit1.Size = new Size(153, 19);
      this.checkEdit1.TabIndex = 4;
      this.checkEdit1.CheckedChanged += new EventHandler(this.checkEdit1_CheckedChanged);
      this.panelControl1.Controls.Add((Control) this.labelControl4);
      this.panelControl1.Controls.Add((Control) this.textEdit3);
      this.panelControl1.Controls.Add((Control) this.simpleButton2);
      this.panelControl1.Controls.Add((Control) this.textEdit2);
      this.panelControl1.Controls.Add((Control) this.labelControl3);
      this.panelControl1.Controls.Add((Control) this.labelControl2);
      this.panelControl1.Enabled = false;
      this.panelControl1.Location = new Point(125, 107);
      this.panelControl1.Name = "panelControl1";
      this.panelControl1.Size = new Size(427, 58);
      this.panelControl1.TabIndex = 3;
      this.labelControl4.Location = new Point(199, 35);
      this.labelControl4.Name = "labelControl4";
      this.labelControl4.Size = new Size(78, 13);
      this.labelControl4.TabIndex = 5;
      this.labelControl4.Text = "(em segundos)";
      this.textEdit3.EditValue = (object) "1";
      this.textEdit3.Location = new Point(160, 32);
      this.textEdit3.Name = "textEdit3";
      this.textEdit3.Size = new Size(33, 20);
      this.textEdit3.TabIndex = 4;
      this.simpleButton2.Location = new Point(372, 4);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(50, 17);
      this.simpleButton2.TabIndex = 3;
      this.simpleButton2.Text = "Buscar";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.textEdit2.Location = new Point(134, 2);
      this.textEdit2.Name = "textEdit2";
      this.textEdit2.Size = new Size(231, 20);
      this.textEdit2.TabIndex = 2;
      this.labelControl3.Location = new Point(6, 39);
      this.labelControl3.Name = "labelControl3";
      this.labelControl3.Size = new Size(148, 13);
      this.labelControl3.TabIndex = 1;
      this.labelControl3.Text = "Intervalo entre cada envio de aviso";
      this.labelControl2.Location = new Point(5, 5);
      this.labelControl2.Name = "labelControl2";
      this.labelControl2.Size = new Size(123, 13);
      this.labelControl2.TabIndex = 0;
      this.labelControl2.Text = "Caminho do Arquivo de Aviso";
      this.simpleButton1.Location = new Point(125, 189);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(75, 23);
      this.simpleButton1.TabIndex = 2;
      this.simpleButton1.Text = "Enviar";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.textEdit1.Location = new Point(125, 46);
      this.textEdit1.Name = "textEdit1";
      this.textEdit1.Properties.Appearance.Font = new Font("Tahoma", 14.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.textEdit1.Properties.Appearance.Options.UseFont = true;
      this.textEdit1.Size = new Size(483, 29);
      this.textEdit1.TabIndex = 1;
      this.labelControl1.Appearance.Font = new Font("Tahoma", 14.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.labelControl1.Location = new Point(5, 49);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(91, 23);
      this.labelControl1.TabIndex = 0;
      this.labelControl1.Text = "Aviso";
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(678, 333);
      this.Controls.Add((Control) this.groupControl1);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (ToServer);
      this.Text = nameof (ToServer);
      this.Load += new EventHandler(this.ToServer_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.groupControl1.PerformLayout();
      this.checkEdit1.Properties.EndInit();
      this.panelControl1.EndInit();
      this.panelControl1.ResumeLayout(false);
      this.panelControl1.PerformLayout();
      this.textEdit3.Properties.EndInit();
      this.textEdit2.Properties.EndInit();
      this.textEdit1.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
