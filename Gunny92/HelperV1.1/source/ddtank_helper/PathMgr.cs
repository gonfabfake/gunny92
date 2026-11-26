using RipGunny;
using System.IO;

namespace ddtank_helper
{
    public class PathMgr
    {
        public static string Site;
        public static bool IsdownloadOK;
        private ham ham = new ham();

        public void Goodpath(int CategotyID, string Pic, int sex, int Level, int Property1)
        {
            string str1 = "Resource";
            string str2 = "";
            if (!Directory.Exists(str1))
                this.ham.taothumuc(str1);
            bool flag1 = sex == 1;
            int num = CategotyID;
            string str3 = Pic;
            string str4 = "show";
            bool flag2 = false;
            string str5 = str4 + ".png";
            if ((num == EquipType.TEMPWEAPON ? 0 : (num != EquipType.ARM ? 1 : 0)) == 0)
            {
                string str6 = "/" + (object)1;
                if (str4.IndexOf("icon") == -1)
                {
                    string str7 = flag2 ? "/1" : "/0";
                }
                string duongdandown1 = PathMgr.Site + "/image/arm/" + Pic + "/00.png";
                string duongdan1 = str1 + "\\arm\\" + Pic + "\\";
                this.ham.taothumuc(duongdan1);
                this.ham.download(duongdandown1, duongdan1 + "\\00.png");
                string duongdandown2 = PathMgr.Site + "/image/arm/" + Pic + "/1/icon.png";
                string duongdan2 = str1 + "\\arm\\" + Pic + "\\1\\";
                this.ham.taothumuc(duongdan2);
                this.ham.download(duongdandown2, duongdan2 + "\\icon.png");
                string duongdandown3 = PathMgr.Site + "/image/arm/" + Pic + "/1/0/game.png";
                string duongdan3 = str1 + "\\arm\\" + Pic + "\\1\\0\\";
                this.ham.taothumuc(duongdan3);
                this.ham.download(duongdandown3, duongdan3 + "\\game.png");
                string duongdandown4 = PathMgr.Site + "/image/arm/" + Pic + "/1/0/show.png";
                string duongdan4 = str1 + "\\arm\\" + Pic + "\\1\\0\\";
                this.ham.taothumuc(duongdan4);
                this.ham.download(duongdandown4, duongdan4 + "\\show.png");
                string duongdandown5 = PathMgr.Site + "/image/arm/" + Pic + "/1/1/game.png";
                string duongdan5 = str1 + "\\arm\\" + Pic + "\\1\\1\\";
                this.ham.taothumuc(duongdan5);
                this.ham.download(duongdandown5, duongdan5 + "\\game.png");
            }
            else
            {
                string str6 = "icon.png";
                if (num == EquipType.UNFRIGHTPROP)
                {
                    str2 = "unfrightprop";
                    if (!Directory.Exists("unfrightprop"))
                        this.ham.taothumuc("Resource\\unfrightprop");
                    string duongdandown = PathMgr.Site + "/image/unfrightprop/" + str3 + "/" + str6;
                    string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan);
                    this.ham.download(duongdandown, duongdan + "\\icon.png");
                }
                if (num == EquipType.TASK)
                {
                    str2 = "task";
                    if (!Directory.Exists("task"))
                        this.ham.taothumuc("Resource\\task");
                    string duongdandown = PathMgr.Site + "/image/task/" + str3 + "/icon.png";
                    string duongdan = str1 + "\\task\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan);
                    this.ham.download(duongdandown, duongdan + "\\icon.png");
                }
                if (num == EquipType.CHATBALL)
                {
                    str2 = "specialprop\\chatBall";
                    if (!Directory.Exists("specialprop"))
                        this.ham.taothumuc("Resource\\specialprop");
                    if (!Directory.Exists("chatBall"))
                        this.ham.taothumuc("Resource\\chatBall");
                    string duongdandown = PathMgr.Site + "/image/specialprop/chatBall/" + str3 + "/icon.png";
                    string duongdan = str1 + "\\specialprop\\chatBall\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan);
                    this.ham.download(duongdandown, duongdan + "\\icon.png");
                }
                if (num == EquipType.HAIR)
                {
                    string str7 = flag1 ? "m/" : "f/";
                    if (!Directory.Exists("equip"))
                        this.ham.taothumuc("Resource\\equip");
                    if (!Directory.Exists("equip\\" + str7))
                        this.ham.taothumuc("equip\\" + str7);
                    if (!Directory.Exists("equip\\" + str7 + "\\hair"))
                        this.ham.taothumuc("equip\\" + str7 + "\\hair");
                    string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/icon_1.png";
                    string duongdan1 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan1);
                    this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                    string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/icon_2.png";
                    string duongdan2 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan2);
                    this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                    string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/1/A/game.png";
                    string duongdan3 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\1\\A";
                    this.ham.taothumuc(duongdan3);
                    this.ham.download(duongdandown3, duongdan3 + "\\game.png");
                    string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/1/A/show.png";
                    string duongdan4 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\1\\A";
                    this.ham.taothumuc(duongdan4);
                    this.ham.download(duongdandown4, duongdan4 + "\\show.png");
                    string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/1/B/game.png";
                    string duongdan5 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\1\\B";
                    this.ham.taothumuc(duongdan5);
                    this.ham.download(duongdandown5, duongdan5 + "\\game.png");
                    string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/1/B/show.png";
                    string duongdan6 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\1\\B";
                    this.ham.taothumuc(duongdan6);
                    this.ham.download(duongdandown6, duongdan6 + "\\show.png");
                    string duongdandown7 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/game.png";
                    string duongdan7 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2";
                    this.ham.taothumuc(duongdan7);
                    this.ham.download(duongdandown7, duongdan7 + "\\game.png");
                    string duongdandown8 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/show.png";
                    string duongdan8 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2";
                    this.ham.taothumuc(duongdan8);
                    this.ham.download(duongdandown8, duongdan8 + "\\show.png");
                    string duongdandown9 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/A/game.png";
                    string duongdan9 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2\\A";
                    this.ham.taothumuc(duongdan9);
                    this.ham.download(duongdandown9, duongdan9 + "\\game.png");
                    string duongdandown10 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/A/show.png";
                    string duongdan10 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2\\A";
                    this.ham.taothumuc(duongdan10);
                    this.ham.download(duongdandown10, duongdan10 + "\\show.png");
                    string duongdandown11 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/B/game.png";
                    string duongdan11 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2\\B";
                    this.ham.taothumuc(duongdan11);
                    this.ham.download(duongdandown11, duongdan11 + "\\game.png");
                    string duongdandown12 = PathMgr.Site + "/image/equip/" + str7 + "/hair/" + Pic + "/2/B/show.png";
                    string duongdan12 = str1 + "\\equip\\" + str7 + "\\hair\\" + Pic + "\\2\\B";
                    this.ham.taothumuc(duongdan12);
                    this.ham.download(duongdandown12, duongdan12 + "\\show.png");
                }
                else
                {
                    if (num == EquipType.CLOTH)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\cloth"))
                            this.ham.taothumuc("equip\\" + str7 + "\\cloth");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/icon_3.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\icon_3.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/1/game.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\game.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/1/show.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\show.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/2/game.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\game.png");
                        string duongdandown7 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/2/show.png";
                        string duongdan7 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan7);
                        this.ham.download(duongdandown7, duongdan7 + "\\show.png");
                        string duongdandown8 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/3/game.png";
                        string duongdan8 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan8);
                        this.ham.download(duongdandown8, duongdan8 + "\\game.png");
                        string duongdandown9 = PathMgr.Site + "/image/equip/" + str7 + "/cloth/" + Pic + "/3/show.png";
                        string duongdan9 = str1 + "\\equip\\" + str7 + "\\cloth\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan9);
                        this.ham.download(duongdandown9, duongdan9 + "\\show.png");
                    }
                    if (num == EquipType.EFF)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\eff"))
                            this.ham.taothumuc("equip\\" + str7 + "\\eff");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/1/game.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\game.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/1/show.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\show.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/2/game.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\game.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/eff/" + Pic + "/2/show.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\eff\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\show.png");
                    }
                    if (num == EquipType.FACE)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\face"))
                            this.ham.taothumuc("equip\\" + str7 + "\\face");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/icon_3.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\icon_3.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/1/game.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\game.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/1/show.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\show.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/2/game.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\game.png");
                        string duongdandown7 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/2/show.png";
                        string duongdan7 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan7);
                        this.ham.download(duongdandown7, duongdan7 + "\\show.png");
                        string duongdandown8 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/3/game.png";
                        string duongdan8 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan8);
                        this.ham.download(duongdandown8, duongdan8 + "\\game.png");
                        string duongdandown9 = PathMgr.Site + "/image/equip/" + str7 + "/face/" + Pic + "/3/show.png";
                        string duongdan9 = str1 + "\\equip\\" + str7 + "\\face\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan9);
                        this.ham.download(duongdandown9, duongdan9 + "\\show.png");
                    }
                    if (num == EquipType.GLASS)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\glass"))
                            this.ham.taothumuc("equip\\" + str7 + "\\glass");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/1/game.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\game.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/1/show.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\show.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/2/game.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\game.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/glass/" + Pic + "/2/show.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\glass\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\show.png");
                    }
                    if (num == EquipType.HEAD)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\head"))
                            this.ham.taothumuc("equip\\" + str7 + "\\head");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/1/game.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\game.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/1/show.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\show.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/2/game.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\game.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/head/" + Pic + "/2/show.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\head\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\show.png");
                    }
                    if (num == EquipType.SUITS)
                    {
                        string str7 = flag1 ? "m/" : "f/";
                        if (!Directory.Exists("equip"))
                            this.ham.taothumuc("Resource\\equip");
                        if (!Directory.Exists("equip\\" + str7))
                            this.ham.taothumuc("equip\\" + str7);
                        if (!Directory.Exists("equip\\" + str7 + "\\suits"))
                            this.ham.taothumuc("equip\\" + str7 + "\\suits");
                        string duongdandown1 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/icon_1.png";
                        string duongdan1 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon_1.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/icon_2.png";
                        string duongdan2 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\icon_2.png");
                        string duongdandown3 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/icon_3.png";
                        string duongdan3 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\icon_3.png");
                        string duongdandown4 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/1/game.png";
                        string duongdan4 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\game.png");
                        string duongdandown5 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/1/game1.png";
                        string duongdan5 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan5);
                        this.ham.download(duongdandown5, duongdan5 + "\\game1.png");
                        string duongdandown6 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/1/show.png";
                        string duongdan6 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\1\\";
                        this.ham.taothumuc(duongdan6);
                        this.ham.download(duongdandown6, duongdan6 + "\\show.png");
                        string duongdandown7 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/2/game.png";
                        string duongdan7 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan7);
                        this.ham.download(duongdandown7, duongdan7 + "\\game.png");
                        string duongdandown8 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/2/show.png";
                        string duongdan8 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\2\\";
                        this.ham.taothumuc(duongdan8);
                        this.ham.download(duongdandown8, duongdan8 + "\\show.png");
                        string duongdandown9 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/3/game.png";
                        string duongdan9 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan9);
                        this.ham.download(duongdandown9, duongdan9 + "\\game.png");
                        string duongdandown10 = PathMgr.Site + "/image/equip/" + str7 + "/suits/" + Pic + "/3/show.png";
                        string duongdan10 = str1 + "\\equip\\" + str7 + "\\suits\\" + Pic + "\\3\\";
                        this.ham.taothumuc(duongdan10);
                        this.ham.download(duongdandown10, duongdan10 + "\\show.png");
                    }
                    if (num == EquipType.ARMLET)
                    {
                        if (!Directory.Exists("equip\\armlet"))
                            this.ham.taothumuc("Resource\\equip\\armlet");
                        string duongdandown = PathMgr.Site + "/image/equip/armlet/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\equip\\armlet\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.NECKLACE)
                    {
                        if (!Directory.Exists("equip\\necklace"))
                            this.ham.taothumuc("Resource\\equip\\necklace");
                        string duongdandown = PathMgr.Site + "/image/equip/necklace/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\equip\\necklace\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if ((num == EquipType.OFFHAND ? 0 : (num != 31 ? 1 : 0)) == 0)
                    {
                        if (!Directory.Exists("equip\\offhand"))
                            this.ham.taothumuc("Resource\\equip\\offhand");
                        string duongdandown = PathMgr.Site + "/image/equip/offhand/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\equip\\offhand\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.HEALSTONE)
                    {
                        if (!Directory.Exists("equip\\recover"))
                            this.ham.taothumuc("Resource\\equip\\recover");
                        string duongdandown = PathMgr.Site + "/image/equip/recover/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\equip\\recover\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.RING)
                    {
                        if (!Directory.Exists("equip\\ring"))
                            this.ham.taothumuc("Resource\\equip\\ring");
                        string duongdandown = PathMgr.Site + "/image/equip/ring/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\equip\\ring\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.WING)
                    {
                        if (!Directory.Exists("equip\\wing"))
                            this.ham.taothumuc("Resource\\equip\\wing");
                        string duongdandown1 = PathMgr.Site + "/image/equip/wing/" + Pic + "/icon.png";
                        string duongdan1 = str1 + "\\equip\\wing\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\icon.png");
                        string duongdandown2 = PathMgr.Site + "/image/equip/wing/" + Pic + "/wings.swf";
                        string duongdan2 = str1 + "\\equip\\wing\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\wings.swf");
                        string duongdandown3 = PathMgr.Site + "/image/equip/wing/" + Pic + "/wings.fla";
                        string duongdan3 = str1 + "\\equip\\wing\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\wings.fla");
                    }
                    if (num == EquipType.CARDBOX)
                    {
                        if (!Directory.Exists("cardbox"))
                            this.ham.taothumuc("Resource\\cardbox");
                        string duongdandown = PathMgr.Site + "/image/cardbox/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\cardbox\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.TEXP)
                    {
                        if (!Directory.Exists("unfrightprop"))
                            this.ham.taothumuc("Resource\\unfrightprop");
                        string duongdandown = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.TEXP_TASK)
                    {
                        if (!Directory.Exists("unfrightprop"))
                            this.ham.taothumuc("Resource\\unfrightprop");
                        string duongdandown = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.GIFTGOODS)
                    {
                        if (!Directory.Exists("unfrightprop"))
                            this.ham.taothumuc("Resource\\unfrightprop");
                        string duongdandown = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == EquipType.CARDEQUIP)
                    {
                        if (!Directory.Exists("card"))
                            this.ham.taothumuc("Resource\\card");
                        string duongdandown = PathMgr.Site + "/image/card/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\card\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if ((num == 30 || num == 34 ? 0 : (num != 35 ? 1 : 0)) == 0)
                    {
                        if (!Directory.Exists("unfrightprop"))
                            this.ham.taothumuc("Resource\\unfrightprop");
                        string duongdandown = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == 32)
                    {
                        if (!Directory.Exists("farm\\crops"))
                            this.ham.taothumuc("Resource\\farm\\crops");
                        string duongdandown1 = PathMgr.Site + "/image/farm/crops/" + Pic + "/crop0.png";
                        string duongdan1 = str1 + "\\farm/crops\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan1);
                        this.ham.download(duongdandown1, duongdan1 + "\\crop0.png");
                        string duongdandown2 = PathMgr.Site + "/image/farm/crops/" + Pic + "/crop1.png";
                        string duongdan2 = str1 + "\\farm/crops\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan2);
                        this.ham.download(duongdandown2, duongdan2 + "\\crop1.png");
                        string duongdandown3 = PathMgr.Site + "/image/farm/crops/" + Pic + "/crop2.png";
                        string duongdan3 = str1 + "\\farm/crops\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan3);
                        this.ham.download(duongdandown3, duongdan3 + "\\crop2.png");
                        string duongdandown4 = PathMgr.Site + "/image/farm/crops/" + Pic + "/seed.png";
                        string duongdan4 = str1 + "\\farm/crops\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan4);
                        this.ham.download(duongdandown4, duongdan4 + "\\seed.png");
                    }
                    if (num == 33)
                    {
                        if (!Directory.Exists("farm\\fertilizer"))
                            this.ham.taothumuc("Resource\\farm\\fertilizer");
                        string duongdandown = PathMgr.Site + "/image/farm/fertilizer/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\farm\\fertilizer\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == 40)
                    {
                        if (!Directory.Exists("unfrightprop"))
                            this.ham.taothumuc("Resource\\unfrightprop");
                        string duongdandown = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\unfrightprop\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == 50)
                    {
                        if (!Directory.Exists("petequip\\arm"))
                            this.ham.taothumuc("Resource\\petequip\\arm");
                        string duongdandown = PathMgr.Site + "/image/petequip/arm/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\petequip\\arm\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == 51)
                    {
                        if (!Directory.Exists("petequip\\hat"))
                            this.ham.taothumuc("Resource\\petequip\\hat");
                        string duongdandown = PathMgr.Site + "/image/petequip/hat/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\petequip\\hat\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num == 52)
                    {
                        if (!Directory.Exists("petequip\\cloth"))
                            this.ham.taothumuc("Resource\\petequip\\cloth");
                        string duongdandown = PathMgr.Site + "/image/petequip/cloth/" + Pic + "/icon.png";
                        string duongdan = str1 + "\\petequip\\cloth\\" + Pic + "\\";
                        this.ham.taothumuc(duongdan);
                        this.ham.download(duongdandown, duongdan + "\\icon.png");
                    }
                    if (num != 61)
                        return;
                    if (!Directory.Exists("unfrightprop"))
                        this.ham.taothumuc("Resource\\unfrightprop");
                    string duongdandown11 = PathMgr.Site + "/image/unfrightprop/" + Pic + "/icon.png";
                    string duongdan11 = str1 + "\\unfrightprop\\" + Pic + "\\";
                    this.ham.taothumuc(duongdan11);
                    this.ham.download(duongdandown11, duongdan11 + "\\icon.png");
                }
            }
        }
    }
}
