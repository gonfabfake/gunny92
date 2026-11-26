// Decompiled with JetBrains decompiler
// Type: ddtank_helper.FrmQuest_Condiction
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ddtank_helper
{
  public class FrmQuest_Condiction : XtraForm
  {
    private Quest_Condiction_Info m_info;
    private bool m_bAddNew = false;
    private int m_iQuestID;
    private int m_iCondictionID;
    private IContainer components = (IContainer) null;
    private GroupControl groupControl1;
    private LayoutControl layoutControl1;
    private LayoutControlGroup layoutControlGroup1;
    private SimpleButton btnCancel;
    private SimpleButton btnSave;
    private TextEdit txtQuestID;
    private LayoutControlItem lciQuestID;
    private TextEdit txtCondictionID;
    private LayoutControlItem lciCondictionID;
    private TextEdit txtCondictionTitle;
    private LayoutControlItem lciCondictionTitle;
    private TextEdit txtCondictionType;
    private LayoutControlItem lciCondictionType;
    private TextEdit txtPara1;
    private LayoutControlItem lciPara1;
    private TextEdit txtPara2;
    private LayoutControlItem lciPara2;
    private CheckEdit ckeisOpitional;
    private LayoutControlItem lciisOpitional;

    public FrmQuest_Condiction()
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
    }

    public FrmQuest_Condiction(int _iQuestID)
    {
      this.InitializeComponent();
      this.m_bAddNew = false;
      this.m_iQuestID = _iQuestID;
    }

    public FrmQuest_Condiction(int _iQuestID, int _CondictionID)
    {
      this.InitializeComponent();
      this.m_bAddNew = true;
      this.m_iQuestID = _iQuestID;
      this.m_iCondictionID = _CondictionID + 1;
    }

    private void FrmQuest_Condiction_Load(object sender, EventArgs e)
    {
      this.LoadInfo();
      this.LoadData();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
      if (this.SaveInfo())
      {
        this.Close();
      }
      else
      {
        int num = (int) XtraMessageBox.Show("Error: " + this.m_info.Message);
      }
    }

    private void btnCancel_Click(object sender, EventArgs e) => this.Close();

    private void LoadInfo()
    {
      if (this.m_bAddNew)
      {
        this.m_info = new Quest_Condiction_Info();
        this.m_info.QuestID = this.m_iQuestID;
        this.m_info.CondictionID = this.m_iCondictionID;
      }
      else
        this.m_info = new Quest_Condiction_Info(this.m_iQuestID);
      if (this.m_info.ExistInDatabase)
        ;
      this.layoutControlGroup1.LoadInfo<Quest_Condiction_Info>(this.m_info);
    }

    private void LoadData()
    {
    }

    private bool CheckSaveInfo() => true;

    private bool SaveInfo() => this.CheckSaveInfo() && (!this.m_bAddNew ? this.m_info.Update() : this.m_info.Create());

    private void FrmQuest_Condiction_Load_1(object sender, EventArgs e)
    {
      this.LoadInfo();
    }

    private void btnSave_Click_1(object sender, EventArgs e)
    {
      if (this.SaveInfo())
      {
        this.Close();
      }
      else
      {
        int num = (int) MessageBox.Show(this.m_info.Message);
      }
    }

    private void txtCondictionType_Click(object sender, EventArgs e)
    {
      int num = (int) MessageBox.Show("+ 3 é a missão: Usar um item ou fazer algo x vezes\r\n| ---> Preencha o id do \"item\" na coluna para1, x na coluna para2\r\n| + 4 é a missão: Matar x jogadores em combate ---> x na coluna para2\r\n| + 5 é a missão: Participar ou concluir x batalhas ---> x na coluna para2\r\n| + 6 é a missão: Vencer X batalhas ---> x na coluna para2\r\n| + 9 é a missão: Aprimorar um item até o nível n\r\n| ---> Em Db0o.Shop_Goods_Categorys, procure o id do item a ser aprimorado e preencha na coluna para1, preencha o número n na coluna para2\r\n| + 10 é a missão: Comprar ou gastar algum \"item\" - geralmente é preciso ir até a loja para concluir\r\n| ---> Preencha o id do item consumido na coluna para1 (medalha, moeda ritual, ouro = 11408,-4,-1), preencha a quantidade necessária na coluna para2\r\n| + 13 é a missão: Derrotar algum monstro x vezes ---> preencha o id do monstro a ser morto na coluna para1, x na coluna para2\r\n| + 15 é a missão: Coletar x itens com id y ---> preencha y na coluna para1, x na coluna para2\r\n| + 16 é a missão: Fazer login no jogo já conclui ---> não há mais nada a dizer sobre essa\r\n| + 17 é a missão: Casar-se ---> essa também não precisa de mais explicação (se quiser trollar, coloque 100 na coluna para2 para dar bastante trabalho de casar)\r\n| + 22 é a missão: Derrotar x jogadores em combate (por tipo)\r\n| ---> Preencha o tipo de combate na coluna para1 (livre, batalha de guilda, desafio = 0,1,2), preencha x na coluna para2\r\n| + 23 é a missão: Concluir x batalhas (por tipo)\r\n| ---> Preencha o tipo de combate na coluna para1 (livre, batalha de guilda, desafio = 0,1,2), preencha x na coluna para2\r\n| + 24 é a missão: Vencer x batalhas (por tipo)\r\n| ---> Preencha o tipo de combate na coluna para1 (livre, batalha de guilda, desafio = 0,1,2), preencha x na coluna para2\r\n| + 26 é a missão: Casal lutar juntos em x batalhas ---> preencha x na coluna para2\r\n| + 28 é a missão: Casal vencer juntos x batalhas ---> preencha x na coluna para2\r\nColetânea!!!\r\nSelecione (arraste o mouse sobre) o número 0 nesta caixa se não conseguir editar");
    }

    private void btnCancel_Click_1(object sender, EventArgs e) => this.Close();

    protected override void Dispose(bool disposing)
    {
      if ((!disposing ? 1 : (this.components == null ? 1 : 0)) == 0)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.groupControl1 = new GroupControl();
      this.layoutControl1 = new LayoutControl();
      this.layoutControlGroup1 = new LayoutControlGroup();
      this.lciQuestID = new LayoutControlItem();
      this.txtQuestID = new TextEdit();
      this.lciCondictionID = new LayoutControlItem();
      this.txtCondictionID = new TextEdit();
      this.lciCondictionTitle = new LayoutControlItem();
      this.txtCondictionTitle = new TextEdit();
      this.lciCondictionType = new LayoutControlItem();
      this.txtCondictionType = new TextEdit();
      this.lciPara1 = new LayoutControlItem();
      this.txtPara1 = new TextEdit();
      this.lciPara2 = new LayoutControlItem();
      this.txtPara2 = new TextEdit();
      this.lciisOpitional = new LayoutControlItem();
      this.ckeisOpitional = new CheckEdit();
      this.btnCancel = new SimpleButton();
      this.btnSave = new SimpleButton();
      this.groupControl1.BeginInit();
      this.groupControl1.SuspendLayout();
      this.layoutControl1.BeginInit();
      this.layoutControl1.SuspendLayout();
      this.layoutControlGroup1.BeginInit();
      this.lciQuestID.BeginInit();
      this.txtQuestID.Properties.BeginInit();
      this.lciCondictionID.BeginInit();
      this.txtCondictionID.Properties.BeginInit();
      this.lciCondictionTitle.BeginInit();
      this.txtCondictionTitle.Properties.BeginInit();
      this.lciCondictionType.BeginInit();
      this.txtCondictionType.Properties.BeginInit();
      this.lciPara1.BeginInit();
      this.txtPara1.Properties.BeginInit();
      this.lciPara2.BeginInit();
      this.txtPara2.Properties.BeginInit();
      this.lciisOpitional.BeginInit();
      this.ckeisOpitional.Properties.BeginInit();
      this.SuspendLayout();
      this.groupControl1.Controls.Add((Control) this.layoutControl1);
      this.groupControl1.Dock = DockStyle.Top;
      this.groupControl1.Location = new Point(0, 0);
      this.groupControl1.Name = "groupControl1";
      this.groupControl1.Size = new Size(707, 223);
      this.groupControl1.TabIndex = 0;
      this.groupControl1.Text = "Informações";
      this.layoutControl1.Controls.Add((Control) this.txtQuestID);
      this.layoutControl1.Controls.Add((Control) this.txtCondictionID);
      this.layoutControl1.Controls.Add((Control) this.txtCondictionTitle);
      this.layoutControl1.Controls.Add((Control) this.txtCondictionType);
      this.layoutControl1.Controls.Add((Control) this.txtPara1);
      this.layoutControl1.Controls.Add((Control) this.txtPara2);
      this.layoutControl1.Controls.Add((Control) this.ckeisOpitional);
      this.layoutControl1.Dock = DockStyle.Fill;
      this.layoutControl1.Location = new Point(2, 22);
      this.layoutControl1.Name = "layoutControl1";
      this.layoutControl1.Root = this.layoutControlGroup1;
      this.layoutControl1.Size = new Size(703, 199);
      this.layoutControl1.TabIndex = 0;
      this.layoutControl1.Text = "layoutControl1";
      this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
      this.layoutControlGroup1.EnableIndentsWithoutBorders = DefaultBoolean.True;
      this.layoutControlGroup1.GroupBordersVisible = false;
      this.layoutControlGroup1.Items.AddRange(new BaseLayoutItem[7]
      {
        (BaseLayoutItem) this.lciQuestID,
        (BaseLayoutItem) this.lciCondictionID,
        (BaseLayoutItem) this.lciCondictionTitle,
        (BaseLayoutItem) this.lciCondictionType,
        (BaseLayoutItem) this.lciPara1,
        (BaseLayoutItem) this.lciPara2,
        (BaseLayoutItem) this.lciisOpitional
      });
      this.layoutControlGroup1.Location = new Point(0, 0);
      this.layoutControlGroup1.Name = "layoutControlGroup1";
      this.layoutControlGroup1.Size = new Size(703, 199);
      this.layoutControlGroup1.Text = "layoutControlGroup1";
      this.layoutControlGroup1.TextVisible = false;
      this.lciQuestID.Control = (Control) this.txtQuestID;
      this.lciQuestID.CustomizationFormText = "lciQuestID";
      this.lciQuestID.Location = new Point(0, 0);
      this.lciQuestID.Name = "lciQuestID";
      this.lciQuestID.Size = new Size(683, 24);
      this.lciQuestID.Text = "QuestID";
      this.lciQuestID.TextSize = new Size(74, 13);
      this.txtQuestID.Location = new Point(89, 12);
      this.txtQuestID.Name = "txtQuestID";
      this.txtQuestID.Size = new Size(602, 20);
      this.txtQuestID.StyleController = (IStyleController) this.layoutControl1;
      this.txtQuestID.TabIndex = 1;
      this.lciCondictionID.Control = (Control) this.txtCondictionID;
      this.lciCondictionID.CustomizationFormText = "lciCondictionID";
      this.lciCondictionID.Location = new Point(0, 143);
      this.lciCondictionID.Name = "lciCondictionID";
      this.lciCondictionID.Size = new Size(683, 36);
      this.lciCondictionID.Text = "CondictionID";
      this.lciCondictionID.TextSize = new Size(74, 13);
      this.txtCondictionID.Location = new Point(89, 155);
      this.txtCondictionID.Name = "txtCondictionID";
      this.txtCondictionID.Size = new Size(602, 20);
      this.txtCondictionID.StyleController = (IStyleController) this.layoutControl1;
      this.txtCondictionID.TabIndex = 2;
      this.lciCondictionTitle.Control = (Control) this.txtCondictionTitle;
      this.lciCondictionTitle.CustomizationFormText = "lciCondictionTitle";
      this.lciCondictionTitle.Location = new Point(0, 119);
      this.lciCondictionTitle.Name = "lciCondictionTitle";
      this.lciCondictionTitle.Size = new Size(683, 24);
      this.lciCondictionTitle.Text = "CondictionTitle";
      this.lciCondictionTitle.TextSize = new Size(74, 13);
      this.txtCondictionTitle.Location = new Point(89, 131);
      this.txtCondictionTitle.Name = "txtCondictionTitle";
      this.txtCondictionTitle.Size = new Size(602, 20);
      this.txtCondictionTitle.StyleController = (IStyleController) this.layoutControl1;
      this.txtCondictionTitle.TabIndex = 3;
      this.lciCondictionType.Control = (Control) this.txtCondictionType;
      this.lciCondictionType.CustomizationFormText = "lciCondictionType";
      this.lciCondictionType.Location = new Point(0, 95);
      this.lciCondictionType.Name = "lciCondictionType";
      this.lciCondictionType.Size = new Size(683, 24);
      this.lciCondictionType.Text = "CondictionType";
      this.lciCondictionType.TextSize = new Size(74, 13);
      this.txtCondictionType.Location = new Point(89, 107);
      this.txtCondictionType.Name = "txtCondictionType";
      this.txtCondictionType.Size = new Size(602, 20);
      this.txtCondictionType.StyleController = (IStyleController) this.layoutControl1;
      this.txtCondictionType.TabIndex = 4;
      this.txtCondictionType.Click += new EventHandler(this.txtCondictionType_Click);
      this.lciPara1.Control = (Control) this.txtPara1;
      this.lciPara1.CustomizationFormText = "lciPara1";
      this.lciPara1.Location = new Point(0, 71);
      this.lciPara1.Name = "lciPara1";
      this.lciPara1.Size = new Size(683, 24);
      this.lciPara1.Text = "Para1";
      this.lciPara1.TextSize = new Size(74, 13);
      this.txtPara1.Location = new Point(89, 83);
      this.txtPara1.Name = "txtPara1";
      this.txtPara1.Size = new Size(602, 20);
      this.txtPara1.StyleController = (IStyleController) this.layoutControl1;
      this.txtPara1.TabIndex = 5;
      this.lciPara2.Control = (Control) this.txtPara2;
      this.lciPara2.CustomizationFormText = "lciPara2";
      this.lciPara2.Location = new Point(0, 47);
      this.lciPara2.Name = "lciPara2";
      this.lciPara2.Size = new Size(683, 24);
      this.lciPara2.Text = "Para2";
      this.lciPara2.TextSize = new Size(74, 13);
      this.txtPara2.Location = new Point(89, 59);
      this.txtPara2.Name = "txtPara2";
      this.txtPara2.Size = new Size(602, 20);
      this.txtPara2.StyleController = (IStyleController) this.layoutControl1;
      this.txtPara2.TabIndex = 6;
      this.lciisOpitional.Control = (Control) this.ckeisOpitional;
      this.lciisOpitional.CustomizationFormText = "lciisOpitional";
      this.lciisOpitional.Location = new Point(0, 24);
      this.lciisOpitional.Name = "lciisOpitional";
      this.lciisOpitional.Size = new Size(683, 23);
      this.lciisOpitional.Text = "isOpitional";
      this.lciisOpitional.TextSize = new Size(74, 13);
      this.ckeisOpitional.Location = new Point(89, 36);
      this.ckeisOpitional.Name = "ckeisOpitional";
      this.ckeisOpitional.Properties.Caption = "isOpitional";
      this.ckeisOpitional.Size = new Size(602, 19);
      this.ckeisOpitional.StyleController = (IStyleController) this.layoutControl1;
      this.ckeisOpitional.TabIndex = 7;
      this.btnCancel.Location = new Point(618, 229);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new Size(75, 23);
      this.btnCancel.TabIndex = 98;
      this.btnCancel.Text = "Sair";
      this.btnCancel.Click += new EventHandler(this.btnCancel_Click_1);
      this.btnSave.Location = new Point(505, 229);
      this.btnSave.Name = "btnSave";
      this.btnSave.Size = new Size(75, 23);
      this.btnSave.TabIndex = 99;
      this.btnSave.Text = "Salvar";
      this.btnSave.Click += new EventHandler(this.btnSave_Click_1);
      this.AutoScaleDimensions = new SizeF(6f, 13f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(707, 268);
      this.Controls.Add((Control) this.btnSave);
      this.Controls.Add((Control) this.btnCancel);
      this.Controls.Add((Control) this.groupControl1);
      this.Name = nameof (FrmQuest_Condiction);
      this.Text = "Quest_Condiction";
      this.Load += new EventHandler(this.FrmQuest_Condiction_Load_1);
      this.groupControl1.EndInit();
      this.groupControl1.ResumeLayout(false);
      this.layoutControl1.EndInit();
      this.layoutControl1.ResumeLayout(false);
      this.layoutControlGroup1.EndInit();
      this.lciQuestID.EndInit();
      this.txtQuestID.Properties.EndInit();
      this.lciCondictionID.EndInit();
      this.txtCondictionID.Properties.EndInit();
      this.lciCondictionTitle.EndInit();
      this.txtCondictionTitle.Properties.EndInit();
      this.lciCondictionType.EndInit();
      this.txtCondictionType.Properties.EndInit();
      this.lciPara1.EndInit();
      this.txtPara1.Properties.EndInit();
      this.lciPara2.EndInit();
      this.txtPara2.Properties.EndInit();
      this.lciisOpitional.EndInit();
      this.ckeisOpitional.Properties.EndInit();
      this.ResumeLayout(false);
    }
  }
}
