// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.Data.PlayerInfo
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;
using System.Collections.Generic;

namespace SqlDataProvider.Data
{
  public class PlayerInfo : DataObject
  {
    private int _agility;
    private int _antiAddiction;
    private DateTime _antiDate;
    private int _attack;
    private string _checkCode;
    private int _checkCount;
    private DateTime _checkDate;
    private int _checkError;
    private string _colors;
    private int _consortiaID;
    private string _consortiaName;
    private bool _consortiaRename;
    private int _dayLoginCount;
    private int _defence;
    private int _escape;
    private DateTime? _expendDate;
    private int _fightPower;
    private int _giftGp;
    private int _giftLevel;
    private int _ddtMoney;
    private int _gold;
    private int _gp;
    private int _grade;
    private int _hide;
    private PlayerInfoHistory _history;
    private TexpInfo _texp;
    private int _id;
    private int _hp;
    private int _inviter;
    private bool _isConsortia;
    private bool _isCreatedMarryRoom;
    private int _IsFirst;
    private bool _isGotRing;
    private bool _isLocked = true;
    private bool _isMarried;
    private byte _typeVIP;
    private bool _canTakeVipReward;
    private DateTime _LastAuncherAward;
    private DateTime _LastAward;
    private DateTime _LastVIPPackTime;
    private DateTime _LastWeekly;
    private int _LastWeeklyVersion;
    private int _luck;
    private int _marryInfoID;
    private int _money;
    private string _nickName;
    private int _nimbus;
    private int _offer;
    private string _PasswordTwo;
    private byte[] _QuestSite;
    private bool _rename;
    private int _repute;
    private int _richesOffer;
    private int _richesRob;
    private int _selfMarryRoomID;
    private bool _sex;
    private string _skin;
    private int _spouseID;
    private string _spouseName;
    private int _state;
    private string _style;
    private Dictionary<string, object> _tempInfo = new Dictionary<string, object>();
    private int _total;
    private string _userName;
    private int _VIPExp;
    private DateTime _VIPExpireDay;
    private int _VIPLevel;
    private int _VIPOfflineDays;
    private int _VIPOnlineDays;
    private int _win;
    private int m_AchievementPoint;
    private int m_AddDayAchievementPoint;
    private DateTime m_AddGPLastDate;
    private int m_AddWeekAchievementPoint;
    private int m_AlreadyGetBox;
    private int m_AnswerSite;
    private int m_BanChat;
    private DateTime m_BanChatEndDate;
    private DateTime m_BoxGetDate;
    private int m_BoxProgression;
    private int m_ChatCount;
    private int m_FailedPasswordAttemptCount;
    private string m_fightlabPermission;
    private int m_gameActiveHide;
    private string m_gameActiveStyle;
    private int m_getBoxLevel;
    private bool m_IsInSpaPubGoldToday;
    private bool m_IsInSpaPubMoneyToday;
    private bool m_IsOpenGift;
    private DateTime m_lastDate;
    private DateTime m_VIPlastDate;
    private DateTime m_LastSpaDate;
    private int m_OnlineTime;
    private string m_PasswordQuest1;
    private string m_PasswordQuest2;
    private string m_pvePermission;
    private int m_SpaPubGoldRoomLimit;
    private int m_SpaPubMoneyRoomLimit;
    private int _maxBuyHonor;
    private string _password;
    private int _medal;
    private bool _isOldPlayer;
    private string _weaklessGuildProgressStr;
    private int _curExp;
    private int _curLevel;
    private byte[] _weaklessGuildProgress;
    private int _magicAttack;
    private int _magicDefence;
    private int _evolutionGrade;
    private int _evolutionExp;
    private int _leagueMoney;
    private bool _isOpenKingBless;
    private int _VIPNextLevelDaysNeeded;
    private int _cardSoul;
    private int _score;
    private int _optionOnOff;
    private bool _isOldPlayerHasValidEquitAtLogin;
    private int _badLuckNumber;
    private int _lastLuckNum;
    private int _luckyNum;
    private DateTime _lastLuckyNumDate;
    private int _uesedFinishTime;
    private int _totemId;
    private int _damageScores;
    private int _petScore;
    private int _myHonor;
    private string _honor;
    private int _hardCurrency;
    private bool _isShowConsortia;
    private DateTime _timeBox;
    private bool _isFistGetPet;
    private int m_myScore;
    private DateTime m_LastRefreshPet;
    private int m_receiebox;
    private int m_receieGrade;
    private int m_needGetBoxTime;
    private DateTime m_LastGetEgg;
    private int _necklaceExp;
    private int _necklaceExpAdd;
    private int _GetSoulCount;
    private int _isFirstDivorce;
    private int _accumulativeLoginDays;
    private int _accumulativeAwardDays;
    private int _mountsType;
    private int _petsID;
    private int _horseRaceCanRaceTime;
    private string _PveEpicPermission;
    private int _zoneID;
    private string _zoneName;
    private int _honorId;
    private int _eggNum;
    private int _flowerNum;
    private bool _isClicked;
    private bool _isAttest;
    private string _imagePath;
    private int _subID;
    private string _subName;
    private bool _isShow;
    private int m_fineSuitExp;
    public bool IsAutoBot;
    public int DameAddPlus;
    public int GuardAddPlus;
    public int AttackAddPlus;
    public int AgiAddPlus;
    public int DefendAddPlus;
    public int LuckAddPlus;
    public int HpAddPlus;
    public int ReduceDamePlus;
    public int StrengthEnchance;

    public TexpInfo Texp
    {
      get => this._texp;
      set
      {
        this._texp = value;
        this._isDirty = true;
      }
    }

    public int MaxBuyHonor
    {
      get => this._maxBuyHonor;
      set
      {
        this._maxBuyHonor = value;
        this._isDirty = true;
      }
    }

    public string Password
    {
      get => this._password;
      set
      {
        this._password = value;
        this._isDirty = true;
      }
    }

    public int Medal
    {
      get => this._medal;
      set
      {
        this._medal = value;
        this._isDirty = true;
      }
    }

    public int hp
    {
      get => this._hp;
      set
      {
        this._hp = value;
        this._isDirty = true;
      }
    }

    public bool IsOldPlayer
    {
      get => this._isOldPlayer;
      set
      {
        this._isOldPlayer = value;
        this._isDirty = true;
      }
    }

    public string WeaklessGuildProgressStr
    {
      get => this._weaklessGuildProgressStr;
      set
      {
        this._weaklessGuildProgressStr = value;
        this._isDirty = true;
      }
    }

    public bool bit(int param1)
    {
      --param1;
      return ((uint) this._weaklessGuildProgress[param1 / 8] & (uint) (1 << param1 % 8)) > 0U;
    }

    public bool IsWeakGuildFinish(int id) => id >= 1 && this.bit(id);

    public void openFunction(Step step)
    {
      int num1 = (int) (step - 1);
      int index = num1 / 8;
      int num2 = num1 % 8;
      byte[] weaklessGuildProgress = this.weaklessGuildProgress;
      if ((uint) weaklessGuildProgress.Length <= 0U)
        return;
      weaklessGuildProgress[index] = (byte) ((uint) weaklessGuildProgress[index] | (uint) (1 << num2));
      this.weaklessGuildProgress = weaklessGuildProgress;
    }

    public void CheckLevelFunction()
    {
      int grade = this.Grade;
      if (grade > 1)
      {
        this.openFunction(Step.POP_WELCOME);
        this.openFunction(Step.CHANNEL_OPEN);
      }
      if (grade > 2)
      {
        this.openFunction(Step.SHOP_OPEN);
        this.openFunction(Step.STORE_OPEN);
        this.openFunction(Step.ENERGY);
        this.openFunction(Step.MAIL_OPEN);
        this.openFunction(Step.SIGN_OPEN);
      }
      if (grade > 3)
        this.openFunction(Step.HP_PROP_OPEN);
      if (grade > 4)
      {
        this.openFunction(Step.MOVE);
        this.openFunction(Step.CIVIL_OPEN);
        this.openFunction(Step.IM_OPEN);
        this.openFunction(Step.PLAY_ONE_GLOW);
      }
      if (grade > 5)
      {
        this.openFunction(Step.BEAT_ROBOT);
        this.openFunction(Step.MASTER_ROOM_OPEN);
        this.openFunction(Step.POP_ANGLE);
      }
      if (grade > 6)
      {
        this.openFunction(Step.POP_THREE_FOUR_FIVE);
        this.openFunction(Step.CONSORTIA_OPEN);
        this.openFunction(Step.SPAWN_SMALL_BOGU);
        this.openFunction(Step.PLANE_PROP_OPEN);
      }
      if (grade > 7)
      {
        this.openFunction(Step.CONSORTIA_SHOW);
        this.openFunction(Step.DUNGEON_OPEN);
        this.openFunction(Step.POP_WIN_II);
      }
      if (grade > 8)
      {
        this.openFunction(Step.DUNGEON_SHOW);
        this.openFunction(Step.BEAT_LIVING_LEFT);
      }
      if (grade > 9)
        this.openFunction(Step.CHURCH_OPEN);
      if (grade > 11)
      {
        this.openFunction(Step.CHURCH_SHOW);
        this.openFunction(Step.TOFF_LIST_OPEN);
      }
      if (grade > 12)
      {
        this.openFunction(Step.TOFF_LIST_SHOW);
        this.openFunction(Step.HOT_WELL_OPEN);
      }
      if (grade > 13)
      {
        this.openFunction(Step.HOT_WELL_SHOW);
        this.openFunction(Step.AUCTION_OPEN);
      }
      if (grade <= 14)
        return;
      this.openFunction(Step.AUCTION_SHOW);
      this.openFunction(Step.CAMPAIGN_LAB_OPEN);
    }

    public void ClearConsortia()
    {
      this.ConsortiaID = 0;
      this.ConsortiaName = "";
      this.RichesOffer = 0;
      this.ConsortiaRepute = 0;
      this.ConsortiaLevel = 0;
      this.StoreLevel = 0;
      this.ShopLevel = 0;
      this.SmithLevel = 0;
      this.ConsortiaHonor = 0;
      this.RichesOffer = 0;
      this.RichesRob = 0;
      this.DutyLevel = 0;
      this.DutyName = "";
      this.Right = 0;
      this.AddDayGP = 0;
      this.AddWeekGP = 0;
      this.AddDayOffer = 0;
      this.AddWeekOffer = 0;
      this.ConsortiaRiches = 0;
    }

    public int AchievementPoint
    {
      get => this.m_AchievementPoint;
      set => this.m_AchievementPoint = value;
    }

    public int AddDayAchievementPoint
    {
      get => this.m_AddDayAchievementPoint;
      set => this.m_AddDayAchievementPoint = value;
    }

    public int AddDayGiftGp { get; set; }

    public int AddDayGP { get; set; }

    public int AddDayOffer { get; set; }

    public DateTime AddGPLastDate
    {
      get => this.m_AddGPLastDate;
      set => this.m_AddGPLastDate = value;
    }

    public int AddWeekAchievementPoint
    {
      get => this.m_AddWeekAchievementPoint;
      set => this.m_AddWeekAchievementPoint = value;
    }

    public int AddWeekGiftGp { get; set; }

    public int AddWeekGP { get; set; }

    public int AddWeekOffer { get; set; }

    public int ApprenticeshipState { get; set; }

    public int AddWeekLeagueScore { get; set; }

    public int TotalPrestige { get; set; }

    public int MountExp
    {
      get => this._curExp;
      set
      {
        this._curExp = value;
        this._isDirty = true;
      }
    }

    public int MountLv
    {
      get => this._curLevel;
      set
      {
        this._curLevel = value;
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

    public int curLevel
    {
      get => this._curLevel;
      set
      {
        this._curLevel = value;
        this._isDirty = true;
      }
    }

    public int Agility
    {
      get => this._agility;
      set
      {
        this._agility = value;
        this._isDirty = true;
      }
    }

    public int AlreadyGetBox
    {
      get => this.m_AlreadyGetBox;
      set => this.m_AlreadyGetBox = value;
    }

    public int AnswerSite
    {
      get => this.m_AnswerSite;
      set => this.m_AnswerSite = value;
    }

    public int AntiAddiction
    {
      get => this._antiAddiction + (int) (DateTime.Now - this._antiDate).TotalMinutes;
      set
      {
        this._antiAddiction = value;
        this._antiDate = DateTime.Now;
      }
    }

    public DateTime AntiDate
    {
      get => this._antiDate;
      set => this._antiDate = value;
    }

    public int Attack
    {
      get => this._attack;
      set
      {
        this._attack = value;
        this._isDirty = true;
      }
    }

    public int BanChat
    {
      get => this.m_BanChat;
      set => this.m_BanChat = value;
    }

    public DateTime BanChatEndDate
    {
      get => this.m_BanChatEndDate;
      set => this.m_BanChatEndDate = value;
    }

    public DateTime BoxGetDate
    {
      get => this.m_BoxGetDate;
      set => this.m_BoxGetDate = value;
    }

    public int BoxProgression
    {
      get => this.m_BoxProgression;
      set => this.m_BoxProgression = value;
    }

    public string ChairmanName { get; set; }

    public int ChatCount
    {
      get => this.m_ChatCount;
      set => this.m_ChatCount = value;
    }

    public string CheckCode
    {
      get => this._checkCode;
      set
      {
        this._checkDate = DateTime.Now;
        this._checkCode = value;
        if (!string.IsNullOrEmpty(this._checkCode))
          ;
      }
    }

    public int CheckCount
    {
      get => this._checkCount;
      set
      {
        this._checkCount = value;
        this._isDirty = true;
      }
    }

    public DateTime CheckDate => this._checkDate;

    public int CheckError
    {
      get => this._checkError;
      set => this._checkError = value;
    }

    public string Colors
    {
      get => this._colors;
      set
      {
        this._colors = value;
        this._isDirty = true;
      }
    }

    public int ConsortiaGiftGp { get; set; }

    public int ConsortiaHonor { get; set; }

    public int ConsortiaID
    {
      get => this._consortiaID;
      set
      {
        if (this._consortiaID == 0 || value == 0)
        {
          this._richesRob = 0;
          this._richesOffer = 0;
        }
        this._consortiaID = value;
      }
    }

    public int ConsortiaLevel { get; set; }

    public string ConsortiaName
    {
      get => this._consortiaName;
      set => this._consortiaName = value;
    }

    public int _badgeID { get; set; }

    public int badgeID
    {
      get => this._badgeID;
      set
      {
        this._badgeID = value;
        this._isDirty = true;
      }
    }

    public bool ConsortiaRename
    {
      get => this._consortiaRename;
      set
      {
        if (this._consortiaRename == value)
          return;
        this._consortiaRename = value;
        this._isDirty = true;
      }
    }

    public int ConsortiaRepute { get; set; }

    public int ConsortiaRiches { get; set; }

    public int DayLoginCount
    {
      get => this._dayLoginCount;
      set
      {
        this._dayLoginCount = value;
        this._isDirty = true;
      }
    }

    public int Defence
    {
      get => this._defence;
      set
      {
        this._defence = value;
        this._isDirty = true;
      }
    }

    public int DutyLevel { get; set; }

    public string DutyName { get; set; }

    public int Escape
    {
      get => this._escape;
      set
      {
        this._escape = value;
        this._isDirty = true;
      }
    }

    public DateTime? ExpendDate
    {
      get => this._expendDate;
      set
      {
        this._expendDate = value;
        this._isDirty = true;
      }
    }

    public int FailedPasswordAttemptCount
    {
      get => this.m_FailedPasswordAttemptCount;
      set => this.m_FailedPasswordAttemptCount = value;
    }

    public string FightLabPermission
    {
      get => this.m_fightlabPermission;
      set => this.m_fightlabPermission = value;
    }

    public int FightPower
    {
      get => this._fightPower;
      set
      {
        if (this._fightPower == value)
          return;
        this._fightPower = value;
        this._isDirty = true;
      }
    }

    public int GameActiveHide
    {
      get => this.m_gameActiveHide;
      set => this.m_gameActiveHide = value;
    }

    public string GameActiveStyle
    {
      get => this.m_gameActiveStyle;
      set => this.m_gameActiveStyle = value;
    }

    public int GetBoxLevel
    {
      get => this.m_getBoxLevel;
      set => this.m_getBoxLevel = value;
    }

    public int GiftGp
    {
      get => this._giftGp;
      set
      {
        this._giftGp = value;
        this._isDirty = true;
      }
    }

    public int GiftLevel
    {
      get => this._giftLevel;
      set
      {
        this._giftLevel = value;
        this._isDirty = true;
      }
    }

    public int GiftToken
    {
      get => this._ddtMoney;
      set => this._ddtMoney = value;
    }

    public int DDTMoney
    {
      get => this._ddtMoney;
      set => this._ddtMoney = value;
    }

    public int Gold
    {
      get => this._gold;
      set
      {
        this._gold = value;
        this._isDirty = true;
      }
    }

    public int GP
    {
      get => this._gp;
      set
      {
        this._gp = value;
        this._isDirty = true;
      }
    }

    public int Grade
    {
      get => this._grade;
      set
      {
        this._grade = value;
        this._isDirty = true;
      }
    }

    public bool HasBagPassword => !string.IsNullOrEmpty(this._PasswordTwo);

    public int Hide
    {
      get => this._hide;
      set
      {
        this._hide = value;
        this._isDirty = true;
      }
    }

    public PlayerInfoHistory History
    {
      get => this._history;
      set => this._history = value;
    }

    public byte[] weaklessGuildProgress
    {
      get => this._weaklessGuildProgress;
      set
      {
        this._weaklessGuildProgress = value;
        this._isDirty = true;
      }
    }

    public int ID
    {
      get => this._id;
      set
      {
        this._id = value;
        this._isDirty = true;
      }
    }

    public int UserID
    {
      get => this._id;
      set
      {
        this._id = value;
        this._isDirty = true;
      }
    }

    public int Inviter
    {
      get => this._inviter;
      set => this._inviter = value;
    }

    public bool IsBanChat { get; set; }

    public bool IsConsortia
    {
      get => this._isConsortia;
      set => this._isConsortia = value;
    }

    public bool IsCreatedMarryRoom
    {
      get => this._isCreatedMarryRoom;
      set
      {
        if (this._isCreatedMarryRoom == value)
          return;
        this._isCreatedMarryRoom = value;
        this._isDirty = true;
      }
    }

    public int IsFirst
    {
      get => this._IsFirst;
      set => this._IsFirst = value;
    }

    public bool IsGotRing
    {
      get => this._isGotRing;
      set
      {
        if (this._isGotRing == value)
          return;
        this._isGotRing = value;
        this._isDirty = true;
      }
    }

    public bool IsInSpaPubGoldToday
    {
      get => this.m_IsInSpaPubGoldToday;
      set => this.m_IsInSpaPubGoldToday = value;
    }

    public bool IsInSpaPubMoneyToday
    {
      get => this.m_IsInSpaPubMoneyToday;
      set => this.m_IsInSpaPubMoneyToday = value;
    }

    public bool IsLocked
    {
      get => this._isLocked;
      set => this._isLocked = value;
    }

    public bool IsMarried
    {
      get => this._isMarried;
      set
      {
        this._isMarried = value;
        this._isDirty = true;
      }
    }

    public bool IsOpenGift
    {
      get => this.m_IsOpenGift;
      set => this.m_IsOpenGift = value;
    }

    public byte typeVIP
    {
      get => this._typeVIP;
      set
      {
        if ((int) this._typeVIP == (int) value)
          return;
        this._typeVIP = value;
        this._isDirty = true;
      }
    }

    public bool CanTakeVipReward
    {
      get => this._canTakeVipReward;
      set
      {
        this._canTakeVipReward = value;
        this._isDirty = true;
      }
    }

    public DateTime LastAuncherAward
    {
      get => this._LastAuncherAward;
      set => this._LastAuncherAward = value;
    }

    public DateTime LastAward
    {
      get => this._LastAward;
      set => this._LastAward = value;
    }

    public DateTime LastDate
    {
      get => this.m_lastDate;
      set => this.m_lastDate = value;
    }

    public DateTime VIPLastDate
    {
      get => this.m_VIPlastDate;
      set => this.m_VIPlastDate = value;
    }

    public DateTime LastSpaDate
    {
      get => this.m_LastSpaDate;
      set => this.m_LastSpaDate = value;
    }

    public DateTime LastVIPPackTime
    {
      get => this._LastVIPPackTime;
      set
      {
        this._LastVIPPackTime = value;
        this._isDirty = true;
      }
    }

    public bool IsLastVIPPackTime() => this._LastVIPPackTime < DateTime.Now.Date;

    public DateTime LastWeekly
    {
      get => this._LastWeekly;
      set => this._LastWeekly = value;
    }

    public int LastWeeklyVersion
    {
      get => this._LastWeeklyVersion;
      set => this._LastWeeklyVersion = value;
    }

    public int Luck
    {
      get => this._luck;
      set
      {
        this._luck = value;
        this._isDirty = true;
      }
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

    public int evolutionGrade
    {
      get => this._evolutionGrade;
      set
      {
        this._evolutionGrade = value;
        this._isDirty = true;
      }
    }

    public int evolutionExp
    {
      get => this._evolutionExp;
      set
      {
        this._evolutionExp = value;
        this._isDirty = true;
      }
    }

    public int MarryInfoID
    {
      get => this._marryInfoID;
      set
      {
        if (this._marryInfoID == value)
          return;
        this._marryInfoID = value;
        this._isDirty = true;
      }
    }

    public int Money
    {
      get => this._money;
      set
      {
        this._money = value;
        this._isDirty = true;
      }
    }

    public string NickName
    {
      get => this._nickName;
      set
      {
        this._nickName = value;
        this._isDirty = true;
      }
    }

    public int Nimbus
    {
      get => this._nimbus;
      set
      {
        if (this._nimbus == value)
          return;
        this._nimbus = value;
        this._isDirty = true;
      }
    }

    public int Offer
    {
      get => this._offer;
      set
      {
        this._offer = value;
        this._isDirty = true;
      }
    }

    public int OnlineTime
    {
      get => this.m_OnlineTime;
      set => this.m_OnlineTime = value;
    }

    public string PasswordQuest1
    {
      get => this.m_PasswordQuest1;
      set => this.m_PasswordQuest1 = value;
    }

    public string PasswordQuest2
    {
      get => this.m_PasswordQuest2;
      set => this.m_PasswordQuest2 = value;
    }

    public string PasswordTwo
    {
      get => this._PasswordTwo;
      set
      {
        this._PasswordTwo = value;
        this._isDirty = true;
      }
    }

    public string PvePermission
    {
      get => this.m_pvePermission;
      set => this.m_pvePermission = value;
    }

    public byte[] QuestSite
    {
      get => this._QuestSite;
      set => this._QuestSite = value;
    }

    public bool Rename
    {
      get => this._rename;
      set
      {
        if (this._rename == value)
          return;
        this._rename = value;
        this._isDirty = true;
      }
    }

    public int Repute
    {
      get => this._repute;
      set
      {
        this._repute = value;
        this._isDirty = true;
      }
    }

    public int ReputeOffer { get; set; }

    public int Riches => this.RichesRob + this.RichesOffer;

    public int LeagueMoney
    {
      get => this._leagueMoney;
      set
      {
        this._leagueMoney = value;
        this._isDirty = true;
      }
    }

    public int RichesOffer
    {
      get => this._richesOffer;
      set
      {
        this._richesOffer = value;
        this._isDirty = true;
      }
    }

    public int RichesRob
    {
      get => this._richesRob;
      set
      {
        this._richesRob = value;
        this._isDirty = true;
      }
    }

    public int Right { get; set; }

    public int SelfMarryRoomID
    {
      get => this._selfMarryRoomID;
      set
      {
        if (this._selfMarryRoomID == value)
          return;
        this._selfMarryRoomID = value;
        this._isDirty = true;
      }
    }

    public bool isOpenKingBless
    {
      get => this._isOpenKingBless;
      set
      {
        this._isOpenKingBless = value;
        this._isDirty = true;
      }
    }

    public bool Sex
    {
      get => this._sex;
      set
      {
        this._sex = value;
        this._isDirty = true;
      }
    }

    public int ShopLevel { get; set; }

    public string Skin
    {
      get => this._skin;
      set
      {
        this._skin = value;
        this._isDirty = true;
      }
    }

    public int SmithLevel { get; set; }

    public int SpaPubGoldRoomLimit
    {
      get => this.m_SpaPubGoldRoomLimit;
      set => this.m_SpaPubGoldRoomLimit = value;
    }

    public int SpaPubMoneyRoomLimit
    {
      get => this.m_SpaPubMoneyRoomLimit;
      set => this.m_SpaPubMoneyRoomLimit = value;
    }

    public int SpouseID
    {
      get => this._spouseID;
      set
      {
        if (this._spouseID == value)
          return;
        this._spouseID = value;
        this._isDirty = true;
      }
    }

    public string SpouseName
    {
      get => this._spouseName;
      set
      {
        if (!(this._spouseName != value))
          return;
        this._spouseName = value;
        this._isDirty = true;
      }
    }

    public int State
    {
      get => this._state;
      set
      {
        this._state = value;
        this._isDirty = true;
      }
    }

    public int StoreLevel { get; set; }

    public int SkillLevel { get; set; }

    public string Style
    {
      get => this._style;
      set
      {
        this._style = value;
        this._isDirty = true;
      }
    }

    public Dictionary<string, object> TempInfo => this._tempInfo;

    public int Total
    {
      get => this._total;
      set
      {
        this._total = value;
        this._isDirty = true;
      }
    }

    public string UserName
    {
      get => this._userName;
      set
      {
        this._userName = value;
        this._isDirty = true;
      }
    }

    public int VIPExp
    {
      get => this._VIPExp;
      set
      {
        if (this._VIPExp == value)
          return;
        this._VIPExp = value;
        this._isDirty = true;
      }
    }

    public DateTime VIPExpireDay
    {
      get => this._VIPExpireDay;
      set
      {
        this._VIPExpireDay = value;
        this._isDirty = true;
      }
    }

    public bool IsVIPExpire() => this._VIPExpireDay.Date < DateTime.Now.Date;

    public int VIPLevel
    {
      get => this._VIPLevel;
      set
      {
        if (this._VIPLevel == value)
          return;
        this._VIPLevel = value;
        this._isDirty = true;
      }
    }

    public int VIPNextLevelDaysNeeded
    {
      get => this._VIPNextLevelDaysNeeded;
      set
      {
        this._VIPNextLevelDaysNeeded = value;
        this._isDirty = true;
      }
    }

    public int VIPOfflineDays
    {
      get => this._VIPOfflineDays;
      set => this._VIPOfflineDays = value;
    }

    public int VIPOnlineDays
    {
      get => this._VIPOnlineDays;
      set => this._VIPOnlineDays = value;
    }

    public int CardSoul
    {
      get => this._cardSoul;
      set => this._cardSoul = value;
    }

    public int Score
    {
      get => this._score;
      set => this._score = value;
    }

    public int OptionOnOff
    {
      get => this._optionOnOff;
      set => this._optionOnOff = value;
    }

    public bool isOldPlayerHasValidEquitAtLogin
    {
      get => this._isOldPlayerHasValidEquitAtLogin;
      set => this._isOldPlayerHasValidEquitAtLogin = value;
    }

    public int badLuckNumber
    {
      get => this._badLuckNumber;
      set => this._badLuckNumber = value;
    }

    public int lastLuckNum
    {
      get => this._lastLuckNum;
      set => this._lastLuckNum = value;
    }

    public int luckyNum
    {
      get => this._luckyNum;
      set => this._luckyNum = value;
    }

    public DateTime lastLuckyNumDate
    {
      get => this._lastLuckyNumDate;
      set => this._lastLuckyNumDate = value;
    }

    public int uesedFinishTime
    {
      get => this._uesedFinishTime;
      set => this._uesedFinishTime = value;
    }

    public int totemId
    {
      get => this._totemId;
      set => this._totemId = value;
    }

    public int damageScores
    {
      get => this._damageScores;
      set => this._damageScores = value;
    }

    public int petScore
    {
      get => this._petScore;
      set => this._petScore = value;
    }

    public int myHonor
    {
      get => this._myHonor;
      set => this._myHonor = value;
    }

    public string Honor
    {
      get => this._honor;
      set => this._honor = value;
    }

    public int hardCurrency
    {
      get => this._hardCurrency;
      set => this._hardCurrency = value;
    }

    public bool IsShowConsortia
    {
      get => this._isShowConsortia;
      set => this._isShowConsortia = value;
    }

    public DateTime TimeBox
    {
      get => this._timeBox;
      set => this._timeBox = value;
    }

    public bool IsValidadteTimeBox() => this._timeBox.Date < DateTime.Now.Date;

    public bool IsFistGetPet
    {
      get => this._isFistGetPet;
      set => this._isFistGetPet = value;
    }

    public int Win
    {
      get => this._win;
      set
      {
        this._win = value;
        this._isDirty = true;
      }
    }

    public int myScore
    {
      get => this.m_myScore;
      set
      {
        this.m_myScore = value;
        this._isDirty = true;
      }
    }

    public DateTime LastRefreshPet
    {
      get => this.m_LastRefreshPet;
      set
      {
        this.m_LastRefreshPet = value;
        this._isDirty = true;
      }
    }

    public int receiebox
    {
      get => this.m_receiebox;
      set
      {
        this.m_receiebox = value;
        this._isDirty = true;
      }
    }

    public int receieGrade
    {
      get => this.m_receieGrade;
      set
      {
        this.m_receieGrade = value;
        this._isDirty = true;
      }
    }

    public int needGetBoxTime
    {
      get => this.m_needGetBoxTime;
      set
      {
        this.m_needGetBoxTime = value;
        this._isDirty = true;
      }
    }

    public DateTime LastGetEgg
    {
      get => this.m_LastGetEgg;
      set
      {
        this.m_LastGetEgg = value;
        this._isDirty = true;
      }
    }

    public int necklaceExp
    {
      get => this._necklaceExp;
      set
      {
        this._necklaceExp = value;
        this._isDirty = true;
      }
    }

    public int necklaceExpAdd
    {
      get => this._necklaceExpAdd;
      set
      {
        this._necklaceExpAdd = value;
        this._isDirty = true;
      }
    }

    public int GetSoulCount
    {
      get => this._GetSoulCount;
      set
      {
        this._GetSoulCount = value;
        this._isDirty = true;
      }
    }

    public int isFirstDivorce
    {
      get => this._isFirstDivorce;
      set
      {
        this._isFirstDivorce = value;
        this._isDirty = true;
      }
    }

    public int accumulativeLoginDays
    {
      get => this._accumulativeLoginDays;
      set
      {
        this._accumulativeLoginDays = value;
        this._isDirty = true;
      }
    }

    public int accumulativeAwardDays
    {
      get => this._accumulativeAwardDays;
      set
      {
        this._accumulativeAwardDays = value;
        this._isDirty = true;
      }
    }

    public int MountsType
    {
      get => this._mountsType;
      set
      {
        this._mountsType = value;
        this._isDirty = true;
      }
    }

    public int PetsID
    {
      get => this._petsID;
      set
      {
        this._petsID = value;
        this._isDirty = true;
      }
    }

    public int horseRaceCanRaceTime
    {
      get => this._horseRaceCanRaceTime;
      set
      {
        this._horseRaceCanRaceTime = value;
        this._isDirty = true;
      }
    }

    public string PveEpicPermission
    {
      get => this._PveEpicPermission;
      set
      {
        this._PveEpicPermission = value;
        this._isDirty = true;
      }
    }

    public int ZoneID
    {
      get => this._zoneID;
      set => this._zoneID = value;
    }

    public string ZoneName
    {
      get => this._zoneName;
      set => this._zoneName = value;
    }

    public int honorId
    {
      get => this._honorId;
      set
      {
        this._honorId = value;
        this._isDirty = true;
      }
    }

    public int eggNum
    {
      get => this._eggNum;
      set => this._eggNum = value;
    }

    public int flowerNum
    {
      get => this._flowerNum;
      set => this._flowerNum = value;
    }

    public bool isClicked
    {
      get => this._isClicked;
      set => this._isClicked = value;
    }

    public bool isAttest
    {
      get => this._isAttest;
      set
      {
        this._isAttest = value;
        this._isDirty = true;
      }
    }

    public string ImagePath
    {
      get => this._imagePath;
      set
      {
        this._imagePath = value;
        this._isDirty = true;
      }
    }

    public int SubID
    {
      get => this._subID;
      set
      {
        this._subID = value;
        this._isDirty = true;
      }
    }

    public string SubName
    {
      get => this._subName;
      set
      {
        this._subName = value;
        this._isDirty = true;
      }
    }

    public bool IsShow
    {
      get => this._isShow;
      set
      {
        this._isShow = value;
        this._isDirty = true;
      }
    }

    public int fineSuitExp
    {
      get => this.m_fineSuitExp;
      set => this.m_fineSuitExp = value;
    }
  }
}
