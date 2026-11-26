// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Sys_Users_Detail_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Sys_Users_Detail_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iUserID;
    private string m_strUserName;
    private string m_strPassword;
    private string m_strNickName;
    private DateTime m_dteDate;
    private bool m_bIsConsortia;
    private int m_iConsortiaID;
    private bool m_bSex;
    private int m_iWin;
    private int m_iTotal;
    private int m_iEscape;
    private int m_iGP;
    private string m_strHonor;
    private int m_iGold;
    private int m_iMoney;
    private string m_strStyle;
    private string m_strColors;
    private int m_iHide;
    private int m_iGrade;
    private int m_iState;
    private int m_iIsFirst;
    private int m_iRepute;
    private DateTime m_dteLastDate;
    private DateTime m_dteChargeDate;
    private DateTime m_dteExpendDate;
    private string m_strActiveIP;
    private DateTime m_dteForbidDate;
    private string m_strSkin;
    private int m_iOffer;
    private bool m_bIsExist;
    private int m_iReputeOffer;
    private DateTime m_dteLastDateSecond;
    private DateTime m_dteLastDateThird;
    private int m_iLoginCount;
    private int m_iOnlineTime;
    private int m_iAntiAddiction;
    private DateTime m_dteAntiDate;
    private int m_iRichesOffer;
    private int m_iRichesRob;
    private int m_iLastDayGP;
    private int m_iAddDayGP;
    private int m_iLastWeekGP;
    private int m_iAddWeekGP;
    private int m_iLastDayOffer;
    private int m_iAddDayOffer;
    private int m_iLastWeekOffer;
    private int m_iAddWeekOffer;
    private int m_iCheckCount;
    private string m_strSite;
    private bool m_bIsMarried;
    private int m_iSpouseID;
    private string m_strSpouseName;
    private int m_iMarryInfoID;
    private int m_iDayLoginCount;
    private string m_strForbidReason;
    private bool m_bIsCreatedMarryRoom;
    private string m_strPasswordTwo;
    private int m_iSelfMarryRoomID;
    private bool m_bIsGotRing;
    private string m_strServerName;
    private bool m_bRename;
    private int m_iNimbus;
    private DateTime m_dteLastAward;
    private int m_iGiftToken;
    private string m_strPvePermission;
    private int m_iOldUserID;
    private string m_email;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int UserID
    {
      get => this.m_iUserID;
      set => this.m_iUserID = value;
    }

    public string UserName
    {
      get => this.m_strUserName;
      set => this.m_strUserName = value;
    }

    public string Email
    {
      get => this.m_email;
      set => this.m_email = value;
    }

    public string Password
    {
      get => this.m_strPassword;
      set => this.m_strPassword = value;
    }

    public string NickName
    {
      get => this.m_strNickName;
      set => this.m_strNickName = value;
    }

    public DateTime Date
    {
      get => this.m_dteDate;
      set => this.m_dteDate = value;
    }

    public bool IsConsortia
    {
      get => this.m_bIsConsortia;
      set => this.m_bIsConsortia = value;
    }

    public int ConsortiaID
    {
      get => this.m_iConsortiaID;
      set => this.m_iConsortiaID = value;
    }

    public bool Sex
    {
      get => this.m_bSex;
      set => this.m_bSex = value;
    }

    public int Win
    {
      get => this.m_iWin;
      set => this.m_iWin = value;
    }

    public int Total
    {
      get => this.m_iTotal;
      set => this.m_iTotal = value;
    }

    public int Escape
    {
      get => this.m_iEscape;
      set => this.m_iEscape = value;
    }

    public int GP
    {
      get => this.m_iGP;
      set => this.m_iGP = value;
    }

    public string Honor
    {
      get => this.m_strHonor;
      set => this.m_strHonor = value;
    }

    public int Gold
    {
      get => this.m_iGold;
      set => this.m_iGold = value;
    }

    public int Money
    {
      get => this.m_iMoney;
      set => this.m_iMoney = value;
    }

    public string Style
    {
      get => this.m_strStyle;
      set => this.m_strStyle = value;
    }

    public string Colors
    {
      get => this.m_strColors;
      set => this.m_strColors = value;
    }

    public int Hide
    {
      get => this.m_iHide;
      set => this.m_iHide = value;
    }

    public int Grade
    {
      get => this.m_iGrade;
      set => this.m_iGrade = value;
    }

    public int State
    {
      get => this.m_iState;
      set => this.m_iState = value;
    }

    public int IsFirst
    {
      get => this.m_iIsFirst;
      set => this.m_iIsFirst = value;
    }

    public int Repute
    {
      get => this.m_iRepute;
      set => this.m_iRepute = value;
    }

    public DateTime LastDate
    {
      get => this.m_dteLastDate;
      set => this.m_dteLastDate = value;
    }

    public DateTime ChargeDate
    {
      get => this.m_dteChargeDate;
      set => this.m_dteChargeDate = value;
    }

    public DateTime ExpendDate
    {
      get => this.m_dteExpendDate;
      set => this.m_dteExpendDate = value;
    }

    public string ActiveIP
    {
      get => this.m_strActiveIP;
      set => this.m_strActiveIP = value;
    }

    public DateTime ForbidDate
    {
      get => this.m_dteForbidDate;
      set => this.m_dteForbidDate = value;
    }

    public string Skin
    {
      get => this.m_strSkin;
      set => this.m_strSkin = value;
    }

    public int Offer
    {
      get => this.m_iOffer;
      set => this.m_iOffer = value;
    }

    public bool IsExist
    {
      get => this.m_bIsExist;
      set => this.m_bIsExist = value;
    }

    public int ReputeOffer
    {
      get => this.m_iReputeOffer;
      set => this.m_iReputeOffer = value;
    }

    public DateTime LastDateSecond
    {
      get => this.m_dteLastDateSecond;
      set => this.m_dteLastDateSecond = value;
    }

    public DateTime LastDateThird
    {
      get => this.m_dteLastDateThird;
      set => this.m_dteLastDateThird = value;
    }

    public int LoginCount
    {
      get => this.m_iLoginCount;
      set => this.m_iLoginCount = value;
    }

    public int OnlineTime
    {
      get => this.m_iOnlineTime;
      set => this.m_iOnlineTime = value;
    }

    public int AntiAddiction
    {
      get => this.m_iAntiAddiction;
      set => this.m_iAntiAddiction = value;
    }

    public DateTime AntiDate
    {
      get => this.m_dteAntiDate;
      set => this.m_dteAntiDate = value;
    }

    public int RichesOffer
    {
      get => this.m_iRichesOffer;
      set => this.m_iRichesOffer = value;
    }

    public int RichesRob
    {
      get => this.m_iRichesRob;
      set => this.m_iRichesRob = value;
    }

    public int LastDayGP
    {
      get => this.m_iLastDayGP;
      set => this.m_iLastDayGP = value;
    }

    public int AddDayGP
    {
      get => this.m_iAddDayGP;
      set => this.m_iAddDayGP = value;
    }

    public int LastWeekGP
    {
      get => this.m_iLastWeekGP;
      set => this.m_iLastWeekGP = value;
    }

    public int AddWeekGP
    {
      get => this.m_iAddWeekGP;
      set => this.m_iAddWeekGP = value;
    }

    public int LastDayOffer
    {
      get => this.m_iLastDayOffer;
      set => this.m_iLastDayOffer = value;
    }

    public int AddDayOffer
    {
      get => this.m_iAddDayOffer;
      set => this.m_iAddDayOffer = value;
    }

    public int LastWeekOffer
    {
      get => this.m_iLastWeekOffer;
      set => this.m_iLastWeekOffer = value;
    }

    public int AddWeekOffer
    {
      get => this.m_iAddWeekOffer;
      set => this.m_iAddWeekOffer = value;
    }

    public int CheckCount
    {
      get => this.m_iCheckCount;
      set => this.m_iCheckCount = value;
    }

    public string Site
    {
      get => this.m_strSite;
      set => this.m_strSite = value;
    }

    public bool IsMarried
    {
      get => this.m_bIsMarried;
      set => this.m_bIsMarried = value;
    }

    public int SpouseID
    {
      get => this.m_iSpouseID;
      set => this.m_iSpouseID = value;
    }

    public string SpouseName
    {
      get => this.m_strSpouseName;
      set => this.m_strSpouseName = value;
    }

    public int MarryInfoID
    {
      get => this.m_iMarryInfoID;
      set => this.m_iMarryInfoID = value;
    }

    public int DayLoginCount
    {
      get => this.m_iDayLoginCount;
      set => this.m_iDayLoginCount = value;
    }

    public string ForbidReason
    {
      get => this.m_strForbidReason;
      set => this.m_strForbidReason = value;
    }

    public bool IsCreatedMarryRoom
    {
      get => this.m_bIsCreatedMarryRoom;
      set => this.m_bIsCreatedMarryRoom = value;
    }

    public string PasswordTwo
    {
      get => this.m_strPasswordTwo;
      set => this.m_strPasswordTwo = value;
    }

    public int SelfMarryRoomID
    {
      get => this.m_iSelfMarryRoomID;
      set => this.m_iSelfMarryRoomID = value;
    }

    public bool IsGotRing
    {
      get => this.m_bIsGotRing;
      set => this.m_bIsGotRing = value;
    }

    public string ServerName
    {
      get => this.m_strServerName;
      set => this.m_strServerName = value;
    }

    public bool Rename
    {
      get => this.m_bRename;
      set => this.m_bRename = value;
    }

    public int Nimbus
    {
      get => this.m_iNimbus;
      set => this.m_iNimbus = value;
    }

    public DateTime LastAward
    {
      get => this.m_dteLastAward;
      set => this.m_dteLastAward = value;
    }

    public int GiftToken
    {
      get => this.m_iGiftToken;
      set => this.m_iGiftToken = value;
    }

    public string PvePermission
    {
      get => this.m_strPvePermission;
      set => this.m_strPvePermission = value;
    }

    public Sys_Users_Detail_Info()
    {
    }

    public Sys_Users_Detail_Info(int _UserID, string Email)
    {
      string cmdText = "SELECT * FROM [Sys_Users_Detail] WHERE 1=1 AND UserID=@UserID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) _UserID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (UserID)].GetType().Name != "DBNull")
            this.m_iUserID = Convert.ToInt32(sqlDataReader[nameof (UserID)].ToString());
          if (sqlDataReader[nameof (UserName)].GetType().Name != "DBNull")
            this.m_strUserName = sqlDataReader[nameof (UserName)].ToString();
          if (sqlDataReader[nameof (Password)].GetType().Name != "DBNull")
            this.m_strPassword = sqlDataReader[nameof (Password)].ToString();
          if (sqlDataReader[nameof (NickName)].GetType().Name != "DBNull")
            this.m_strNickName = sqlDataReader[nameof (NickName)].ToString();
          if (sqlDataReader[nameof (Date)].GetType().Name != "DBNull")
            this.m_dteDate = (DateTime) sqlDataReader[nameof (Date)];
          if (sqlDataReader[nameof (IsConsortia)].GetType().Name != "DBNull")
            this.m_bIsConsortia = (bool) sqlDataReader[nameof (IsConsortia)];
          if (sqlDataReader[nameof (ConsortiaID)].GetType().Name != "DBNull")
            this.m_iConsortiaID = Convert.ToInt32(sqlDataReader[nameof (ConsortiaID)].ToString());
          if (sqlDataReader[nameof (Sex)].GetType().Name != "DBNull")
            this.m_bSex = (bool) sqlDataReader[nameof (Sex)];
          if (sqlDataReader[nameof (Win)].GetType().Name != "DBNull")
            this.m_iWin = Convert.ToInt32(sqlDataReader[nameof (Win)].ToString());
          if (sqlDataReader[nameof (Total)].GetType().Name != "DBNull")
            this.m_iTotal = Convert.ToInt32(sqlDataReader[nameof (Total)].ToString());
          if (sqlDataReader[nameof (Escape)].GetType().Name != "DBNull")
            this.m_iEscape = Convert.ToInt32(sqlDataReader[nameof (Escape)].ToString());
          if (sqlDataReader[nameof (GP)].GetType().Name != "DBNull")
            this.m_iGP = Convert.ToInt32(sqlDataReader[nameof (GP)].ToString());
          if (sqlDataReader[nameof (Honor)].GetType().Name != "DBNull")
            this.m_strHonor = sqlDataReader[nameof (Honor)].ToString();
          if (sqlDataReader[nameof (Gold)].GetType().Name != "DBNull")
            this.m_iGold = Convert.ToInt32(sqlDataReader[nameof (Gold)].ToString());
          if (sqlDataReader[nameof (Money)].GetType().Name != "DBNull")
            this.m_iMoney = Convert.ToInt32(sqlDataReader[nameof (Money)].ToString());
          if (sqlDataReader[nameof (Style)].GetType().Name != "DBNull")
            this.m_strStyle = sqlDataReader[nameof (Style)].ToString();
          if (sqlDataReader[nameof (Colors)].GetType().Name != "DBNull")
            this.m_strColors = sqlDataReader[nameof (Colors)].ToString();
          if (sqlDataReader[nameof (Hide)].GetType().Name != "DBNull")
            this.m_iHide = Convert.ToInt32(sqlDataReader[nameof (Hide)].ToString());
          if (sqlDataReader[nameof (Grade)].GetType().Name != "DBNull")
            this.m_iGrade = Convert.ToInt32(sqlDataReader[nameof (Grade)].ToString());
          if (sqlDataReader[nameof (State)].GetType().Name != "DBNull")
            this.m_iState = Convert.ToInt32(sqlDataReader[nameof (State)].ToString());
          if (sqlDataReader[nameof (IsFirst)].GetType().Name != "DBNull")
            this.m_iIsFirst = Convert.ToInt32(sqlDataReader[nameof (IsFirst)].ToString());
          if (sqlDataReader[nameof (Repute)].GetType().Name != "DBNull")
            this.m_iRepute = Convert.ToInt32(sqlDataReader[nameof (Repute)].ToString());
          if (sqlDataReader[nameof (LastDate)].GetType().Name != "DBNull")
            this.m_dteLastDate = (DateTime) sqlDataReader[nameof (LastDate)];
          if (sqlDataReader[nameof (ChargeDate)].GetType().Name != "DBNull")
            this.m_dteChargeDate = (DateTime) sqlDataReader[nameof (ChargeDate)];
          if (sqlDataReader[nameof (ExpendDate)].GetType().Name != "DBNull")
            this.m_dteExpendDate = (DateTime) sqlDataReader[nameof (ExpendDate)];
          if (sqlDataReader[nameof (ActiveIP)].GetType().Name != "DBNull")
            this.m_strActiveIP = sqlDataReader[nameof (ActiveIP)].ToString();
          if (sqlDataReader[nameof (ForbidDate)].GetType().Name != "DBNull")
            this.m_dteForbidDate = (DateTime) sqlDataReader[nameof (ForbidDate)];
          if (sqlDataReader[nameof (Skin)].GetType().Name != "DBNull")
            this.m_strSkin = sqlDataReader[nameof (Skin)].ToString();
          if (sqlDataReader[nameof (Offer)].GetType().Name != "DBNull")
            this.m_iOffer = Convert.ToInt32(sqlDataReader[nameof (Offer)].ToString());
          if (sqlDataReader[nameof (IsExist)].GetType().Name != "DBNull")
            this.m_bIsExist = (bool) sqlDataReader[nameof (IsExist)];
          if (sqlDataReader[nameof (ReputeOffer)].GetType().Name != "DBNull")
            this.m_iReputeOffer = Convert.ToInt32(sqlDataReader[nameof (ReputeOffer)].ToString());
          if (sqlDataReader[nameof (LastDateSecond)].GetType().Name != "DBNull")
            this.m_dteLastDateSecond = (DateTime) sqlDataReader[nameof (LastDateSecond)];
          if (sqlDataReader[nameof (LastDateThird)].GetType().Name != "DBNull")
            this.m_dteLastDateThird = (DateTime) sqlDataReader[nameof (LastDateThird)];
          if (sqlDataReader[nameof (LoginCount)].GetType().Name != "DBNull")
            this.m_iLoginCount = Convert.ToInt32(sqlDataReader[nameof (LoginCount)].ToString());
          if (sqlDataReader[nameof (OnlineTime)].GetType().Name != "DBNull")
            this.m_iOnlineTime = Convert.ToInt32(sqlDataReader[nameof (OnlineTime)].ToString());
          if (sqlDataReader[nameof (AntiAddiction)].GetType().Name != "DBNull")
            this.m_iAntiAddiction = Convert.ToInt32(sqlDataReader[nameof (AntiAddiction)].ToString());
          if (sqlDataReader[nameof (AntiDate)].GetType().Name != "DBNull")
            this.m_dteAntiDate = (DateTime) sqlDataReader[nameof (AntiDate)];
          if (sqlDataReader[nameof (RichesOffer)].GetType().Name != "DBNull")
            this.m_iRichesOffer = Convert.ToInt32(sqlDataReader[nameof (RichesOffer)].ToString());
          if (sqlDataReader[nameof (RichesRob)].GetType().Name != "DBNull")
            this.m_iRichesRob = Convert.ToInt32(sqlDataReader[nameof (RichesRob)].ToString());
          if (sqlDataReader[nameof (LastDayGP)].GetType().Name != "DBNull")
            this.m_iLastDayGP = Convert.ToInt32(sqlDataReader[nameof (LastDayGP)].ToString());
          if (sqlDataReader[nameof (AddDayGP)].GetType().Name != "DBNull")
            this.m_iAddDayGP = Convert.ToInt32(sqlDataReader[nameof (AddDayGP)].ToString());
          if (sqlDataReader[nameof (LastWeekGP)].GetType().Name != "DBNull")
            this.m_iLastWeekGP = Convert.ToInt32(sqlDataReader[nameof (LastWeekGP)].ToString());
          if (sqlDataReader[nameof (AddWeekGP)].GetType().Name != "DBNull")
            this.m_iAddWeekGP = Convert.ToInt32(sqlDataReader[nameof (AddWeekGP)].ToString());
          if (sqlDataReader[nameof (LastDayOffer)].GetType().Name != "DBNull")
            this.m_iLastDayOffer = Convert.ToInt32(sqlDataReader[nameof (LastDayOffer)].ToString());
          if (sqlDataReader[nameof (AddDayOffer)].GetType().Name != "DBNull")
            this.m_iAddDayOffer = Convert.ToInt32(sqlDataReader[nameof (AddDayOffer)].ToString());
          if (sqlDataReader[nameof (LastWeekOffer)].GetType().Name != "DBNull")
            this.m_iLastWeekOffer = Convert.ToInt32(sqlDataReader[nameof (LastWeekOffer)].ToString());
          if (sqlDataReader[nameof (AddWeekOffer)].GetType().Name != "DBNull")
            this.m_iAddWeekOffer = Convert.ToInt32(sqlDataReader[nameof (AddWeekOffer)].ToString());
          if (sqlDataReader[nameof (CheckCount)].GetType().Name != "DBNull")
            this.m_iCheckCount = Convert.ToInt32(sqlDataReader[nameof (CheckCount)].ToString());
          if (sqlDataReader[nameof (Site)].GetType().Name != "DBNull")
            this.m_strSite = sqlDataReader[nameof (Site)].ToString();
          if (sqlDataReader[nameof (IsMarried)].GetType().Name != "DBNull")
            this.m_bIsMarried = (bool) sqlDataReader[nameof (IsMarried)];
          if (sqlDataReader[nameof (SpouseID)].GetType().Name != "DBNull")
            this.m_iSpouseID = Convert.ToInt32(sqlDataReader[nameof (SpouseID)].ToString());
          if (sqlDataReader[nameof (SpouseName)].GetType().Name != "DBNull")
            this.m_strSpouseName = sqlDataReader[nameof (SpouseName)].ToString();
          if (sqlDataReader[nameof (MarryInfoID)].GetType().Name != "DBNull")
            this.m_iMarryInfoID = Convert.ToInt32(sqlDataReader[nameof (MarryInfoID)].ToString());
          if (sqlDataReader[nameof (DayLoginCount)].GetType().Name != "DBNull")
            this.m_iDayLoginCount = Convert.ToInt32(sqlDataReader[nameof (DayLoginCount)].ToString());
          if (sqlDataReader[nameof (ForbidReason)].GetType().Name != "DBNull")
            this.m_strForbidReason = sqlDataReader[nameof (ForbidReason)].ToString();
          if (sqlDataReader[nameof (IsCreatedMarryRoom)].GetType().Name != "DBNull")
            this.m_bIsCreatedMarryRoom = (bool) sqlDataReader[nameof (IsCreatedMarryRoom)];
          if (sqlDataReader[nameof (PasswordTwo)].GetType().Name != "DBNull")
            this.m_strPasswordTwo = sqlDataReader[nameof (PasswordTwo)].ToString();
          if (sqlDataReader[nameof (SelfMarryRoomID)].GetType().Name != "DBNull")
            this.m_iSelfMarryRoomID = Convert.ToInt32(sqlDataReader[nameof (SelfMarryRoomID)].ToString());
          if (sqlDataReader[nameof (IsGotRing)].GetType().Name != "DBNull")
            this.m_bIsGotRing = (bool) sqlDataReader[nameof (IsGotRing)];
          if (sqlDataReader[nameof (ServerName)].GetType().Name != "DBNull")
            this.m_strServerName = sqlDataReader[nameof (ServerName)].ToString();
          if (sqlDataReader[nameof (Rename)].GetType().Name != "DBNull")
            this.m_bRename = (bool) sqlDataReader[nameof (Rename)];
          if (sqlDataReader[nameof (Nimbus)].GetType().Name != "DBNull")
            this.m_iNimbus = Convert.ToInt32(sqlDataReader[nameof (Nimbus)].ToString());
          if (sqlDataReader[nameof (LastAward)].GetType().Name != "DBNull")
            this.m_dteLastAward = (DateTime) sqlDataReader[nameof (LastAward)];
          if (sqlDataReader[nameof (GiftToken)].GetType().Name != "DBNull")
            this.m_iGiftToken = Convert.ToInt32(sqlDataReader[nameof (GiftToken)].ToString());
          if (sqlDataReader[nameof (PvePermission)].GetType().Name != "DBNull")
            this.m_strPvePermission = sqlDataReader[nameof (PvePermission)].ToString();
          this.m_iOldUserID = this.m_iUserID;
          sqlDataReader.Close();
          sqlCommand.Dispose();
        }
        else
          this.m_bExistInDataBase = false;
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
      }
      finally
      {
        connection.Close();
      }
    }

    public Sys_Users_Detail_Info(int _UserID, string password, string email)
    {
      string cmdText = "SELECT * FROM [Sys_Users_Detail] WHERE 1=1 AND UserID=@UserID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) _UserID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (UserID)].GetType().Name != "DBNull")
            this.m_iUserID = Convert.ToInt32(sqlDataReader[nameof (UserID)].ToString());
          if (sqlDataReader[nameof (UserName)].GetType().Name != "DBNull")
            this.m_strUserName = sqlDataReader[nameof (UserName)].ToString();
          this.m_strPassword = password;
          if (sqlDataReader[nameof (NickName)].GetType().Name != "DBNull")
            this.m_strNickName = sqlDataReader[nameof (NickName)].ToString();
          if (sqlDataReader[nameof (Date)].GetType().Name != "DBNull")
            this.m_dteDate = (DateTime) sqlDataReader[nameof (Date)];
          if (sqlDataReader[nameof (IsConsortia)].GetType().Name != "DBNull")
            this.m_bIsConsortia = (bool) sqlDataReader[nameof (IsConsortia)];
          if (sqlDataReader[nameof (ConsortiaID)].GetType().Name != "DBNull")
            this.m_iConsortiaID = Convert.ToInt32(sqlDataReader[nameof (ConsortiaID)].ToString());
          if (sqlDataReader[nameof (Sex)].GetType().Name != "DBNull")
            this.m_bSex = (bool) sqlDataReader[nameof (Sex)];
          if (sqlDataReader[nameof (Win)].GetType().Name != "DBNull")
            this.m_iWin = Convert.ToInt32(sqlDataReader[nameof (Win)].ToString());
          if (sqlDataReader[nameof (Total)].GetType().Name != "DBNull")
            this.m_iTotal = Convert.ToInt32(sqlDataReader[nameof (Total)].ToString());
          if (sqlDataReader[nameof (Escape)].GetType().Name != "DBNull")
            this.m_iEscape = Convert.ToInt32(sqlDataReader[nameof (Escape)].ToString());
          if (sqlDataReader[nameof (GP)].GetType().Name != "DBNull")
            this.m_iGP = Convert.ToInt32(sqlDataReader[nameof (GP)].ToString());
          if (sqlDataReader[nameof (Honor)].GetType().Name != "DBNull")
            this.m_strHonor = sqlDataReader[nameof (Honor)].ToString();
          if (sqlDataReader[nameof (Gold)].GetType().Name != "DBNull")
            this.m_iGold = Convert.ToInt32(sqlDataReader[nameof (Gold)].ToString());
          if (sqlDataReader[nameof (Money)].GetType().Name != "DBNull")
            this.m_iMoney = Convert.ToInt32(sqlDataReader[nameof (Money)].ToString());
          if (sqlDataReader[nameof (Style)].GetType().Name != "DBNull")
            this.m_strStyle = sqlDataReader[nameof (Style)].ToString();
          if (sqlDataReader[nameof (Colors)].GetType().Name != "DBNull")
            this.m_strColors = sqlDataReader[nameof (Colors)].ToString();
          if (sqlDataReader[nameof (Hide)].GetType().Name != "DBNull")
            this.m_iHide = Convert.ToInt32(sqlDataReader[nameof (Hide)].ToString());
          if (sqlDataReader[nameof (Grade)].GetType().Name != "DBNull")
            this.m_iGrade = Convert.ToInt32(sqlDataReader[nameof (Grade)].ToString());
          if (sqlDataReader[nameof (State)].GetType().Name != "DBNull")
            this.m_iState = Convert.ToInt32(sqlDataReader[nameof (State)].ToString());
          if (sqlDataReader[nameof (IsFirst)].GetType().Name != "DBNull")
            this.m_iIsFirst = Convert.ToInt32(sqlDataReader[nameof (IsFirst)].ToString());
          if (sqlDataReader[nameof (Repute)].GetType().Name != "DBNull")
            this.m_iRepute = Convert.ToInt32(sqlDataReader[nameof (Repute)].ToString());
          if (sqlDataReader[nameof (LastDate)].GetType().Name != "DBNull")
            this.m_dteLastDate = (DateTime) sqlDataReader[nameof (LastDate)];
          if (sqlDataReader[nameof (ChargeDate)].GetType().Name != "DBNull")
            this.m_dteChargeDate = (DateTime) sqlDataReader[nameof (ChargeDate)];
          if (sqlDataReader[nameof (ExpendDate)].GetType().Name != "DBNull")
            this.m_dteExpendDate = (DateTime) sqlDataReader[nameof (ExpendDate)];
          if (sqlDataReader[nameof (ActiveIP)].GetType().Name != "DBNull")
            this.m_strActiveIP = sqlDataReader[nameof (ActiveIP)].ToString();
          if (sqlDataReader[nameof (ForbidDate)].GetType().Name != "DBNull")
            this.m_dteForbidDate = (DateTime) sqlDataReader[nameof (ForbidDate)];
          if (sqlDataReader[nameof (Skin)].GetType().Name != "DBNull")
            this.m_strSkin = sqlDataReader[nameof (Skin)].ToString();
          if (sqlDataReader[nameof (Offer)].GetType().Name != "DBNull")
            this.m_iOffer = Convert.ToInt32(sqlDataReader[nameof (Offer)].ToString());
          if (sqlDataReader[nameof (IsExist)].GetType().Name != "DBNull")
            this.m_bIsExist = (bool) sqlDataReader[nameof (IsExist)];
          if (sqlDataReader[nameof (ReputeOffer)].GetType().Name != "DBNull")
            this.m_iReputeOffer = Convert.ToInt32(sqlDataReader[nameof (ReputeOffer)].ToString());
          if (sqlDataReader[nameof (LastDateSecond)].GetType().Name != "DBNull")
            this.m_dteLastDateSecond = (DateTime) sqlDataReader[nameof (LastDateSecond)];
          if (sqlDataReader[nameof (LastDateThird)].GetType().Name != "DBNull")
            this.m_dteLastDateThird = (DateTime) sqlDataReader[nameof (LastDateThird)];
          if (sqlDataReader[nameof (LoginCount)].GetType().Name != "DBNull")
            this.m_iLoginCount = Convert.ToInt32(sqlDataReader[nameof (LoginCount)].ToString());
          if (sqlDataReader[nameof (OnlineTime)].GetType().Name != "DBNull")
            this.m_iOnlineTime = Convert.ToInt32(sqlDataReader[nameof (OnlineTime)].ToString());
          if (sqlDataReader[nameof (AntiAddiction)].GetType().Name != "DBNull")
            this.m_iAntiAddiction = Convert.ToInt32(sqlDataReader[nameof (AntiAddiction)].ToString());
          if (sqlDataReader[nameof (AntiDate)].GetType().Name != "DBNull")
            this.m_dteAntiDate = (DateTime) sqlDataReader[nameof (AntiDate)];
          if (sqlDataReader[nameof (RichesOffer)].GetType().Name != "DBNull")
            this.m_iRichesOffer = Convert.ToInt32(sqlDataReader[nameof (RichesOffer)].ToString());
          if (sqlDataReader[nameof (RichesRob)].GetType().Name != "DBNull")
            this.m_iRichesRob = Convert.ToInt32(sqlDataReader[nameof (RichesRob)].ToString());
          if (sqlDataReader[nameof (LastDayGP)].GetType().Name != "DBNull")
            this.m_iLastDayGP = Convert.ToInt32(sqlDataReader[nameof (LastDayGP)].ToString());
          if (sqlDataReader[nameof (AddDayGP)].GetType().Name != "DBNull")
            this.m_iAddDayGP = Convert.ToInt32(sqlDataReader[nameof (AddDayGP)].ToString());
          if (sqlDataReader[nameof (LastWeekGP)].GetType().Name != "DBNull")
            this.m_iLastWeekGP = Convert.ToInt32(sqlDataReader[nameof (LastWeekGP)].ToString());
          if (sqlDataReader[nameof (AddWeekGP)].GetType().Name != "DBNull")
            this.m_iAddWeekGP = Convert.ToInt32(sqlDataReader[nameof (AddWeekGP)].ToString());
          if (sqlDataReader[nameof (LastDayOffer)].GetType().Name != "DBNull")
            this.m_iLastDayOffer = Convert.ToInt32(sqlDataReader[nameof (LastDayOffer)].ToString());
          if (sqlDataReader[nameof (AddDayOffer)].GetType().Name != "DBNull")
            this.m_iAddDayOffer = Convert.ToInt32(sqlDataReader[nameof (AddDayOffer)].ToString());
          if (sqlDataReader[nameof (LastWeekOffer)].GetType().Name != "DBNull")
            this.m_iLastWeekOffer = Convert.ToInt32(sqlDataReader[nameof (LastWeekOffer)].ToString());
          if (sqlDataReader[nameof (AddWeekOffer)].GetType().Name != "DBNull")
            this.m_iAddWeekOffer = Convert.ToInt32(sqlDataReader[nameof (AddWeekOffer)].ToString());
          if (sqlDataReader[nameof (CheckCount)].GetType().Name != "DBNull")
            this.m_iCheckCount = Convert.ToInt32(sqlDataReader[nameof (CheckCount)].ToString());
          if (sqlDataReader[nameof (Site)].GetType().Name != "DBNull")
            this.m_strSite = sqlDataReader[nameof (Site)].ToString();
          if (sqlDataReader[nameof (IsMarried)].GetType().Name != "DBNull")
            this.m_bIsMarried = (bool) sqlDataReader[nameof (IsMarried)];
          if (sqlDataReader[nameof (SpouseID)].GetType().Name != "DBNull")
            this.m_iSpouseID = Convert.ToInt32(sqlDataReader[nameof (SpouseID)].ToString());
          if (sqlDataReader[nameof (SpouseName)].GetType().Name != "DBNull")
            this.m_strSpouseName = sqlDataReader[nameof (SpouseName)].ToString();
          if (sqlDataReader[nameof (MarryInfoID)].GetType().Name != "DBNull")
            this.m_iMarryInfoID = Convert.ToInt32(sqlDataReader[nameof (MarryInfoID)].ToString());
          if (sqlDataReader[nameof (DayLoginCount)].GetType().Name != "DBNull")
            this.m_iDayLoginCount = Convert.ToInt32(sqlDataReader[nameof (DayLoginCount)].ToString());
          if (sqlDataReader[nameof (ForbidReason)].GetType().Name != "DBNull")
            this.m_strForbidReason = sqlDataReader[nameof (ForbidReason)].ToString();
          if (sqlDataReader[nameof (IsCreatedMarryRoom)].GetType().Name != "DBNull")
            this.m_bIsCreatedMarryRoom = (bool) sqlDataReader[nameof (IsCreatedMarryRoom)];
          if (sqlDataReader[nameof (PasswordTwo)].GetType().Name != "DBNull")
            this.m_strPasswordTwo = sqlDataReader[nameof (PasswordTwo)].ToString();
          if (sqlDataReader[nameof (SelfMarryRoomID)].GetType().Name != "DBNull")
            this.m_iSelfMarryRoomID = Convert.ToInt32(sqlDataReader[nameof (SelfMarryRoomID)].ToString());
          if (sqlDataReader[nameof (IsGotRing)].GetType().Name != "DBNull")
            this.m_bIsGotRing = (bool) sqlDataReader[nameof (IsGotRing)];
          if (sqlDataReader[nameof (ServerName)].GetType().Name != "DBNull")
            this.m_strServerName = sqlDataReader[nameof (ServerName)].ToString();
          if (sqlDataReader[nameof (Rename)].GetType().Name != "DBNull")
            this.m_bRename = (bool) sqlDataReader[nameof (Rename)];
          if (sqlDataReader[nameof (Nimbus)].GetType().Name != "DBNull")
            this.m_iNimbus = Convert.ToInt32(sqlDataReader[nameof (Nimbus)].ToString());
          if (sqlDataReader[nameof (LastAward)].GetType().Name != "DBNull")
            this.m_dteLastAward = (DateTime) sqlDataReader[nameof (LastAward)];
          if (sqlDataReader[nameof (GiftToken)].GetType().Name != "DBNull")
            this.m_iGiftToken = Convert.ToInt32(sqlDataReader[nameof (GiftToken)].ToString());
          if (sqlDataReader[nameof (PvePermission)].GetType().Name != "DBNull")
            this.m_strPvePermission = sqlDataReader[nameof (PvePermission)].ToString();
          this.m_iOldUserID = this.m_iUserID;
          this.m_email = email;
          sqlDataReader.Close();
          sqlCommand.Dispose();
        }
        else
          this.m_bExistInDataBase = false;
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
      }
      finally
      {
        connection.Close();
      }
    }

    public bool Create()
    {
      string cmdText = "INSERT INTO [Sys_Users_Detail] ([UserName],[Password],[NickName],[Date],[IsConsortia],[ConsortiaID],[Sex],[Win],[Total],[Escape],[GP],[Honor],[Gold],[Money],[Style],[Colors],[Hide],[Grade],[State],[IsFirst],[Repute],[LastDate],[ChargeDate],[ExpendDate],[ActiveIP],[ForbidDate],[Skin],[Offer],[IsExist],[ReputeOffer],[LastDateSecond],[LastDateThird],[LoginCount],[OnlineTime],[AntiAddiction],[AntiDate],[RichesOffer],[RichesRob],[LastDayGP],[AddDayGP],[LastWeekGP],[AddWeekGP],[LastDayOffer],[AddDayOffer],[LastWeekOffer],[AddWeekOffer],[CheckCount],[Site],[IsMarried],[SpouseID],[SpouseName],[MarryInfoID],[DayLoginCount],[ForbidReason],[IsCreatedMarryRoom],[PasswordTwo],[SelfMarryRoomID],[IsGotRing],[ServerName],[Rename],[Nimbus],[LastAward],[GiftToken],[PvePermission])  OUTPUT [INSERTED].[UserID] VALUES (@UserName, @Password, @NickName, @Date, @IsConsortia, @ConsortiaID, @Sex, @Win, @Total, @Escape, @GP, @Honor, @Gold, @Money, @Style, @Colors, @Hide, @Grade, @State, @IsFirst, @Repute, @LastDate, @ChargeDate, @ExpendDate, @ActiveIP, @ForbidDate, @Skin, @Offer, @IsExist, @ReputeOffer, @LastDateSecond, @LastDateThird, @LoginCount, @OnlineTime, @AntiAddiction, @AntiDate, @RichesOffer, @RichesRob, @LastDayGP, @AddDayGP, @LastWeekGP, @AddWeekGP, @LastDayOffer, @AddDayOffer, @LastWeekOffer, @AddWeekOffer, @CheckCount, @Site, @IsMarried, @SpouseID, @SpouseName, @MarryInfoID, @DayLoginCount, @ForbidReason, @IsCreatedMarryRoom, @PasswordTwo, @SelfMarryRoomID, @IsGotRing, @ServerName, @Rename, @Nimbus, @LastAward, @GiftToken, @PvePermission);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        if (this.m_strUserName != null)
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) this.m_strUserName;
        else
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPassword != null)
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) this.m_strPassword;
        else
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNickName != null)
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) this.m_strNickName;
        else
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteDate != new DateTime())
          sqlCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) this.m_dteDate;
        else
          sqlCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsConsortia", SqlDbType.Bit).Value = (object) this.m_bIsConsortia;
        sqlCommand.Parameters.Add("@ConsortiaID", SqlDbType.Int).Value = (object) this.m_iConsortiaID;
        sqlCommand.Parameters.Add("@Sex", SqlDbType.Bit).Value = (object) this.m_bSex;
        sqlCommand.Parameters.Add("@Win", SqlDbType.Int).Value = (object) this.m_iWin;
        sqlCommand.Parameters.Add("@Total", SqlDbType.Int).Value = (object) this.m_iTotal;
        sqlCommand.Parameters.Add("@Escape", SqlDbType.Int).Value = (object) this.m_iEscape;
        sqlCommand.Parameters.Add("@GP", SqlDbType.Int).Value = (object) this.m_iGP;
        if (this.m_strHonor != null)
          sqlCommand.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) this.m_strHonor;
        else
          sqlCommand.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Gold", SqlDbType.Int).Value = (object) this.m_iGold;
        sqlCommand.Parameters.Add("@Money", SqlDbType.Int).Value = (object) this.m_iMoney;
        if (this.m_strStyle != null)
          sqlCommand.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) this.m_strStyle;
        else
          sqlCommand.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strColors != null)
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) this.m_strColors;
        else
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Hide", SqlDbType.Int).Value = (object) this.m_iHide;
        sqlCommand.Parameters.Add("@Grade", SqlDbType.Int).Value = (object) this.m_iGrade;
        sqlCommand.Parameters.Add("@State", SqlDbType.Int).Value = (object) this.m_iState;
        sqlCommand.Parameters.Add("@IsFirst", SqlDbType.Int).Value = (object) this.m_iIsFirst;
        sqlCommand.Parameters.Add("@Repute", SqlDbType.Int).Value = (object) this.m_iRepute;
        if (this.m_dteLastDate != new DateTime())
          sqlCommand.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) this.m_dteLastDate;
        else
          sqlCommand.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteChargeDate != new DateTime())
          sqlCommand.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) this.m_dteChargeDate;
        else
          sqlCommand.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteExpendDate != new DateTime())
          sqlCommand.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) this.m_dteExpendDate;
        else
          sqlCommand.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strActiveIP != null)
          sqlCommand.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) this.m_strActiveIP;
        else
          sqlCommand.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteForbidDate != new DateTime())
          sqlCommand.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) this.m_dteForbidDate;
        else
          sqlCommand.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strSkin != null)
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) this.m_strSkin;
        else
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Offer", SqlDbType.Int).Value = (object) this.m_iOffer;
        sqlCommand.Parameters.Add("@IsExist", SqlDbType.Bit).Value = (object) this.m_bIsExist;
        sqlCommand.Parameters.Add("@ReputeOffer", SqlDbType.Int).Value = (object) this.m_iReputeOffer;
        if (this.m_dteLastDateSecond != new DateTime())
          sqlCommand.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) this.m_dteLastDateSecond;
        else
          sqlCommand.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteLastDateThird != new DateTime())
          sqlCommand.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) this.m_dteLastDateThird;
        else
          sqlCommand.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@LoginCount", SqlDbType.Int).Value = (object) this.m_iLoginCount;
        sqlCommand.Parameters.Add("@OnlineTime", SqlDbType.Int).Value = (object) this.m_iOnlineTime;
        sqlCommand.Parameters.Add("@AntiAddiction", SqlDbType.Int).Value = (object) this.m_iAntiAddiction;
        if (this.m_dteAntiDate != new DateTime())
          sqlCommand.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) this.m_dteAntiDate;
        else
          sqlCommand.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RichesOffer", SqlDbType.Int).Value = (object) this.m_iRichesOffer;
        sqlCommand.Parameters.Add("@RichesRob", SqlDbType.Int).Value = (object) this.m_iRichesRob;
        sqlCommand.Parameters.Add("@LastDayGP", SqlDbType.Int).Value = (object) this.m_iLastDayGP;
        sqlCommand.Parameters.Add("@AddDayGP", SqlDbType.Int).Value = (object) this.m_iAddDayGP;
        sqlCommand.Parameters.Add("@LastWeekGP", SqlDbType.Int).Value = (object) this.m_iLastWeekGP;
        sqlCommand.Parameters.Add("@AddWeekGP", SqlDbType.Int).Value = (object) this.m_iAddWeekGP;
        sqlCommand.Parameters.Add("@LastDayOffer", SqlDbType.Int).Value = (object) this.m_iLastDayOffer;
        sqlCommand.Parameters.Add("@AddDayOffer", SqlDbType.Int).Value = (object) this.m_iAddDayOffer;
        sqlCommand.Parameters.Add("@LastWeekOffer", SqlDbType.Int).Value = (object) this.m_iLastWeekOffer;
        sqlCommand.Parameters.Add("@AddWeekOffer", SqlDbType.Int).Value = (object) this.m_iAddWeekOffer;
        sqlCommand.Parameters.Add("@CheckCount", SqlDbType.Int).Value = (object) this.m_iCheckCount;
        if (this.m_strSite != null)
          sqlCommand.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) this.m_strSite;
        else
          sqlCommand.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsMarried", SqlDbType.Bit).Value = (object) this.m_bIsMarried;
        sqlCommand.Parameters.Add("@SpouseID", SqlDbType.Int).Value = (object) this.m_iSpouseID;
        if (this.m_strSpouseName != null)
          sqlCommand.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) this.m_strSpouseName;
        else
          sqlCommand.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MarryInfoID", SqlDbType.Int).Value = (object) this.m_iMarryInfoID;
        sqlCommand.Parameters.Add("@DayLoginCount", SqlDbType.Int).Value = (object) this.m_iDayLoginCount;
        if (this.m_strForbidReason != null)
          sqlCommand.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) this.m_strForbidReason;
        else
          sqlCommand.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsCreatedMarryRoom", SqlDbType.Bit).Value = (object) this.m_bIsCreatedMarryRoom;
        if (this.m_strPasswordTwo != null)
          sqlCommand.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) this.m_strPasswordTwo;
        else
          sqlCommand.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@SelfMarryRoomID", SqlDbType.Int).Value = (object) this.m_iSelfMarryRoomID;
        sqlCommand.Parameters.Add("@IsGotRing", SqlDbType.Bit).Value = (object) this.m_bIsGotRing;
        if (this.m_strServerName != null)
          sqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) this.m_strServerName;
        else
          sqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Rename", SqlDbType.Bit).Value = (object) this.m_bRename;
        sqlCommand.Parameters.Add("@Nimbus", SqlDbType.Int).Value = (object) this.m_iNimbus;
        if (this.m_dteLastAward != new DateTime())
          sqlCommand.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) this.m_dteLastAward;
        else
          sqlCommand.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@GiftToken", SqlDbType.Int).Value = (object) this.m_iGiftToken;
        if (this.m_strPvePermission != null)
          sqlCommand.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) this.m_strPvePermission;
        else
          sqlCommand.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        this.m_iUserID = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
        sqlCommand.Dispose();
        return true;
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        return false;
      }
      finally
      {
        connection.Close();
      }
    }

    public bool Update()
    {
      string cmdText = "UPDATE [Sys_Users_Detail] SET [UserName] = @UserName, [Password] = @Password, [NickName] = @NickName, [Date] = @Date, [IsConsortia] = @IsConsortia, [ConsortiaID] = @ConsortiaID, [Sex] = @Sex, [Win] = @Win, [Total] = @Total, [Escape] = @Escape, [GP] = @GP, [Honor] = @Honor, [Gold] = @Gold, [Money] = @Money, [Style] = @Style, [Colors] = @Colors, [Hide] = @Hide, [Grade] = @Grade, [State] = @State, [IsFirst] = @IsFirst, [Repute] = @Repute, [LastDate] = @LastDate, [ChargeDate] = @ChargeDate, [ExpendDate] = @ExpendDate, [ActiveIP] = @ActiveIP, [ForbidDate] = @ForbidDate, [Skin] = @Skin, [Offer] = @Offer, [IsExist] = @IsExist, [ReputeOffer] = @ReputeOffer, [LastDateSecond] = @LastDateSecond, [LastDateThird] = @LastDateThird, [LoginCount] = @LoginCount, [OnlineTime] = @OnlineTime, [AntiAddiction] = @AntiAddiction, [AntiDate] = @AntiDate, [RichesOffer] = @RichesOffer, [RichesRob] = @RichesRob, [LastDayGP] = @LastDayGP, [AddDayGP] = @AddDayGP, [LastWeekGP] = @LastWeekGP, [AddWeekGP] = @AddWeekGP, [LastDayOffer] = @LastDayOffer, [AddDayOffer] = @AddDayOffer, [LastWeekOffer] = @LastWeekOffer, [AddWeekOffer] = @AddWeekOffer, [CheckCount] = @CheckCount, [Site] = @Site, [IsMarried] = @IsMarried, [SpouseID] = @SpouseID, [SpouseName] = @SpouseName, [MarryInfoID] = @MarryInfoID, [DayLoginCount] = @DayLoginCount, [ForbidReason] = @ForbidReason, [IsCreatedMarryRoom] = @IsCreatedMarryRoom, [PasswordTwo] = @PasswordTwo, [SelfMarryRoomID] = @SelfMarryRoomID, [IsGotRing] = @IsGotRing, [ServerName] = @ServerName, [Rename] = @Rename, [Nimbus] = @Nimbus, [LastAward] = @LastAward, [GiftToken] = @GiftToken, [PvePermission] = @PvePermission WHERE UserID = @OldUserID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        if (this.m_strUserName != null)
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) this.m_strUserName;
        else
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPassword != null)
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) this.m_strPassword;
        else
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNickName != null)
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) this.m_strNickName;
        else
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteDate != new DateTime())
          sqlCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) this.m_dteDate;
        else
          sqlCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsConsortia", SqlDbType.Bit).Value = (object) this.m_bIsConsortia;
        sqlCommand.Parameters.Add("@ConsortiaID", SqlDbType.Int).Value = (object) this.m_iConsortiaID;
        sqlCommand.Parameters.Add("@Sex", SqlDbType.Bit).Value = (object) this.m_bSex;
        sqlCommand.Parameters.Add("@Win", SqlDbType.Int).Value = (object) this.m_iWin;
        sqlCommand.Parameters.Add("@Total", SqlDbType.Int).Value = (object) this.m_iTotal;
        sqlCommand.Parameters.Add("@Escape", SqlDbType.Int).Value = (object) this.m_iEscape;
        sqlCommand.Parameters.Add("@GP", SqlDbType.Int).Value = (object) this.m_iGP;
        if (this.m_strHonor != null)
          sqlCommand.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) this.m_strHonor;
        else
          sqlCommand.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Gold", SqlDbType.Int).Value = (object) this.m_iGold;
        sqlCommand.Parameters.Add("@Money", SqlDbType.Int).Value = (object) this.m_iMoney;
        if (this.m_strStyle != null)
          sqlCommand.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) this.m_strStyle;
        else
          sqlCommand.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strColors != null)
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) this.m_strColors;
        else
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Hide", SqlDbType.Int).Value = (object) this.m_iHide;
        sqlCommand.Parameters.Add("@Grade", SqlDbType.Int).Value = (object) this.m_iGrade;
        sqlCommand.Parameters.Add("@State", SqlDbType.Int).Value = (object) this.m_iState;
        sqlCommand.Parameters.Add("@IsFirst", SqlDbType.Int).Value = (object) this.m_iIsFirst;
        sqlCommand.Parameters.Add("@Repute", SqlDbType.Int).Value = (object) this.m_iRepute;
        if (this.m_dteLastDate != new DateTime())
          sqlCommand.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) this.m_dteLastDate;
        else
          sqlCommand.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteChargeDate != new DateTime())
          sqlCommand.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) this.m_dteChargeDate;
        else
          sqlCommand.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteExpendDate != new DateTime())
          sqlCommand.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) this.m_dteExpendDate;
        else
          sqlCommand.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strActiveIP != null)
          sqlCommand.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) this.m_strActiveIP;
        else
          sqlCommand.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteForbidDate != new DateTime())
          sqlCommand.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) this.m_dteForbidDate;
        else
          sqlCommand.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strSkin != null)
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) this.m_strSkin;
        else
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Offer", SqlDbType.Int).Value = (object) this.m_iOffer;
        sqlCommand.Parameters.Add("@IsExist", SqlDbType.Bit).Value = (object) this.m_bIsExist;
        sqlCommand.Parameters.Add("@ReputeOffer", SqlDbType.Int).Value = (object) this.m_iReputeOffer;
        if (this.m_dteLastDateSecond != new DateTime())
          sqlCommand.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) this.m_dteLastDateSecond;
        else
          sqlCommand.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteLastDateThird != new DateTime())
          sqlCommand.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) this.m_dteLastDateThird;
        else
          sqlCommand.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@LoginCount", SqlDbType.Int).Value = (object) this.m_iLoginCount;
        sqlCommand.Parameters.Add("@OnlineTime", SqlDbType.Int).Value = (object) this.m_iOnlineTime;
        sqlCommand.Parameters.Add("@AntiAddiction", SqlDbType.Int).Value = (object) this.m_iAntiAddiction;
        if (this.m_dteAntiDate != new DateTime())
          sqlCommand.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) this.m_dteAntiDate;
        else
          sqlCommand.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RichesOffer", SqlDbType.Int).Value = (object) this.m_iRichesOffer;
        sqlCommand.Parameters.Add("@RichesRob", SqlDbType.Int).Value = (object) this.m_iRichesRob;
        sqlCommand.Parameters.Add("@LastDayGP", SqlDbType.Int).Value = (object) this.m_iLastDayGP;
        sqlCommand.Parameters.Add("@AddDayGP", SqlDbType.Int).Value = (object) this.m_iAddDayGP;
        sqlCommand.Parameters.Add("@LastWeekGP", SqlDbType.Int).Value = (object) this.m_iLastWeekGP;
        sqlCommand.Parameters.Add("@AddWeekGP", SqlDbType.Int).Value = (object) this.m_iAddWeekGP;
        sqlCommand.Parameters.Add("@LastDayOffer", SqlDbType.Int).Value = (object) this.m_iLastDayOffer;
        sqlCommand.Parameters.Add("@AddDayOffer", SqlDbType.Int).Value = (object) this.m_iAddDayOffer;
        sqlCommand.Parameters.Add("@LastWeekOffer", SqlDbType.Int).Value = (object) this.m_iLastWeekOffer;
        sqlCommand.Parameters.Add("@AddWeekOffer", SqlDbType.Int).Value = (object) this.m_iAddWeekOffer;
        sqlCommand.Parameters.Add("@CheckCount", SqlDbType.Int).Value = (object) this.m_iCheckCount;
        if (this.m_strSite != null)
          sqlCommand.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) this.m_strSite;
        else
          sqlCommand.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsMarried", SqlDbType.Bit).Value = (object) this.m_bIsMarried;
        sqlCommand.Parameters.Add("@SpouseID", SqlDbType.Int).Value = (object) this.m_iSpouseID;
        if (this.m_strSpouseName != null)
          sqlCommand.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) this.m_strSpouseName;
        else
          sqlCommand.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MarryInfoID", SqlDbType.Int).Value = (object) this.m_iMarryInfoID;
        sqlCommand.Parameters.Add("@DayLoginCount", SqlDbType.Int).Value = (object) this.m_iDayLoginCount;
        if (this.m_strForbidReason != null)
          sqlCommand.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) this.m_strForbidReason;
        else
          sqlCommand.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsCreatedMarryRoom", SqlDbType.Bit).Value = (object) this.m_bIsCreatedMarryRoom;
        if (this.m_strPasswordTwo != null)
          sqlCommand.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) this.m_strPasswordTwo;
        else
          sqlCommand.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@SelfMarryRoomID", SqlDbType.Int).Value = (object) this.m_iSelfMarryRoomID;
        sqlCommand.Parameters.Add("@IsGotRing", SqlDbType.Bit).Value = (object) this.m_bIsGotRing;
        if (this.m_strServerName != null)
          sqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) this.m_strServerName;
        else
          sqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Rename", SqlDbType.Bit).Value = (object) this.m_bRename;
        sqlCommand.Parameters.Add("@Nimbus", SqlDbType.Int).Value = (object) this.m_iNimbus;
        if (this.m_dteLastAward != new DateTime())
          sqlCommand.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) this.m_dteLastAward;
        else
          sqlCommand.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@GiftToken", SqlDbType.Int).Value = (object) this.m_iGiftToken;
        if (this.m_strPvePermission != null)
          sqlCommand.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) this.m_strPvePermission;
        else
          sqlCommand.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldUserID", SqlDbType.Int).Value = (object) this.m_iOldUserID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_75;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_75;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_75:
      return flag;
    }

    public bool Update(bool Is30, string newpw, string newemail)
    {
      string cmdText1 = "UPDATE [Sys_Users_Detail] SET [UserName] = @UserName, [Password] = @Password, [NickName] = @NickName, [Date] = @Date, [IsConsortia] = @IsConsortia, [ConsortiaID] = @ConsortiaID, [Sex] = @Sex, [Win] = @Win, [Total] = @Total, [Escape] = @Escape, [GP] = @GP, [Honor] = @Honor, [Gold] = @Gold, [Money] = @Money, [Style] = @Style, [Colors] = @Colors, [Hide] = @Hide, [Grade] = @Grade, [State] = @State, [IsFirst] = @IsFirst, [Repute] = @Repute, [LastDate] = @LastDate, [ChargeDate] = @ChargeDate, [ExpendDate] = @ExpendDate, [ActiveIP] = @ActiveIP, [ForbidDate] = @ForbidDate, [Skin] = @Skin, [Offer] = @Offer, [IsExist] = @IsExist, [ReputeOffer] = @ReputeOffer, [LastDateSecond] = @LastDateSecond, [LastDateThird] = @LastDateThird, [LoginCount] = @LoginCount, [OnlineTime] = @OnlineTime, [AntiAddiction] = @AntiAddiction, [AntiDate] = @AntiDate, [RichesOffer] = @RichesOffer, [RichesRob] = @RichesRob, [LastDayGP] = @LastDayGP, [AddDayGP] = @AddDayGP, [LastWeekGP] = @LastWeekGP, [AddWeekGP] = @AddWeekGP, [LastDayOffer] = @LastDayOffer, [AddDayOffer] = @AddDayOffer, [LastWeekOffer] = @LastWeekOffer, [AddWeekOffer] = @AddWeekOffer, [CheckCount] = @CheckCount, [Site] = @Site, [IsMarried] = @IsMarried, [SpouseID] = @SpouseID, [SpouseName] = @SpouseName, [MarryInfoID] = @MarryInfoID, [DayLoginCount] = @DayLoginCount, [ForbidReason] = @ForbidReason, [IsCreatedMarryRoom] = @IsCreatedMarryRoom, [PasswordTwo] = @PasswordTwo, [SelfMarryRoomID] = @SelfMarryRoomID, [IsGotRing] = @IsGotRing, [ServerName] = @ServerName, [Rename] = @Rename, [Nimbus] = @Nimbus, [LastAward] = @LastAward, [GiftToken] = @GiftToken, [PvePermission] = @PvePermission WHERE UserID = @OldUserID";
      SqlConnection connection1 = new SqlConnection(ConnectDataBase.ConnectionString);
      connection1.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand1 = new SqlCommand(cmdText1, connection1);
        sqlCommand1.CommandType = CommandType.Text;
        sqlCommand1.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        if (this.m_strUserName != null)
          sqlCommand1.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) this.m_strUserName;
        else
          sqlCommand1.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPassword != null)
          sqlCommand1.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) this.m_strPassword;
        else
          sqlCommand1.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNickName != null)
          sqlCommand1.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) this.m_strNickName;
        else
          sqlCommand1.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteDate != new DateTime())
          sqlCommand1.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) this.m_dteDate;
        else
          sqlCommand1.Parameters.Add("@Date", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@IsConsortia", SqlDbType.Bit).Value = (object) this.m_bIsConsortia;
        sqlCommand1.Parameters.Add("@ConsortiaID", SqlDbType.Int).Value = (object) this.m_iConsortiaID;
        sqlCommand1.Parameters.Add("@Sex", SqlDbType.Bit).Value = (object) this.m_bSex;
        sqlCommand1.Parameters.Add("@Win", SqlDbType.Int).Value = (object) this.m_iWin;
        sqlCommand1.Parameters.Add("@Total", SqlDbType.Int).Value = (object) this.m_iTotal;
        sqlCommand1.Parameters.Add("@Escape", SqlDbType.Int).Value = (object) this.m_iEscape;
        sqlCommand1.Parameters.Add("@GP", SqlDbType.Int).Value = (object) this.m_iGP;
        if (this.m_strHonor != null)
          sqlCommand1.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) this.m_strHonor;
        else
          sqlCommand1.Parameters.Add("@Honor", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@Gold", SqlDbType.Int).Value = (object) this.m_iGold;
        sqlCommand1.Parameters.Add("@Money", SqlDbType.Int).Value = (object) this.m_iMoney;
        if (this.m_strStyle != null)
          sqlCommand1.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) this.m_strStyle;
        else
          sqlCommand1.Parameters.Add("@Style", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strColors != null)
          sqlCommand1.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) this.m_strColors;
        else
          sqlCommand1.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@Hide", SqlDbType.Int).Value = (object) this.m_iHide;
        sqlCommand1.Parameters.Add("@Grade", SqlDbType.Int).Value = (object) this.m_iGrade;
        sqlCommand1.Parameters.Add("@State", SqlDbType.Int).Value = (object) this.m_iState;
        sqlCommand1.Parameters.Add("@IsFirst", SqlDbType.Int).Value = (object) this.m_iIsFirst;
        sqlCommand1.Parameters.Add("@Repute", SqlDbType.Int).Value = (object) this.m_iRepute;
        if (this.m_dteLastDate != new DateTime())
          sqlCommand1.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) this.m_dteLastDate;
        else
          sqlCommand1.Parameters.Add("@LastDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteChargeDate != new DateTime())
          sqlCommand1.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) this.m_dteChargeDate;
        else
          sqlCommand1.Parameters.Add("@ChargeDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteExpendDate != new DateTime())
          sqlCommand1.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) this.m_dteExpendDate;
        else
          sqlCommand1.Parameters.Add("@ExpendDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strActiveIP != null)
          sqlCommand1.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) this.m_strActiveIP;
        else
          sqlCommand1.Parameters.Add("@ActiveIP", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteForbidDate != new DateTime())
          sqlCommand1.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) this.m_dteForbidDate;
        else
          sqlCommand1.Parameters.Add("@ForbidDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_strSkin != null)
          sqlCommand1.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) this.m_strSkin;
        else
          sqlCommand1.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@Offer", SqlDbType.Int).Value = (object) this.m_iOffer;
        sqlCommand1.Parameters.Add("@IsExist", SqlDbType.Bit).Value = (object) this.m_bIsExist;
        sqlCommand1.Parameters.Add("@ReputeOffer", SqlDbType.Int).Value = (object) this.m_iReputeOffer;
        if (this.m_dteLastDateSecond != new DateTime())
          sqlCommand1.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) this.m_dteLastDateSecond;
        else
          sqlCommand1.Parameters.Add("@LastDateSecond", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteLastDateThird != new DateTime())
          sqlCommand1.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) this.m_dteLastDateThird;
        else
          sqlCommand1.Parameters.Add("@LastDateThird", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@LoginCount", SqlDbType.Int).Value = (object) this.m_iLoginCount;
        sqlCommand1.Parameters.Add("@OnlineTime", SqlDbType.Int).Value = (object) this.m_iOnlineTime;
        sqlCommand1.Parameters.Add("@AntiAddiction", SqlDbType.Int).Value = (object) this.m_iAntiAddiction;
        if (this.m_dteAntiDate != new DateTime())
          sqlCommand1.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) this.m_dteAntiDate;
        else
          sqlCommand1.Parameters.Add("@AntiDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@RichesOffer", SqlDbType.Int).Value = (object) this.m_iRichesOffer;
        sqlCommand1.Parameters.Add("@RichesRob", SqlDbType.Int).Value = (object) this.m_iRichesRob;
        sqlCommand1.Parameters.Add("@LastDayGP", SqlDbType.Int).Value = (object) this.m_iLastDayGP;
        sqlCommand1.Parameters.Add("@AddDayGP", SqlDbType.Int).Value = (object) this.m_iAddDayGP;
        sqlCommand1.Parameters.Add("@LastWeekGP", SqlDbType.Int).Value = (object) this.m_iLastWeekGP;
        sqlCommand1.Parameters.Add("@AddWeekGP", SqlDbType.Int).Value = (object) this.m_iAddWeekGP;
        sqlCommand1.Parameters.Add("@LastDayOffer", SqlDbType.Int).Value = (object) this.m_iLastDayOffer;
        sqlCommand1.Parameters.Add("@AddDayOffer", SqlDbType.Int).Value = (object) this.m_iAddDayOffer;
        sqlCommand1.Parameters.Add("@LastWeekOffer", SqlDbType.Int).Value = (object) this.m_iLastWeekOffer;
        sqlCommand1.Parameters.Add("@AddWeekOffer", SqlDbType.Int).Value = (object) this.m_iAddWeekOffer;
        sqlCommand1.Parameters.Add("@CheckCount", SqlDbType.Int).Value = (object) this.m_iCheckCount;
        if (this.m_strSite != null)
          sqlCommand1.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) this.m_strSite;
        else
          sqlCommand1.Parameters.Add("@Site", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@IsMarried", SqlDbType.Bit).Value = (object) this.m_bIsMarried;
        sqlCommand1.Parameters.Add("@SpouseID", SqlDbType.Int).Value = (object) this.m_iSpouseID;
        if (this.m_strSpouseName != null)
          sqlCommand1.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) this.m_strSpouseName;
        else
          sqlCommand1.Parameters.Add("@SpouseName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@MarryInfoID", SqlDbType.Int).Value = (object) this.m_iMarryInfoID;
        sqlCommand1.Parameters.Add("@DayLoginCount", SqlDbType.Int).Value = (object) this.m_iDayLoginCount;
        if (this.m_strForbidReason != null)
          sqlCommand1.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) this.m_strForbidReason;
        else
          sqlCommand1.Parameters.Add("@ForbidReason", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@IsCreatedMarryRoom", SqlDbType.Bit).Value = (object) this.m_bIsCreatedMarryRoom;
        if (this.m_strPasswordTwo != null)
          sqlCommand1.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) this.m_strPasswordTwo;
        else
          sqlCommand1.Parameters.Add("@PasswordTwo", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@SelfMarryRoomID", SqlDbType.Int).Value = (object) this.m_iSelfMarryRoomID;
        sqlCommand1.Parameters.Add("@IsGotRing", SqlDbType.Bit).Value = (object) this.m_bIsGotRing;
        if (this.m_strServerName != null)
          sqlCommand1.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) this.m_strServerName;
        else
          sqlCommand1.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@Rename", SqlDbType.Bit).Value = (object) this.m_bRename;
        sqlCommand1.Parameters.Add("@Nimbus", SqlDbType.Int).Value = (object) this.m_iNimbus;
        if (this.m_dteLastAward != new DateTime())
          sqlCommand1.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) this.m_dteLastAward;
        else
          sqlCommand1.Parameters.Add("@LastAward", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@GiftToken", SqlDbType.Int).Value = (object) this.m_iGiftToken;
        if (this.m_strPvePermission != null)
          sqlCommand1.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) this.m_strPvePermission;
        else
          sqlCommand1.Parameters.Add("@PvePermission", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand1.Parameters.Add("@OldUserID", SqlDbType.Int).Value = (object) this.m_iOldUserID;
        int num = sqlCommand1.ExecuteNonQuery();
        sqlCommand1.Dispose();
        SqlConnection connection2 = new SqlConnection(ConfigurationSettings.AppSettings["member"]);
        SqlCommand sqlCommand2;
        if (Is30)
        {
          sqlCommand2 = new SqlCommand("UPDATE Sys_User_Info SET UserEmail = '" + newemail + "' where UserID = " + (object) this.m_iUserID, connection1);
        }
        else
        {
          ham ham = new ham();
          string cmdText2 = "UPDATE Mem_UserInfo SET Password =CHANGE_ME'CHANGE_ME', Email = '" + newemail + "' where UserID = " + (object) ham.SelectUserID(this.m_strUserName);
          connection2.Open();
          sqlCommand2 = new SqlCommand(cmdText2, connection2);
        }
        sqlCommand2.CommandType = CommandType.Text;
        sqlCommand2.ExecuteNonQuery();
        sqlCommand2.Dispose();
        connection2.Close();
        if (num == 1)
        {
          flag = true;
          goto label_78;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_78;
      }
      finally
      {
        connection1.Close();
      }
      flag = false;
label_78:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Sys_Users_Detail] WHERE 1=1  AND [UserID] = @UserID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_6;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_6;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_6:
      return flag;
    }

    public bool Save() => !this.m_bExistInDataBase ? this.Create() : this.Update();

    public string InsertQuery
    {
      get
      {
        string[] strArray1 = new string[129];
        strArray1[0] = "INSERT INTO [Sys_Users_Detail] ([UserName],[Password],[NickName],[Date],[IsConsortia],[ConsortiaID],[Sex],[Win],[Total],[Escape],[GP],[Honor],[Gold],[Money],[Style],[Colors],[Hide],[Grade],[State],[IsFirst],[Repute],[LastDate],[ChargeDate],[ExpendDate],[ActiveIP],[ForbidDate],[Skin],[Offer],[IsExist],[ReputeOffer],[LastDateSecond],[LastDateThird],[LoginCount],[OnlineTime],[AntiAddiction],[AntiDate],[RichesOffer],[RichesRob],[LastDayGP],[AddDayGP],[LastWeekGP],[AddWeekGP],[LastDayOffer],[AddDayOffer],[LastWeekOffer],[AddWeekOffer],[CheckCount],[Site],[IsMarried],[SpouseID],[SpouseName],[MarryInfoID],[DayLoginCount],[ForbidReason],[IsCreatedMarryRoom],[PasswordTwo],[SelfMarryRoomID],[IsGotRing],[ServerName],[Rename],[Nimbus],[LastAward],[GiftToken],[PvePermission])  OUTPUT [INSERTED].[UserID] VALUES (";
        strArray1[1] = this.UserName == null ? "NULL" : "N'" + this.UserName + "'";
        strArray1[2] = ", ";
        strArray1[3] = this.Password =CHANGE_ME"NULL" : "N'" + this.Password + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.NickName == null ? "NULL" : "N'" + this.NickName + "'";
        strArray1[6] = ", ";
        string[] strArray2 = strArray1;
        DateTime date = this.Date;
        string str1 = "'" + this.Date.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray2[7] = str1;
        strArray1[8] = ", ";
        string[] strArray3 = strArray1;
        int num1 = this.IsConsortia ? 1 : 0;
        string str2 = "N'" + (object) (this.IsConsortia ? 1 : 0) + "'";
        strArray3[9] = str2;
        strArray1[10] = ", ";
        string[] strArray4 = strArray1;
        int consortiaId = this.ConsortiaID;
        string str3 = "'" + (object) this.ConsortiaID + "'";
        strArray4[11] = str3;
        strArray1[12] = ", ";
        string[] strArray5 = strArray1;
        int num2 = this.Sex ? 1 : 0;
        string str4 = "N'" + (object) (this.Sex ? 1 : 0) + "'";
        strArray5[13] = str4;
        strArray1[14] = ", ";
        string[] strArray6 = strArray1;
        int win = this.Win;
        string str5 = "'" + (object) this.Win + "'";
        strArray6[15] = str5;
        strArray1[16] = ", ";
        string[] strArray7 = strArray1;
        int total = this.Total;
        string str6 = "'" + (object) this.Total + "'";
        strArray7[17] = str6;
        strArray1[18] = ", ";
        string[] strArray8 = strArray1;
        int escape = this.Escape;
        string str7 = "'" + (object) this.Escape + "'";
        strArray8[19] = str7;
        strArray1[20] = ", ";
        string[] strArray9 = strArray1;
        int gp = this.GP;
        string str8 = "'" + (object) this.GP + "'";
        strArray9[21] = str8;
        strArray1[22] = ", ";
        strArray1[23] = this.Honor == null ? "NULL" : "N'" + this.Honor + "'";
        strArray1[24] = ", ";
        string[] strArray10 = strArray1;
        int gold = this.Gold;
        string str9 = "'" + (object) this.Gold + "'";
        strArray10[25] = str9;
        strArray1[26] = ", ";
        string[] strArray11 = strArray1;
        int money = this.Money;
        string str10 = "'" + (object) this.Money + "'";
        strArray11[27] = str10;
        strArray1[28] = ", ";
        strArray1[29] = this.Style == null ? "NULL" : "N'" + this.Style + "'";
        strArray1[30] = ", ";
        strArray1[31] = this.Colors == null ? "NULL" : "N'" + this.Colors + "'";
        strArray1[32] = ", ";
        string[] strArray12 = strArray1;
        int hide = this.Hide;
        string str11 = "'" + (object) this.Hide + "'";
        strArray12[33] = str11;
        strArray1[34] = ", ";
        string[] strArray13 = strArray1;
        int grade = this.Grade;
        string str12 = "'" + (object) this.Grade + "'";
        strArray13[35] = str12;
        strArray1[36] = ", ";
        string[] strArray14 = strArray1;
        int state = this.State;
        string str13 = "'" + (object) this.State + "'";
        strArray14[37] = str13;
        strArray1[38] = ", ";
        string[] strArray15 = strArray1;
        int isFirst = this.IsFirst;
        string str14 = "'" + (object) this.IsFirst + "'";
        strArray15[39] = str14;
        strArray1[40] = ", ";
        string[] strArray16 = strArray1;
        int repute1 = this.Repute;
        string str15 = "'" + (object) this.Repute + "'";
        strArray16[41] = str15;
        strArray1[42] = ", ";
        string[] strArray17 = strArray1;
        DateTime lastDate1 = this.LastDate;
        string str16 = "'" + this.LastDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray17[43] = str16;
        strArray1[44] = ", ";
        string[] strArray18 = strArray1;
        DateTime chargeDate = this.ChargeDate;
        DateTime dateTime = this.ChargeDate;
        string str17 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray18[45] = str17;
        strArray1[46] = ", ";
        string[] strArray19 = strArray1;
        DateTime expendDate = this.ExpendDate;
        dateTime = this.ExpendDate;
        string str18 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray19[47] = str18;
        strArray1[48] = ", ";
        strArray1[49] = this.ActiveIP == null ? "NULL" : "N'" + this.ActiveIP + "'";
        strArray1[50] = ", ";
        string[] strArray20 = strArray1;
        DateTime forbidDate = this.ForbidDate;
        dateTime = this.ForbidDate;
        string str19 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray20[51] = str19;
        strArray1[52] = ", ";
        strArray1[53] = this.Skin == null ? "NULL" : "N'" + this.Skin + "'";
        strArray1[54] = ", ";
        string[] strArray21 = strArray1;
        int offer = this.Offer;
        string str20 = "'" + (object) this.Offer + "'";
        strArray21[55] = str20;
        strArray1[56] = ", ";
        string[] strArray22 = strArray1;
        int num3 = this.IsExist ? 1 : 0;
        string str21 = "N'" + (object) (this.IsExist ? 1 : 0) + "'";
        strArray22[57] = str21;
        strArray1[58] = ", ";
        string[] strArray23 = strArray1;
        int repute2 = this.Repute;
        string str22 = "'" + (object) this.Repute + "'";
        strArray23[59] = str22;
        strArray1[60] = "Offer, ";
        string[] strArray24 = strArray1;
        DateTime lastDate2 = this.LastDate;
        dateTime = this.LastDate;
        string str23 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray24[61] = str23;
        strArray1[62] = "Second, ";
        string[] strArray25 = strArray1;
        DateTime lastDate3 = this.LastDate;
        dateTime = this.LastDate;
        string str24 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray25[63] = str24;
        strArray1[64] = "Third, ";
        string[] strArray26 = strArray1;
        int loginCount = this.LoginCount;
        string str25 = "'" + (object) this.LoginCount + "'";
        strArray26[65] = str25;
        strArray1[66] = ", ";
        string[] strArray27 = strArray1;
        int onlineTime = this.OnlineTime;
        string str26 = "'" + (object) this.OnlineTime + "'";
        strArray27[67] = str26;
        strArray1[68] = ", ";
        string[] strArray28 = strArray1;
        int antiAddiction = this.AntiAddiction;
        string str27 = "'" + (object) this.AntiAddiction + "'";
        strArray28[69] = str27;
        strArray1[70] = ", ";
        string[] strArray29 = strArray1;
        DateTime antiDate = this.AntiDate;
        dateTime = this.AntiDate;
        string str28 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray29[71] = str28;
        strArray1[72] = ", ";
        string[] strArray30 = strArray1;
        int richesOffer = this.RichesOffer;
        string str29 = "'" + (object) this.RichesOffer + "'";
        strArray30[73] = str29;
        strArray1[74] = ", ";
        string[] strArray31 = strArray1;
        int richesRob = this.RichesRob;
        string str30 = "'" + (object) this.RichesRob + "'";
        strArray31[75] = str30;
        strArray1[76] = ", ";
        string[] strArray32 = strArray1;
        int lastDayGp = this.LastDayGP;
        string str31 = "'" + (object) this.LastDayGP + "'";
        strArray32[77] = str31;
        strArray1[78] = ", ";
        string[] strArray33 = strArray1;
        int addDayGp = this.AddDayGP;
        string str32 = "'" + (object) this.AddDayGP + "'";
        strArray33[79] = str32;
        strArray1[80] = ", ";
        string[] strArray34 = strArray1;
        int lastWeekGp = this.LastWeekGP;
        string str33 = "'" + (object) this.LastWeekGP + "'";
        strArray34[81] = str33;
        strArray1[82] = ", ";
        string[] strArray35 = strArray1;
        int addWeekGp = this.AddWeekGP;
        string str34 = "'" + (object) this.AddWeekGP + "'";
        strArray35[83] = str34;
        strArray1[84] = ", ";
        string[] strArray36 = strArray1;
        int lastDayOffer = this.LastDayOffer;
        string str35 = "'" + (object) this.LastDayOffer + "'";
        strArray36[85] = str35;
        strArray1[86] = ", ";
        string[] strArray37 = strArray1;
        int addDayOffer = this.AddDayOffer;
        string str36 = "'" + (object) this.AddDayOffer + "'";
        strArray37[87] = str36;
        strArray1[88] = ", ";
        string[] strArray38 = strArray1;
        int lastWeekOffer = this.LastWeekOffer;
        string str37 = "'" + (object) this.LastWeekOffer + "'";
        strArray38[89] = str37;
        strArray1[90] = ", ";
        string[] strArray39 = strArray1;
        int addWeekOffer = this.AddWeekOffer;
        string str38 = "'" + (object) this.AddWeekOffer + "'";
        strArray39[91] = str38;
        strArray1[92] = ", ";
        string[] strArray40 = strArray1;
        int checkCount = this.CheckCount;
        string str39 = "'" + (object) this.CheckCount + "'";
        strArray40[93] = str39;
        strArray1[94] = ", ";
        strArray1[95] = this.Site == null ? "NULL" : "N'" + this.Site + "'";
        strArray1[96] = ", ";
        string[] strArray41 = strArray1;
        int num4 = this.IsMarried ? 1 : 0;
        string str40 = "N'" + (object) (this.IsMarried ? 1 : 0) + "'";
        strArray41[97] = str40;
        strArray1[98] = ", ";
        string[] strArray42 = strArray1;
        int spouseId = this.SpouseID;
        string str41 = "'" + (object) this.SpouseID + "'";
        strArray42[99] = str41;
        strArray1[100] = ", ";
        strArray1[101] = this.SpouseName == null ? "NULL" : "N'" + this.SpouseName + "'";
        strArray1[102] = ", ";
        string[] strArray43 = strArray1;
        int marryInfoId = this.MarryInfoID;
        string str42 = "'" + (object) this.MarryInfoID + "'";
        strArray43[103] = str42;
        strArray1[104] = ", ";
        string[] strArray44 = strArray1;
        int dayLoginCount = this.DayLoginCount;
        string str43 = "'" + (object) this.DayLoginCount + "'";
        strArray44[105] = str43;
        strArray1[106] = ", ";
        strArray1[107] = this.ForbidReason == null ? "NULL" : "N'" + this.ForbidReason + "'";
        strArray1[108] = ", ";
        string[] strArray45 = strArray1;
        int num5 = this.IsCreatedMarryRoom ? 1 : 0;
        string str44 = "N'" + (object) (this.IsCreatedMarryRoom ? 1 : 0) + "'";
        strArray45[109] = str44;
        strArray1[110] = ", ";
        strArray1[111] = this.Password =CHANGE_ME"NULL" : "N'" + this.Password + "'";
        strArray1[112] = "Two, ";
        string[] strArray46 = strArray1;
        int selfMarryRoomId = this.SelfMarryRoomID;
        string str45 = "'" + (object) this.SelfMarryRoomID + "'";
        strArray46[113] = str45;
        strArray1[114] = ", ";
        string[] strArray47 = strArray1;
        int num6 = this.IsGotRing ? 1 : 0;
        string str46 = "N'" + (object) (this.IsGotRing ? 1 : 0) + "'";
        strArray47[115] = str46;
        strArray1[116] = ", ";
        strArray1[117] = this.ServerName == null ? "NULL" : "N'" + this.ServerName + "'";
        strArray1[118] = ", ";
        string[] strArray48 = strArray1;
        int num7 = this.Rename ? 1 : 0;
        string str47 = "N'" + (object) (this.Rename ? 1 : 0) + "'";
        strArray48[119] = str47;
        strArray1[120] = ", ";
        string[] strArray49 = strArray1;
        int nimbus = this.Nimbus;
        string str48 = "'" + (object) this.Nimbus + "'";
        strArray49[121] = str48;
        strArray1[122] = ", ";
        string[] strArray50 = strArray1;
        DateTime lastAward = this.LastAward;
        dateTime = this.LastAward;
        string str49 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray50[123] = str49;
        strArray1[124] = ", ";
        string[] strArray51 = strArray1;
        int giftToken = this.GiftToken;
        string str50 = "'" + (object) this.GiftToken + "'";
        strArray51[125] = str50;
        strArray1[126] = ", ";
        strArray1[(int) sbyte.MaxValue] = this.PvePermission == null ? "NULL" : "N'" + this.PvePermission + "'";
        strArray1[128] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[131];
        objArray1[0] = (object) "UPDATE [Sys_Users_Detail] SET [UserName] = ";
        objArray1[1] = this.UserName == null ? (object) "NULL" : (object) ("N'" + this.UserName + "'");
        objArray1[2] = (object) ", [Password] = ";
        objArray1[3] = this.Password =CHANGE_ME"NULL" : (object) ("N'" + this.Password + "'");
        objArray1[4] = (object) ", [NickName] = ";
        objArray1[5] = this.NickName == null ? (object) "NULL" : (object) ("N'" + this.NickName + "'");
        objArray1[6] = (object) ", [Date] = ";
        object[] objArray2 = objArray1;
        DateTime date = this.Date;
        string str1 = "'" + this.Date.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray2[7] = (object) str1;
        objArray1[8] = (object) ", [IsConsortia] = ";
        object[] objArray3 = objArray1;
        int num1 = this.IsConsortia ? 1 : 0;
        string str2 = "N'" + (object) (this.IsConsortia ? 1 : 0) + "'";
        objArray3[9] = (object) str2;
        objArray1[10] = (object) ", [ConsortiaID] = ";
        object[] objArray4 = objArray1;
        int consortiaId = this.ConsortiaID;
        string str3 = "'" + (object) this.ConsortiaID + "'";
        objArray4[11] = (object) str3;
        objArray1[12] = (object) ", [Sex] = ";
        object[] objArray5 = objArray1;
        int num2 = this.Sex ? 1 : 0;
        string str4 = "N'" + (object) (this.Sex ? 1 : 0) + "'";
        objArray5[13] = (object) str4;
        objArray1[14] = (object) ", [Win] = ";
        object[] objArray6 = objArray1;
        int win = this.Win;
        string str5 = "'" + (object) this.Win + "'";
        objArray6[15] = (object) str5;
        objArray1[16] = (object) ", [Total] = ";
        object[] objArray7 = objArray1;
        int total = this.Total;
        string str6 = "'" + (object) this.Total + "'";
        objArray7[17] = (object) str6;
        objArray1[18] = (object) ", [Escape] = ";
        object[] objArray8 = objArray1;
        int escape = this.Escape;
        string str7 = "'" + (object) this.Escape + "'";
        objArray8[19] = (object) str7;
        objArray1[20] = (object) ", [GP] = ";
        object[] objArray9 = objArray1;
        int gp = this.GP;
        string str8 = "'" + (object) this.GP + "'";
        objArray9[21] = (object) str8;
        objArray1[22] = (object) ", [Honor] = ";
        objArray1[23] = this.Honor == null ? (object) "NULL" : (object) ("N'" + this.Honor + "'");
        objArray1[24] = (object) ", [Gold] = ";
        object[] objArray10 = objArray1;
        int gold = this.Gold;
        string str9 = "'" + (object) this.Gold + "'";
        objArray10[25] = (object) str9;
        objArray1[26] = (object) ", [Money] = ";
        object[] objArray11 = objArray1;
        int money = this.Money;
        string str10 = "'" + (object) this.Money + "'";
        objArray11[27] = (object) str10;
        objArray1[28] = (object) ", [Style] = ";
        objArray1[29] = this.Style == null ? (object) "NULL" : (object) ("N'" + this.Style + "'");
        objArray1[30] = (object) ", [Colors] = ";
        objArray1[31] = this.Colors == null ? (object) "NULL" : (object) ("N'" + this.Colors + "'");
        objArray1[32] = (object) ", [Hide] = ";
        object[] objArray12 = objArray1;
        int hide = this.Hide;
        string str11 = "'" + (object) this.Hide + "'";
        objArray12[33] = (object) str11;
        objArray1[34] = (object) ", [Grade] = ";
        object[] objArray13 = objArray1;
        int grade = this.Grade;
        string str12 = "'" + (object) this.Grade + "'";
        objArray13[35] = (object) str12;
        objArray1[36] = (object) ", [State] = ";
        object[] objArray14 = objArray1;
        int state = this.State;
        string str13 = "'" + (object) this.State + "'";
        objArray14[37] = (object) str13;
        objArray1[38] = (object) ", [IsFirst] = ";
        object[] objArray15 = objArray1;
        int isFirst = this.IsFirst;
        string str14 = "'" + (object) this.IsFirst + "'";
        objArray15[39] = (object) str14;
        objArray1[40] = (object) ", [Repute] = ";
        object[] objArray16 = objArray1;
        int repute1 = this.Repute;
        string str15 = "'" + (object) this.Repute + "'";
        objArray16[41] = (object) str15;
        objArray1[42] = (object) ", [LastDate] = ";
        object[] objArray17 = objArray1;
        DateTime lastDate1 = this.LastDate;
        string str16 = "'" + this.LastDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray17[43] = (object) str16;
        objArray1[44] = (object) ", [ChargeDate] = ";
        object[] objArray18 = objArray1;
        DateTime chargeDate = this.ChargeDate;
        DateTime dateTime = this.ChargeDate;
        string str17 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray18[45] = (object) str17;
        objArray1[46] = (object) ", [ExpendDate] = ";
        object[] objArray19 = objArray1;
        DateTime expendDate = this.ExpendDate;
        dateTime = this.ExpendDate;
        string str18 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray19[47] = (object) str18;
        objArray1[48] = (object) ", [ActiveIP] = ";
        objArray1[49] = this.ActiveIP == null ? (object) "NULL" : (object) ("N'" + this.ActiveIP + "'");
        objArray1[50] = (object) ", [ForbidDate] = ";
        object[] objArray20 = objArray1;
        DateTime forbidDate = this.ForbidDate;
        dateTime = this.ForbidDate;
        string str19 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray20[51] = (object) str19;
        objArray1[52] = (object) ", [Skin] = ";
        objArray1[53] = this.Skin == null ? (object) "NULL" : (object) ("N'" + this.Skin + "'");
        objArray1[54] = (object) ", [Offer] = ";
        object[] objArray21 = objArray1;
        int offer = this.Offer;
        string str20 = "'" + (object) this.Offer + "'";
        objArray21[55] = (object) str20;
        objArray1[56] = (object) ", [IsExist] = ";
        object[] objArray22 = objArray1;
        int num3 = this.IsExist ? 1 : 0;
        string str21 = "N'" + (object) (this.IsExist ? 1 : 0) + "'";
        objArray22[57] = (object) str21;
        objArray1[58] = (object) ", [ReputeOffer] = ";
        object[] objArray23 = objArray1;
        int repute2 = this.Repute;
        string str22 = "'" + (object) this.Repute + "'";
        objArray23[59] = (object) str22;
        objArray1[60] = (object) "Offer, [LastDateSecond] = ";
        object[] objArray24 = objArray1;
        DateTime lastDate2 = this.LastDate;
        dateTime = this.LastDate;
        string str23 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray24[61] = (object) str23;
        objArray1[62] = (object) "Second, [LastDateThird] = ";
        object[] objArray25 = objArray1;
        DateTime lastDate3 = this.LastDate;
        dateTime = this.LastDate;
        string str24 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray25[63] = (object) str24;
        objArray1[64] = (object) "Third, [LoginCount] = ";
        object[] objArray26 = objArray1;
        int loginCount = this.LoginCount;
        string str25 = "'" + (object) this.LoginCount + "'";
        objArray26[65] = (object) str25;
        objArray1[66] = (object) ", [OnlineTime] = ";
        object[] objArray27 = objArray1;
        int onlineTime = this.OnlineTime;
        string str26 = "'" + (object) this.OnlineTime + "'";
        objArray27[67] = (object) str26;
        objArray1[68] = (object) ", [AntiAddiction] = ";
        object[] objArray28 = objArray1;
        int antiAddiction = this.AntiAddiction;
        string str27 = "'" + (object) this.AntiAddiction + "'";
        objArray28[69] = (object) str27;
        objArray1[70] = (object) ", [AntiDate] = ";
        object[] objArray29 = objArray1;
        DateTime antiDate = this.AntiDate;
        dateTime = this.AntiDate;
        string str28 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray29[71] = (object) str28;
        objArray1[72] = (object) ", [RichesOffer] = ";
        object[] objArray30 = objArray1;
        int richesOffer = this.RichesOffer;
        string str29 = "'" + (object) this.RichesOffer + "'";
        objArray30[73] = (object) str29;
        objArray1[74] = (object) ", [RichesRob] = ";
        object[] objArray31 = objArray1;
        int richesRob = this.RichesRob;
        string str30 = "'" + (object) this.RichesRob + "'";
        objArray31[75] = (object) str30;
        objArray1[76] = (object) ", [LastDayGP] = ";
        object[] objArray32 = objArray1;
        int lastDayGp = this.LastDayGP;
        string str31 = "'" + (object) this.LastDayGP + "'";
        objArray32[77] = (object) str31;
        objArray1[78] = (object) ", [AddDayGP] = ";
        object[] objArray33 = objArray1;
        int addDayGp = this.AddDayGP;
        string str32 = "'" + (object) this.AddDayGP + "'";
        objArray33[79] = (object) str32;
        objArray1[80] = (object) ", [LastWeekGP] = ";
        object[] objArray34 = objArray1;
        int lastWeekGp = this.LastWeekGP;
        string str33 = "'" + (object) this.LastWeekGP + "'";
        objArray34[81] = (object) str33;
        objArray1[82] = (object) ", [AddWeekGP] = ";
        object[] objArray35 = objArray1;
        int addWeekGp = this.AddWeekGP;
        string str34 = "'" + (object) this.AddWeekGP + "'";
        objArray35[83] = (object) str34;
        objArray1[84] = (object) ", [LastDayOffer] = ";
        object[] objArray36 = objArray1;
        int lastDayOffer = this.LastDayOffer;
        string str35 = "'" + (object) this.LastDayOffer + "'";
        objArray36[85] = (object) str35;
        objArray1[86] = (object) ", [AddDayOffer] = ";
        object[] objArray37 = objArray1;
        int addDayOffer = this.AddDayOffer;
        string str36 = "'" + (object) this.AddDayOffer + "'";
        objArray37[87] = (object) str36;
        objArray1[88] = (object) ", [LastWeekOffer] = ";
        object[] objArray38 = objArray1;
        int lastWeekOffer = this.LastWeekOffer;
        string str37 = "'" + (object) this.LastWeekOffer + "'";
        objArray38[89] = (object) str37;
        objArray1[90] = (object) ", [AddWeekOffer] = ";
        object[] objArray39 = objArray1;
        int addWeekOffer = this.AddWeekOffer;
        string str38 = "'" + (object) this.AddWeekOffer + "'";
        objArray39[91] = (object) str38;
        objArray1[92] = (object) ", [CheckCount] = ";
        object[] objArray40 = objArray1;
        int checkCount = this.CheckCount;
        string str39 = "'" + (object) this.CheckCount + "'";
        objArray40[93] = (object) str39;
        objArray1[94] = (object) ", [Site] = ";
        objArray1[95] = this.Site == null ? (object) "NULL" : (object) ("N'" + this.Site + "'");
        objArray1[96] = (object) ", [IsMarried] = ";
        object[] objArray41 = objArray1;
        int num4 = this.IsMarried ? 1 : 0;
        string str40 = "N'" + (object) (this.IsMarried ? 1 : 0) + "'";
        objArray41[97] = (object) str40;
        objArray1[98] = (object) ", [SpouseID] = ";
        object[] objArray42 = objArray1;
        int spouseId = this.SpouseID;
        string str41 = "'" + (object) this.SpouseID + "'";
        objArray42[99] = (object) str41;
        objArray1[100] = (object) ", [SpouseName] = ";
        objArray1[101] = this.SpouseName == null ? (object) "NULL" : (object) ("N'" + this.SpouseName + "'");
        objArray1[102] = (object) ", [MarryInfoID] = ";
        object[] objArray43 = objArray1;
        int marryInfoId = this.MarryInfoID;
        string str42 = "'" + (object) this.MarryInfoID + "'";
        objArray43[103] = (object) str42;
        objArray1[104] = (object) ", [DayLoginCount] = ";
        object[] objArray44 = objArray1;
        int dayLoginCount = this.DayLoginCount;
        string str43 = "'" + (object) this.DayLoginCount + "'";
        objArray44[105] = (object) str43;
        objArray1[106] = (object) ", [ForbidReason] = ";
        objArray1[107] = this.ForbidReason == null ? (object) "NULL" : (object) ("N'" + this.ForbidReason + "'");
        objArray1[108] = (object) ", [IsCreatedMarryRoom] = ";
        object[] objArray45 = objArray1;
        int num5 = this.IsCreatedMarryRoom ? 1 : 0;
        string str44 = "N'" + (object) (this.IsCreatedMarryRoom ? 1 : 0) + "'";
        objArray45[109] = (object) str44;
        objArray1[110] = (object) ", [PasswordTwo] = ";
        objArray1[111] = this.Password =CHANGE_ME"NULL" : (object) ("N'" + this.Password + "'");
        objArray1[112] = (object) "Two, [SelfMarryRoomID] = ";
        object[] objArray46 = objArray1;
        int selfMarryRoomId = this.SelfMarryRoomID;
        string str45 = "'" + (object) this.SelfMarryRoomID + "'";
        objArray46[113] = (object) str45;
        objArray1[114] = (object) ", [IsGotRing] = ";
        object[] objArray47 = objArray1;
        int num6 = this.IsGotRing ? 1 : 0;
        string str46 = "N'" + (object) (this.IsGotRing ? 1 : 0) + "'";
        objArray47[115] = (object) str46;
        objArray1[116] = (object) ", [ServerName] = ";
        objArray1[117] = this.ServerName == null ? (object) "NULL" : (object) ("N'" + this.ServerName + "'");
        objArray1[118] = (object) ", [Rename] = ";
        object[] objArray48 = objArray1;
        int num7 = this.Rename ? 1 : 0;
        string str47 = "N'" + (object) (this.Rename ? 1 : 0) + "'";
        objArray48[119] = (object) str47;
        objArray1[120] = (object) ", [Nimbus] = ";
        object[] objArray49 = objArray1;
        int nimbus = this.Nimbus;
        string str48 = "'" + (object) this.Nimbus + "'";
        objArray49[121] = (object) str48;
        objArray1[122] = (object) ", [LastAward] = ";
        object[] objArray50 = objArray1;
        DateTime lastAward = this.LastAward;
        dateTime = this.LastAward;
        string str49 = "'" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray50[123] = (object) str49;
        objArray1[124] = (object) ", [GiftToken] = ";
        object[] objArray51 = objArray1;
        int giftToken = this.GiftToken;
        string str50 = "'" + (object) this.GiftToken + "'";
        objArray51[125] = (object) str50;
        objArray1[126] = (object) ", [PvePermission] = ";
        objArray1[(int) sbyte.MaxValue] = this.PvePermission == null ? (object) "NULL" : (object) ("N'" + this.PvePermission + "'");
        objArray1[128] = (object) " WHERE UserID = '";
        objArray1[129] = (object) this.m_iOldUserID;
        objArray1[130] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int userId = this.UserID;
        return "DELETE FROM [Sys_Users_Detail] WHERE 1=1  AND [UserID] = " + ("'" + (object) this.UserID + "'");
      }
    }
  }
}
