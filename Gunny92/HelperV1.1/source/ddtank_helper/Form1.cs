using ddtank_helper.Item;
using ddtank_helper.Khac;
using ddtank_helper.Notice;
using ddtank_helper.Properties;
using ddtank_helper.User;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraNavBar;
using DevExpress.XtraNavBar.ViewInfo;
using DevExpress.XtraTab;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace ddtank_helper
{
  public class Form1 : Form
  {
    public static string publickey;
    public static bool IsActived = false;
    public static string Lang;
    private ham _ham = new ham();
    public static string tenngguoidung;
    private string cmm;
    public double ver = 0.9;
    public static bool _Is30 = false;
    private IContainer components = (IContainer) null;
    private NavBarGroup navBarGroup1;
    private NavBarItem navBarItem1;
    private NavBarItem navBarItem2;
    private DockManager dockManager1;
    private DockPanel dockPanel1;
    private ControlContainer dockPanel1_Container;
    private XtraTabControl xtraTabControl1;
    private NavBarItem navBarItem3;
    private NavBarItem navBarItem5;
    private NavBarControl navBarControl3;
    private NavBarGroup navBarGroup2;
    private NavBarItem navBarItem6;
    private NavBarControl navBarControl2;
    private NavBarGroup navBarGroup3;
    private NavBarItem navBarItem7;
    private NavBarItem navBarItem8;
    private NavBarControl navBarControl4;
    private NavBarGroup navBarGroup4;
    private NavBarItem navBarItem9;
    private Timer timer1;
    private NavBarControl navBarControl1;
    private NavBarControl navBarControl5;
    private NavBarGroup navBarGroup5;
    private NavBarItem navBarItem10;
    private NavBarItem navBarItem11;
    private NavBarItem navBarItem12;
    private NavBarItem navBarItem13;
    private NavBarItem navBarItem4;
    private NavBarItem navBarItem14;
    private NavBarItem navBarItem15;
    private NavBarItem navBarItem16;
    private NavBarItem navBarItem17;
    private NavBarItem navBarItem20;
    private NavBarItem navBarItem19;

    public Form1() => this.InitializeComponent();

    private void button1_Click(object sender, EventArgs e)
    {
      using (FileStream fileStream = new FileStream("D:\\item.xml", FileMode.Open))
      {
        using (XmlReader xmlReader = XmlReader.Create((Stream) fileStream))
        {
          foreach (IntemInfo.Result result in (new XmlSerializer(typeof (ItemInfo.Result)).Deserialize(xmlReader) as IntemInfo.Result).ItemTemplate)
          {
            string insertQuery = new Shop_Goods_Info()
            {
              TemplateID = result.TemplateID,
              Name = result.Name,
              Remark = "",
              CategoryID = result.CategoryID,
              Attack = result.Attack,
              Defence = result.Defence,
              Agility = result.Agility,
              Luck = result.Luck,
              Level = result.Level,
              Quality = result.Quality,
              Pic = result.Pic,
              MaxCount = result.MaxCount,
              NeedSex = result.NeedSex,
              NeedLevel = result.NeedLevel,
              CanStrengthen = result.CanStrengthen,
              CanCompose = result.CanCompose,
              CanDrop = result.CanDrop,
              CanEquip = result.CanEquip,
              CanUse = result.CanUse,
              CanDelete = result.CanDelete,
              Script = result.Script,
              Data = result.Data,
              Colors = result.Colors,
              Property1 = result.Property1,
              Property2 = Convert.ToInt32(result.Property2),
              Property3 = result.Property3,
              Property4 = Convert.ToInt32(result.Property4),
              Property5 = Convert.ToInt32(result.Property5),
              Property6 = result.Property6,
              Property7 = result.Property7,
              Property8 = result.Property8,
              Valid = 0,
              Count = 0,
              BindType = result.BindType,
              FusionType = Convert.ToInt32(result.FusionType),
              FusionRate = Convert.ToInt32(result.FusionRate),
              FusionNeedRate = Convert.ToInt32(result.FusionNeedRate),
              Hole = result.Hole,
              RefineryLevel = result.RefineryLevel,
              ReclaimValue = result.ReclaimValue,
              ReclaimType = result.ReclaimType,
              CanRecycle = result.CanRecycle,
              FloorPrice = result.FloorPrice,
              SuitId = result.SuitId,
              Description = result.Description,
              AddTime = Convert.ToDateTime(result.AddTime)
            }.InsertQuery;
          }
        }
      }
    }

    private void button2_Click(object sender, EventArgs e)
    {
      using (FileStream fileStream = new FileStream("D:\\balllist.xml", FileMode.Open))
      {
        using (XmlReader xmlReader = XmlReader.Create((Stream) fileStream))
        {
          foreach (Balllist.ResultItem resultItem in (new XmlSerializer(typeof (Balllist.Result)).Deserialize(xmlReader) as Balllist.Result).Item)
          {
            string insertQuery = new Ball_Info()
            {
              ID = Convert.ToInt32(resultItem.ID),
              Name = "Arma",
              Power = ((double) Convert.ToInt32(resultItem.Power)),
              Radii = Convert.ToInt32(resultItem.Radii),
              FlyingPartical = resultItem.FlyingPartical,
              BombPartical = resultItem.BombPartical,
              Crater = resultItem.Crater,
              AttackResponse = Convert.ToInt32(resultItem.AttackResponse),
              IsSpin = Convert.ToBoolean(resultItem.IsSpin),
              Mass = Convert.ToInt32(resultItem.Mass),
              SpinVA = ((double) Convert.ToInt32(resultItem.SpinVA)),
              SpinV = Convert.ToInt32(resultItem.SpinV),
              Amount = Convert.ToInt32(resultItem.Amount),
              Wind = Convert.ToInt32(resultItem.Wind),
              DragIndex = Convert.ToInt32(resultItem.DragIndex),
              Weight = Convert.ToInt32(resultItem.Weight),
              Shake = Convert.ToBoolean(resultItem.Shake),
              ShootSound = resultItem.ShootSound,
              BombSound = resultItem.BombSound,
              Delay = 200,
              ActionType = Convert.ToInt32(resultItem.ActionType),
              HasTunnel = true
            }.InsertQuery;
          }
        }
      }
    }

    private void button3_Click(object sender, EventArgs e)
    {
      using (FileStream fileStream = new FileStream("D:\\bombconfig.xml", FileMode.Open))
      {
        using (XmlReader xmlReader = XmlReader.Create((Stream) fileStream))
        {
          foreach (BombConfig.ResultItem resultItem in (new XmlSerializer(typeof (BombConfig.Result)).Deserialize(xmlReader) as BombConfig.Result).Item)
          {
            BallConfig_Info ballConfigInfo = new BallConfig_Info()
            {
              TemplateID = Convert.ToInt32(resultItem.TemplateID),
              Common = Convert.ToInt32(resultItem.Common),
              CommonAddWound = Convert.ToInt32(resultItem.CommonAddWound),
              CommonMultiBall = Convert.ToInt32(resultItem.CommonMultiBall),
              Special = Convert.ToInt32(resultItem.Special)
            };
            if (new BallConfig_Info(Convert.ToInt32(resultItem.TemplateID)).TemplateID == 0)
              ;
          }
        }
      }
    }

    private void navBarItem1_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Downloads";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        download download = new download();
        download.TopLevel = false;
        xtraTabPage.Controls.Add((Control) download);
        download.Dock = DockStyle.Fill;
        download.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void xtraTabControl1_CloseButtonClick(object sender, EventArgs e)
    {
      try
      {
        this.xtraTabControl1.TabPages.Remove(this.xtraTabControl1.SelectedTabPage);
        if (download.t == null)
          return;
        download.t.Abort();
      }
      catch
      {
      }
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (download.t == null)
        return;
      download.t.Abort();
    }

    private void navBarItem2_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Editar Item";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        Gi gi = new Gi();
        gi.TopLevel = false;
        xtraTabPage.Controls.Add((Control) gi);
        gi.Dock = DockStyle.Fill;
        gi.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem3_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Editar Loja";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        editshop editshop = new editshop();
        editshop.TopLevel = false;
        xtraTabPage.Controls.Add((Control) editshop);
        editshop.Dock = DockStyle.Fill;
        editshop.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem4_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Editar Item de PvE";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        Pve pve = new Pve();
        pve.TopLevel = false;
        xtraTabPage.Controls.Add((Control) pve);
        pve.Dock = DockStyle.Fill;
        pve.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem5_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Missões";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        Quest quest = new Quest();
        quest.TopLevel = false;
        xtraTabPage.Controls.Add((Control) quest);
        quest.Dock = DockStyle.Fill;
        quest.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem6_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Usuários";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        FormUser formUser = new FormUser();
        formUser.TopLevel = false;
        xtraTabPage.Controls.Add((Control) formUser);
        formUser.Dock = DockStyle.Fill;
        formUser.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem8_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
    }

    private void navBarItem7_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Enviar Aviso para o Servidor";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        ToServer toServer = new ToServer();
        toServer.TopLevel = false;
        xtraTabPage.Controls.Add((Control) toServer);
        toServer.Dock = DockStyle.Fill;
        toServer.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem8_LinkClicked_1(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Código-Presente";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        ActiveFrm activeFrm = new ActiveFrm();
        activeFrm.TopLevel = false;
        xtraTabPage.Controls.Add((Control) activeFrm);
        activeFrm.Dock = DockStyle.Fill;
        activeFrm.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem9_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add("Gerenciador de Contas");
      ddtank_helper.Info.Info info = new ddtank_helper.Info.Info();
      info.TopLevel = false;
      xtraTabPage.Controls.Add((Control) info);
      info.Dock = DockStyle.Fill;
      info.Show();
    }

    private bool processIsRunning(string process) => Process.GetProcessesByName(process).Length == 1;

    private void Form1_Load(object sender, EventArgs e) => this.checkhienthi(true);

    private void checkhienthi(bool kickhoat)
    {
      if (!kickhoat)
        return;
      this.navBarControl1.Enabled = true;
      this.navBarControl2.Enabled = true;
      this.navBarControl3.Enabled = true;
      this.navBarControl5.Enabled = true;
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
      if (!Form1.IsActived)
        return;
      this.checkhienthi(true);
      this.timer1.Enabled = false;
    }

    private void navBarItem10_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de NPCs";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        NPCfm npCfm = new NPCfm();
        npCfm.TopLevel = false;
        xtraTabPage.Controls.Add((Control) npCfm);
        npCfm.Dock = DockStyle.Fill;
        npCfm.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem11_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add("Gerenciador de Servidores");
        ServerList serverList = new ServerList();
        serverList.TopLevel = false;
        xtraTabPage.Controls.Add((Control) serverList);
        serverList.Dock = DockStyle.Fill;
        serverList.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem12_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de PvE";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        PVEInfo pveInfo = new PVEInfo();
        pveInfo.TopLevel = false;
        xtraTabPage.Controls.Add((Control) pveInfo);
        pveInfo.Dock = DockStyle.Fill;
        pveInfo.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem13_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Mapas";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        GameMap gameMap = new GameMap();
        gameMap.TopLevel = false;
        xtraTabPage.Controls.Add((Control) gameMap);
        gameMap.Dock = DockStyle.Fill;
        gameMap.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem4_LinkClicked_1(object sender, NavBarLinkEventArgs e)
    {
      string text = "Atualizar Sala dos Campeões";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        Top top = new Top();
        top.TopLevel = false;
        xtraTabPage.Controls.Add((Control) top);
        top.Dock = DockStyle.Fill;
        top.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem14_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      string text = "Gerenciador de Servidor";
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add(text);
        GS gs = new GS();
        gs.TopLevel = false;
        xtraTabPage.Controls.Add((Control) gs);
        gs.Dock = DockStyle.Fill;
        gs.Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem15_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      bool flag = true;
      for (int index = 0; index < this.xtraTabControl1.TabPages.Count; ++index)
      {
        if (this.xtraTabControl1.TabPages[index].Text == "Yahoo Bot")
          flag = false;
      }
      if (flag)
      {
        if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
        {
          XtraTabPage xtraTabPage = this.xtraTabControl1.TabPages.Add("Yahoo Bot");
          Yahoo yahoo = new Yahoo();
          yahoo.TopLevel = false;
          xtraTabPage.Controls.Add((Control) yahoo);
          yahoo.Dock = DockStyle.Fill;
          yahoo.Show();
        }
        else
        {
          int num1 = (int) MessageBox.Show(this.cmm);
        }
      }
      else
      {
        int num2 = (int) MessageBox.Show("Só é permitido abrir 1 janela do Yahoo Bot");
      }
    }

    private void navBarItem16_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        new FrmWebShop().Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem17_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        new FrmSpin().Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
      }
    }

    private void navBarItem20_LinkClicked(object sender, NavBarLinkEventArgs e)
    {
      if (Check.KiemTra(Form1.tenngguoidung, Form1.publickey, ref this.cmm))
      {
        new FrmSendMail().Show();
      }
      else
      {
        int num = (int) MessageBox.Show(this.cmm);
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
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (Form1));
      this.navBarControl1 = new NavBarControl();
      this.navBarGroup1 = new NavBarGroup();
      this.navBarItem1 = new NavBarItem();
      this.navBarItem2 = new NavBarItem();
      this.navBarItem3 = new NavBarItem();
      this.navBarItem5 = new NavBarItem();
      this.navBarItem8 = new NavBarItem();
      this.dockManager1 = new DockManager(this.components);
      this.dockPanel1 = new DockPanel();
      this.dockPanel1_Container = new ControlContainer();
      this.navBarControl5 = new NavBarControl();
      this.navBarGroup5 = new NavBarGroup();
      this.navBarItem10 = new NavBarItem();
      this.navBarItem11 = new NavBarItem();
      this.navBarItem12 = new NavBarItem();
      this.navBarItem13 = new NavBarItem();
      this.navBarItem15 = new NavBarItem();
      this.navBarItem16 = new NavBarItem();
      this.navBarItem17 = new NavBarItem();
      this.navBarControl4 = new NavBarControl();
      this.navBarGroup4 = new NavBarGroup();
      this.navBarItem9 = new NavBarItem();
      this.navBarControl2 = new NavBarControl();
      this.navBarGroup3 = new NavBarGroup();
      this.navBarItem7 = new NavBarItem();
      this.navBarItem4 = new NavBarItem();
      this.navBarItem14 = new NavBarItem();
      this.navBarControl3 = new NavBarControl();
      this.navBarGroup2 = new NavBarGroup();
      this.navBarItem6 = new NavBarItem();
      this.navBarItem20 = new NavBarItem();
      this.xtraTabControl1 = new XtraTabControl();
      this.timer1 = new Timer(this.components);
      this.navBarItem19 = new NavBarItem();
      this.navBarControl1.BeginInit();
      this.dockManager1.BeginInit();
      this.dockPanel1.SuspendLayout();
      this.dockPanel1_Container.SuspendLayout();
      this.navBarControl5.BeginInit();
      this.navBarControl4.BeginInit();
      this.navBarControl2.BeginInit();
      this.navBarControl3.BeginInit();
      this.xtraTabControl1.BeginInit();
      this.SuspendLayout();
      this.navBarControl1.ActiveGroup = this.navBarGroup1;
      this.navBarControl1.Enabled = false;
      this.navBarControl1.Groups.AddRange(new NavBarGroup[1]
      {
        this.navBarGroup1
      });
      this.navBarControl1.Items.AddRange(new NavBarItem[5]
      {
        this.navBarItem1,
        this.navBarItem2,
        this.navBarItem3,
        this.navBarItem5,
        this.navBarItem8
      });
      this.navBarControl1.Location = new Point(3, 0);
      this.navBarControl1.Name = "navBarControl1";
      this.navBarControl1.OptionsNavPane.ExpandedWidth = 133;
      this.navBarControl1.Size = new Size(156, 306);
      this.navBarControl1.TabIndex = 3;
      this.navBarControl1.Text = "navBarControl1";
      this.navBarControl1.View = (BaseViewInfoRegistrator) new StandardSkinNavigationPaneViewInfoRegistrator("DevExpress Style");
      this.navBarGroup1.Caption = "Gerenciamento de Itens";
      this.navBarGroup1.Expanded = true;
      this.navBarGroup1.ItemLinks.AddRange(new NavBarItemLink[5]
      {
        new NavBarItemLink(this.navBarItem1),
        new NavBarItemLink(this.navBarItem2),
        new NavBarItemLink(this.navBarItem3),
        new NavBarItemLink(this.navBarItem5),
        new NavBarItemLink(this.navBarItem8)
      });
      this.navBarGroup1.Name = "navBarGroup1";
      this.navBarItem1.Caption = "Baixar";
      this.navBarItem1.Name = "navBarItem1";
      this.navBarItem1.SmallImage = (Image) Resources._1402868563_Load;
      this.navBarItem1.LinkClicked += new NavBarLinkEventHandler(this.navBarItem1_LinkClicked);
      this.navBarItem2.Caption = "Editar Item";
      this.navBarItem2.Name = "navBarItem2";
      this.navBarItem2.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem2.LinkClicked += new NavBarLinkEventHandler(this.navBarItem2_LinkClicked);
      this.navBarItem3.Caption = "Editar Loja";
      this.navBarItem3.Name = "navBarItem3";
      this.navBarItem3.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem3.LinkClicked += new NavBarLinkEventHandler(this.navBarItem3_LinkClicked);
      this.navBarItem5.Caption = "Gerenciar Missões";
      this.navBarItem5.Name = "navBarItem5";
      this.navBarItem5.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem5.LinkClicked += new NavBarLinkEventHandler(this.navBarItem5_LinkClicked);
      this.navBarItem8.Caption = "Código-Presente";
      this.navBarItem8.Name = "navBarItem8";
      this.navBarItem8.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem8.LinkClicked += new NavBarLinkEventHandler(this.navBarItem8_LinkClicked_1);
      this.dockManager1.Form = (ContainerControl) this;
      this.dockManager1.RootPanels.AddRange(new DockPanel[1]
      {
        this.dockPanel1
      });
      this.dockManager1.TopZIndexControls.AddRange(new string[5]
      {
        "DevExpress.XtraBars.BarDockControl",
        "DevExpress.XtraBars.StandaloneBarDockControl",
        "System.Windows.Forms.StatusBar",
        "DevExpress.XtraBars.Ribbon.RibbonStatusBar",
        "DevExpress.XtraBars.Ribbon.RibbonControl"
      });
      this.dockPanel1.Controls.Add((Control) this.dockPanel1_Container);
      this.dockPanel1.Dock = DockingStyle.Left;
      this.dockPanel1.ID = new Guid("cbff090c-83fd-403c-9121-44f52279b023");
      this.dockPanel1.Location = new Point(0, 0);
      this.dockPanel1.Name = "dockPanel1";
      this.dockPanel1.OriginalSize = new Size(351, 200);
      this.dockPanel1.Size = new Size(351, 622);
      this.dockPanel1.Text = "Funções";
      this.dockPanel1_Container.Controls.Add((Control) this.navBarControl5);
      this.dockPanel1_Container.Controls.Add((Control) this.navBarControl4);
      this.dockPanel1_Container.Controls.Add((Control) this.navBarControl2);
      this.dockPanel1_Container.Controls.Add((Control) this.navBarControl3);
      this.dockPanel1_Container.Controls.Add((Control) this.navBarControl1);
      this.dockPanel1_Container.Location = new Point(4, 23);
      this.dockPanel1_Container.Name = "dockPanel1_Container";
      this.dockPanel1_Container.Size = new Size(343, 595);
      this.dockPanel1_Container.TabIndex = 0;
      this.navBarControl5.ActiveGroup = this.navBarGroup5;
      this.navBarControl5.Enabled = false;
      this.navBarControl5.Groups.AddRange(new NavBarGroup[1]
      {
        this.navBarGroup5
      });
      this.navBarControl5.Items.AddRange(new NavBarItem[7]
      {
        this.navBarItem10,
        this.navBarItem11,
        this.navBarItem12,
        this.navBarItem13,
        this.navBarItem15,
        this.navBarItem16,
        this.navBarItem17
      });
      this.navBarControl5.Location = new Point(165, 0);
      this.navBarControl5.Name = "navBarControl5";
      this.navBarControl5.OptionsNavPane.ExpandedWidth = 158;
      this.navBarControl5.Size = new Size(175, 658);
      this.navBarControl5.TabIndex = 8;
      this.navBarControl5.Text = "navBarControl5";
      this.navBarControl5.View = (BaseViewInfoRegistrator) new StandardSkinNavigationPaneViewInfoRegistrator("DevExpress Style");
      this.navBarGroup5.Caption = "Gerenciamento de Dados";
      this.navBarGroup5.Expanded = true;
      this.navBarGroup5.ItemLinks.AddRange(new NavBarItemLink[7]
      {
        new NavBarItemLink(this.navBarItem10),
        new NavBarItemLink(this.navBarItem11),
        new NavBarItemLink(this.navBarItem12),
        new NavBarItemLink(this.navBarItem13),
        new NavBarItemLink(this.navBarItem15),
        new NavBarItemLink(this.navBarItem16),
        new NavBarItemLink(this.navBarItem17)
      });
      this.navBarGroup5.Name = "navBarGroup5";
      this.navBarItem10.Caption = "NPC";
      this.navBarItem10.Name = "navBarItem10";
      this.navBarItem10.SmallImage = (Image) Resources._1404246613_red_monster_happy;
      this.navBarItem10.LinkClicked += new NavBarLinkEventHandler(this.navBarItem10_LinkClicked);
      this.navBarItem11.Caption = "Lista de Servidores";
      this.navBarItem11.Name = "navBarItem11";
      this.navBarItem11.SmallImage = (Image) Resources._1404251002_list;
      this.navBarItem11.LinkClicked += new NavBarLinkEventHandler(this.navBarItem11_LinkClicked);
      this.navBarItem12.Caption = "PvE";
      this.navBarItem12.Name = "navBarItem12";
      this.navBarItem12.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem12.LinkClicked += new NavBarLinkEventHandler(this.navBarItem12_LinkClicked);
      this.navBarItem13.Caption = "Editar Mapa";
      this.navBarItem13.Name = "navBarItem13";
      this.navBarItem13.SmallImage = (Image) Resources._1402868805_document_edit;
      this.navBarItem13.LinkClicked += new NavBarLinkEventHandler(this.navBarItem13_LinkClicked);
      this.navBarItem15.Caption = "Yahoo! Bot";
      this.navBarItem15.Name = "navBarItem15";
      this.navBarItem15.SmallImage = (Image) Resources._1405071532_yahoo;
      this.navBarItem15.Visible = false;
      this.navBarItem15.LinkClicked += new NavBarLinkEventHandler(this.navBarItem15_LinkClicked);
      this.navBarItem16.Caption = "WebShop";
      this.navBarItem16.Name = "navBarItem16";
      this.navBarItem16.SmallImage = (Image) Resources.cloud_database_24;
      this.navBarItem16.Visible = false;
      this.navBarItem16.LinkClicked += new NavBarLinkEventHandler(this.navBarItem16_LinkClicked);
      this.navBarItem17.Caption = "Gerenciar Roleta de Caixas";
      this.navBarItem17.Name = "navBarItem17";
      this.navBarItem17.SmallImage = (Image) Resources.gift_box_32;
      this.navBarItem17.Visible = false;
      this.navBarItem17.LinkClicked += new NavBarLinkEventHandler(this.navBarItem17_LinkClicked);
      this.navBarControl4.ActiveGroup = this.navBarGroup4;
      this.navBarControl4.Groups.AddRange(new NavBarGroup[1]
      {
        this.navBarGroup4
      });
      this.navBarControl4.Items.AddRange(new NavBarItem[1]
      {
        this.navBarItem9
      });
      this.navBarControl4.Location = new Point(3, 519);
      this.navBarControl4.Name = "navBarControl4";
      this.navBarControl4.OptionsNavPane.ExpandedWidth = 181;
      this.navBarControl4.Size = new Size(156, 261);
      this.navBarControl4.TabIndex = 7;
      this.navBarControl4.Text = "navBarControl4";
      this.navBarControl4.View = (BaseViewInfoRegistrator) new StandardSkinNavigationPaneViewInfoRegistrator("DevExpress Style");
      this.navBarGroup4.Caption = "Usuário";
      this.navBarGroup4.Expanded = true;
      this.navBarGroup4.ItemLinks.AddRange(new NavBarItemLink[1]
      {
        new NavBarItemLink(this.navBarItem9)
      });
      this.navBarGroup4.Name = "navBarGroup4";
      this.navBarItem9.Caption = "Informações";
      this.navBarItem9.Name = "navBarItem9";
      this.navBarItem9.SmallImage = (Image) Resources._1403471327_infomation;
      this.navBarItem9.LinkClicked += new NavBarLinkEventHandler(this.navBarItem9_LinkClicked);
      this.navBarControl2.ActiveGroup = this.navBarGroup3;
      this.navBarControl2.Enabled = false;
      this.navBarControl2.Groups.AddRange(new NavBarGroup[1]
      {
        this.navBarGroup3
      });
      this.navBarControl2.Items.AddRange(new NavBarItem[3]
      {
        this.navBarItem7,
        this.navBarItem4,
        this.navBarItem14
      });
      this.navBarControl2.Location = new Point(3, 348);
      this.navBarControl2.Name = "navBarControl2";
      this.navBarControl2.OptionsNavPane.ExpandedWidth = 176;
      this.navBarControl2.Size = new Size(156, 251);
      this.navBarControl2.TabIndex = 6;
      this.navBarControl2.Text = "navBarControl2";
      this.navBarControl2.View = (BaseViewInfoRegistrator) new StandardSkinNavigationPaneViewInfoRegistrator("DevExpress Style");
      this.navBarGroup3.Caption = "Servidor";
      this.navBarGroup3.Expanded = true;
      this.navBarGroup3.ItemLinks.AddRange(new NavBarItemLink[3]
      {
        new NavBarItemLink(this.navBarItem7),
        new NavBarItemLink(this.navBarItem4),
        new NavBarItemLink(this.navBarItem14)
      });
      this.navBarGroup3.Name = "navBarGroup3";
      this.navBarItem7.Caption = "Aviso";
      this.navBarItem7.Name = "navBarItem7";
      this.navBarItem7.SmallImage = (Image) Resources._1403046778_Comment;
      this.navBarItem7.LinkClicked += new NavBarLinkEventHandler(this.navBarItem7_LinkClicked);
      this.navBarItem4.Caption = "Sala dos Campeões";
      this.navBarItem4.Name = "navBarItem4";
      this.navBarItem4.SmallImage = (Image) Resources._1404453228_Report;
      this.navBarItem4.LinkClicked += new NavBarLinkEventHandler(this.navBarItem4_LinkClicked_1);
      this.navBarItem14.Caption = "Servidor do Jogo";
      this.navBarItem14.Name = "navBarItem14";
      this.navBarItem14.SmallImage = (Image) Resources.cloud_database_24;
      this.navBarItem14.LinkClicked += new NavBarLinkEventHandler(this.navBarItem14_LinkClicked);
      this.navBarControl3.ActiveGroup = this.navBarGroup2;
      this.navBarControl3.Enabled = false;
      this.navBarControl3.Groups.AddRange(new NavBarGroup[1]
      {
        this.navBarGroup2
      });
      this.navBarControl3.Items.AddRange(new NavBarItem[2]
      {
        this.navBarItem6,
        this.navBarItem20
      });
      this.navBarControl3.Location = new Point(5, 237);
      this.navBarControl3.Name = "navBarControl3";
      this.navBarControl3.OptionsNavPane.ExpandedWidth = 184;
      this.navBarControl3.Size = new Size(154, 158);
      this.navBarControl3.TabIndex = 5;
      this.navBarControl3.Text = "navBarControl3";
      this.navBarControl3.View = (BaseViewInfoRegistrator) new StandardSkinNavigationPaneViewInfoRegistrator("DevExpress Style");
      this.navBarGroup2.Caption = "Gerenciamento de Jogadores";
      this.navBarGroup2.Expanded = true;
      this.navBarGroup2.ItemLinks.AddRange(new NavBarItemLink[2]
      {
        new NavBarItemLink(this.navBarItem6),
        new NavBarItemLink(this.navBarItem20)
      });
      this.navBarGroup2.Name = "navBarGroup2";
      this.navBarItem6.Caption = "Buscar Jogador";
      this.navBarItem6.Name = "navBarItem6";
      this.navBarItem6.SmallImage = (Image) Resources._1402869475_Person;
      this.navBarItem6.LinkClicked += new NavBarLinkEventHandler(this.navBarItem6_LinkClicked);
      this.navBarItem20.Caption = "Enviar Carta para o Servidor";
      this.navBarItem20.Name = "navBarItem20";
      this.navBarItem20.SmallImage = (Image) Resources._1404453228_Report;
      this.navBarItem20.LinkClicked += new NavBarLinkEventHandler(this.navBarItem20_LinkClicked);
      this.xtraTabControl1.ClosePageButtonShowMode = ClosePageButtonShowMode.InActiveTabPageAndTabControlHeader;
      this.xtraTabControl1.Dock = DockStyle.Fill;
      this.xtraTabControl1.Location = new Point(351, 0);
      this.xtraTabControl1.Name = "xtraTabControl1";
      this.xtraTabControl1.Size = new Size(652, 622);
      this.xtraTabControl1.TabIndex = 4;
      this.xtraTabControl1.CloseButtonClick += new EventHandler(this.xtraTabControl1_CloseButtonClick);
      this.timer1.Enabled = true;
      this.timer1.Tick += new EventHandler(this.timer1_Tick);
      this.navBarItem19.Caption = "Buscar Jogador";
      this.navBarItem19.Name = "navBarItem19";
      this.navBarItem19.SmallImage = (Image) Resources._1402869475_Person;
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1003, 622);
      this.Controls.Add((Control) this.xtraTabControl1);
      this.Controls.Add((Control) this.dockPanel1);
      this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
      this.Name = nameof (Form1);
      this.StartPosition = FormStartPosition.CenterScreen;
      this.Text = "DDTank Helper - Painel do Administrador";
      this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
      this.Load += new EventHandler(this.Form1_Load);
      this.navBarControl1.EndInit();
      this.dockManager1.EndInit();
      this.dockPanel1.ResumeLayout(false);
      this.dockPanel1_Container.ResumeLayout(false);
      this.navBarControl5.EndInit();
      this.navBarControl4.EndInit();
      this.navBarControl2.EndInit();
      this.navBarControl3.EndInit();
      this.xtraTabControl1.EndInit();
      this.ResumeLayout(false);
    }
  }
}
