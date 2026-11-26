// ddtank_helper.Item.download
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using Balllist;
using BombConfig;
using ddtank_helper;
using ddtank_helper.Properties;
using DevExpress.XtraEditors;
using IntemInfo;
using MAP;
using NPC;
using PetElement;
using PetSkill;
using PetSKillTemplate;
using Pettemplate;
using QuestList;
using RuneTemplate;
using ShopItem;
using ShopShow;

public class download : Form
{
    private string linkreq;

    public ham _ham = new ham();

    private PathMgr path = new PathMgr();

    public static Thread t;

    private bool xong = false;

    private int maxcout_item = 0;

    private int maxcout_ballconfig = 0;

    private int maxcout_balllist = 0;

    private int maxcout_shop = 0;

    private int maxcout_shopShow = 0;

    private int maxcout_Rune = 0;

    private int maxcout_map = 0;

    private int maxcout_npc = 0;

    private int maxcout_pet = 0;

    private int maxcout_petskill = 0;

    private int maxcout_pettemplateskill = 0;

    private int maxcout_petelement = 0;

    private int maxcout_questlist = 0;

    private int maxcout_questcondiction = 0;

    private int maxcout_questgoods = 0;

    public static int soluong = 0;

    private List<string> Listbomb = new List<string>();

    private string tenitem = "";

    private int loai = 0;

    private int x = 0;

    private WebClient client = new WebClient();

    private IContainer components = null;

    private Panel panel1;

    private GroupControl groupControl1;

    private GroupBox groupBox2;

    private CheckBox checkBox2;

    private CheckBox checkBox1;

    private GroupBox groupBox1;

    private RadioButton radioButton6;

    private RadioButton radioButton5;

    private RadioButton radioButton4;

    private RadioButton radioButton1;

    private RadioButton radioButton2;

    private RadioButton radioButton3;

    private LabelControl labelControl5;

    private SimpleButton simpleButton1;

    private TextEdit textEdit1;

    private GroupControl groupControl2;

    private ProgressBarControl progressBarControl1;

    private Label label8;

    private LabelControl labelControl7;

    private LabelControl labelControl1;

    private LabelControl labelControl6;

    private LabelControl labelControl2;

    private LabelControl labelControl4;

    private LabelControl labelControl3;

    private System.Windows.Forms.Timer timer1;

    private System.Windows.Forms.Timer timer2;

    private System.Windows.Forms.Timer timer3;

    private System.Windows.Forms.Timer timer4;

    private System.Windows.Forms.Timer timer5;

    private System.Windows.Forms.Timer timer6;

    private RadioButton radioButton7;

    private System.Windows.Forms.Timer timer7;

    public download()
    {
        InitializeComponent();
    }

    public void InsertShopGoods()
    {
        using (FileStream input = new FileStream("temp\\item_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(IntemInfo.Result));
                IntemInfo.Result result = xmlSerializer.Deserialize(xmlReader) as IntemInfo.Result;
                maxcout_item = result.ItemTemplate.Length;
                IntemInfo.Result[] itemTemplate = result.ItemTemplate;
                foreach (IntemInfo.Result result2 in itemTemplate)
                {
                    bool flag = false;
                    Shop_Goods_Info shop_Goods_Info = new Shop_Goods_Info();
                    Shop_Goods_Info shop_Goods_Info2 = new Shop_Goods_Info(result2.TemplateID);
                    shop_Goods_Info.TemplateID = result2.TemplateID;
                    shop_Goods_Info.Name = result2.Name.Replace("'", "");
                    shop_Goods_Info.Remark = "";
                    shop_Goods_Info.CategoryID = result2.CategoryID;
                    shop_Goods_Info.Attack = result2.Attack;
                    shop_Goods_Info.Defence = result2.Defence;
                    shop_Goods_Info.Agility = result2.Agility;
                    shop_Goods_Info.Luck = result2.Luck;
                    shop_Goods_Info.Level = result2.Level;
                    shop_Goods_Info.Quality = result2.Quality;
                    shop_Goods_Info.Pic = result2.Pic;
                    shop_Goods_Info.MaxCount = result2.MaxCount;
                    shop_Goods_Info.NeedSex = result2.NeedSex;
                    shop_Goods_Info.NeedLevel = result2.NeedLevel;
                    shop_Goods_Info.CanStrengthen = result2.CanStrengthen;
                    shop_Goods_Info.CanCompose = result2.CanCompose;
                    shop_Goods_Info.CanDrop = result2.CanDrop;
                    shop_Goods_Info.CanEquip = result2.CanEquip;
                    shop_Goods_Info.CanUse = result2.CanUse;
                    shop_Goods_Info.CanDelete = result2.CanDelete;
                    shop_Goods_Info.Script = result2.Script;
                    shop_Goods_Info.Data = result2.Data;
                    shop_Goods_Info.Colors = result2.Colors;
                    shop_Goods_Info.Property1 = result2.Property1;
                    shop_Goods_Info.Property2 = Convert.ToInt32(result2.Property2);
                    shop_Goods_Info.Property3 = result2.Property3;
                    shop_Goods_Info.Property4 = Convert.ToInt32(result2.Property4);
                    shop_Goods_Info.Property5 = Convert.ToInt32(result2.Property5);
                    shop_Goods_Info.Property6 = result2.Property6;
                    shop_Goods_Info.Property7 = result2.Property7;
                    shop_Goods_Info.Property8 = result2.Property8;
                    shop_Goods_Info.Valid = 0;
                    shop_Goods_Info.Count = 0;
                    shop_Goods_Info.BindType = result2.BindType;
                    shop_Goods_Info.FusionType = Convert.ToInt32(result2.FusionType);
                    shop_Goods_Info.FusionRate = Convert.ToInt32(result2.FusionRate);
                    shop_Goods_Info.FusionNeedRate = Convert.ToInt32(result2.FusionNeedRate);
                    shop_Goods_Info.Hole = result2.Hole;
                    shop_Goods_Info.RefineryLevel = result2.RefineryLevel;
                    shop_Goods_Info.ReclaimValue = result2.ReclaimValue;
                    shop_Goods_Info.ReclaimType = result2.ReclaimType;
                    shop_Goods_Info.CanRecycle = result2.CanRecycle;
                    shop_Goods_Info.FloorPrice = result2.FloorPrice;
                    shop_Goods_Info.SuitId = result2.SuitId;
                    shop_Goods_Info.Description = result2.Description;
                    try
                    {
                        shop_Goods_Info.AddTime = Convert.ToDateTime(result2.AddTime);
                    }
                    catch
                    {
                        shop_Goods_Info.AddTime = DateTime.Now;
                    }
                    string text = "";
                    text = (Form1._Is30 ? shop_Goods_Info.InsertQuery2 : shop_Goods_Info.InsertQuery);
                    if (checkBox1.Checked)
                    {
                        if (shop_Goods_Info2.TemplateID == 0)
                        {
                            flag = true;
                        }
                        if (flag)
                        {
                            if (shop_Goods_Info.CategoryID == 7 && shop_Goods_Info.TemplateID < 10000)
                            {
                                string sql = "INSERT INTO [Item_Strengthen_Goods] ([Level] ,[CurrentEquip] ,[GainEquip] ,[OrginEquip]) VALUES (9, " + shop_Goods_Info.TemplateID + "," + shop_Goods_Info.TemplateID + "1," + shop_Goods_Info.TemplateID + ")";
                                _ham.hamchenStrengthenGoods(sql);
                                sql = "INSERT INTO [Item_Strengthen_Goods] ([Level] ,[CurrentEquip] ,[GainEquip] ,[OrginEquip]) VALUES (11, " + shop_Goods_Info.TemplateID + "1," + shop_Goods_Info.TemplateID + "2," + shop_Goods_Info.TemplateID + "1)";
                                _ham.hamchenStrengthenGoods(sql);
                                sql = "INSERT INTO [Item_Strengthen_Goods] ([Level] ,[CurrentEquip] ,[GainEquip] ,[OrginEquip]) VALUES (14, " + shop_Goods_Info.TemplateID + "2," + shop_Goods_Info.TemplateID + "3," + shop_Goods_Info.TemplateID + "2)";
                                _ham.hamchenStrengthenGoods(sql);
                            }
                            if (checkBox2.Checked)
                            {
                                path.Goodpath(result2.CategoryID, result2.Pic, result2.NeedSex, result2.Level, result2.Property1);
                                if (PathMgr.IsdownloadOK)
                                {
                                    _ham.hamchen(text);
                                }
                            }
                            else
                            {
                                _ham.hamchen(text);
                            }
                        }
                    }
                    else if (checkBox2.Checked)
                    {
                        path.Goodpath(result2.CategoryID, result2.Pic, result2.NeedSex, result2.Level, result2.Property1);
                        if (PathMgr.IsdownloadOK)
                        {
                            _ham.hamchen(text);
                        }
                    }
                    else
                    {
                        _ham.hamchen(text);
                    }
                    tenitem = result2.Name;
                    x++;
                    if (x == maxcout_item - 1)
                    {
                        loai = 1;
                        x = 0;
                    }
                }
                t = new Thread(InsertBombconfig);
                t.Start();
            }
        }
    }

    public void InsertBombconfig()
    {
        using (FileStream input = new FileStream("temp\\bombconfig_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(BombConfig.Result));
                BombConfig.Result result = xmlSerializer.Deserialize(xmlReader) as BombConfig.Result;
                maxcout_ballconfig = result.Item.Length;
                BombConfig.ResultItem[] item = result.Item;
                foreach (BombConfig.ResultItem resultItem in item)
                {
                    BallConfig_Info ballConfig_Info = new BallConfig_Info();
                    BallConfig_Info ballConfig_Info2 = new BallConfig_Info(resultItem.TemplateID.ToInt());
                    ballConfig_Info.TemplateID = Convert.ToInt32(resultItem.TemplateID);
                    ballConfig_Info.Common = Convert.ToInt32(resultItem.Common);
                    ballConfig_Info.CommonAddWound = Convert.ToInt32(resultItem.CommonAddWound);
                    ballConfig_Info.CommonMultiBall = Convert.ToInt32(resultItem.CommonMultiBall);
                    ballConfig_Info.Special = Convert.ToInt32(resultItem.Special);
                    new BallConfig_Info(Convert.ToInt32(resultItem.TemplateID));
                    string text = "";
                    text = (Form1._Is30 ? ballConfig_Info.InsertQuery2 : ballConfig_Info.InsertQuery);
                    if (checkBox1.Checked)
                    {
                        if (ballConfig_Info2.TemplateID == 0)
                        {
                            _ham.hamchenbomb(text);
                            if (checkBox2.Checked)
                            {
                                if (!Directory.Exists("Resource\\bomb\\blastout"))
                                {
                                    _ham.taothumuc("Resource\\bomb\\blastout");
                                }
                                string text2 = "Resource\\bomb\\blastout";
                                _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.Common + ".swf", text2 + "\\blastout" + ballConfig_Info.Common + ".swf");
                                _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.CommonAddWound + ".swf", text2 + "\\blastout" + ballConfig_Info.CommonAddWound + ".swf");
                                _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.CommonMultiBall + ".swf", text2 + "\\blastout" + ballConfig_Info.CommonMultiBall + ".swf");
                                _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.Special + ".swf", text2 + "\\blastout" + ballConfig_Info.Special + ".swf");
                            }
                        }
                    }
                    else
                    {
                        _ham.hamchenbomb(text);
                        if (checkBox2.Checked)
                        {
                            if (!Directory.Exists("Resource\\bomb\\blastout"))
                            {
                                _ham.taothumuc("Resource\\bomb\\blastout");
                            }
                            string text2 = "Resource\\bomb\\blastout";
                            _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.Common + ".swf", text2 + "\\blastout" + ballConfig_Info.Common + ".swf");
                            _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.CommonAddWound + ".swf", text2 + "\\blastout" + ballConfig_Info.CommonAddWound + ".swf");
                            _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.CommonMultiBall + ".swf", text2 + "\\blastout" + ballConfig_Info.CommonMultiBall + ".swf");
                            _ham.download(PathMgr.Site + "/image/bomb/blastout/blastout" + ballConfig_Info.Special + ".swf", text2 + "\\blastout" + ballConfig_Info.Special + ".swf");
                        }
                    }
                    x++;
                    if (x == maxcout_ballconfig + 1)
                    {
                        loai = 2;
                        x = 0;
                    }
                }
                t = new Thread(InsertBalllist);
                t.Start();
            }
        }
    }

    public void InsertBalllist()
    {
        _ham.taothumuc("Server");
        using (FileStream input = new FileStream("temp\\balllist_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(Balllist.Result));
                Balllist.Result result = xmlSerializer.Deserialize(xmlReader) as Balllist.Result;
                maxcout_balllist = result.Item.Length;
                Balllist.ResultItem[] item = result.Item;
                foreach (Balllist.ResultItem resultItem in item)
                {
                    Ball_Info ball_Info = new Ball_Info();
                    Ball_Info ball_Info2 = new Ball_Info(resultItem.ID.ToInt());
                    ball_Info.ID = Convert.ToInt32(resultItem.ID);
                    ball_Info.Name = "Arma";
                    ball_Info.Power = Convert.ToDouble(resultItem.Power);
                    ball_Info.Radii = Convert.ToInt32(resultItem.Radii);
                    ball_Info.FlyingPartical = resultItem.FlyingPartical;
                    ball_Info.BombPartical = resultItem.BombPartical;
                    ball_Info.Crater = resultItem.Crater;
                    ball_Info.AttackResponse = Convert.ToInt32(resultItem.AttackResponse);
                    ball_Info.IsSpin = Convert.ToBoolean(resultItem.IsSpin);
                    ball_Info.Mass = Convert.ToInt32(resultItem.Mass);
                    ball_Info.SpinVA = Convert.ToDouble(resultItem.SpinVA);
                    ball_Info.SpinV = Convert.ToInt32(resultItem.SpinV);
                    ball_Info.Amount = Convert.ToInt32(resultItem.Amount);
                    ball_Info.Wind = Convert.ToInt32(resultItem.Wind);
                    ball_Info.DragIndex = Convert.ToInt32(resultItem.DragIndex);
                    ball_Info.Weight = Convert.ToInt32(resultItem.Weight);
                    ball_Info.Shake = Convert.ToBoolean(resultItem.Shake);
                    ball_Info.ShootSound = resultItem.ShootSound;
                    ball_Info.BombSound = resultItem.BombSound;
                    ball_Info.Delay = 200;
                    ball_Info.ActionType = Convert.ToInt32(resultItem.ActionType);
                    ball_Info.HasTunnel = true;
                    string insertQuery = ball_Info.InsertQuery;
                    tenitem = ball_Info.Name;
                    if (checkBox1.Checked)
                    {
                        if (ball_Info2.ID == 0)
                        {
                            _ham.hamchenballlist(insertQuery.Replace("''", "'NULL'"));
                            try
                            {
                                _ham.taothumuc("temp\\cr\\" + ball_Info.ID);
                                Listbomb.Add("temp\\cr\\" + ball_Info.ID + "\\crater.png");
                                _ham.client.DownloadFile(PathMgr.Site + "/image/bomb/crater/" + ball_Info.Crater + "/crater.png", "temp\\cr\\" + ball_Info.ID + "\\crater.png");
                            }
                            catch
                            {
                                byte[] bomb = Resources.bomb;
                                File.WriteAllBytes("Server\\" + ball_Info.ID + ".bomb", bomb);
                            }
                            if (checkBox2.Checked)
                            {
                                if (!Directory.Exists("Resource\\bomb\\bullet"))
                                {
                                    _ham.taothumuc("Resource\\bomb\\bullet");
                                }
                                if (!Directory.Exists("Resource\\bomb\\crater"))
                                {
                                    _ham.taothumuc("Resource\\bomb\\crater");
                                }
                                string str = "Resource\\bomb\\bullet";
                                _ham.download(PathMgr.Site + "/image/bomb/bullet/bullet" + ball_Info.BombPartical + ".swf", str + "\\bullet" + ball_Info.BombPartical + ".swf");
                                if (ball_Info.Crater != "")
                                {
                                    str = "Resource\\bomb\\crater\\" + ball_Info.Crater;
                                    _ham.taothumuc(str);
                                    _ham.download(PathMgr.Site + "/image/bomb/crater/" + ball_Info.Crater + "/crater.png", str + "\\Crater.png");
                                    _ham.download(PathMgr.Site + "/image/bomb/crater/" + ball_Info.Crater + "/craterbrink.png", str + "\\craterbrink.png");
                                }
                            }
                        }
                    }
                    else
                    {
                        _ham.hamchenballlist(insertQuery.Replace("''", "'NULL'"));
                        try
                        {
                            _ham.taothumuc("temp\\cr\\" + ball_Info.ID);
                            Listbomb.Add("temp\\cr\\" + ball_Info.ID + "\\crater.png");
                            _ham.client.DownloadFile(PathMgr.Site + "/image/bomb/crater/" + ball_Info.ID + "/crater.png", "temp\\cr\\" + ball_Info.ID + "\\crater.png");
                        }
                        catch
                        {
                            byte[] bomb = Resources.bomb;
                            File.WriteAllBytes("Server\\" + ball_Info.ID + ".bomb", bomb);
                        }
                        if (checkBox2.Checked)
                        {
                            if (!Directory.Exists("Resource\\bomb\\bullet"))
                            {
                                _ham.taothumuc("Resource\\bomb\\bullet");
                            }
                            if (!Directory.Exists("Resource\\bomb\\crater"))
                            {
                                _ham.taothumuc("Resource\\bomb\\crater");
                            }
                            string str = "Resource\\bomb\\bullet";
                            _ham.download(PathMgr.Site + "/image/bomb/bullet/bullet" + ball_Info.BombPartical + ".swf", str + "\\bullet" + ball_Info.BombPartical + ".swf");
                            if (ball_Info.Crater != "")
                            {
                                str = "Resource\\bomb\\crater\\" + ball_Info.Crater;
                                _ham.taothumuc(str);
                                _ham.download(PathMgr.Site + "/image/bomb/crater/" + ball_Info.Crater + "/crater.png", str + "\\Crater.png");
                                _ham.download(PathMgr.Site + "/image/bomb/crater/" + ball_Info.Crater + "/craterbrink.png", str + "\\craterbrink.png");
                            }
                        }
                    }
                    x++;
                }
                if (Directory.Exists("temp\\cr"))
                {
                    _ham.makebomb("temp\\cr", "Server", "");
                }
                for (int j = 0; j < Listbomb.Count; j++)
                {
                    try
                    {
                        File.Delete(Listbomb[j]);
                    }
                    catch
                    {
                    }
                }
                xong = true;
            }
        }
    }
    public void InsertShopList()
    {
        using (FileStream input = new FileStream("temp\\ShopItemList_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(ShopItem.Result));
                ShopItem.Result result = xmlSerializer.Deserialize(xmlReader) as ShopItem.Result;
                maxcout_shop = result.Store.Length;
                ShopItem.ResultItem[] store = result.Store;
                foreach (ShopItem.ResultItem resultItem in store)
                {
                    Shop_Info shop_Info = new Shop_Info();
                    Shop_Info shop_Info2 = new Shop_Info(resultItem.ID);
                    shop_Info.ID = resultItem.ID;
                    shop_Info.ShopID = (int)resultItem.ShopID;
                    shop_Info.GroupID = (int)resultItem.GroupID;
                    shop_Info.TemplateID = resultItem.TemplateID;
                    shop_Info.BuyType = (int)resultItem.BuyType;
                    shop_Info.IsContinue = true;
                    shop_Info.IsBind = (int)resultItem.IsBind;
                    shop_Info.IsVouch = (int)resultItem.IsVouch;
                    shop_Info.Label = (int)resultItem.Label;
                    shop_Info.Beat = 1.0;
                    shop_Info.AUnit = (int)resultItem.AUnit;
                    shop_Info.APrice1 = resultItem.APrice1;
                    shop_Info.AValue1 = resultItem.AValue1;
                    shop_Info.APrice2 = resultItem.APrice2;
                    shop_Info.AValue2 = (int)resultItem.AValue2;
                    shop_Info.APrice3 = resultItem.APrice3;
                    shop_Info.AValue3 = (int)resultItem.AValue3;
                    shop_Info.BUnit = resultItem.BUnit;
                    shop_Info.BPrice1 = resultItem.BPrice1;
                    shop_Info.BValue1 = resultItem.BValue1;
                    shop_Info.BPrice2 = resultItem.BPrice2;
                    shop_Info.BValue2 = (int)resultItem.BValue2;
                    shop_Info.BPrice3 = resultItem.BPrice3;
                    shop_Info.BValue3 = (int)resultItem.BValue3;
                    shop_Info.CUnit = resultItem.CUnit;
                    shop_Info.CPrice1 = resultItem.CPrice1;
                    shop_Info.CValue1 = resultItem.CValue1;
                    shop_Info.CPrice2 = resultItem.CPrice2;
                    shop_Info.CValue2 = (int)resultItem.CValue2;
                    shop_Info.CPrice3 = resultItem.CPrice3;
                    shop_Info.Sort = 1.0;
                    shop_Info.CValue3 = (int)resultItem.CValue3;
                    shop_Info.IsCheap = resultItem.IsCheap;
                    shop_Info.LimitCount = resultItem.LimitCount;
                    shop_Info.StartDate = resultItem.StartDate;
                    shop_Info.EndDate = resultItem.EndDate;
                    shop_Info.CanBuy = false;
                    string insertQuery = shop_Info.InsertQuery;
                    if (checkBox1.Checked)
                    {
                        if (shop_Info2.ID == 0.0)
                        {
                            _ham.hamchenShopList(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.hamchenShopList(insertQuery);
                    }
                    x++;
                    tenitem = shop_Info.ID.ToString();
                }
                loai = 4;
                x = 0;
            }
        }
        t = new Thread(InsertShopShow);
        t.Start();
    }

    public void InsertShopShow()
    {
        using (FileStream input = new FileStream("temp\\ShopGoodsShowList_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(ShopShow.Result));
                ShopShow.Result result = xmlSerializer.Deserialize(xmlReader) as ShopShow.Result;
                maxcout_shopShow = result.Store.Length;
                ResultStoreItem[] store = result.Store;
                foreach (ResultStoreItem resultStoreItem in store)
                {
                    ShopGoodsShowList_Info shopGoodsShowList_Info = new ShopGoodsShowList_Info();
                    ShopGoodsShowList_Info shopGoodsShowList_Info2 = new ShopGoodsShowList_Info(resultStoreItem.ShopId.ToInt());
                    shopGoodsShowList_Info.Type = Convert.ToInt32(resultStoreItem.Type);
                    shopGoodsShowList_Info.ShopId = Convert.ToInt32(resultStoreItem.ShopId);
                    string insertQuery = shopGoodsShowList_Info.InsertQuery;
                    if (checkBox1.Checked)
                    {
                        if (shopGoodsShowList_Info2.ShopId == 0)
                        {
                            _ham.ShopGoodsShowList(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.ShopGoodsShowList(insertQuery);
                    }
                    x++;
                }
                xong = true;
            }
        }
    }

    public void InsertRune()
    {
        using (FileStream input = new FileStream("temp\\runetemplatelist_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(RuneTemplate.Result));
                RuneTemplate.Result result = xmlSerializer.Deserialize(xmlReader) as RuneTemplate.Result;
                maxcout_Rune = result.RuneTemplate.Length;
                ResultRuneTemplateRune[] runeTemplate = result.RuneTemplate;
                foreach (ResultRuneTemplateRune resultRuneTemplateRune in runeTemplate)
                {
                    Rune_Template_Info rune_Template_Info = new Rune_Template_Info();
                    Rune_Template_Info rune_Template_Info2 = new Rune_Template_Info(resultRuneTemplateRune.TemplateID.ToInt());
                    rune_Template_Info.TemplateID = Convert.ToInt32(resultRuneTemplateRune.TemplateID);
                    rune_Template_Info.NextTemplateID = Convert.ToInt32(resultRuneTemplateRune.NextTemplateID);
                    rune_Template_Info.Name = resultRuneTemplateRune.Name;
                    rune_Template_Info.BaseLevel = Convert.ToInt32(resultRuneTemplateRune.BaseLevel);
                    rune_Template_Info.MaxLevel = Convert.ToInt32(resultRuneTemplateRune.MaxLevel);
                    rune_Template_Info.Type1 = Convert.ToInt32(resultRuneTemplateRune.Type1);
                    rune_Template_Info.Attribute1 = resultRuneTemplateRune.Attribute1;
                    rune_Template_Info.Turn1 = Convert.ToInt32(resultRuneTemplateRune.Turn1);
                    rune_Template_Info.Rate1 = Convert.ToInt32(resultRuneTemplateRune.Rate1);
                    rune_Template_Info.Type2 = Convert.ToInt32(resultRuneTemplateRune.Type2);
                    rune_Template_Info.Attribute2 = resultRuneTemplateRune.Attribute2;
                    rune_Template_Info.Turn2 = Convert.ToInt32(resultRuneTemplateRune.Turn2);
                    rune_Template_Info.Rate2 = Convert.ToInt32(resultRuneTemplateRune.Rate2);
                    rune_Template_Info.Type3 = Convert.ToInt32(resultRuneTemplateRune.Type3);
                    rune_Template_Info.Attribute3 = resultRuneTemplateRune.Attribute3;
                    rune_Template_Info.Turn3 = Convert.ToInt32(resultRuneTemplateRune.Turn3);
                    rune_Template_Info.Rate3 = Convert.ToInt32(resultRuneTemplateRune.Rate3);
                    string insertQuery = rune_Template_Info.InsertQuery;
                    tenitem = rune_Template_Info.Name;
                    if (checkBox1.Checked)
                    {
                        if (rune_Template_Info2.TemplateID == 0)
                        {
                            _ham.hamchenChauBau(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.hamchenChauBau(insertQuery);
                    }
                    x++;
                }
                xong = true;
            }
        }
    }

    public void InsertNPC()
    {
        using (FileStream input = new FileStream("temp\\NPCInfoList_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(NPC.Result));
                NPC.Result result = xmlSerializer.Deserialize(xmlReader) as NPC.Result;
                maxcout_npc = result.Item.Length;
                NPC.ResultItem[] item = result.Item;
                foreach (NPC.ResultItem resultItem in item)
                {
                    NPC_Info_Info nPC_Info_Info = new NPC_Info_Info();
                    NPC_Info_Info nPC_Info_Info2 = new NPC_Info_Info(resultItem.ID.ToInt());
                    nPC_Info_Info.ID = Convert.ToInt32(resultItem.ID);
                    nPC_Info_Info.Name = Convert.ToString(resultItem.Name);
                    nPC_Info_Info.Level = Convert.ToInt32(resultItem.Level);
                    nPC_Info_Info.Camp = Convert.ToInt32(resultItem.Camp);
                    nPC_Info_Info.Type = Convert.ToInt32(resultItem.Type);
                    nPC_Info_Info.X = -10;
                    nPC_Info_Info.Y = -20;
                    nPC_Info_Info.Width = 190;
                    nPC_Info_Info.Height = 200;
                    nPC_Info_Info.Blood = Convert.ToInt32(resultItem.Blood);
                    nPC_Info_Info.MoveMin = Convert.ToInt32(resultItem.MoveMin);
                    nPC_Info_Info.MoveMax = Convert.ToInt32(resultItem.MoveMax);
                    nPC_Info_Info.BaseDamage = Convert.ToInt32(resultItem.BaseDamage);
                    nPC_Info_Info.BaseGuard = Convert.ToInt32(resultItem.BaseGuard);
                    nPC_Info_Info.Defence = Convert.ToInt32(resultItem.Defence);
                    nPC_Info_Info.Agility = Convert.ToInt32(resultItem.Agility);
                    nPC_Info_Info.Lucky = Convert.ToInt32(resultItem.Lucky);
                    nPC_Info_Info.Attack = 0;
                    nPC_Info_Info.ModelID = Convert.ToString(resultItem.ModelID);
                    nPC_Info_Info.ResourcesPath = Convert.ToString(resultItem.ResourcesPath);
                    nPC_Info_Info.DropRate = Convert.ToString(resultItem.DropRate);
                    nPC_Info_Info.Experience = Convert.ToInt32(resultItem.Experience);
                    nPC_Info_Info.Delay = Convert.ToInt32(resultItem.Delay);
                    nPC_Info_Info.Immunity = Convert.ToInt32(resultItem.Immunity);
                    nPC_Info_Info.Alert = Convert.ToInt32(resultItem.Alert);
                    nPC_Info_Info.Range = Convert.ToInt32(resultItem.Range);
                    nPC_Info_Info.Preserve = Convert.ToInt32(resultItem.Preserve);
                    nPC_Info_Info.Script = Convert.ToString(resultItem.Script);
                    nPC_Info_Info.FireX = Convert.ToInt32(resultItem.FireX);
                    nPC_Info_Info.FireY = Convert.ToInt32(resultItem.FireY);
                    nPC_Info_Info.DropId = 0;//Convert.ToInt32(resultItem.DropId);
                    nPC_Info_Info.CurrentBallId = 0;
                    nPC_Info_Info.speed = 3;
                    string insertQuery = nPC_Info_Info.InsertQuery;
                    tenitem = nPC_Info_Info.Name;
                    if (checkBox1.Checked)
                    {
                        if (nPC_Info_Info2.ID == 0)
                        {
                            if (checkBox2.Checked)
                            {
                                if (!Directory.Exists("Resource\\game\\living"))
                                {
                                    _ham.taothumuc("Resource\\game\\living");
                                }
                                _ham.download(PathMgr.Site + "/" + nPC_Info_Info.ResourcesPath, nPC_Info_Info.ResourcesPath.Replace("image/game/living/", "Resource\\game\\living\\"));
                            }
                            _ham.hamchenNPC(insertQuery);
                        }
                    }
                    else
                    {
                        if (checkBox2.Checked)
                        {
                            if (!Directory.Exists("Resource\\game\\living"))
                            {
                                _ham.taothumuc("Resource\\game\\living");
                            }
                            _ham.download(PathMgr.Site + "/" + nPC_Info_Info.ResourcesPath, nPC_Info_Info.ResourcesPath.Replace("image/game/living/", "Resource\\game\\living\\"));
                        }
                        _ham.hamchenNPC(insertQuery);
                    }
                    x++;
                }
                xong = true;
            }
        }
    }

    public void InsertMap()
    {
        using (FileStream input = new FileStream("temp\\LoadMapsItems_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(MAP.Result));
                MAP.Result result = xmlSerializer.Deserialize(xmlReader) as MAP.Result;
                maxcout_map = result.Item.Length;
                MAP.ResultItem[] item = result.Item;
                foreach (MAP.ResultItem resultItem in item)
                {
                    Game_Map_Info game_Map_Info = new Game_Map_Info();
                    Game_Map_Info game_Map_Info2 = new Game_Map_Info(resultItem.ID.ToInt());
                    game_Map_Info.ID = Convert.ToInt32(resultItem.ID);
                    game_Map_Info.Name = Convert.ToString(resultItem.Name);
                    game_Map_Info.Description = Convert.ToString(resultItem.Description);
                    game_Map_Info.ForegroundWidth = Convert.ToInt32(resultItem.ForegroundWidth);
                    game_Map_Info.ForegroundHeight = Convert.ToInt32(resultItem.ForegroundHeight);
                    game_Map_Info.BackroundWidht = Convert.ToInt32(resultItem.BackroundWidht);
                    game_Map_Info.BackroundHeight = Convert.ToInt32(resultItem.BackroundHeight);
                    game_Map_Info.DeadWidth = Convert.ToInt32(resultItem.DeadWidth);
                    game_Map_Info.DeadHeight = Convert.ToInt32(resultItem.DeadHeight);
                    game_Map_Info.Weight = Convert.ToInt32(resultItem.Weight);
                    game_Map_Info.DragIndex = Convert.ToInt32(resultItem.DragIndex);
                    game_Map_Info.ForePic = Convert.ToString(resultItem.ForePic);
                    game_Map_Info.BackPic = Convert.ToString(resultItem.BackPic);
                    game_Map_Info.DeadPic = Convert.ToString(resultItem.DeadPic);
                    game_Map_Info.Pic = Convert.ToString(resultItem.Pic);
                    game_Map_Info.Remark = Convert.ToString(resultItem.Remark);
                    game_Map_Info.BackMusic = Convert.ToString(resultItem.BackMusic);
                    game_Map_Info.PosX = "500,400|600,420|700,440|800,460";
                    game_Map_Info.Type = Convert.ToInt32(resultItem.Type);
                    game_Map_Info.PosX1 = "500,400|600,420|700,440|800,460";
                    string insertQuery = game_Map_Info.InsertQuery;
                    tenitem = game_Map_Info.Name;
                    if (checkBox1.Checked)
                    {
                        if (game_Map_Info2.ID == 0)
                        {
                            if (checkBox2.Checked)
                            {
                                if (!Directory.Exists("Resource\\map"))
                                {
                                    _ham.taothumuc("Resource\\map");
                                }
                                string text = "Resource\\map\\" + game_Map_Info.ID;
                                _ham.taothumuc(text);
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/icon.png", text + "\\icon.png");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/back.jpg", text + "\\back.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/dead.png", text + "\\dead.png");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/fore.png", text + "\\fore.png");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/samll_map.png", text + "\\samll_map.png");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/samll_map_s.png", text + "\\samll_map_s.png");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show1.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show2.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show3.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show8.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show4.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show5.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show6.jpg", text + "\\show1.jpg");
                                _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show7.jpg", text + "\\show1.jpg");
                            }
                            _ham.hamchenmap(insertQuery);
                        }
                    }
                    else
                    {
                        if (checkBox2.Checked)
                        {
                            if (!Directory.Exists("Resource\\map"))
                            {
                                _ham.taothumuc("Resource\\map");
                            }
                            string text = "Resource\\map\\" + game_Map_Info.ID;
                            _ham.taothumuc(text);
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/icon.png", text + "\\icon.png");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/back.jpg", text + "\\back.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/dead.png", text + "\\dead.png");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/fore.png", text + "\\fore.png");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/samll_map.png", text + "\\samll_map.png");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/samll_map_s.png", text + "\\samll_map_s.png");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show1.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show2.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show3.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show8.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show4.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show5.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show6.jpg", text + "\\show1.jpg");
                            _ham.download(PathMgr.Site + "/image/map/" + game_Map_Info.ID + "/show7.jpg", text + "\\show1.jpg");
                        }
                        _ham.hamchenmap(insertQuery);
                    }
                    x++;
                }
                if (Directory.Exists("Resource\\map"))
                {
                    _ham.makemap("Resource\\map", "Server\\map");
                }
                xong = true;
            }
        }
    }

    public void InsertPetTemplate()
    {
        try
        {
            string filePath = "temp\\pettemplateinfo.xml";
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Error: XML file not found.");
                return;
            }

            using (FileStream input = new FileStream(filePath, FileMode.Open))
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(Pettemplate.Result));
                Pettemplate.Result result = xmlSerializer.Deserialize(xmlReader) as Pettemplate.Result;

                if (result == null || result.item == null)
                {
                    Console.WriteLine("Error: Invalid XML file.");
                    return;
                }

                maxcout_pet = result.item.Length;

                foreach (Pettemplate.ResultItem resultItem in result.item)
                {
                    Pet_Template_Info_Info petInfo = new Pet_Template_Info_Info
                    {
                        TemplateID = TryParseInt(resultItem.TemplateID),
                        Name = resultItem.Name,
                        KindID = TryParseInt(resultItem.KindID),
                        Description = resultItem.Description,
                        Pic = resultItem.Pic,
                        RareLevel = TryParseInt(resultItem.RareLevel),
                        MP = TryParseInt(resultItem.MP),
                        StarLevel = TryParseInt(resultItem.StarLevel),
                        GameAssetUrl = resultItem.GameAssetUrl,
                        EvolutionID = TryParseInt(resultItem.EvolutionID),
                        HighAgility = TryParseInt(resultItem.HighAgility),
                        HighAgilityGrow = TryParseInt(resultItem.HighAgilityGrow),
                        HighAttack = TryParseInt(resultItem.HighAttack),
                        HighAttackGrow = TryParseInt(resultItem.HighAttackGrow),
                        HighBlood = TryParseInt(resultItem.HighBlood),
                        HighBloodGrow = TryParseInt(resultItem.HighBloodGrow),
                        HighDamage = TryParseInt(resultItem.HighDamage),
                        HighDamageGrow = TryParseInt(resultItem.HighDamageGrow),
                        HighDefence = TryParseInt(resultItem.HighDefence),
                        HighDefenceGrow = TryParseInt(resultItem.HighDefenceGrow),
                        HighGuard = TryParseInt(resultItem.HighGuard),
                        HighGuardGrow = TryParseInt(resultItem.HighGuardGrow),
                        HighLuck = TryParseInt(resultItem.HighLuck),
                        HighLuckGrow = TryParseInt(resultItem.HighLuckGrow),
                        //CollectID = TryParseInt(resultItem.CollectID),
                        //WashGetCount = TryParseInt(resultItem.WashGetCount),
                        //LowBloodGrow = TryParseInt(resultItem.LowBloodGrow),
                        //LowAttackGrow = TryParseInt(resultItem.LowAttackGrow),
                        //LowDefenceGrow = TryParseInt(resultItem.LowDefenceGrow),
                        //LowAgilityGrow = TryParseInt(resultItem.LowAgilityGrow),
                        //LowLuckGrow = TryParseInt(resultItem.LowLuckGrow),
                        //NeedStarExp = TryParseInt(resultItem.NeedStarExp),
                        //NextID = TryParseInt(resultItem.NextID),
                        //PetType = TryParseInt(resultItem.PetType),
                    };

                    string insertQuery = petInfo.InsertQuery;
                    tenitem = petInfo.Name;

                    if (checkBox2.Checked)
                    {
                        DownloadPetAssets(petInfo);
                    }

                    _ham.hamchenPET(insertQuery);
                    x++;
                }

                t = new Thread(InsertPetSkill);
                t.Start();
                x = 0;
                loai = 6;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

    private int TryParseInt(string value)
    {
        return int.TryParse(value, out int result) ? result : 0;
    }

    private void DownloadPetAssets(Pet_Template_Info_Info petInfo)
    {
        string basePath = "Resource\\pet\\" + petInfo.Pic;
        _ham.taothumuc(basePath);
        _ham.download(PathMgr.Site + "/image/pet/" + petInfo.Pic + "/icon1.png", basePath + "\\icon1.png");
        _ham.download(PathMgr.Site + "/image/pet/" + petInfo.Pic + "/icon2.png", basePath + "\\icon2.png");
        _ham.download(PathMgr.Site + "/image/pet/" + petInfo.Pic + "/icon3.png", basePath + "\\icon3.png");

        string assetPath = "Resource\\gameasset\\";
        _ham.taothumuc(assetPath);
        _ham.download(PathMgr.Site + "/image/gameasset/" + petInfo.GameAssetUrl + ".swf", assetPath + petInfo.GameAssetUrl + ".swf");
    }
    public void InsertPetSkill()
    {
        using (FileStream input = new FileStream("temp\\petskillinfo.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(PetSkill.Result));
                PetSkill.Result result = xmlSerializer.Deserialize(xmlReader) as PetSkill.Result;
                maxcout_petskill = result.item.Length;
                PetSkill.ResultItem[] item = result.item;
                foreach (PetSkill.ResultItem resultItem in item)
                {
                    Pet_Skill_Info_Info pet_Skill_Info_Info = new Pet_Skill_Info_Info();
                    Pet_Skill_Info_Info pet_Skill_Info_Info2 = new Pet_Skill_Info_Info(resultItem.ID.ToInt());
                    pet_Skill_Info_Info.ID = Convert.ToInt32(resultItem.ID);
                    pet_Skill_Info_Info.Name = Convert.ToString(resultItem.Name);
                    pet_Skill_Info_Info.ElementIDs = Convert.ToString(resultItem.ElementIDs);
                    pet_Skill_Info_Info.Description = Convert.ToString(resultItem.Description);
                    pet_Skill_Info_Info.BallType = Convert.ToInt32(resultItem.BallType);
                    pet_Skill_Info_Info.NewBallID = Convert.ToInt32(resultItem.NewBallID);
                    pet_Skill_Info_Info.CostMP = Convert.ToInt32(resultItem.CostMP);
                    pet_Skill_Info_Info.Pic = Convert.ToInt32(resultItem.Pic);
                    pet_Skill_Info_Info.Action = Convert.ToString(resultItem.Action);
                    pet_Skill_Info_Info.EffectPic = Convert.ToString(resultItem.EffectPic);
                    pet_Skill_Info_Info.Delay = Convert.ToInt32(resultItem.Delay);
                    pet_Skill_Info_Info.ColdDown = Convert.ToInt32(resultItem.ColdDown);
                    pet_Skill_Info_Info.GameType = Convert.ToInt32(resultItem.GameType);
                    pet_Skill_Info_Info.Probability = Convert.ToInt32(resultItem.Probability);
                    pet_Skill_Info_Info.Damage = 0;
                    pet_Skill_Info_Info.DamageCrit = 0;
                    tenitem = pet_Skill_Info_Info.Name;
                    string insertQuery = pet_Skill_Info_Info.InsertQuery;
                    if (checkBox1.Checked)
                    {
                        if (pet_Skill_Info_Info2.ID == 0)
                        {
                            if (checkBox2.Checked && pet_Skill_Info_Info.Pic != -1)
                            {
                                _ham.download(PathMgr.Site + "/image/petskill/" + pet_Skill_Info_Info.Pic + "/icon.png", "Resource\\petskill\\" + pet_Skill_Info_Info.Pic + "\\icon.png");
                            }
                            _ham.hamchenpetskill(insertQuery);
                        }
                    }
                    else
                    {
                        if (checkBox2.Checked && pet_Skill_Info_Info.Pic != -1)
                        {
                            _ham.taothumuc("Resource\\petskill\\" + pet_Skill_Info_Info.Pic);
                            _ham.download(PathMgr.Site + "/image/petskill/" + pet_Skill_Info_Info.Pic + "/icon.png", "Resource\\petskill\\" + pet_Skill_Info_Info.Pic + "\\icon.png");
                        }
                        _ham.hamchenpetskill(insertQuery);
                    }
                    x++;
                }
                loai = 7;
                x = 0;
                t = new Thread(InsertPetSkillTemplate);
                t.Start();
            }
        }
    }

    public void InsertPetSkillTemplate()
    {
        using (FileStream input = new FileStream("temp\\petskilltemplateinfo.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(PetSKillTemplate.Result));
                PetSKillTemplate.Result result = xmlSerializer.Deserialize(xmlReader) as PetSKillTemplate.Result;
                maxcout_pettemplateskill = result.item.Length;
                PetSKillTemplate.ResultItem[] item = result.item;
                foreach (PetSKillTemplate.ResultItem resultItem in item)
                {
                    Pet_Skill_Template_Info_Info pet_Skill_Template_Info_Info = new Pet_Skill_Template_Info_Info();
                    new Pet_Skill_Template_Info_Info(resultItem.SkillID.ToInt());
                    pet_Skill_Template_Info_Info.PetTemplateID = Convert.ToInt32(resultItem.PetTemplateID);
                    pet_Skill_Template_Info_Info.KindID = Convert.ToInt32(resultItem.KindID);
                    pet_Skill_Template_Info_Info.GetType = Convert.ToInt32(resultItem.GetType);
                    pet_Skill_Template_Info_Info.SkillID = Convert.ToInt32(resultItem.SkillID);
                    pet_Skill_Template_Info_Info.SkillBookID = Convert.ToInt32(resultItem.SkillBookID);
                    pet_Skill_Template_Info_Info.MinLevel = Convert.ToInt32(resultItem.MinLevel);
                    pet_Skill_Template_Info_Info.DeleteSkillIDs = Convert.ToString(resultItem.DeleteSkillIDs);
                    string insertQuery = pet_Skill_Template_Info_Info.InsertQuery;
                    if (checkBox1.Checked)
                    {
                        if (pet_Skill_Template_Info_Info.SkillID == 0)
                        {
                            _ham.hamchenpetskilltemplate(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.hamchenpetskilltemplate(insertQuery);
                    }
                    x++;
                }
                loai = 8;
                x = 0;
                t = new Thread(InsertPetElement);
                t.Start();
            }
        }
    }

    public void InsertPetElement()
    {
        using (FileStream input = new FileStream("temp\\petskillelementinfo.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(PetElement.Result));
                PetElement.Result result = xmlSerializer.Deserialize(xmlReader) as PetElement.Result;
                maxcout_petelement = result.item.Length;
                PetElement.ResultItem[] item = result.item;
                foreach (PetElement.ResultItem resultItem in item)
                {
                    Pet_Skill_Element_Info_Info pet_Skill_Element_Info_Info = new Pet_Skill_Element_Info_Info();
                    Pet_Skill_Element_Info_Info pet_Skill_Element_Info_Info2 = new Pet_Skill_Element_Info_Info(resultItem.ID.ToInt());
                    pet_Skill_Element_Info_Info.ID = Convert.ToInt32(resultItem.ID);
                    pet_Skill_Element_Info_Info.Name = Convert.ToString(resultItem.Name);
                    pet_Skill_Element_Info_Info.EffectPic = Convert.ToString(resultItem.EffectPic);
                    pet_Skill_Element_Info_Info.Description = Convert.ToString(resultItem.Description);
                    if (!string.IsNullOrEmpty(resultItem.Pic))
                    {
                        pet_Skill_Element_Info_Info.Pic = Convert.ToInt32(resultItem.Pic);
                    }
                    else
                    {
                        pet_Skill_Element_Info_Info.Pic = 0;
                    }
                    string insertQuery = pet_Skill_Element_Info_Info.InsertQuery;
                    tenitem = pet_Skill_Element_Info_Info.Name;
                    if (checkBox1.Checked)
                    {
                        if (pet_Skill_Element_Info_Info2.ID == 0)
                        {
                            _ham.hamchenpetelement(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.hamchenpetelement(insertQuery);
                    }
                    x++;
                }
                xong = true;
            }
        }
    }

    public void InsertQuestList()
    {
        using (FileStream input = new FileStream("temp\\QuestList_de.xml", FileMode.Open))
        {
            using (XmlReader xmlReader = XmlReader.Create(input))
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(QuestList.Result));
                QuestList.Result result = xmlSerializer.Deserialize(xmlReader) as QuestList.Result;
                maxcout_questlist = result.Item.Length;
                QuestList.ResultItem[] item = result.Item;
                foreach (QuestList.ResultItem resultItem in item)
                {
                    Quest_Info quest_Info = new Quest_Info();
                    Quest_Info quest_Info2 = new Quest_Info(resultItem.ID.ToInt());
                    quest_Info.ID = Convert.ToInt32(resultItem.ID);
                    quest_Info.QuestID = Convert.ToInt32(resultItem.QuestID);
                    quest_Info.Title = Convert.ToString(resultItem.Title).Replace("'", "");
                    quest_Info.Detail = Convert.ToString(resultItem.Detail).Replace("'", "");
                    quest_Info.Objective = Convert.ToString(resultItem.Objective);
                    quest_Info.NeedMinLevel = Convert.ToInt32(resultItem.NeedMinLevel);
                    quest_Info.NeedMaxLevel = Convert.ToInt32(resultItem.NeedMaxLevel);
                    quest_Info.PreQuestID = Convert.ToString(resultItem.PreQuestID);
                    quest_Info.NextQuestID = Convert.ToString(resultItem.NextQuestID);
                    quest_Info.IsOther = Convert.ToInt32(resultItem.IsOther);
                    quest_Info.CanRepeat = Convert.ToBoolean(resultItem.CanRepeat);
                    quest_Info.RepeatInterval = Convert.ToInt32(resultItem.RepeatInterval);
                    quest_Info.RepeatMax = Convert.ToInt32(resultItem.RepeatMax);
                    quest_Info.RewardGP = Convert.ToInt32(resultItem.RewardGP);
                    quest_Info.RewardGold = Convert.ToInt32(resultItem.RewardGold);
                    quest_Info.RewardBindMoney = Convert.ToInt32(resultItem.RewardBindMoney);
                    quest_Info.RewardOffer = Convert.ToInt32(resultItem.RewardOffer);
                    quest_Info.RewardRiches = Convert.ToInt32(resultItem.RewardRiches);
                    quest_Info.RewardBuffID = Convert.ToInt32(resultItem.RewardBuffID);
                    quest_Info.RewardBuffDate = Convert.ToInt32(resultItem.RewardBuffDate);
                    quest_Info.RewardMoney = Convert.ToInt32(resultItem.RewardMoney);
                    quest_Info.Rands = Convert.ToDouble(resultItem.Rands);
                    quest_Info.RandDouble = Convert.ToInt32(resultItem.RandDouble);
                    quest_Info.TimeMode = Convert.ToBoolean(resultItem.TimeMode);
                    quest_Info.StartDate = Convert.ToDateTime(resultItem.StartDate);
                    quest_Info.EndDate = Convert.ToDateTime(resultItem.EndDate);
                    quest_Info.MapID = Convert.ToInt32(resultItem.MapID);
                    quest_Info.AutoEquip = Convert.ToBoolean(resultItem.AutoEquip);
                    quest_Info.OneKeyFinishNeedMoney = Convert.ToInt32(resultItem.OneKeyFinishNeedMoney);
                    quest_Info.Rank = Convert.ToString(resultItem.Rank);
                    quest_Info.StarLev = Convert.ToInt32(resultItem.StarLev);
                    quest_Info.NotMustCount = Convert.ToInt32(resultItem.NotMustCount);
                    quest_Info.Level2NeedMoney = Convert.ToInt32(resultItem.Level2NeedMoney);
                    quest_Info.Level3NeedMoney = Convert.ToInt32(resultItem.Level3NeedMoney);
                    quest_Info.Level4NeedMoney = Convert.ToInt32(resultItem.Level4NeedMoney);
                    quest_Info.Level5NeedMoney = Convert.ToInt32(resultItem.Level5NeedMoney);
                    string insertQuery = quest_Info.InsertQuery;
                    if (checkBox1.Checked)
                    {
                        if (quest_Info2.ID == 0)
                        {
                            _ham.hamchenQuestlist(insertQuery);
                        }
                    }
                    else
                    {
                        _ham.hamchenQuestlist(insertQuery);
                    }
                    x++;
                    tenitem = quest_Info.Title;
                    if (resultItem.Item_Condiction != null)
                    {
                        ResultItemItem_Condiction[] item_Condiction = resultItem.Item_Condiction;
                        foreach (ResultItemItem_Condiction resultItemItem_Condiction in item_Condiction)
                        {
                            Quest_Condiction_Info quest_Condiction_Info = new Quest_Condiction_Info();
                            Quest_Condiction_Info quest_Condiction_Info2 = new Quest_Condiction_Info(resultItemItem_Condiction.QuestID.ToInt(), resultItemItem_Condiction.CondictionID.ToInt());
                            quest_Condiction_Info.QuestID = Convert.ToInt32(resultItemItem_Condiction.QuestID);
                            quest_Condiction_Info.CondictionID = Convert.ToInt32(resultItemItem_Condiction.CondictionID);
                            quest_Condiction_Info.CondictionTitle = Convert.ToString(resultItemItem_Condiction.CondictionTitle).Replace("'", "");
                            quest_Condiction_Info.CondictionType = Convert.ToInt32(resultItemItem_Condiction.CondictionType);
                            quest_Condiction_Info.Para1 = Convert.ToInt32(resultItemItem_Condiction.Para1);
                            quest_Condiction_Info.Para2 = Convert.ToInt32(resultItemItem_Condiction.Para2);
                            quest_Condiction_Info.isOpitional = Convert.ToBoolean(resultItemItem_Condiction.isOpitional);
                            string insertQuery2 = quest_Condiction_Info.InsertQuery;
                            if (checkBox1.Checked)
                            {
                                if (quest_Condiction_Info2.CondictionID == 0)
                                {
                                    _ham.hamchenQuestcondiction(insertQuery2);
                                }
                            }
                            else
                            {
                                _ham.hamchenQuestcondiction(insertQuery2);
                            }
                        }
                    }
                    if (resultItem.Item_Good == null)
                    {
                        continue;
                    }
                    ResultItemItem_Good[] item_Good = resultItem.Item_Good;
                    foreach (ResultItemItem_Good resultItemItem_Good in item_Good)
                    {
                        Quest_Goods_Info quest_Goods_Info = new Quest_Goods_Info();
                        Quest_Goods_Info quest_Goods_Info2 = new Quest_Goods_Info(resultItemItem_Good.QuestID.ToInt());
                        quest_Goods_Info.QuestID = Convert.ToInt32(resultItemItem_Good.QuestID);
                        quest_Goods_Info.RewardItemID = Convert.ToInt32(resultItemItem_Good.RewardItemID);
                        quest_Goods_Info.IsSelect = Convert.ToBoolean(resultItemItem_Good.IsSelect);
                        quest_Goods_Info.RewardItemValid = Convert.ToInt32(resultItemItem_Good.RewardItemValid);
                        quest_Goods_Info.RewardItemCount1 = Convert.ToInt32(resultItemItem_Good.RewardItemCount1);
                        quest_Goods_Info.RewardItemCount2 = Convert.ToInt32(resultItemItem_Good.RewardItemCount2);
                        quest_Goods_Info.RewardItemCount3 = Convert.ToInt32(resultItemItem_Good.RewardItemCount3);
                        quest_Goods_Info.RewardItemCount4 = Convert.ToInt32(resultItemItem_Good.RewardItemCount4);
                        quest_Goods_Info.RewardItemCount5 = Convert.ToInt32(resultItemItem_Good.RewardItemCount5);
                        quest_Goods_Info.StrengthenLevel = Convert.ToInt32(resultItemItem_Good.StrengthenLevel);
                        quest_Goods_Info.AttackCompose = Convert.ToInt32(resultItemItem_Good.AttackCompose);
                        quest_Goods_Info.DefendCompose = Convert.ToInt32(resultItemItem_Good.DefendCompose);
                        quest_Goods_Info.AgilityCompose = Convert.ToInt32(resultItemItem_Good.AgilityCompose);
                        quest_Goods_Info.LuckCompose = Convert.ToInt32(resultItemItem_Good.LuckCompose);
                        quest_Goods_Info.IsCount = Convert.ToBoolean(resultItemItem_Good.IsCount);
                        quest_Goods_Info.IsBind = Convert.ToBoolean(resultItemItem_Good.IsBind);
                        string insertQuery3 = quest_Goods_Info.InsertQuery;
                        if (checkBox1.Checked)
                        {
                            if (quest_Goods_Info2.QuestID == 0)
                            {
                                _ham.hamchenQuestGoods(insertQuery3);
                            }
                        }
                        else
                        {
                            _ham.hamchenQuestGoods(insertQuery3);
                        }
                    }
                }
                xong = true;
            }
        }
    }

    private void simpleButton1_Click(object sender, EventArgs e)
    {
        try
        {
            WebClient webClient = new WebClient();
            string[] array = webClient.DownloadString(textEdit1.Text).Replace("\n", "\r").Split('\r');
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].IndexOf("<SITE value=") > -1)
                {
                    PathMgr.Site = array[i].Replace("<SITE value=", "").Replace("\n", "").Replace("\"", "")
                        .Replace("\" />", "")
                        .Replace("    ", "")
                        .Replace("/ />", "")
                        .Replace("/>", "");
                    if (PathMgr.Site == "http://gunny.vcdn.vn")
                    {
                        PathMgr.Site = "http://res.gn.zing.vn";
                    }
                }
                if (array[i].IndexOf("<REQUEST_PATH value=") > -1)
                {
                    linkreq = array[i].Replace("<REQUEST_PATH value=", "").Replace("\n", "").Replace("\"", "")
                        .Replace("\" />", "")
                        .Replace("    ", "")
                        .Replace(" />", "")
                        .Replace("/>/", "")
                        .Replace("/>", "");
                }
            }
        }
        catch
        {
            MessageBox.Show("Não foi possível carregar as informações do endereço acima, verifique novamente");
        }
        if (radioButton1.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/TemplateAllList.xml", "temp\\item.xml");
                _ham.decompressFile("temp\\item.xml", "temp\\item_de.xml");
                _ham.download(linkreq + "/BombConfig.xml", "temp\\bombconfig.xml");
                _ham.decompressFile("temp\\bombconfig.xml", "temp\\bombconfig_de.xml");
                _ham.download(linkreq + "/BallList.xml", "temp\\balllist.xml");
                _ham.decompressFile("temp\\balllist.xml", "temp\\balllist_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                _ham.hamchen("--Ferramenta que gera Query SQL para adicionar novos itens ao banco de dados a partir de um arquivo xml, versão 0.3");
                _ham.hamchen("--Para uso na versão Gunny II");
                _ham.hamchen("--Execute este arquivo selecionando o banco de dados Tank que você está usando para inserir novos itens");
                _ham.hamchen("--Faça backup dos dados antes de executar; o autor não se responsabiliza por eventuais erros");
                _ham.hamchen("--Autor: bt90");
                t = new Thread(InsertShopGoods);
                timer1.Enabled = true;
                t.Start();
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton2.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/ShopGoodsShowList.xml", "temp\\ShopGoodsShowList.xml");
                _ham.decompressFile("temp\\ShopGoodsShowList.xml", "temp\\ShopGoodsShowList_de.xml");
                _ham.download(linkreq + "/ShopItemList.xml", "temp\\ShopItemList.xml");
                _ham.decompressFile("temp\\ShopItemList.xml", "temp\\ShopItemList_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                loai = 3;
                _ham.taothumuc("Query");
                t = new Thread(InsertShopList);
                t.Start();
                timer2.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton3.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/runetemplatelist.xml", "temp\\runetemplatelist.xml");
                _ham.decompressFile("temp\\runetemplatelist.xml", "temp\\runetemplatelist_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                t = new Thread(InsertRune);
                t.Start();
                timer3.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton4.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/LoadMapsItems.xml", "temp\\LoadMapsItems.xml");
                _ham.decompressFile("temp\\LoadMapsItems.xml", "temp\\LoadMapsItems_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                t = new Thread(InsertMap);
                t.Start();
                timer4.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton5.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/NPCInfoList.xml", "temp\\NPCInfoList.xml");
                _ham.decompressFile("temp\\NPCInfoList.xml", "temp\\NPCInfoList_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                t = new Thread(InsertNPC);
                t.Start();
                timer5.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton6.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/pettemplateinfo.xml", "temp\\pettemplateinfo.xml");
                _ham.download(linkreq + "/petskillelementinfo.xml", "temp\\petskillelementinfo.xml");
                _ham.download(linkreq + "/petskillinfo.xml", "temp\\petskillinfo.xml");
                _ham.download(linkreq + "/petskilltemplateinfo.xml", "temp\\petskilltemplateinfo.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                t = new Thread(InsertPetTemplate);
                t.Start();
                timer6.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
        else if (radioButton7.Checked)
        {
            bool flag = false;
            labelControl7.Text = "Baixando arquivo......";
            try
            {
                _ham.taothumuc("temp");
                _ham.download(linkreq + "/QuestList.xml", "temp\\QuestList.xml");
                _ham.decompressFile("temp\\QuestList.xml", "temp\\QuestList_de.xml");
                flag = true;
            }
            catch
            {
                MessageBox.Show("O link de request está indisponível ou você está offline, verifique novamente");
            }
            if (flag)
            {
                _ham.taothumuc("Query");
                t = new Thread(InsertQuestList);
                t.Start();
                timer7.Enabled = true;
                simpleButton1.Text = "Sair";
                simpleButton1.Enabled = false;
            }
        }
    }

    private void timer1_Tick(object sender, EventArgs e)
    {
        if (maxcout_item > 0 && loai == 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_item;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo Shop_Goods";
            label8.Text = Convert.ToString(x * 100 / maxcout_item) + " %";
            labelControl3.Text = x + "/" + maxcout_item;
            labelControl4.Text = tenitem;
        }
        if (loai == 1 && maxcout_ballconfig > 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_ballconfig;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo BallConfig";
            label8.Text = Convert.ToString(x * 100 / maxcout_ballconfig) + " %";
            labelControl3.Text = x + "/" + maxcout_ballconfig;
            labelControl4.Text = tenitem;
        }
        if (loai == 2 && maxcout_balllist > 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_balllist;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo Balllist";
            label8.Text = Convert.ToString(x * 100 / maxcout_balllist) + " %";
            labelControl3.Text = x + "/" + maxcout_balllist;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            try
            {
                _ham.DeleteFolder("temp\\cr");
                _ham.DeleteFolder("temp");
            }
            catch
            {
            }
            labelControl7.Text = "Query criada com sucesso.";
            timer1.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer2_Tick(object sender, EventArgs e)
    {
        if (maxcout_shop > 0 && loai == 3)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_shop;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo Shop";
            label8.Text = Convert.ToString(x * 100 / maxcout_shop) + " %";
            labelControl3.Text = x + "/" + maxcout_shop;
            labelControl4.Text = tenitem;
        }
        if (maxcout_shopShow > 0 && loai == 4)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_shopShow;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo ShopGoodsShowList";
            label8.Text = Convert.ToString(x * 100 / maxcout_shopShow) + " %";
            labelControl3.Text = x + "/" + maxcout_shopShow;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer2.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer3_Tick(object sender, EventArgs e)
    {
        if (maxcout_Rune > 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_Rune;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Gerando arquivo Rune Template";
            label8.Text = Convert.ToString(x * 100 / maxcout_Rune) + " %";
            labelControl3.Text = x + "/" + maxcout_Rune;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer3.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer4_Tick(object sender, EventArgs e)
    {
        if (maxcout_map > 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_map;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando mapa...";
            label8.Text = Convert.ToString(x * 100 / maxcout_map) + " %";
            labelControl3.Text = x + "/" + maxcout_map;
            if (tenitem == "Gerando arquivo de mapa para o Servidor, aguarde.....")
            {
                labelControl4.Text = tenitem + "(" + soluong + "/" + Directory.GetDirectories("Resource\\map").LongCount() + ")";
            }
            else
            {
                labelControl4.Text = tenitem;
            }
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer4.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer5_Tick(object sender, EventArgs e)
    {
        if (maxcout_npc > 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_npc;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando NPCs...";
            label8.Text = Convert.ToString(x * 100 / maxcout_npc) + " %";
            labelControl3.Text = x + "/" + maxcout_npc;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer5.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer6_Tick(object sender, EventArgs e)
    {
        if (maxcout_pet > 0 && loai == 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_pet;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando Pets...";
            label8.Text = Convert.ToString(x * 100 / maxcout_pet) + " %";
            labelControl3.Text = x + "/" + maxcout_pet;
            labelControl4.Text = tenitem;
        }
        if (maxcout_petskill > 0 && loai == 6)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_petskill;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando Habilidades de Pet...";
            label8.Text = Convert.ToString(x * 100 / maxcout_petskill) + " %";
            labelControl3.Text = x + "/" + maxcout_petskill;
            labelControl4.Text = tenitem;
        }
        if (maxcout_pettemplateskill > 0 && loai == 7)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_pettemplateskill;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando Habilidades de Templates de Pet...";
            label8.Text = Convert.ToString(x * 100 / maxcout_pettemplateskill) + " %";
            labelControl3.Text = x + "/" + maxcout_pettemplateskill;
            labelControl4.Text = tenitem;
        }
        if (maxcout_petelement > 0 && loai == 8)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_petelement;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando Pet_Skill_Element_Info...";
            label8.Text = Convert.ToString(x * 100 / maxcout_petelement) + " %";
            labelControl3.Text = x + "/" + maxcout_petelement;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer6.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void timer7_Tick(object sender, EventArgs e)
    {
        if (maxcout_questlist > 0 && loai == 0)
        {
            progressBarControl1.Properties.Minimum = 0;
            progressBarControl1.Properties.Maximum = maxcout_questlist;
            progressBarControl1.EditValue = x;
            labelControl7.Text = "Carregando Lista de Missões...";
            label8.Text = Convert.ToString(x * 100 / maxcout_questlist) + " %";
            labelControl3.Text = x + "/" + maxcout_questlist;
            labelControl4.Text = tenitem;
        }
        if (xong)
        {
            labelControl7.Text = "Query criada com sucesso.";
            timer7.Enabled = false;
            MessageBox.Show("Concluído");
            x = 0;
            simpleButton1.Enabled = true;
        }
    }

    private void simpleButton2_Click(object sender, EventArgs e)
    {
        InsertShopGoods();
    }

    private void download_Load(object sender, EventArgs e)
    {
        if (Form1.Lang == "eng")
        {
            groupBox2.Text = "Advance";
            checkBox2.Text = "Download resource";
            checkBox1.Text = "Filter Item";
            groupBox1.Text = "Option";
            radioButton3.Text = "Treasure";
            simpleButton1.Text = "Start";
            groupControl2.Text = "Thread";
            labelControl1.Text = "Total:";
            labelControl6.Text = "Processing....:";
            labelControl2.Text = "Making Item:";
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panel1 = new System.Windows.Forms.Panel();
        groupControl1 = new DevExpress.XtraEditors.GroupControl();
        groupBox2 = new System.Windows.Forms.GroupBox();
        checkBox2 = new System.Windows.Forms.CheckBox();
        checkBox1 = new System.Windows.Forms.CheckBox();
        groupBox1 = new System.Windows.Forms.GroupBox();
        radioButton7 = new System.Windows.Forms.RadioButton();
        radioButton6 = new System.Windows.Forms.RadioButton();
        radioButton5 = new System.Windows.Forms.RadioButton();
        radioButton4 = new System.Windows.Forms.RadioButton();
        radioButton1 = new System.Windows.Forms.RadioButton();
        radioButton2 = new System.Windows.Forms.RadioButton();
        radioButton3 = new System.Windows.Forms.RadioButton();
        labelControl5 = new DevExpress.XtraEditors.LabelControl();
        simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
        textEdit1 = new DevExpress.XtraEditors.TextEdit();
        groupControl2 = new DevExpress.XtraEditors.GroupControl();
        progressBarControl1 = new DevExpress.XtraEditors.ProgressBarControl();
        label8 = new System.Windows.Forms.Label();
        labelControl7 = new DevExpress.XtraEditors.LabelControl();
        labelControl1 = new DevExpress.XtraEditors.LabelControl();
        labelControl6 = new DevExpress.XtraEditors.LabelControl();
        labelControl2 = new DevExpress.XtraEditors.LabelControl();
        labelControl4 = new DevExpress.XtraEditors.LabelControl();
        labelControl3 = new DevExpress.XtraEditors.LabelControl();
        timer1 = new System.Windows.Forms.Timer(components);
        timer2 = new System.Windows.Forms.Timer(components);
        timer3 = new System.Windows.Forms.Timer(components);
        timer4 = new System.Windows.Forms.Timer(components);
        timer5 = new System.Windows.Forms.Timer(components);
        timer6 = new System.Windows.Forms.Timer(components);
        timer7 = new System.Windows.Forms.Timer(components);
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)groupControl1).BeginInit();
        groupControl1.SuspendLayout();
        groupBox2.SuspendLayout();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupControl2).BeginInit();
        groupControl2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)progressBarControl1.Properties).BeginInit();
        SuspendLayout();
        panel1.Controls.Add(groupControl1);
        panel1.Controls.Add(groupControl2);
        panel1.Location = new System.Drawing.Point(10, 12);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(646, 367);
        panel1.TabIndex = 43;
        groupControl1.Controls.Add(groupBox2);
        groupControl1.Controls.Add(groupBox1);
        groupControl1.Controls.Add(labelControl5);
        groupControl1.Controls.Add(simpleButton1);
        groupControl1.Controls.Add(textEdit1);
        groupControl1.Location = new System.Drawing.Point(9, 6);
        groupControl1.Name = "groupControl1";
        groupControl1.Size = new System.Drawing.Size(627, 140);
        groupControl1.TabIndex = 40;
        groupControl1.Text = "Thông Tin";
        groupBox2.Controls.Add(checkBox2);
        groupBox2.Controls.Add(checkBox1);
        groupBox2.Location = new System.Drawing.Point(354, 61);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(200, 74);
        groupBox2.TabIndex = 36;
        groupBox2.TabStop = false;
        groupBox2.Text = "Avançado";
        checkBox2.AutoSize = true;
        checkBox2.Location = new System.Drawing.Point(90, 33);
        checkBox2.Name = "checkBox2";
        checkBox2.Size = new System.Drawing.Size(90, 17);
        checkBox2.TabIndex = 42;
        checkBox2.Text = "Carregar Recursos";
        checkBox2.UseVisualStyleBackColor = true;
        checkBox1.AutoSize = true;
        checkBox1.Checked = true;
        checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
        checkBox1.Location = new System.Drawing.Point(17, 33);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(66, 17);
        checkBox1.TabIndex = 41;
        checkBox1.Text = "Filtrar Item";
        checkBox1.UseVisualStyleBackColor = true;
        groupBox1.Controls.Add(radioButton7);
        groupBox1.Controls.Add(radioButton6);
        groupBox1.Controls.Add(radioButton5);
        groupBox1.Controls.Add(radioButton4);
        groupBox1.Controls.Add(radioButton1);
        groupBox1.Controls.Add(radioButton2);
        groupBox1.Controls.Add(radioButton3);
        groupBox1.Location = new System.Drawing.Point(9, 61);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(322, 74);
        groupBox1.TabIndex = 40;
        groupBox1.TabStop = false;
        groupBox1.Text = "Opções";
        radioButton7.AutoSize = true;
        radioButton7.Location = new System.Drawing.Point(69, 51);
        radioButton7.Name = "radioButton7";
        radioButton7.Size = new System.Drawing.Size(53, 17);
        radioButton7.TabIndex = 43;
        radioButton7.Text = "Quest";
        radioButton7.UseVisualStyleBackColor = true;
        radioButton6.AutoSize = true;
        radioButton6.Location = new System.Drawing.Point(6, 51);
        radioButton6.Name = "radioButton6";
        radioButton6.Size = new System.Drawing.Size(46, 17);
        radioButton6.TabIndex = 42;
        radioButton6.Text = "PET";
        radioButton6.UseVisualStyleBackColor = true;
        radioButton5.AutoSize = true;
        radioButton5.Location = new System.Drawing.Point(264, 19);
        radioButton5.Name = "radioButton5";
        radioButton5.Size = new System.Drawing.Size(47, 17);
        radioButton5.TabIndex = 41;
        radioButton5.Text = "NPC";
        radioButton5.UseVisualStyleBackColor = true;
        radioButton4.AutoSize = true;
        radioButton4.Location = new System.Drawing.Point(212, 19);
        radioButton4.Name = "radioButton4";
        radioButton4.Size = new System.Drawing.Size(46, 17);
        radioButton4.TabIndex = 40;
        radioButton4.Text = "Map";
        radioButton4.UseVisualStyleBackColor = true;
        radioButton1.AutoSize = true;
        radioButton1.Checked = true;
        radioButton1.Location = new System.Drawing.Point(6, 19);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new System.Drawing.Size(45, 17);
        radioButton1.TabIndex = 37;
        radioButton1.TabStop = true;
        radioButton1.Text = "Item";
        radioButton1.UseVisualStyleBackColor = true;
        radioButton2.AutoSize = true;
        radioButton2.Location = new System.Drawing.Point(69, 19);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new System.Drawing.Size(50, 17);
        radioButton2.TabIndex = 38;
        radioButton2.Text = "Shop";
        radioButton2.UseVisualStyleBackColor = true;
        radioButton3.AutoSize = true;
        radioButton3.Location = new System.Drawing.Point(135, 19);
        radioButton3.Name = "radioButton3";
        radioButton3.Size = new System.Drawing.Size(71, 17);
        radioButton3.TabIndex = 39;
        radioButton3.Text = "Joia";
        radioButton3.UseVisualStyleBackColor = true;
        labelControl5.Location = new System.Drawing.Point(9, 38);
        labelControl5.Name = "labelControl5";
        labelControl5.Size = new System.Drawing.Size(87, 13);
        labelControl5.TabIndex = 33;
        labelControl5.Text = "Link file config.xml";
        simpleButton1.Location = new System.Drawing.Point(560, 61);
        simpleButton1.Name = "simpleButton1";
        simpleButton1.Size = new System.Drawing.Size(62, 23);
        simpleButton1.TabIndex = 0;
        simpleButton1.Text = "Iniciar";
        simpleButton1.Click += new System.EventHandler(simpleButton1_Click);
        textEdit1.EditValue = "https://s1.gn.zing.vn/config.xml";
        textEdit1.Location = new System.Drawing.Point(102, 35);
        textEdit1.Name = "textEdit1";
        textEdit1.Size = new System.Drawing.Size(520, 20);
        textEdit1.TabIndex = 32;
        groupControl2.Controls.Add(progressBarControl1);
        groupControl2.Controls.Add(label8);
        groupControl2.Controls.Add(labelControl7);
        groupControl2.Controls.Add(labelControl1);
        groupControl2.Controls.Add(labelControl6);
        groupControl2.Controls.Add(labelControl2);
        groupControl2.Controls.Add(labelControl4);
        groupControl2.Controls.Add(labelControl3);
        groupControl2.Location = new System.Drawing.Point(9, 162);
        groupControl2.Name = "groupControl2";
        groupControl2.Size = new System.Drawing.Size(627, 194);
        groupControl2.TabIndex = 41;
        groupControl2.Text = "Progresso";
        progressBarControl1.Location = new System.Drawing.Point(5, 83);
        progressBarControl1.Name = "progressBarControl1";
        progressBarControl1.Size = new System.Drawing.Size(584, 18);
        progressBarControl1.TabIndex = 1;
        label8.AutoSize = true;
        label8.Location = new System.Drawing.Point(588, 85);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(21, 13);
        label8.TabIndex = 27;
        label8.Text = "0%";
        labelControl7.Location = new System.Drawing.Point(89, 25);
        labelControl7.Name = "labelControl7";
        labelControl7.Size = new System.Drawing.Size(12, 13);
        labelControl7.TabIndex = 35;
        labelControl7.Text = "...";
        labelControl1.Location = new System.Drawing.Point(5, 45);
        labelControl1.Name = "labelControl1";
        labelControl1.Size = new System.Drawing.Size(42, 13);
        labelControl1.TabIndex = 28;
        labelControl1.Text = "Total:";
        labelControl6.Location = new System.Drawing.Point(5, 26);
        labelControl6.Name = "labelControl6";
        labelControl6.Size = new System.Drawing.Size(78, 13);
        labelControl6.TabIndex = 34;
        labelControl6.Text = "Executando:";
        labelControl2.Location = new System.Drawing.Point(5, 64);
        labelControl2.Name = "labelControl2";
        labelControl2.Size = new System.Drawing.Size(72, 13);
        labelControl2.TabIndex = 29;
        labelControl2.Text = "Criando item:";
        labelControl4.Location = new System.Drawing.Point(83, 64);
        labelControl4.Name = "labelControl4";
        labelControl4.Size = new System.Drawing.Size(12, 13);
        labelControl4.TabIndex = 31;
        labelControl4.Text = "...";
        labelControl3.Location = new System.Drawing.Point(53, 45);
        labelControl3.Name = "labelControl3";
        labelControl3.Size = new System.Drawing.Size(12, 13);
        labelControl3.TabIndex = 30;
        labelControl3.Text = "...";
        timer1.Interval = 5;
        timer1.Tick += new System.EventHandler(timer1_Tick);
        timer2.Interval = 50;
        timer2.Tick += new System.EventHandler(timer2_Tick);
        timer3.Tick += new System.EventHandler(timer3_Tick);
        timer4.Interval = 10;
        timer4.Tick += new System.EventHandler(timer4_Tick);
        timer5.Tick += new System.EventHandler(timer5_Tick);
        timer6.Interval = 50;
        timer6.Tick += new System.EventHandler(timer6_Tick);
        timer7.Interval = 50;
        timer7.Tick += new System.EventHandler(timer7_Tick);
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.ClientSize = new System.Drawing.Size(666, 411);
        base.Controls.Add(panel1);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        base.Name = "download";
        Text = "download";
        base.Load += new System.EventHandler(download_Load);
        panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)groupControl1).EndInit();
        groupControl1.ResumeLayout(false);
        groupControl1.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)textEdit1.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupControl2).EndInit();
        groupControl2.ResumeLayout(false);
        groupControl2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)progressBarControl1.Properties).EndInit();
        ResumeLayout(false);
    }
}
