// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Khac.setpoint
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper.Khac
{
  public class setpoint : XtraForm
  {
    private int solanclick = 0;
    private int _m_mapid;
    private string mes;
    private IContainer components = (IContainer) null;
    private Button button1;
    private RadioButton radioButton1;
    private RadioButton radioButton2;
    private TextBox textBox1;
    private Label label1;
    private Button button2;

    public setpoint(int mapID)
    {
      this.InitializeComponent();
      this._m_mapid = mapID;
    }

    public void SetValue(Point p)
    {
      this.mes = "Já foram definidas as 4 coordenadas. Se não estiver satisfeito, clique em \"Refazer\"";
      if (this.solanclick > 3)
      {
        int num = (int) MessageBox.Show(this.mes);
      }
      else
      {
        if (this.solanclick == 3)
        {
          TextBox textBox1 = this.textBox1;
          textBox1.Text = textBox1.Text + (object) p.X + "," + (object) p.Y;
        }
        else
        {
          TextBox textBox1 = this.textBox1;
          textBox1.Text = textBox1.Text + (object) p.X + "," + (object) p.Y + "|";
        }
        ++this.solanclick;
      }
    }

    private void button1_Click(object sender, EventArgs e)
    {
      this.mes = !(Form1.Lang == "eng") ? "Coordenadas insuficientes, selecione mais" : "Number of coordinates is not enough, please select more";
      Game_Map_Info gameMapInfo = new Game_Map_Info(this._m_mapid);
      if (this.solanclick >= 3)
      {
        if (this.radioButton1.Checked)
          gameMapInfo.updatePosX(this.textBox1.Text);
        else
          gameMapInfo.updatePosX1(this.textBox1.Text);
        this.textBox1.Text = "";
        this.solanclick = 0;
        int num = (int) MessageBox.Show("OK");
      }
      else
      {
        int num1 = (int) MessageBox.Show(this.mes);
      }
    }

    private void radioButton1_CheckedChanged(object sender, EventArgs e)
    {
      this.textBox1.Text = "";
      this.solanclick = 0;
    }

    private void radioButton2_CheckedChanged(object sender, EventArgs e)
    {
      this.textBox1.Text = "";
      this.solanclick = 0;
    }

    private void button2_Click(object sender, EventArgs e)
    {
      this.textBox1.Text = "";
      this.solanclick = 0;
    }

    private void setpoint_FormClosing(object sender, FormClosingEventArgs e) => new imgmap().Close();

    private void setpoint_Load(object sender, EventArgs e)
    {
      if (!(Form1.Lang == "eng"))
        return;
      this.button2.Text = "Reset";
      this.label1.Text = "Coordinates";
      this.button1.Text = "Agree";
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.button1 = new Button();
      this.radioButton1 = new RadioButton();
      this.radioButton2 = new RadioButton();
      this.textBox1 = new TextBox();
      this.label1 = new Label();
      this.button2 = new Button();
      this.SuspendLayout();
      this.button1.Location = new Point(55, 67);
      this.button1.Name = "button1";
      this.button1.Size = new Size(75, 23);
      this.button1.TabIndex = 0;
      this.button1.Text = "Confirmar";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new EventHandler(this.button1_Click);
      this.radioButton1.AutoSize = true;
      this.radioButton1.Checked = true;
      this.radioButton1.Location = new Point(55, 44);
      this.radioButton1.Name = "radioButton1";
      this.radioButton1.Size = new Size(48, 17);
      this.radioButton1.TabIndex = 1;
      this.radioButton1.TabStop = true;
      this.radioButton1.Text = "PosX";
      this.radioButton1.UseVisualStyleBackColor = true;
      this.radioButton1.CheckedChanged += new EventHandler(this.radioButton1_CheckedChanged);
      this.radioButton2.AutoSize = true;
      this.radioButton2.Location = new Point(109, 44);
      this.radioButton2.Name = "radioButton2";
      this.radioButton2.Size = new Size(54, 17);
      this.radioButton2.TabIndex = 2;
      this.radioButton2.TabStop = true;
      this.radioButton2.Text = "PosX1";
      this.radioButton2.UseVisualStyleBackColor = true;
      this.radioButton2.CheckedChanged += new EventHandler(this.radioButton2_CheckedChanged);
      this.textBox1.Enabled = false;
      this.textBox1.Location = new Point(84, 17);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new Size(248, 21);
      this.textBox1.TabIndex = 3;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(9, 20);
      this.label1.Name = "label1";
      this.label1.Size = new Size(40, 13);
      this.label1.TabIndex = 4;
      this.label1.Text = "Coordenada";
      this.button2.Location = new Point(146, 67);
      this.button2.Name = "button2";
      this.button2.Size = new Size(75, 23);
      this.button2.TabIndex = 5;
      this.button2.Text = "Refazer";
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Click += new EventHandler(this.button2_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(358, 115);
      this.Controls.Add((Control) this.button2);
      this.Controls.Add((Control) this.label1);
      this.Controls.Add((Control) this.textBox1);
      this.Controls.Add((Control) this.radioButton2);
      this.Controls.Add((Control) this.radioButton1);
      this.Controls.Add((Control) this.button1);
      this.Name = nameof (setpoint);
      this.Text = nameof (setpoint);
      this.TopMost = true;
      this.FormClosing += new FormClosingEventHandler(this.setpoint_FormClosing);
      this.Load += new EventHandler(this.setpoint_Load);
      this.ResumeLayout(false);
      this.PerformLayout();
    }
  }
}
