// Decompiled with JetBrains decompiler
// Type: GunnyAdmin.Goods.FrmSendGoods
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using Bussiness;
using ddtank_helper;
using ddtank_helper.WebService;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace GunnyAdmin.Goods
{
  public class FrmSendGoods : XtraForm
  {
    private WebClient client;
    private int iUserID = 0;
    private bool[] listChoose;
    private int[] temlistID = new int[5];
    private PictureBox[] listPictuerBox;
    private LabelControl[] listName;
    private TextEdit[] listSoLuong;
    private TextEdit[] listValiday;
    private TextEdit[] listCH;
    private TextEdit[] listAK;
    private TextEdit[] listDF;
    private TextEdit[] listLK;
    private TextEdit[] listAG;
    private CheckBox[] listKhoa;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private PanelControl panelControl1;
    private PictureBox pictureBox1;
    private LabelControl labelControl3;
    private LabelControl labelControl2;
    private TextEdit txtCount1;
    private TextEdit txtValiDay1;
    private TextEdit txtAG1;
    private TextEdit txtDF1;
    private TextEdit txtLK1;
    private TextEdit txtAT1;
    private LabelControl labeName1;
    private PictureBox ptbImg1;
    private LabelControl labelControl4;
    private LabelControl labelControl5;
    private LabelControl labelControl6;
    private LabelControl labelControl7;
    private LabelControl labelControl8;
    private TextEdit txtCH1;
    private CheckBox ckeKhoa1;
    private CheckBox ckeKhoa2;
    private LabelControl labelControl1;
    private TextEdit txtCH2;
    private LabelControl labelControl9;
    private LabelControl labelControl10;
    private LabelControl labelControl11;
    private LabelControl labelControl12;
    private LabelControl labelControl13;
    private LabelControl labelControl14;
    private TextEdit txtCount2;
    private TextEdit txtValiDay2;
    private TextEdit txtAG2;
    private TextEdit txtDF2;
    private TextEdit txtLK2;
    private TextEdit txtAT2;
    private LabelControl labeName2;
    private PictureBox ptbImg2;
    private CheckBox ckeKhoa3;
    private LabelControl labelControl16;
    private TextEdit txtCH3;
    private LabelControl labelControl17;
    private LabelControl labelControl18;
    private LabelControl labelControl19;
    private LabelControl labelControl20;
    private LabelControl labelControl21;
    private LabelControl labelControl22;
    private TextEdit txtCount3;
    private TextEdit txtValiDay3;
    private TextEdit txtAG3;
    private TextEdit txtDF3;
    private TextEdit txtLK3;
    private TextEdit txtAT3;
    private LabelControl labeName3;
    private PictureBox ptbIm3;
    private CheckBox ckeKhoa4;
    private LabelControl labelControl24;
    private TextEdit txtCH4;
    private LabelControl labelControl25;
    private LabelControl labelControl26;
    private LabelControl labelControl27;
    private LabelControl labelControl28;
    private LabelControl labelControl29;
    private LabelControl labelControl30;
    private TextEdit txtCount4;
    private TextEdit txtValiDay4;
    private TextEdit txtAG4;
    private TextEdit txtDF4;
    private TextEdit txtLK4;
    private TextEdit txtAT4;
    private LabelControl labeName4;
    private PictureBox ptbIm4;
    private CheckBox ckeKhoa5;
    private LabelControl labelControl32;
    private TextEdit txtCH5;
    private LabelControl labelControl33;
    private LabelControl labelControl34;
    private LabelControl labelControl35;
    private LabelControl labelControl36;
    private LabelControl labelControl37;
    private LabelControl labelControl38;
    private TextEdit txtCount5;
    private TextEdit txtValiDay5;
    private TextEdit txtAG5;
    private TextEdit txtDF5;
    private TextEdit txtLK5;
    private TextEdit txtAT5;
    private LabelControl labeName5;
    private PictureBox ptbImg5;
    private SimpleButton simpleButton1;
    private GridControl gridControl1;
    private GridView gridView1;
    private GridColumn colTemplateID;
    private GridColumn colName;
    private GridColumn colCategoryID;
    private GridColumn colPic;
    private GridColumn colNeedSex;
    private GroupControl groupControl2;
    private SimpleButton simpleButton2;
    private Label label3;
    private TextEdit textEdit3;
    private Label label2;
    private TextEdit textEdit2;
    private Label label4;
    private TextEdit txtGold;
    private Label label1;
    private TextEdit txtMoney;

    public FrmSendGoods(int iUserID)
    {
      this.InitializeComponent();
      this.client = new WebClient();
      this.client.Headers.Add("user-agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
      this.client.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
      this.client.Headers.Add("Accept-Language", "en-US,en;q=0.5");
      this.iUserID = iUserID;
      this.listChoose = new bool[5];
      this.listPictuerBox = new PictureBox[5]
      {
        this.ptbImg1,
        this.ptbImg2,
        this.ptbIm3,
        this.ptbIm4,
        this.ptbImg5
      };
      this.listName = new LabelControl[5]
      {
        this.labeName1,
        this.labeName2,
        this.labeName3,
        this.labeName4,
        this.labeName5
      };
      this.listSoLuong = new TextEdit[5]
      {
        this.txtCount1,
        this.txtCount2,
        this.txtCount3,
        this.txtCount4,
        this.txtCount5
      };
      this.listValiday = new TextEdit[5]
      {
        this.txtValiDay1,
        this.txtValiDay2,
        this.txtValiDay3,
        this.txtValiDay4,
        this.txtValiDay5
      };
      this.listCH = new TextEdit[5]
      {
        this.txtCH1,
        this.txtCH2,
        this.txtCH3,
        this.txtCH4,
        this.txtCH5
      };
      this.listAK = new TextEdit[5]
      {
        this.txtAT1,
        this.txtAT2,
        this.txtAT3,
        this.txtAT4,
        this.txtAT5
      };
      this.listDF = new TextEdit[5]
      {
        this.txtDF1,
        this.txtDF2,
        this.txtDF3,
        this.txtDF4,
        this.txtDF5
      };
      this.listLK = new TextEdit[5]
      {
        this.txtLK1,
        this.txtLK2,
        this.txtLK3,
        this.txtLK4,
        this.txtLK5
      };
      this.listAG = new TextEdit[5]
      {
        this.txtAG1,
        this.txtAG2,
        this.txtAG3,
        this.txtAG4,
        this.txtAG5
      };
      this.listKhoa = new CheckBox[5]
      {
        this.ckeKhoa1,
        this.ckeKhoa2,
        this.ckeKhoa3,
        this.ckeKhoa4,
        this.ckeKhoa5
      };
    }

    private void FrmSendGoods_Load(object sender, EventArgs e)
    {
      this.gridControl1.DataSource = (object) Shop_Goods_Data.GetList();
      if (!(Form1.Lang == "eng"))
        return;
      this.groupControl1.Text = "List item";
      this.simpleButton1.Text = "Choose";
      this.labelControl2.Text = "Valid Day";
      this.labelControl8.Text = "Str";
      this.ckeKhoa1.Text = "Bind";
      this.labelControl14.Text = "Valid Day";
      this.labeName1.Text = "Name";
      this.labeName2.Text = "Name";
      this.labeName3.Text = "Name";
      this.labeName4.Text = "Name";
      this.labeName5.Text = "Name";
      this.labelControl16.Text = "Str";
      this.labelControl22.Text = "Valid Day";
      this.labeName3.Text = "Name";
      this.labelControl24.Text = "Str";
      this.labelControl30.Text = "Valid Day";
      this.labelControl32.Text = "Str";
      this.labelControl38.Text = "Valid Day";
      this.label4.Text = "Gold";
      this.label1.Text = "Coin";
      this.label3.Text = "Content";
      this.textEdit3.EditValue = (object) "This is a letter sent from the system, please do not replay";
      this.textEdit2.EditValue = (object) "Send from System";
      this.simpleButton2.Text = "Send";
      this.groupControl2.Text = "Items attachments";
      this.label2.Text = "Title";
    }

    private void gridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
    {
      try
      {
        if (this.gridView1.GetFocusedRowCellValue(this.colPic) == null)
          return;
        string hdPic = this.gridView1.GetFocusedRowCellValue(this.colPic).ToString();
        string hdsex = this.gridView1.GetFocusedRowCellValue(this.colNeedSex).ToString();
        this.gridView1.GetFocusedRowCellValue(this.colTemplateID).ToString();
        this.pictureBox1.Image = this.client.DownloadData(DDTankUtils.ConvertImages(this.gridView1.GetFocusedRowCellValue(this.colCategoryID).ToInt(), hdPic, hdsex)).ToImage();
      }
      catch
      {
      }
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
      for (int index = 0; index < 5; ++index)
      {
        if (!this.listChoose[index])
        {
          try
          {
            this.temlistID[index] = this.gridView1.GetFocusedRowCellValue(this.colTemplateID).ToInt();
            string hdPic = this.gridView1.GetFocusedRowCellValue(this.colPic).ToString();
            string hdsex = this.gridView1.GetFocusedRowCellValue(this.colNeedSex).ToString();
            int Category = this.gridView1.GetFocusedRowCellValue(this.colCategoryID).ToInt();
            string address = DDTankUtils.ConvertImages(Category, hdPic, hdsex);
            string str = this.gridView1.GetFocusedRowCellValue(this.colName).ToString();
            this.listPictuerBox[index].Image = this.client.DownloadData(address).ToImage();
            this.listChoose[index] = true;
            this.listName[index].Text = str;
            switch (Category)
            {
              case 11:
                this.listSoLuong[index].Text = "1";
                this.listSoLuong[index].Enabled = true;
                break;
              case 34:
                this.listSoLuong[index].Text = "1";
                this.listSoLuong[index].Enabled = true;
                break;
              default:
                this.listSoLuong[index].Text = "1";
                this.listSoLuong[index].Enabled = false;
                break;
            }
            this.listAK[index].Text = "0";
            this.listDF[index].Text = "0";
            this.listAG[index].Text = "0";
            this.listLK[index].Text = "0";
            this.listCH[index].Text = "0";
            this.listValiday[index].Text = "0";
            break;
          }
          catch
          {
          }
        }
      }
    }

    private void ptbImg1_Click(object sender, EventArgs e)
    {
      this.listChoose[0] = false;
      this.listPictuerBox[0].Image = (Image) null;
    }

    private void ptbImg2_Click(object sender, EventArgs e)
    {
      this.listChoose[1] = false;
      this.listPictuerBox[1].Image = (Image) null;
    }

    private void ptbIm3_Click(object sender, EventArgs e)
    {
      this.listChoose[2] = false;
      this.listPictuerBox[2].Image = (Image) null;
    }

    private void ptbIm4_Click(object sender, EventArgs e)
    {
      this.listChoose[3] = false;
      this.listPictuerBox[3].Image = (Image) null;
    }

    private void ptbImg5_Click(object sender, EventArgs e)
    {
      this.listChoose[4] = false;
      this.listPictuerBox[4].Image = (Image) null;
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
      PlayerBussiness playerBussiness = new PlayerBussiness();
      string str = "";
      for (int index = 0; index < 5; ++index)
      {
        if (this.listChoose[index])
        {
          str = str + (object) this.temlistID[index] + "," + this.listSoLuong[index].Text + "," + this.listValiday[index].Text + "," + this.listCH[index].Text + "," + this.listAK[index].Text + "," + this.listDF[index].Text + "," + this.listAG[index].Text + "," + this.listLK[index].Text + "," + this.listKhoa[index].Checked.ToString() + "|";
          this.listChoose[index] = false;
          this.listPictuerBox[index].Image = (Image) null;
          this.listAK[index].Text = "0";
          this.listDF[index].Text = "0";
          this.listAG[index].Text = "0";
          this.listLK[index].Text = "0";
          this.listCH[index].Text = "0";
        }
      }
      playerBussiness.SendMailAndItem(this.textEdit2.Text, this.textEdit3.Text, this.iUserID, this.txtGold.Text.ToInt(), this.txtMoney.Text.ToInt(), str);
      CenterServiceClient centerServiceClient = new CenterServiceClient();
      centerServiceClient.MailNotice(this.iUserID);
      centerServiceClient.Close();
      int num = (int) MessageBox.Show("Send OK");
    }

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupControl1 = new GroupControl();
      this.gridControl1 = new GridControl();
      this.gridView1 = new GridView();
      this.colTemplateID = new GridColumn();
      this.colName = new GridColumn();
      this.colCategoryID = new GridColumn();
      this.colPic = new GridColumn();
      this.colNeedSex = new GridColumn();
      this.panelControl1 = new PanelControl();
      this.simpleButton1 = new SimpleButton();
      this.pictureBox1 = new PictureBox();
      this.labelControl3 = new LabelControl();
      this.labelControl2 = new LabelControl();
      this.txtCount1 = new TextEdit();
      this.txtValiDay1 = new TextEdit();
      this.txtAG1 = new TextEdit();
      this.txtDF1 = new TextEdit();
      this.txtLK1 = new TextEdit();
      this.txtAT1 = new TextEdit();
      this.labeName1 = new LabelControl();
      this.ptbImg1 = new PictureBox();
      this.labelControl4 = new LabelControl();
      this.labelControl5 = new LabelControl();
      this.labelControl6 = new LabelControl();
      this.labelControl7 = new LabelControl();
      this.labelControl8 = new LabelControl();
      this.txtCH1 = new TextEdit();
      this.ckeKhoa1 = new CheckBox();
      this.ckeKhoa2 = new CheckBox();
      this.labelControl1 = new LabelControl();
      this.txtCH2 = new TextEdit();
      this.labelControl9 = new LabelControl();
      this.labelControl10 = new LabelControl();
      this.labelControl11 = new LabelControl();
      this.labelControl12 = new LabelControl();
      this.labelControl13 = new LabelControl();
      this.labelControl14 = new LabelControl();
      this.txtCount2 = new TextEdit();
      this.txtValiDay2 = new TextEdit();
      this.txtAG2 = new TextEdit();
      this.txtDF2 = new TextEdit();
      this.txtLK2 = new TextEdit();
      this.txtAT2 = new TextEdit();
      this.labeName2 = new LabelControl();
      this.ptbImg2 = new PictureBox();
      this.ckeKhoa3 = new CheckBox();
      this.labelControl16 = new LabelControl();
      this.txtCH3 = new TextEdit();
      this.labelControl17 = new LabelControl();
      this.labelControl18 = new LabelControl();
      this.labelControl19 = new LabelControl();
      this.labelControl20 = new LabelControl();
      this.labelControl21 = new LabelControl();
      this.labelControl22 = new LabelControl();
      this.txtCount3 = new TextEdit();
      this.txtValiDay3 = new TextEdit();
      this.txtAG3 = new TextEdit();
      this.txtDF3 = new TextEdit();
      this.txtLK3 = new TextEdit();
      this.txtAT3 = new TextEdit();
      this.labeName3 = new LabelControl();
      this.ptbIm3 = new PictureBox();
      this.ckeKhoa4 = new CheckBox();
      this.labelControl24 = new LabelControl();
      this.txtCH4 = new TextEdit();
      this.labelControl25 = new LabelControl();
      this.labelControl26 = new LabelControl();
      this.labelControl27 = new LabelControl();
      this.labelControl28 = new LabelControl();
      this.labelControl29 = new LabelControl();
      this.labelControl30 = new LabelControl();
      this.txtCount4 = new TextEdit();
      this.txtValiDay4 = new TextEdit();
      this.txtAG4 = new TextEdit();
      this.txtDF4 = new TextEdit();
      this.txtLK4 = new TextEdit();
      this.txtAT4 = new TextEdit();
      this.labeName4 = new LabelControl();
      this.ptbIm4 = new PictureBox();
      this.ckeKhoa5 = new CheckBox();
      this.labelControl32 = new LabelControl();
      this.txtCH5 = new TextEdit();
      this.labelControl33 = new LabelControl();
      this.labelControl34 = new LabelControl();
      this.labelControl35 = new LabelControl();
      this.labelControl36 = new LabelControl();
      this.labelControl37 = new LabelControl();
      this.labelControl38 = new LabelControl();
      this.txtCount5 = new TextEdit();
      this.txtValiDay5 = new TextEdit();
      this.txtAG5 = new TextEdit();
      this.txtDF5 = new TextEdit();
      this.txtLK5 = new TextEdit();
      this.txtAT5 = new TextEdit();
      this.labeName5 = new LabelControl();
      this.ptbImg5 = new PictureBox();
      this.groupControl2 = new GroupControl();
      this.label4 = new Label();
      this.txtGold = new TextEdit();
      this.label1 = new Label();
      this.txtMoney = new TextEdit();
      this.label3 = new Label();
      this.textEdit3 = new TextEdit();
      this.label2 = new Label();
      this.textEdit2 = new TextEdit();
      this.simpleButton2 = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.gridControl1.BeginInit();
      this.gridView1.BeginInit();
      this.panelControl1.BeginInit();
      this.panelControl1.SuspendLayout();
      ((ISupportInitialize) this.pictureBox1).BeginInit();
      this.txtCount1.Properties.BeginInit();
      this.txtValiDay1.Properties.BeginInit();
      this.txtAG1.Properties.BeginInit();
      this.txtDF1.Properties.BeginInit();
      this.txtLK1.Properties.BeginInit();
      this.txtAT1.Properties.BeginInit();
      ((ISupportInitialize) this.ptbImg1).BeginInit();
      this.txtCH1.Properties.BeginInit();
      this.txtCH2.Properties.BeginInit();
      this.txtCount2.Properties.BeginInit();
      this.txtValiDay2.Properties.BeginInit();
      this.txtAG2.Properties.BeginInit();
      this.txtDF2.Properties.BeginInit();
      this.txtLK2.Properties.BeginInit();
      this.txtAT2.Properties.BeginInit();
      ((ISupportInitialize) this.ptbImg2).BeginInit();
      this.txtCH3.Properties.BeginInit();
      this.txtCount3.Properties.BeginInit();
      this.txtValiDay3.Properties.BeginInit();
      this.txtAG3.Properties.BeginInit();
      this.txtDF3.Properties.BeginInit();
      this.txtLK3.Properties.BeginInit();
      this.txtAT3.Properties.BeginInit();
      ((ISupportInitialize) this.ptbIm3).BeginInit();
      this.txtCH4.Properties.BeginInit();
      this.txtCount4.Properties.BeginInit();
      this.txtValiDay4.Properties.BeginInit();
      this.txtAG4.Properties.BeginInit();
      this.txtDF4.Properties.BeginInit();
      this.txtLK4.Properties.BeginInit();
      this.txtAT4.Properties.BeginInit();
      ((ISupportInitialize) this.ptbIm4).BeginInit();
      this.txtCH5.Properties.BeginInit();
      this.txtCount5.Properties.BeginInit();
      this.txtValiDay5.Properties.BeginInit();
      this.txtAG5.Properties.BeginInit();
      this.txtDF5.Properties.BeginInit();
      this.txtLK5.Properties.BeginInit();
      this.txtAT5.Properties.BeginInit();
      ((ISupportInitialize) this.ptbImg5).BeginInit();
      this.groupControl2.BeginInit();
      this.groupControl2.SuspendLayout();
      this.txtGold.Properties.BeginInit();
      this.txtMoney.Properties.BeginInit();
      this.textEdit3.Properties.BeginInit();
      this.textEdit2.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.gridControl1);
      this.groupControl1.Dock = DockStyle.Left;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(407, 417);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Lista de Itens";
      this.gridControl1.Dock = DockStyle.Fill;
      this.gridControl1.Location = new Point(2, 22);
      this.gridControl1.MainView = (BaseView) this.gridView1;
      this.gridControl1.Name = "gridControl1";
      this.gridControl1.Size = new Size(403, 393);
      this.gridControl1.TabIndex = 0;
      this.gridControl1.ViewCollection.AddRange(new BaseView[1]
      {
        (BaseView) this.gridView1
      });
      this.gridView1.Columns.AddRange(new GridColumn[5]
      {
        this.colTemplateID,
        this.colName,
        this.colCategoryID,
        this.colPic,
        this.colNeedSex
      });
      this.gridView1.GridControl = this.gridControl1;
      this.gridView1.Name = "gridView1";
      this.gridView1.OptionsBehavior.Editable = false;
      this.gridView1.OptionsView.ShowAutoFilterRow = true;
      this.gridView1.FocusedRowChanged += new FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
      this.colTemplateID.Caption = "TemplateID";
      this.colTemplateID.FieldName = "TemplateID";
      this.colTemplateID.Name = "colTemplateID";
      this.colTemplateID.Visible = true;
      this.colTemplateID.VisibleIndex = 0;
      this.colTemplateID.Width = 166;
      this.colName.Caption = "Name";
      this.colName.FieldName = "Name";
      this.colName.Name = "colName";
      this.colName.Visible = true;
      this.colName.VisibleIndex = 1;
      this.colName.Width = 491;
      this.colCategoryID.Caption = "CategoryID";
      this.colCategoryID.FieldName = "CategoryID";
      this.colCategoryID.Name = "colCategoryID";
      this.colCategoryID.Visible = true;
      this.colCategoryID.VisibleIndex = 2;
      this.colCategoryID.Width = 267;
      this.colPic.Caption = "Pic";
      this.colPic.FieldName = "Pic";
      this.colPic.Name = "colPic";
      this.colNeedSex.Caption = "NeedSex";
      this.colNeedSex.FieldName = "NeedSex";
      this.colNeedSex.Name = "colNeedSex";
      this.colNeedSex.Visible = true;
      this.colNeedSex.VisibleIndex = 3;
      this.colNeedSex.Width = 256;
      this.panelControl1.Controls.Add((Control) this.simpleButton1);
      this.panelControl1.Controls.Add((Control) this.pictureBox1);
      this.panelControl1.Dock = DockStyle.Left;
      this.panelControl1.Location = new Point(407, 0);
      this.panelControl1.Name = "panelControl1";
      this.panelControl1.Size = new Size(87, 417);
      this.panelControl1.TabIndex = 1;
      this.simpleButton1.Location = new Point(8, 117);
      this.simpleButton1.Name = "simpleButton1";
      this.simpleButton1.Size = new Size(70, 23);
      this.simpleButton1.TabIndex = 1;
      this.simpleButton1.Text = "Selecionar";
      this.simpleButton1.Click += new EventHandler(this.simpleButton1_Click);
      this.pictureBox1.Location = new Point(8, 13);
      this.pictureBox1.Name = "pictureBox1";
      this.pictureBox1.Size = new Size(70, 70);
      this.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
      this.pictureBox1.TabIndex = 0;
      this.pictureBox1.TabStop = false;
      this.labelControl3.Location = new Point(195, 53);
      this.labelControl3.Name = "labelControl3";
      this.labelControl3.Size = new Size(11, 13);
      this.labelControl3.TabIndex = 21;
      this.labelControl3.Text = "SL";
      this.labelControl2.Location = new Point(91, 53);
      this.labelControl2.Name = "labelControl2";
      this.labelControl2.Size = new Size(46, 13);
      this.labelControl2.TabIndex = 20;
      this.labelControl2.Text = "Validade";
      this.txtCount1.Location = new Point(215, 48);
      this.txtCount1.Name = "txtCount1";
      this.txtCount1.Size = new Size(46, 20);
      this.txtCount1.TabIndex = 19;
      this.txtValiDay1.Location = new Point(143, 50);
      this.txtValiDay1.Name = "txtValiDay1";
      this.txtValiDay1.Size = new Size(46, 20);
      this.txtValiDay1.TabIndex = 18;
      this.txtAG1.Location = new Point(214, 114);
      this.txtAG1.Name = "txtAG1";
      this.txtAG1.Size = new Size(46, 20);
      this.txtAG1.TabIndex = 17;
      this.txtDF1.Location = new Point(214, 93);
      this.txtDF1.Name = "txtDF1";
      this.txtDF1.Size = new Size(46, 20);
      this.txtDF1.TabIndex = 16;
      this.txtLK1.Location = new Point(143, 114);
      this.txtLK1.Name = "txtLK1";
      this.txtLK1.Size = new Size(46, 20);
      this.txtLK1.TabIndex = 15;
      this.txtAT1.Location = new Point(143, 93);
      this.txtAT1.Name = "txtAT1";
      this.txtAT1.Size = new Size(46, 20);
      this.txtAT1.TabIndex = 14;
      this.labeName1.Location = new Point(25, 38);
      this.labeName1.Name = "labeName1";
      this.labeName1.Size = new Size(18, 13);
      this.labeName1.TabIndex = 13;
      this.labeName1.Text = "Nome";
      this.ptbImg1.Location = new Point(25, 53);
      this.ptbImg1.Name = "ptbImg1";
      this.ptbImg1.Size = new Size(60, 60);
      this.ptbImg1.SizeMode = PictureBoxSizeMode.Zoom;
      this.ptbImg1.TabIndex = 12;
      this.ptbImg1.TabStop = false;
      this.ptbImg1.Click += new EventHandler(this.ptbImg1_Click);
      this.labelControl4.Location = new Point(92, 96);
      this.labelControl4.Name = "labelControl4";
      this.labelControl4.Size = new Size(13, 13);
      this.labelControl4.TabIndex = 22;
      this.labelControl4.Text = "AT";
      this.labelControl5.Location = new Point(195, 96);
      this.labelControl5.Name = "labelControl5";
      this.labelControl5.Size = new Size(13, 13);
      this.labelControl5.TabIndex = 23;
      this.labelControl5.Text = "DF";
      this.labelControl6.Location = new Point(91, 117);
      this.labelControl6.Name = "labelControl6";
      this.labelControl6.Size = new Size(11, 13);
      this.labelControl6.TabIndex = 24;
      this.labelControl6.Text = "LK";
      this.labelControl7.Location = new Point(195, 117);
      this.labelControl7.Name = "labelControl7";
      this.labelControl7.Size = new Size(14, 13);
      this.labelControl7.TabIndex = 25;
      this.labelControl7.Text = "AG";
      this.labelControl8.Location = new Point(91, 75);
      this.labelControl8.Name = "labelControl8";
      this.labelControl8.Size = new Size(14, 13);
      this.labelControl8.TabIndex = 27;
      this.labelControl8.Text = "CH";
      this.txtCH1.Location = new Point(143, 72);
      this.txtCH1.Name = "txtCH1";
      this.txtCH1.Size = new Size(46, 20);
      this.txtCH1.TabIndex = 26;
      this.ckeKhoa1.AutoSize = true;
      this.ckeKhoa1.Location = new Point(195, 74);
      this.ckeKhoa1.Name = "ckeKhoa1";
      this.ckeKhoa1.Size = new Size(50, 17);
      this.ckeKhoa1.TabIndex = 28;
      this.ckeKhoa1.Text = "Bloquear";
      this.ckeKhoa1.UseVisualStyleBackColor = true;
      this.ckeKhoa2.AutoSize = true;
      this.ckeKhoa2.Location = new Point(195, 201);
      this.ckeKhoa2.Name = "ckeKhoa2";
      this.ckeKhoa2.Size = new Size(56, 17);
      this.ckeKhoa2.TabIndex = 45;
      this.ckeKhoa2.Text = "Khoa1";
      this.ckeKhoa2.UseVisualStyleBackColor = true;
      this.labelControl1.Location = new Point(92, 202);
      this.labelControl1.Name = "labelControl1";
      this.labelControl1.Size = new Size(14, 13);
      this.labelControl1.TabIndex = 44;
      this.labelControl1.Text = "CH";
      this.txtCH2.Location = new Point(143, 202);
      this.txtCH2.Name = "txtCH2";
      this.txtCH2.Size = new Size(46, 20);
      this.txtCH2.TabIndex = 43;
      this.labelControl9.Location = new Point(195, 247);
      this.labelControl9.Name = "labelControl9";
      this.labelControl9.Size = new Size(14, 13);
      this.labelControl9.TabIndex = 42;
      this.labelControl9.Text = "AG";
      this.labelControl10.Location = new Point(91, 247);
      this.labelControl10.Name = "labelControl10";
      this.labelControl10.Size = new Size(11, 13);
      this.labelControl10.TabIndex = 41;
      this.labelControl10.Text = "LK";
      this.labelControl11.Location = new Point(195, 226);
      this.labelControl11.Name = "labelControl11";
      this.labelControl11.Size = new Size(13, 13);
      this.labelControl11.TabIndex = 40;
      this.labelControl11.Text = "DF";
      this.labelControl12.Location = new Point(92, 226);
      this.labelControl12.Name = "labelControl12";
      this.labelControl12.Size = new Size(13, 13);
      this.labelControl12.TabIndex = 39;
      this.labelControl12.Text = "AT";
      this.labelControl13.Location = new Point(195, 183);
      this.labelControl13.Name = "labelControl13";
      this.labelControl13.Size = new Size(11, 13);
      this.labelControl13.TabIndex = 38;
      this.labelControl13.Text = "SL";
      this.labelControl14.Location = new Point(91, 183);
      this.labelControl14.Name = "labelControl14";
      this.labelControl14.Size = new Size(46, 13);
      this.labelControl14.TabIndex = 37;
      this.labelControl14.Text = "Validade";
      this.txtCount2.Location = new Point(214, 180);
      this.txtCount2.Name = "txtCount2";
      this.txtCount2.Size = new Size(46, 20);
      this.txtCount2.TabIndex = 36;
      this.txtValiDay2.Location = new Point(143, 180);
      this.txtValiDay2.Name = "txtValiDay2";
      this.txtValiDay2.Size = new Size(46, 20);
      this.txtValiDay2.TabIndex = 35;
      this.txtAG2.Location = new Point(215, 244);
      this.txtAG2.Name = "txtAG2";
      this.txtAG2.Size = new Size(46, 20);
      this.txtAG2.TabIndex = 34;
      this.txtDF2.Location = new Point(215, 223);
      this.txtDF2.Name = "txtDF2";
      this.txtDF2.Size = new Size(46, 20);
      this.txtDF2.TabIndex = 33;
      this.txtLK2.Location = new Point(143, 244);
      this.txtLK2.Name = "txtLK2";
      this.txtLK2.Size = new Size(46, 20);
      this.txtLK2.TabIndex = 32;
      this.txtAT2.Location = new Point(143, 223);
      this.txtAT2.Name = "txtAT2";
      this.txtAT2.Size = new Size(46, 20);
      this.txtAT2.TabIndex = 31;
      this.labeName2.Location = new Point(25, 168);
      this.labeName2.Name = "labeName2";
      this.labeName2.Size = new Size(18, 13);
      this.labeName2.TabIndex = 30;
      this.labeName2.Text = "Nome";
      this.ptbImg2.Location = new Point(25, 183);
      this.ptbImg2.Name = "ptbImg2";
      this.ptbImg2.Size = new Size(60, 60);
      this.ptbImg2.SizeMode = PictureBoxSizeMode.Zoom;
      this.ptbImg2.TabIndex = 29;
      this.ptbImg2.TabStop = false;
      this.ptbImg2.Click += new EventHandler(this.ptbImg2_Click);
      this.ckeKhoa3.AutoSize = true;
      this.ckeKhoa3.Location = new Point(195, 323);
      this.ckeKhoa3.Name = "ckeKhoa3";
      this.ckeKhoa3.Size = new Size(56, 17);
      this.ckeKhoa3.TabIndex = 62;
      this.ckeKhoa3.Text = "Khoa1";
      this.ckeKhoa3.UseVisualStyleBackColor = true;
      this.labelControl16.Location = new Point(88, 324);
      this.labelControl16.Name = "labelControl16";
      this.labelControl16.Size = new Size(14, 13);
      this.labelControl16.TabIndex = 61;
      this.labelControl16.Text = "CH";
      this.txtCH3.Location = new Point(143, 321);
      this.txtCH3.Name = "txtCH3";
      this.txtCH3.Size = new Size(46, 20);
      this.txtCH3.TabIndex = 60;
      this.labelControl17.Location = new Point(195, 367);
      this.labelControl17.Name = "labelControl17";
      this.labelControl17.Size = new Size(14, 13);
      this.labelControl17.TabIndex = 59;
      this.labelControl17.Text = "AG";
      this.labelControl18.Location = new Point(91, 367);
      this.labelControl18.Name = "labelControl18";
      this.labelControl18.Size = new Size(11, 13);
      this.labelControl18.TabIndex = 58;
      this.labelControl18.Text = "LK";
      this.labelControl19.Location = new Point(195, 345);
      this.labelControl19.Name = "labelControl19";
      this.labelControl19.Size = new Size(13, 13);
      this.labelControl19.TabIndex = 57;
      this.labelControl19.Text = "DF";
      this.labelControl20.Location = new Point(91, 345);
      this.labelControl20.Name = "labelControl20";
      this.labelControl20.Size = new Size(13, 13);
      this.labelControl20.TabIndex = 56;
      this.labelControl20.Text = "AT";
      this.labelControl21.Location = new Point(195, 302);
      this.labelControl21.Name = "labelControl21";
      this.labelControl21.Size = new Size(11, 13);
      this.labelControl21.TabIndex = 55;
      this.labelControl21.Text = "SL";
      this.labelControl22.Location = new Point(91, 302);
      this.labelControl22.Name = "labelControl22";
      this.labelControl22.Size = new Size(46, 13);
      this.labelControl22.TabIndex = 54;
      this.labelControl22.Text = "Validade";
      this.txtCount3.Location = new Point(214, 299);
      this.txtCount3.Name = "txtCount3";
      this.txtCount3.Size = new Size(46, 20);
      this.txtCount3.TabIndex = 53;
      this.txtValiDay3.Location = new Point(143, 299);
      this.txtValiDay3.Name = "txtValiDay3";
      this.txtValiDay3.Size = new Size(46, 20);
      this.txtValiDay3.TabIndex = 52;
      this.txtAG3.Location = new Point(215, 364);
      this.txtAG3.Name = "txtAG3";
      this.txtAG3.Size = new Size(46, 20);
      this.txtAG3.TabIndex = 51;
      this.txtDF3.Location = new Point(215, 342);
      this.txtDF3.Name = "txtDF3";
      this.txtDF3.Size = new Size(46, 20);
      this.txtDF3.TabIndex = 50;
      this.txtLK3.Location = new Point(143, 364);
      this.txtLK3.Name = "txtLK3";
      this.txtLK3.Size = new Size(46, 20);
      this.txtLK3.TabIndex = 49;
      this.txtAT3.Location = new Point(143, 342);
      this.txtAT3.Name = "txtAT3";
      this.txtAT3.Size = new Size(46, 20);
      this.txtAT3.TabIndex = 48;
      this.labeName3.Location = new Point(27, 287);
      this.labeName3.Name = "labeName3";
      this.labeName3.Size = new Size(18, 13);
      this.labeName3.TabIndex = 47;
      this.labeName3.Text = "Nome";
      this.ptbIm3.Location = new Point(25, 302);
      this.ptbIm3.Name = "ptbIm3";
      this.ptbIm3.Size = new Size(60, 60);
      this.ptbIm3.SizeMode = PictureBoxSizeMode.Zoom;
      this.ptbIm3.TabIndex = 46;
      this.ptbIm3.TabStop = false;
      this.ptbIm3.Click += new EventHandler(this.ptbIm3_Click);
      this.ckeKhoa4.AutoSize = true;
      this.ckeKhoa4.Location = new Point(467, 74);
      this.ckeKhoa4.Name = "ckeKhoa4";
      this.ckeKhoa4.Size = new Size(56, 17);
      this.ckeKhoa4.TabIndex = 79;
      this.ckeKhoa4.Text = "Khoa1";
      this.ckeKhoa4.UseVisualStyleBackColor = true;
      this.labelControl24.Location = new Point(364, 75);
      this.labelControl24.Name = "labelControl24";
      this.labelControl24.Size = new Size(14, 13);
      this.labelControl24.TabIndex = 78;
      this.labelControl24.Text = "CH";
      this.txtCH4.Location = new Point(415, 72);
      this.txtCH4.Name = "txtCH4";
      this.txtCH4.Size = new Size(46, 20);
      this.txtCH4.TabIndex = 77;
      this.labelControl25.Location = new Point(467, 117);
      this.labelControl25.Name = "labelControl25";
      this.labelControl25.Size = new Size(14, 13);
      this.labelControl25.TabIndex = 76;
      this.labelControl25.Text = "AG";
      this.labelControl26.Location = new Point(363, 117);
      this.labelControl26.Name = "labelControl26";
      this.labelControl26.Size = new Size(11, 13);
      this.labelControl26.TabIndex = 75;
      this.labelControl26.Text = "LK";
      this.labelControl27.Location = new Point(467, 96);
      this.labelControl27.Name = "labelControl27";
      this.labelControl27.Size = new Size(13, 13);
      this.labelControl27.TabIndex = 74;
      this.labelControl27.Text = "DF";
      this.labelControl28.Location = new Point(364, 96);
      this.labelControl28.Name = "labelControl28";
      this.labelControl28.Size = new Size(13, 13);
      this.labelControl28.TabIndex = 73;
      this.labelControl28.Text = "AT";
      this.labelControl29.Location = new Point(467, 51);
      this.labelControl29.Name = "labelControl29";
      this.labelControl29.Size = new Size(11, 13);
      this.labelControl29.TabIndex = 72;
      this.labelControl29.Text = "SL";
      this.labelControl30.Location = new Point(363, 53);
      this.labelControl30.Name = "labelControl30";
      this.labelControl30.Size = new Size(46, 13);
      this.labelControl30.TabIndex = 71;
      this.labelControl30.Text = "Validade";
      this.txtCount4.Location = new Point(484, 50);
      this.txtCount4.Name = "txtCount4";
      this.txtCount4.Size = new Size(46, 20);
      this.txtCount4.TabIndex = 70;
      this.txtValiDay4.Location = new Point(415, 50);
      this.txtValiDay4.Name = "txtValiDay4";
      this.txtValiDay4.Size = new Size(46, 20);
      this.txtValiDay4.TabIndex = 69;
      this.txtAG4.Location = new Point(484, 114);
      this.txtAG4.Name = "txtAG4";
      this.txtAG4.Size = new Size(46, 20);
      this.txtAG4.TabIndex = 68;
      this.txtDF4.Location = new Point(484, 93);
      this.txtDF4.Name = "txtDF4";
      this.txtDF4.Size = new Size(46, 20);
      this.txtDF4.TabIndex = 67;
      this.txtLK4.Location = new Point(415, 114);
      this.txtLK4.Name = "txtLK4";
      this.txtLK4.Size = new Size(46, 20);
      this.txtLK4.TabIndex = 66;
      this.txtAT4.Location = new Point(415, 93);
      this.txtAT4.Name = "txtAT4";
      this.txtAT4.Size = new Size(46, 20);
      this.txtAT4.TabIndex = 65;
      this.labeName4.Location = new Point(299, 38);
      this.labeName4.Name = "labeName4";
      this.labeName4.Size = new Size(18, 13);
      this.labeName4.TabIndex = 64;
      this.labeName4.Text = "Nome";
      this.ptbIm4.Location = new Point(299, 53);
      this.ptbIm4.Name = "ptbIm4";
      this.ptbIm4.Size = new Size(60, 60);
      this.ptbIm4.SizeMode = PictureBoxSizeMode.Zoom;
      this.ptbIm4.TabIndex = 63;
      this.ptbIm4.TabStop = false;
      this.ptbIm4.Click += new EventHandler(this.ptbIm4_Click);
      this.ckeKhoa5.AutoSize = true;
      this.ckeKhoa5.Location = new Point(467, 204);
      this.ckeKhoa5.Name = "ckeKhoa5";
      this.ckeKhoa5.Size = new Size(56, 17);
      this.ckeKhoa5.TabIndex = 96;
      this.ckeKhoa5.Text = "Khoa1";
      this.ckeKhoa5.UseVisualStyleBackColor = true;
      this.labelControl32.Location = new Point(363, 202);
      this.labelControl32.Name = "labelControl32";
      this.labelControl32.Size = new Size(14, 13);
      this.labelControl32.TabIndex = 95;
      this.labelControl32.Text = "CH";
      this.txtCH5.Location = new Point(415, 202);
      this.txtCH5.Name = "txtCH5";
      this.txtCH5.Size = new Size(46, 20);
      this.txtCH5.TabIndex = 94;
      this.labelControl33.Location = new Point(466, 247);
      this.labelControl33.Name = "labelControl33";
      this.labelControl33.Size = new Size(14, 13);
      this.labelControl33.TabIndex = 93;
      this.labelControl33.Text = "AG";
      this.labelControl34.Location = new Point(363, 247);
      this.labelControl34.Name = "labelControl34";
      this.labelControl34.Size = new Size(11, 13);
      this.labelControl34.TabIndex = 92;
      this.labelControl34.Text = "LK";
      this.labelControl35.Location = new Point(468, 226);
      this.labelControl35.Name = "labelControl35";
      this.labelControl35.Size = new Size(13, 13);
      this.labelControl35.TabIndex = 91;
      this.labelControl35.Text = "DF";
      this.labelControl36.Location = new Point(363, 226);
      this.labelControl36.Name = "labelControl36";
      this.labelControl36.Size = new Size(13, 13);
      this.labelControl36.TabIndex = 90;
      this.labelControl36.Text = "AT";
      this.labelControl37.Location = new Point(467, 183);
      this.labelControl37.Name = "labelControl37";
      this.labelControl37.Size = new Size(11, 13);
      this.labelControl37.TabIndex = 89;
      this.labelControl37.Text = "SL";
      this.labelControl38.Location = new Point(363, 183);
      this.labelControl38.Name = "labelControl38";
      this.labelControl38.Size = new Size(46, 13);
      this.labelControl38.TabIndex = 88;
      this.labelControl38.Text = "Validade";
      this.txtCount5.Location = new Point(484, 180);
      this.txtCount5.Name = "txtCount5";
      this.txtCount5.Size = new Size(46, 20);
      this.txtCount5.TabIndex = 87;
      this.txtValiDay5.Location = new Point(415, 180);
      this.txtValiDay5.Name = "txtValiDay5";
      this.txtValiDay5.Size = new Size(46, 20);
      this.txtValiDay5.TabIndex = 86;
      this.txtAG5.Location = new Point(484, 244);
      this.txtAG5.Name = "txtAG5";
      this.txtAG5.Size = new Size(46, 20);
      this.txtAG5.TabIndex = 85;
      this.txtDF5.Location = new Point(484, 223);
      this.txtDF5.Name = "txtDF5";
      this.txtDF5.Size = new Size(46, 20);
      this.txtDF5.TabIndex = 84;
      this.txtLK5.Location = new Point(415, 244);
      this.txtLK5.Name = "txtLK5";
      this.txtLK5.Size = new Size(46, 20);
      this.txtLK5.TabIndex = 83;
      this.txtAT5.Location = new Point(415, 223);
      this.txtAT5.Name = "txtAT5";
      this.txtAT5.Size = new Size(46, 20);
      this.txtAT5.TabIndex = 82;
      this.labeName5.Location = new Point(299, 168);
      this.labeName5.Name = "labeName5";
      this.labeName5.Size = new Size(18, 13);
      this.labeName5.TabIndex = 81;
      this.labeName5.Text = "Nome";
      this.ptbImg5.Location = new Point(299, 183);
      this.ptbImg5.Name = "ptbImg5";
      this.ptbImg5.Size = new Size(60, 60);
      this.ptbImg5.SizeMode = PictureBoxSizeMode.Zoom;
      this.ptbImg5.TabIndex = 80;
      this.ptbImg5.TabStop = false;
      this.ptbImg5.Click += new EventHandler(this.ptbImg5_Click);
      this.groupControl2.Controls.Add((Control) this.label4);
      this.groupControl2.Controls.Add((Control) this.txtGold);
      this.groupControl2.Controls.Add((Control) this.label1);
      this.groupControl2.Controls.Add((Control) this.txtMoney);
      this.groupControl2.Controls.Add((Control) this.label3);
      this.groupControl2.Controls.Add((Control) this.textEdit3);
      this.groupControl2.Controls.Add((Control) this.label2);
      this.groupControl2.Controls.Add((Control) this.textEdit2);
      this.groupControl2.Controls.Add((Control) this.simpleButton2);
      this.groupControl2.Controls.Add((Control) this.ptbImg1);
      this.groupControl2.Controls.Add((Control) this.ckeKhoa5);
      this.groupControl2.Controls.Add((Control) this.labeName1);
      this.groupControl2.Controls.Add((Control) this.labelControl32);
      this.groupControl2.Controls.Add((Control) this.txtAT1);
      this.groupControl2.Controls.Add((Control) this.txtCH5);
      this.groupControl2.Controls.Add((Control) this.txtLK1);
      this.groupControl2.Controls.Add((Control) this.labelControl33);
      this.groupControl2.Controls.Add((Control) this.txtDF1);
      this.groupControl2.Controls.Add((Control) this.labelControl34);
      this.groupControl2.Controls.Add((Control) this.txtAG1);
      this.groupControl2.Controls.Add((Control) this.labelControl35);
      this.groupControl2.Controls.Add((Control) this.txtValiDay1);
      this.groupControl2.Controls.Add((Control) this.labelControl36);
      this.groupControl2.Controls.Add((Control) this.txtCount1);
      this.groupControl2.Controls.Add((Control) this.labelControl37);
      this.groupControl2.Controls.Add((Control) this.labelControl2);
      this.groupControl2.Controls.Add((Control) this.labelControl38);
      this.groupControl2.Controls.Add((Control) this.labelControl3);
      this.groupControl2.Controls.Add((Control) this.txtCount5);
      this.groupControl2.Controls.Add((Control) this.labelControl4);
      this.groupControl2.Controls.Add((Control) this.txtValiDay5);
      this.groupControl2.Controls.Add((Control) this.labelControl5);
      this.groupControl2.Controls.Add((Control) this.txtAG5);
      this.groupControl2.Controls.Add((Control) this.labelControl6);
      this.groupControl2.Controls.Add((Control) this.txtDF5);
      this.groupControl2.Controls.Add((Control) this.labelControl7);
      this.groupControl2.Controls.Add((Control) this.txtLK5);
      this.groupControl2.Controls.Add((Control) this.txtCH1);
      this.groupControl2.Controls.Add((Control) this.txtAT5);
      this.groupControl2.Controls.Add((Control) this.labelControl8);
      this.groupControl2.Controls.Add((Control) this.labeName5);
      this.groupControl2.Controls.Add((Control) this.ckeKhoa1);
      this.groupControl2.Controls.Add((Control) this.ptbImg5);
      this.groupControl2.Controls.Add((Control) this.ptbImg2);
      this.groupControl2.Controls.Add((Control) this.ckeKhoa4);
      this.groupControl2.Controls.Add((Control) this.labeName2);
      this.groupControl2.Controls.Add((Control) this.labelControl24);
      this.groupControl2.Controls.Add((Control) this.txtAT2);
      this.groupControl2.Controls.Add((Control) this.txtCH4);
      this.groupControl2.Controls.Add((Control) this.txtLK2);
      this.groupControl2.Controls.Add((Control) this.labelControl25);
      this.groupControl2.Controls.Add((Control) this.txtDF2);
      this.groupControl2.Controls.Add((Control) this.labelControl26);
      this.groupControl2.Controls.Add((Control) this.txtAG2);
      this.groupControl2.Controls.Add((Control) this.labelControl27);
      this.groupControl2.Controls.Add((Control) this.txtValiDay2);
      this.groupControl2.Controls.Add((Control) this.labelControl28);
      this.groupControl2.Controls.Add((Control) this.txtCount2);
      this.groupControl2.Controls.Add((Control) this.labelControl29);
      this.groupControl2.Controls.Add((Control) this.labelControl14);
      this.groupControl2.Controls.Add((Control) this.labelControl30);
      this.groupControl2.Controls.Add((Control) this.labelControl13);
      this.groupControl2.Controls.Add((Control) this.txtCount4);
      this.groupControl2.Controls.Add((Control) this.labelControl12);
      this.groupControl2.Controls.Add((Control) this.txtValiDay4);
      this.groupControl2.Controls.Add((Control) this.labelControl11);
      this.groupControl2.Controls.Add((Control) this.txtAG4);
      this.groupControl2.Controls.Add((Control) this.labelControl10);
      this.groupControl2.Controls.Add((Control) this.txtDF4);
      this.groupControl2.Controls.Add((Control) this.labelControl9);
      this.groupControl2.Controls.Add((Control) this.txtLK4);
      this.groupControl2.Controls.Add((Control) this.txtCH2);
      this.groupControl2.Controls.Add((Control) this.txtAT4);
      this.groupControl2.Controls.Add((Control) this.labelControl1);
      this.groupControl2.Controls.Add((Control) this.labeName4);
      this.groupControl2.Controls.Add((Control) this.ckeKhoa2);
      this.groupControl2.Controls.Add((Control) this.ptbIm4);
      this.groupControl2.Controls.Add((Control) this.ptbIm3);
      this.groupControl2.Controls.Add((Control) this.ckeKhoa3);
      this.groupControl2.Controls.Add((Control) this.labeName3);
      this.groupControl2.Controls.Add((Control) this.labelControl16);
      this.groupControl2.Controls.Add((Control) this.txtAT3);
      this.groupControl2.Controls.Add((Control) this.txtCH3);
      this.groupControl2.Controls.Add((Control) this.txtLK3);
      this.groupControl2.Controls.Add((Control) this.labelControl17);
      this.groupControl2.Controls.Add((Control) this.txtDF3);
      this.groupControl2.Controls.Add((Control) this.labelControl18);
      this.groupControl2.Controls.Add((Control) this.txtAG3);
      this.groupControl2.Controls.Add((Control) this.labelControl19);
      this.groupControl2.Controls.Add((Control) this.txtValiDay3);
      this.groupControl2.Controls.Add((Control) this.labelControl20);
      this.groupControl2.Controls.Add((Control) this.txtCount3);
      this.groupControl2.Controls.Add((Control) this.labelControl21);
      this.groupControl2.Controls.Add((Control) this.labelControl22);
      this.groupControl2.Dock = DockStyle.Fill;
      this.groupControl2.Location = new Point(494, 0);
      this.groupControl2.Name = "groupControl2";
      this.groupControl2.Size = new Size(563, 417);
      this.groupControl2.TabIndex = 97;
      this.groupControl2.Text = "Item em Anexo";
      this.label4.AutoSize = true;
      this.label4.Location = new Point(299, 358);
      this.label4.Name = "label4";
      this.label4.Size = new Size(31, 13);
      this.label4.TabIndex = 107;
      this.label4.Text = "Ouro";
      this.txtGold.EditValue = (object) "0";
      this.txtGold.Location = new Point(387, 355);
      this.txtGold.Name = "txtGold";
      this.txtGold.Size = new Size(143, 20);
      this.txtGold.TabIndex = 106;
      this.label1.AutoSize = true;
      this.label1.Location = new Point(299, 332);
      this.label1.Name = "label1";
      this.label1.Size = new Size(19, 13);
      this.label1.TabIndex = 105;
      this.label1.Text = "Xu";
      this.txtMoney.EditValue = (object) "0";
      this.txtMoney.Location = new Point(387, 329);
      this.txtMoney.Name = "txtMoney";
      this.txtMoney.Size = new Size(143, 20);
      this.txtMoney.TabIndex = 104;
      this.label3.AutoSize = true;
      this.label3.Location = new Point(299, 306);
      this.label3.Name = "label3";
      this.label3.Size = new Size(49, 13);
      this.label3.TabIndex = 103;
      this.label3.Text = "Conteúdo";
      this.textEdit3.EditValue = (object) "Esta é uma mensagem enviada pelo sistema, por favor não responda";
      this.textEdit3.Location = new Point(387, 303);
      this.textEdit3.Name = "textEdit3";
      this.textEdit3.Size = new Size(143, 20);
      this.textEdit3.TabIndex = 102;
      this.label2.AutoSize = true;
      this.label2.Location = new Point(299, 280);
      this.label2.Name = "label2";
      this.label2.Size = new Size(42, 13);
      this.label2.TabIndex = 101;
      this.label2.Text = "Título";
      this.textEdit2.EditValue = (object) "Mensagem enviada pelo sistema";
      this.textEdit2.Location = new Point(387, 277);
      this.textEdit2.Name = "textEdit2";
      this.textEdit2.Size = new Size(143, 20);
      this.textEdit2.TabIndex = 100;
      this.simpleButton2.Location = new Point(451, 381);
      this.simpleButton2.Name = "simpleButton2";
      this.simpleButton2.Size = new Size(75, 23);
      this.simpleButton2.TabIndex = 97;
      this.simpleButton2.Text = "Enviar";
      this.simpleButton2.Click += new EventHandler(this.simpleButton2_Click);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1057, 417);
      this.Controls.Add((Control) this.groupControl2);
      this.Controls.Add((Control) this.panelControl1);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmSendGoods);
      this.Text = nameof (FrmSendGoods);
      this.Load += new EventHandler(this.FrmSendGoods_Load);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.gridControl1.EndInit();
      this.gridView1.EndInit();
      this.panelControl1.EndInit();
      this.panelControl1.ResumeLayout(false);
      ((ISupportInitialize) this.pictureBox1).EndInit();
      this.txtCount1.Properties.EndInit();
      this.txtValiDay1.Properties.EndInit();
      this.txtAG1.Properties.EndInit();
      this.txtDF1.Properties.EndInit();
      this.txtLK1.Properties.EndInit();
      this.txtAT1.Properties.EndInit();
      ((ISupportInitialize) this.ptbImg1).EndInit();
      this.txtCH1.Properties.EndInit();
      this.txtCH2.Properties.EndInit();
      this.txtCount2.Properties.EndInit();
      this.txtValiDay2.Properties.EndInit();
      this.txtAG2.Properties.EndInit();
      this.txtDF2.Properties.EndInit();
      this.txtLK2.Properties.EndInit();
      this.txtAT2.Properties.EndInit();
      ((ISupportInitialize) this.ptbImg2).EndInit();
      this.txtCH3.Properties.EndInit();
      this.txtCount3.Properties.EndInit();
      this.txtValiDay3.Properties.EndInit();
      this.txtAG3.Properties.EndInit();
      this.txtDF3.Properties.EndInit();
      this.txtLK3.Properties.EndInit();
      this.txtAT3.Properties.EndInit();
      ((ISupportInitialize) this.ptbIm3).EndInit();
      this.txtCH4.Properties.EndInit();
      this.txtCount4.Properties.EndInit();
      this.txtValiDay4.Properties.EndInit();
      this.txtAG4.Properties.EndInit();
      this.txtDF4.Properties.EndInit();
      this.txtLK4.Properties.EndInit();
      this.txtAT4.Properties.EndInit();
      ((ISupportInitialize) this.ptbIm4).EndInit();
      this.txtCH5.Properties.EndInit();
      this.txtCount5.Properties.EndInit();
      this.txtValiDay5.Properties.EndInit();
      this.txtAG5.Properties.EndInit();
      this.txtDF5.Properties.EndInit();
      this.txtLK5.Properties.EndInit();
      this.txtAT5.Properties.EndInit();
      ((ISupportInitialize) this.ptbImg5).EndInit();
      this.groupControl2.EndInit();
      this.groupControl2.ResumeLayout(false);
      this.groupControl2.PerformLayout();
      this.txtGold.Properties.EndInit();
      this.txtMoney.Properties.EndInit();
      this.textEdit3.Properties.EndInit();
      this.textEdit2.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
