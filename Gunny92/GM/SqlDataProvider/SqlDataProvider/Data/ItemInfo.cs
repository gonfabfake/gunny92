using System;

namespace SqlDataProvider.Data
{
    public class ItemInfo : DataObject
    {
        private ItemTemplateInfo _template;
        private ItemTemplateInfo _goldEquip;
        private int _zoneID;
        private int _itemID;
        private int _userID;
        private int _bagType;
        private int _templateId;
        private int _place;
        private int _count;
        private bool _isJudage;
        private string _color;
        private bool _isExist;
        private int _strengthenLevel;
        private int _strengthenExp;
        private int _attackCompose;
        private int _defendCompose;
        private int _luckCompose;
        private int _agilityCompose;
        private bool _isBinds;
        private bool _isUsed;
        private bool _goodsLock;
        private string _skin;
        private DateTime _beginDate;
        private int _validDate;
        private DateTime _removeDate;
        private int _removeType;
        private int _hole1;
        private int _hole2;
        private int _hole3;
        private int _hole4;
        private int _hole5;
        private int _hole6;
        private int _strengthenTimes;
        private int _hole5Level;
        private int _hole6Level;
        private int _hole5Exp;
        private int _hole6Exp;
        private bool _isGold;
        private int _goldValidDate;
        private DateTime _goldBeginTime;
        private string _latentEnergyCurStr;
        private string _latentEnergyNewStr;
        private DateTime _latentEnergyEndTime;
        private int _LianExp;
        private int _LianGrade;
        private bool _isTips = false;
        private bool _isLogs = false;
        private int _beadExp;
        private int _beadLevel;
        private bool _beadIsLock;
        private bool _isShowBind;
        private int _Damage;
        private int _Guard;
        private int _Blood;
        private int _Bless;
        private DateTime _advanceDate;
        private bool _avatarActivity;
        private int _magicAttack;
        private int _magicDefence;
        private int _magicExp;
        private int _magicLevel;
        private int _curExp;
        private bool _cellLocked;

        public ItemInfo(ItemTemplateInfo temp) => this._template = temp;

        public ItemTemplateInfo Template => this._template;

        public ItemTemplateInfo GoldEquip
        {
            get => this._goldEquip == null ? this._template : this._goldEquip;
            set
            {
                this._goldEquip = value;
                this._isDirty = true;
            }
        }

        public int ZoneID
        {
            set
            {
                this._zoneID = value;
                this._isDirty = true;
            }
            get => this._zoneID;
        }

        public int ItemID
        {
            set
            {
                this._itemID = value;
                this._isDirty = true;
            }
            get => this._itemID;
        }

        public int UserID
        {
            set
            {
                this._userID = value;
                this._isDirty = true;
            }
            get => this._userID;
        }

        public int BagType
        {
            set
            {
                this._bagType = value;
                this._isDirty = true;
            }
            get => this._bagType;
        }

        public int TemplateID
        {
            set
            {
                this._templateId = value;
                this._isDirty = true;
            }
            get => this._templateId;
        }

        public int Place
        {
            set
            {
                this._place = value;
                this._isDirty = true;
            }
            get => this._place;
        }

        public int Count
        {
            set
            {
                this._count = value;
                this._isDirty = true;
            }
            get => this._count;
        }

        public bool IsJudge
        {
            set
            {
                this._isJudage = value;
                this._isDirty = true;
            }
            get => this._isJudage;
        }

        public string Color
        {
            set
            {
                this._color = value;
                this._isDirty = true;
            }
            get => this._color;
        }

        public bool IsExist
        {
            set
            {
                this._isExist = value;
                this._isDirty = true;
            }
            get => this._isExist;
        }

        public int StrengthenLevel
        {
            set
            {
                this._strengthenLevel = value;
                this._isDirty = true;
            }
            get => this._strengthenLevel;
        }

        public int StrengthenExp
        {
            set
            {
                this._strengthenExp = value;
                this._isDirty = true;
            }
            get => this._strengthenExp;
        }

        public int AttackCompose
        {
            set
            {
                this._attackCompose = value;
                this._isDirty = true;
            }
            get => this._attackCompose;
        }

        public int DefendCompose
        {
            set
            {
                this._defendCompose = value;
                this._isDirty = true;
            }
            get => this._defendCompose;
        }

        public int LuckCompose
        {
            set
            {
                this._luckCompose = value;
                this._isDirty = true;
            }
            get => this._luckCompose;
        }

        public int AgilityCompose
        {
            set
            {
                this._agilityCompose = value;
                this._isDirty = true;
            }
            get => this._agilityCompose;
        }

        public bool SameMagicstone(string type)
        {
            string str = type;
            if (str == "att")
                return this._agilityCompose == 0 && this._attackCompose > 0 && this._defendCompose == 0 && this._luckCompose == 0 && this._magicAttack == 0 && this._magicDefence == 0;
            if (str == "def")
                return this._agilityCompose == 0 && this._attackCompose == 0 && this._defendCompose > 0 && this._luckCompose == 0 && this._magicAttack == 0 && this._magicDefence == 0;
            if (str == "agi")
                return this._agilityCompose > 0 && this._attackCompose == 0 && this._defendCompose == 0 && this._luckCompose == 0 && this._magicAttack == 0 && this._magicDefence == 0;
            if (str == "luc")
                return this._agilityCompose == 0 && this._attackCompose == 0 && this._defendCompose == 0 && this._luckCompose > 0 && this._magicAttack == 0 && this._magicDefence == 0;
            if (str == "mgatt")
                return this._agilityCompose == 0 && this._attackCompose == 0 && this._defendCompose == 0 && this._luckCompose == 0 && this._magicAttack > 0 && this._magicDefence == 0;
            return str == "mgdef" && this._agilityCompose == 0 && this._attackCompose == 0 && this._defendCompose == 0 && this._luckCompose == 0 && this._magicAttack == 0 && this._magicDefence > 0;
        }

        public bool IsEnchant()
        {
            switch (this.Template.CategoryID)
            {
                case 8:
                case 9:
                    return this.Template.Property1 >= 5;
                default:
                    return false;
            }
        }

        public bool IsBinds
        {
            set
            {
                this._isBinds = value;
                this._isDirty = true;
            }
            get => this._isBinds;
        }

        public bool IsUsed
        {
            set
            {
                if (this._isUsed == value)
                    return;
                this._isUsed = value;
                this._isDirty = true;
            }
            get => this._isUsed;
        }

        public bool goodsLock
        {
            set
            {
                if (this._goodsLock == value)
                    return;
                this._goodsLock = value;
                this._isDirty = true;
            }
            get => this._goodsLock;
        }

        public string Skin
        {
            set
            {
                this._skin = value;
                this._isDirty = true;
            }
            get => this._skin;
        }

        public DateTime BeginDate
        {
            set
            {
                this._beginDate = value;
                this._isDirty = true;
            }
            get => this._beginDate;
        }

        public int ValidDate
        {
            set
            {
                this._validDate = value > 999 ? 365 : value;
                this._isDirty = true;
            }
            get => this._validDate;
        }

        public DateTime RemoveDate
        {
            set
            {
                this._removeDate = value;
                this._isDirty = true;
            }
            get => this._removeDate;
        }

        public int RemoveType
        {
            set
            {
                this._removeType = value;
                this._removeDate = DateTime.Now;
                this._isDirty = true;
            }
            get => this._removeType;
        }

        public int Hole1
        {
            get => this._hole1;
            set
            {
                this._hole1 = value;
                this._isDirty = true;
            }
        }

        public int Hole2
        {
            get => this._hole2;
            set
            {
                this._hole2 = value;
                this._isDirty = true;
            }
        }

        public int Hole3
        {
            get => this._hole3;
            set
            {
                this._hole3 = value;
                this._isDirty = true;
            }
        }

        public int Hole4
        {
            get => this._hole4;
            set
            {
                this._hole4 = value;
                this._isDirty = true;
            }
        }

        public int Hole5
        {
            get => this._hole5;
            set
            {
                this._hole5 = value;
                this._isDirty = true;
            }
        }

        public int Hole6
        {
            get => this._hole6;
            set
            {
                this._hole6 = value;
                this._isDirty = true;
            }
        }

        public int StrengthenTimes
        {
            get => this._strengthenTimes;
            set
            {
                this._strengthenTimes = value;
                this._isDirty = true;
            }
        }

        public int Hole5Level
        {
            get => this._hole5Level;
            set
            {
                this._hole5Level = value;
                this._isDirty = true;
            }
        }

        public int Hole6Level
        {
            get => this._hole6Level;
            set
            {
                this._hole6Level = value;
                this._isDirty = true;
            }
        }

        public int Hole5Exp
        {
            get => this._hole5Exp;
            set
            {
                this._hole5Exp = value;
                this._isDirty = true;
            }
        }

        public int Hole6Exp
        {
            get => this._hole6Exp;
            set
            {
                this._hole6Exp = value;
                this._isDirty = true;
            }
        }

        public bool IsGold => this.IsValidGoldItem();

        public int goldValidDate
        {
            get => this._goldValidDate;
            set
            {
                this._goldValidDate = value;
                this._isDirty = true;
            }
        }

        public DateTime goldBeginTime
        {
            set
            {
                this._goldBeginTime = value;
                this._isDirty = true;
            }
            get => this._goldBeginTime;
        }

        public string latentEnergyCurStr
        {
            get => this._latentEnergyCurStr;
            set
            {
                this._latentEnergyCurStr = value;
                this._isDirty = true;
            }
        }

        public string latentEnergyNewStr
        {
            get => this._latentEnergyNewStr;
            set
            {
                this._latentEnergyNewStr = value;
                this._isDirty = true;
            }
        }

        public DateTime latentEnergyEndTime
        {
            set
            {
                this._latentEnergyEndTime = value;
                this._isDirty = true;
            }
            get => this._latentEnergyEndTime;
        }

        public int LianExp
        {
            get => this._LianExp;
            set => this._LianExp = value;
        }

        public int LianGrade
        {
            get => this._LianGrade;
            set => this._LianGrade = value;
        }

        public string Pic => this.IsGold ? this.GoldEquip.Pic : (this._template == null ? "" : this._template.Pic);

        public int RefineryLevel => this.IsGold ? this.GoldEquip.RefineryLevel : (this._template == null ? 0 : this._template.RefineryLevel);

        public int Attack
        {
            get
            {
                int num = this._template == null ? 0 : this._template.Attack;
                if (this.IsGold)
                    num = this.GoldEquip.Attack;
                return this._attackCompose + num;
            }
        }

        public int Defence
        {
            get
            {
                int num = this._template == null ? 0 : this._template.Defence;
                if (this.IsGold)
                    num = this.GoldEquip.Defence;
                return this._defendCompose + num;
            }
        }

        public int Agility
        {
            get
            {
                int num = this._template == null ? 0 : this._template.Agility;
                if (this.IsGold)
                    num = this.GoldEquip.Agility;
                return this._agilityCompose + num;
            }
        }

        public int Luck
        {
            get
            {
                int num = this._template == null ? 0 : this._template.Luck;
                if (this.IsGold)
                    num = this.GoldEquip.Luck;
                return this._luckCompose + num;
            }
        }

        public bool IsTips
        {
            get => this._isTips;
            set => this._isTips = value;
        }

        public bool IsLogs
        {
            get => this._isLogs;
            set => this._isLogs = value;
        }

        public int beadExp
        {
            get => this._beadExp;
            set
            {
                this._beadExp = value;
                this._isDirty = true;
            }
        }

        public int beadLevel
        {
            get => this._beadLevel;
            set
            {
                this._beadLevel = value;
                this._isDirty = true;
            }
        }

        public bool beadIsLock
        {
            get => this._beadIsLock;
            set
            {
                this._beadIsLock = value;
                this._isDirty = true;
            }
        }

        public bool isShowBind
        {
            get => this._isShowBind;
            set
            {
                this._isShowBind = value;
                this._isDirty = true;
            }
        }

        public int Damage
        {
            get => this._Damage;
            set
            {
                this._Damage = value;
                this._isDirty = true;
            }
        }

        public int Guard
        {
            get => this._Guard;
            set
            {
                this._Guard = value;
                this._isDirty = true;
            }
        }

        public int Blood
        {
            get => this._Blood;
            set
            {
                this._Blood = value;
                this._isDirty = true;
            }
        }

        public int Bless
        {
            get => this._Bless;
            set
            {
                this._Bless = value;
                this._isDirty = true;
            }
        }

        public DateTime AdvanceDate
        {
            set
            {
                this._advanceDate = value;
                this._isDirty = true;
            }
            get => this._advanceDate;
        }

        public bool IsAdvanceDate() => this._advanceDate.Date < DateTime.Now.Date;

        public bool AvatarActivity
        {
            set
            {
                if (this._avatarActivity == value)
                    return;
                this._avatarActivity = value;
                this._isDirty = true;
            }
            get => this._avatarActivity;
        }

        public int MagicAttack
        {
            get => this._magicAttack;
            set
            {
                this._magicAttack = value;
                this._isDirty = true;
            }
        }

        public int MagicDefence
        {
            get => this._magicDefence;
            set
            {
                this._magicDefence = value;
                this._isDirty = true;
            }
        }

        public int MagicExp
        {
            get => this._magicExp;
            set
            {
                this._magicExp = value;
                this._isDirty = true;
            }
        }

        public int MagicLevel
        {
            get => this._magicLevel;
            set
            {
                this._magicLevel = value;
                this._isDirty = true;
            }
        }

        public int curExp
        {
            get => this._curExp;
            set
            {
                this._curExp = value;
                this._isDirty = true;
            }
        }

        public bool cellLocked
        {
            get => this._cellLocked;
            set
            {
                this._cellLocked = value;
                this._isDirty = true;
            }
        }

        public ItemInfo Clone()
        {
            ItemInfo itemInfo = new ItemInfo(this._template);
            itemInfo._userID = this._userID;
            itemInfo._validDate = this._validDate;
            itemInfo._templateId = this._templateId;
            itemInfo._goldEquip = this._goldEquip;
            itemInfo._strengthenLevel = this._strengthenLevel;
            itemInfo._strengthenExp = this._strengthenExp;
            itemInfo._luckCompose = this._luckCompose;
            itemInfo._itemID = 0;
            itemInfo._isJudage = this._isJudage;
            itemInfo._isExist = this._isExist;
            itemInfo._isBinds = this._isBinds;
            itemInfo._isUsed = this._isUsed;
            itemInfo._defendCompose = this._defendCompose;
            itemInfo._count = this._count;
            itemInfo._color = this._color;
            itemInfo.Skin = this._skin;
            itemInfo._beginDate = this._beginDate;
            itemInfo._attackCompose = this._attackCompose;
            itemInfo._agilityCompose = this._agilityCompose;
            itemInfo._bagType = this._bagType;
            itemInfo._isDirty = true;
            itemInfo._removeDate = this._removeDate;
            itemInfo._removeType = this._removeType;
            itemInfo._hole1 = this._hole1;
            itemInfo._hole2 = this._hole2;
            itemInfo._hole3 = this._hole3;
            itemInfo._hole4 = this._hole4;
            itemInfo._hole5 = this._hole5;
            itemInfo._hole6 = this._hole6;
            itemInfo._hole5Exp = this._hole5Exp;
            itemInfo._hole5Level = this._hole5Level;
            itemInfo._hole6Exp = this._hole6Exp;
            itemInfo._hole6Level = this._hole6Level;
            itemInfo._isGold = this._isGold;
            itemInfo._goldBeginTime = this._goldBeginTime;
            itemInfo._goldValidDate = this._goldValidDate;
            itemInfo._strengthenExp = this._strengthenExp;
            itemInfo._latentEnergyCurStr = this._latentEnergyCurStr;
            itemInfo._latentEnergyNewStr = this._latentEnergyNewStr;
            itemInfo._latentEnergyEndTime = this._latentEnergyEndTime;
            itemInfo._beadExp = this._beadExp;
            itemInfo._beadLevel = this._beadLevel;
            itemInfo._beadIsLock = this._beadIsLock;
            itemInfo._isShowBind = this._isShowBind;
            itemInfo._Damage = this._Damage;
            itemInfo._Guard = this._Guard;
            itemInfo._Bless = this._Bless;
            itemInfo._Blood = this._Blood;
            itemInfo.AdvanceDate = this._advanceDate;
            itemInfo._avatarActivity = this._avatarActivity;
            itemInfo._goodsLock = this._goodsLock;
            itemInfo._magicAttack = this._magicAttack;
            itemInfo._magicDefence = this._magicDefence;
            itemInfo._magicExp = this._magicExp;
            itemInfo._magicLevel = this._magicLevel;
            itemInfo._curExp = this._curExp;
            itemInfo._cellLocked = this._cellLocked;
            return itemInfo;
        }

        public bool IsValidItemAll() => (uint)this._validDate <= 0U || DateTime.Compare(this._beginDate.AddDays((double)this._validDate), DateTime.Now) > 0;

        public bool IsValidItem() => this._validDate == 0 || !this._isUsed || DateTime.Compare(this._beginDate.AddDays((double)this._validDate), DateTime.Now) > 0;

        public bool IsValidGoldItem() => this.GoldEquip != null && this._goldValidDate > 0 && DateTime.Compare(this._goldBeginTime.AddDays((double)this._goldValidDate), DateTime.Now) > 0;

        public bool IsValidLatentEnergy() => this._latentEnergyEndTime.Date < DateTime.Now.Date;

        public void ResetLatentEnergy()
        {
            this._latentEnergyCurStr = "0,0,0,0";
            this._latentEnergyNewStr = "0,0,0,0";
        }

        public bool CanLatentEnergy()
        {
            switch (this.Template.CategoryID)
            {
                case 2:
                case 3:
                case 4:
                case 6:
                case 13:
                case 15:
                    return true;
                default:
                    return false;
            }
        }

        public bool CanStackedTo(ItemInfo to) => this._templateId == to.TemplateID && this.Template.MaxCount > 1 && this._isBinds == to.IsBinds && this._isUsed == to._isUsed && (this.ValidDate == 0 || this.BeginDate.Date == to.BeginDate.Date && this.ValidDate == this.ValidDate);

        public int GetBagType => (int)this._template.BagType;

        public int eqType()
        {
            switch (this._template.CategoryID)
            {
                case 51:
                    return 1;
                case 52:
                    return 2;
                default:
                    return 0;
            }
        }

        public bool IsProp()
        {
            switch (this._template.CategoryID)
            {
                case 11:
                case 18:
                case 32:
                case 34:
                case 35:
                case 40:
                    return true;
                default:
                    return false;
            }
        }

        public bool CanEquip() => this._template.CategoryID < 10 || this._template.CategoryID >= 13 && this._template.CategoryID <= 16;

        public string GetBagName()
        {
            switch (this._template.CategoryID)
            {
                case 10:
                case 11:
                    return "Game.Server.GameObjects.Prop";
                case 12:
                    return "Game.Server.GameObjects.Task";
                default:
                    return "Game.Server.GameObjects.Equip";
            }
        }

        public static ItemInfo CreateFromTemplate(ItemTemplateInfo goods, int count, int type)
        {
            if (goods == null)
                return (ItemInfo)null;
            ItemInfo itemInfo = new ItemInfo(goods);
            itemInfo.AgilityCompose = 0;
            itemInfo.AttackCompose = 0;
            itemInfo.BeginDate = DateTime.Now;
            itemInfo.Color = "";
            itemInfo.Skin = "";
            itemInfo.DefendCompose = 0;
            itemInfo.IsUsed = false;
            itemInfo.IsDirty = false;
            itemInfo.IsExist = true;
            itemInfo.IsJudge = true;
            itemInfo.LuckCompose = 0;
            itemInfo.StrengthenLevel = 0;
            itemInfo.TemplateID = goods.TemplateID;
            itemInfo.ValidDate = 0;
            itemInfo.Count = count;
            itemInfo.IsBinds = goods.BindType == 1;
            itemInfo._removeDate = DateTime.Now;
            itemInfo._removeType = type;
            itemInfo.Hole1 = -1;
            itemInfo.Hole2 = -1;
            itemInfo.Hole3 = -1;
            itemInfo.Hole4 = -1;
            itemInfo.Hole5 = -1;
            itemInfo.Hole6 = -1;
            itemInfo.Hole5Exp = 0;
            itemInfo.Hole5Level = 0;
            itemInfo.Hole6Exp = 0;
            itemInfo.Hole6Level = 0;
            itemInfo.goldValidDate = 0;
            itemInfo.goldBeginTime = DateTime.Now;
            itemInfo.StrengthenExp = 0;
            itemInfo.latentEnergyCurStr = "0,0,0,0";
            itemInfo.latentEnergyNewStr = "0,0,0,0";
            itemInfo.latentEnergyEndTime = DateTime.Now;
            itemInfo.beadExp = 0;
            itemInfo.beadLevel = 0;
            itemInfo.beadIsLock = false;
            itemInfo.isShowBind = false;
            itemInfo.Damage = 0;
            itemInfo.Guard = 0;
            itemInfo.Bless = 0;
            itemInfo.Blood = 0;
            itemInfo.AdvanceDate = DateTime.Now;
            itemInfo.AvatarActivity = false;
            itemInfo.goodsLock = false;
            itemInfo.MagicAttack = 0;
            itemInfo.MagicDefence = 0;
            itemInfo.MagicExp = 0;
            itemInfo.MagicLevel = 0;
            itemInfo.curExp = 0;
            itemInfo.cellLocked = false;
            return itemInfo;
        }

        public static ItemInfo CloneFromTemplate(ItemTemplateInfo goods, ItemInfo item)
        {
            if (goods == null)
                return (ItemInfo)null;
            ItemInfo itemInfo = new ItemInfo(goods);
            itemInfo.AgilityCompose = item.AgilityCompose;
            itemInfo.AttackCompose = item.AttackCompose;
            itemInfo.BeginDate = item.BeginDate;
            itemInfo.Color = item.Color;
            itemInfo.Skin = item.Skin;
            itemInfo.DefendCompose = item.DefendCompose;
            itemInfo.IsBinds = item.IsBinds;
            itemInfo.Place = item.Place;
            itemInfo.BagType = item.BagType;
            itemInfo.IsUsed = item.IsUsed;
            itemInfo.IsDirty = item.IsDirty;
            itemInfo.IsExist = item.IsExist;
            itemInfo.IsJudge = item.IsJudge;
            itemInfo.LuckCompose = item.LuckCompose;
            itemInfo.StrengthenExp = item.StrengthenExp;
            itemInfo.StrengthenLevel = item.StrengthenLevel;
            itemInfo.TemplateID = goods.TemplateID;
            itemInfo.ValidDate = item.ValidDate;
            itemInfo._template = goods;
            itemInfo.Count = item.Count;
            itemInfo._removeDate = item._removeDate;
            itemInfo._removeType = item._removeType;
            itemInfo.Hole1 = item.Hole1;
            itemInfo.Hole2 = item.Hole2;
            itemInfo.Hole3 = item.Hole3;
            itemInfo.Hole4 = item.Hole4;
            itemInfo.Hole5 = item.Hole5;
            itemInfo.Hole6 = item.Hole6;
            itemInfo.Hole5Level = item.Hole5Level;
            itemInfo.Hole5Exp = item.Hole5Exp;
            itemInfo.Hole6Level = item.Hole6Level;
            itemInfo.Hole6Exp = item.Hole6Exp;
            itemInfo.goldBeginTime = item.goldBeginTime;
            itemInfo.goldValidDate = item.goldValidDate;
            itemInfo.latentEnergyEndTime = item.latentEnergyEndTime;
            itemInfo.latentEnergyCurStr = item.latentEnergyCurStr;
            itemInfo.latentEnergyNewStr = item.latentEnergyNewStr;
            itemInfo.AdvanceDate = item.AdvanceDate;
            itemInfo.goodsLock = item.goodsLock;
            itemInfo.MagicAttack = item.MagicAttack;
            itemInfo.MagicDefence = item.MagicDefence;
            itemInfo.MagicExp = item.MagicExp;
            itemInfo.MagicLevel = item.MagicLevel;
            itemInfo.curExp = item.curExp;
            itemInfo.cellLocked = item.cellLocked;
            if (itemInfo.isDress())
                itemInfo.AvatarActivity = item.AvatarActivity;
            if (goods.CategoryID == 1 || goods.CategoryID == 5 || goods.CategoryID == 7)
            {
                ItemInfo.OpenHole(ref itemInfo);
            }
            return itemInfo;
        }

        public bool IsBead() => this._template.Property1 == 31 && this._template.CategoryID == 11;

        public bool IsEquipPet() => this._template.CategoryID == 50 || this._template.CategoryID == 51 || this._template.CategoryID == 52;

        public bool IsCard()
        {
            switch (this._template.CategoryID)
            {
                case 11:
                    return this._template.TemplateID == 112108 || this._template.TemplateID == 112150;
                case 18:
                    return true;
                default:
                    return false;
            }
        }

        public bool IsPuzzle()
        {
            switch (this._templateId)
            {
                case 201386:
                case 201387:
                case 201388:
                case 201389:
                case 201390:
                case 201391:
                    return true;
                default:
                    return false;
            }
        }

        public int GetRemainDate()
        {
            if (this.ValidDate == 0)
                return int.MaxValue;
            if (!this._isUsed)
                return this.ValidDate;
            int num = DateTime.Compare(this._beginDate.AddDays((double)this._validDate), DateTime.Now);
            return num < 0 ? 0 : num;
        }

        public bool isDress()
        {
            switch (this._template.CategoryID)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 13:
                case 15:
                    return true;
                default:
                    return false;
            }
        }

        public bool isDrill(int holelv)
        {
            switch (this._template.TemplateID)
            {
                case 11026:
                    return holelv == 2;
                case 11027:
                    return holelv == 3;
                case 11034:
                    return holelv == 4;
                case 11035:
                    return holelv == 0;
                case 11036:
                    return holelv == 1;
                default:
                    return false;
            }
        }

        public bool isTexp() => this._template.CategoryID == 20;

        public bool isGemStone()
        {
            switch (this._template.TemplateID)
            {
                case 100100:
                case 201264:
                    return true;
                default:
                    return false;
            }
        }

        public static void OpenHole(ref ItemInfo item)
        {
            string[] strArray1 = item.Template.Hole.Split('|');
            for (int index = 0; index < strArray1.Length; ++index)
            {
                string[] strArray2 = strArray1[index].Split(',');
                if (item.StrengthenLevel >= Convert.ToInt32(strArray2[0]) && Convert.ToInt32(strArray2[1]) != -1)
                {
                    switch (index)
                    {
                        case 0:
                            if (item.Hole1 < 0)
                            {
                                item.Hole1 = 0;
                                break;
                            }
                            break;
                        case 1:
                            if (item.Hole2 < 0)
                            {
                                item.Hole2 = 0;
                                break;
                            }
                            break;
                        case 2:
                            if (item.Hole3 < 0)
                            {
                                item.Hole3 = 0;
                                break;
                            }
                            break;
                        case 3:
                            if (item.Hole4 < 0)
                            {
                                item.Hole4 = 0;
                                break;
                            }
                            break;
                        case 4:
                            if (item.Hole5 < 0)
                            {
                                item.Hole5 = 0;
                                break;
                            }
                            break;
                        case 5:
                            if (item.Hole6 < 0)
                            {
                                item.Hole6 = 0;
                                break;
                            }
                            break;
                    }
                }
            }
        }
    }
}
