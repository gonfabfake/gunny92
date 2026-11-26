// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Quest_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Quest_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private int m_iQuestID;
    private string m_strTitle;
    private string m_strDetail;
    private string m_strObjective;
    private int m_iNeedMinLevel;
    private int m_iNeedMaxLevel;
    private string m_strPreQuestID;
    private string m_strNextQuestID;
    private int m_iIsOther;
    private bool m_bCanRepeat;
    private int m_iRepeatInterval;
    private int m_iRepeatMax;
    private int m_iRewardGP;
    private int m_iRewardGold;
    private int m_iRewardBindMoney;
    private int m_iRewardOffer;
    private int m_iRewardRiches;
    private int m_iRewardBuffID;
    private int m_iRewardBuffDate;
    private int m_iRewardMoney;
    private double m_Rands;
    private int m_iRandDouble;
    private bool m_bTimeMode;
    private DateTime m_dteStartDate;
    private DateTime m_dteEndDate;
    private int m_iMapID;
    private bool m_bAutoEquip;
    private int m_iOneKeyFinishNeedMoney;
    private string m_strRank;
    private int m_iStarLev;
    private int m_iNotMustCount;
    private int m_iLevel2NeedMoney;
    private int m_iLevel3NeedMoney;
    private int m_iLevel4NeedMoney;
    private int m_iLevel5NeedMoney;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public int QuestID
    {
      get => this.m_iQuestID;
      set => this.m_iQuestID = value;
    }

    public string Title
    {
      get => this.m_strTitle;
      set => this.m_strTitle = value;
    }

    public string Detail
    {
      get => this.m_strDetail;
      set => this.m_strDetail = value;
    }

    public string Objective
    {
      get => this.m_strObjective;
      set => this.m_strObjective = value;
    }

    public int NeedMinLevel
    {
      get => this.m_iNeedMinLevel;
      set => this.m_iNeedMinLevel = value;
    }

    public int NeedMaxLevel
    {
      get => this.m_iNeedMaxLevel;
      set => this.m_iNeedMaxLevel = value;
    }

    public string PreQuestID
    {
      get => this.m_strPreQuestID;
      set => this.m_strPreQuestID = value;
    }

    public string NextQuestID
    {
      get => this.m_strNextQuestID;
      set => this.m_strNextQuestID = value;
    }

    public int IsOther
    {
      get => this.m_iIsOther;
      set => this.m_iIsOther = value;
    }

    public bool CanRepeat
    {
      get => this.m_bCanRepeat;
      set => this.m_bCanRepeat = value;
    }

    public int RepeatInterval
    {
      get => this.m_iRepeatInterval;
      set => this.m_iRepeatInterval = value;
    }

    public int RepeatMax
    {
      get => this.m_iRepeatMax;
      set => this.m_iRepeatMax = value;
    }

    public int RewardGP
    {
      get => this.m_iRewardGP;
      set => this.m_iRewardGP = value;
    }

    public int RewardGold
    {
      get => this.m_iRewardGold;
      set => this.m_iRewardGold = value;
    }

    public int RewardBindMoney
    {
      get => this.m_iRewardBindMoney;
      set => this.m_iRewardBindMoney = value;
    }

    public int RewardOffer
    {
      get => this.m_iRewardOffer;
      set => this.m_iRewardOffer = value;
    }

    public int RewardRiches
    {
      get => this.m_iRewardRiches;
      set => this.m_iRewardRiches = value;
    }

    public int RewardBuffID
    {
      get => this.m_iRewardBuffID;
      set => this.m_iRewardBuffID = value;
    }

    public int RewardBuffDate
    {
      get => this.m_iRewardBuffDate;
      set => this.m_iRewardBuffDate = value;
    }

    public int RewardMoney
    {
      get => this.m_iRewardMoney;
      set => this.m_iRewardMoney = value;
    }

    public double Rands
    {
      get => this.m_Rands;
      set => this.m_Rands = value;
    }

    public int RandDouble
    {
      get => this.m_iRandDouble;
      set => this.m_iRandDouble = value;
    }

    public bool TimeMode
    {
      get => this.m_bTimeMode;
      set => this.m_bTimeMode = value;
    }

    public DateTime StartDate
    {
      get => this.m_dteStartDate;
      set => this.m_dteStartDate = value;
    }

    public DateTime EndDate
    {
      get => this.m_dteEndDate;
      set => this.m_dteEndDate = value;
    }

    public int MapID
    {
      get => this.m_iMapID;
      set => this.m_iMapID = value;
    }

    public bool AutoEquip
    {
      get => this.m_bAutoEquip;
      set => this.m_bAutoEquip = value;
    }

    public int OneKeyFinishNeedMoney
    {
      get => this.m_iOneKeyFinishNeedMoney;
      set => this.m_iOneKeyFinishNeedMoney = value;
    }

    public string Rank
    {
      get => this.m_strRank;
      set => this.m_strRank = value;
    }

    public int StarLev
    {
      get => this.m_iStarLev;
      set => this.m_iStarLev = value;
    }

    public int NotMustCount
    {
      get => this.m_iNotMustCount;
      set => this.m_iNotMustCount = value;
    }

    public int Level2NeedMoney
    {
      get => this.m_iLevel2NeedMoney;
      set => this.m_iLevel2NeedMoney = value;
    }

    public int Level3NeedMoney
    {
      get => this.m_iLevel3NeedMoney;
      set => this.m_iLevel3NeedMoney = value;
    }

    public int Level4NeedMoney
    {
      get => this.m_iLevel4NeedMoney;
      set => this.m_iLevel4NeedMoney = value;
    }

    public int Level5NeedMoney
    {
      get => this.m_iLevel5NeedMoney;
      set => this.m_iLevel5NeedMoney = value;
    }

    public Quest_Info()
    {
    }

    public Quest_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Quest] WHERE 1=1 AND ID=@ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) _ID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_iID = Convert.ToInt32(sqlDataReader[nameof (ID)].ToString());
          if (sqlDataReader[nameof (QuestID)].GetType().Name != "DBNull")
            this.m_iQuestID = Convert.ToInt32(sqlDataReader[nameof (QuestID)].ToString());
          if (sqlDataReader[nameof (Title)].GetType().Name != "DBNull")
            this.m_strTitle = sqlDataReader[nameof (Title)].ToString();
          if (sqlDataReader[nameof (Detail)].GetType().Name != "DBNull")
            this.m_strDetail = sqlDataReader[nameof (Detail)].ToString();
          if (sqlDataReader[nameof (Objective)].GetType().Name != "DBNull")
            this.m_strObjective = sqlDataReader[nameof (Objective)].ToString();
          if (sqlDataReader[nameof (NeedMinLevel)].GetType().Name != "DBNull")
            this.m_iNeedMinLevel = Convert.ToInt32(sqlDataReader[nameof (NeedMinLevel)].ToString());
          if (sqlDataReader[nameof (NeedMaxLevel)].GetType().Name != "DBNull")
            this.m_iNeedMaxLevel = Convert.ToInt32(sqlDataReader[nameof (NeedMaxLevel)].ToString());
          if (sqlDataReader[nameof (PreQuestID)].GetType().Name != "DBNull")
            this.m_strPreQuestID = sqlDataReader[nameof (PreQuestID)].ToString();
          if (sqlDataReader[nameof (NextQuestID)].GetType().Name != "DBNull")
            this.m_strNextQuestID = sqlDataReader[nameof (NextQuestID)].ToString();
          if (sqlDataReader[nameof (IsOther)].GetType().Name != "DBNull")
            this.m_iIsOther = Convert.ToInt32(sqlDataReader[nameof (IsOther)].ToString());
          if (sqlDataReader[nameof (CanRepeat)].GetType().Name != "DBNull")
            this.m_bCanRepeat = (bool) sqlDataReader[nameof (CanRepeat)];
          if (sqlDataReader[nameof (RepeatInterval)].GetType().Name != "DBNull")
            this.m_iRepeatInterval = Convert.ToInt32(sqlDataReader[nameof (RepeatInterval)].ToString());
          if (sqlDataReader[nameof (RepeatMax)].GetType().Name != "DBNull")
            this.m_iRepeatMax = Convert.ToInt32(sqlDataReader[nameof (RepeatMax)].ToString());
          if (sqlDataReader[nameof (RewardGP)].GetType().Name != "DBNull")
            this.m_iRewardGP = Convert.ToInt32(sqlDataReader[nameof (RewardGP)].ToString());
          if (sqlDataReader[nameof (RewardGold)].GetType().Name != "DBNull")
            this.m_iRewardGold = Convert.ToInt32(sqlDataReader[nameof (RewardGold)].ToString());
          if (sqlDataReader[nameof (RewardBindMoney)].GetType().Name != "DBNull")
            this.m_iRewardBindMoney = Convert.ToInt32(sqlDataReader[nameof (RewardBindMoney)].ToString());
          if (sqlDataReader[nameof (RewardOffer)].GetType().Name != "DBNull")
            this.m_iRewardOffer = Convert.ToInt32(sqlDataReader[nameof (RewardOffer)].ToString());
          if (sqlDataReader[nameof (RewardRiches)].GetType().Name != "DBNull")
            this.m_iRewardRiches = Convert.ToInt32(sqlDataReader[nameof (RewardRiches)].ToString());
          if (sqlDataReader[nameof (RewardBuffID)].GetType().Name != "DBNull")
            this.m_iRewardBuffID = Convert.ToInt32(sqlDataReader[nameof (RewardBuffID)].ToString());
          if (sqlDataReader[nameof (RewardBuffDate)].GetType().Name != "DBNull")
            this.m_iRewardBuffDate = Convert.ToInt32(sqlDataReader[nameof (RewardBuffDate)].ToString());
          if (sqlDataReader[nameof (RewardMoney)].GetType().Name != "DBNull")
            this.m_iRewardMoney = Convert.ToInt32(sqlDataReader[nameof (RewardMoney)].ToString());
          if (sqlDataReader[nameof (Rands)].GetType().Name != "DBNull")
            this.m_Rands = Convert.ToDouble(sqlDataReader[nameof (Rands)].ToString());
          if (sqlDataReader[nameof (RandDouble)].GetType().Name != "DBNull")
            this.m_iRandDouble = Convert.ToInt32(sqlDataReader[nameof (RandDouble)].ToString());
          if (sqlDataReader[nameof (TimeMode)].GetType().Name != "DBNull")
            this.m_bTimeMode = (bool) sqlDataReader[nameof (TimeMode)];
          if (sqlDataReader[nameof (StartDate)].GetType().Name != "DBNull")
            this.m_dteStartDate = (DateTime) sqlDataReader[nameof (StartDate)];
          if (sqlDataReader[nameof (EndDate)].GetType().Name != "DBNull")
            this.m_dteEndDate = (DateTime) sqlDataReader[nameof (EndDate)];
          if (sqlDataReader[nameof (MapID)].GetType().Name != "DBNull")
            this.m_iMapID = Convert.ToInt32(sqlDataReader[nameof (MapID)].ToString());
          if (sqlDataReader[nameof (AutoEquip)].GetType().Name != "DBNull")
            this.m_bAutoEquip = (bool) sqlDataReader[nameof (AutoEquip)];
          if (sqlDataReader[nameof (OneKeyFinishNeedMoney)].GetType().Name != "DBNull")
            this.m_iOneKeyFinishNeedMoney = Convert.ToInt32(sqlDataReader[nameof (OneKeyFinishNeedMoney)].ToString());
          if (sqlDataReader[nameof (Rank)].GetType().Name != "DBNull")
            this.m_strRank = sqlDataReader[nameof (Rank)].ToString();
          if (sqlDataReader[nameof (StarLev)].GetType().Name != "DBNull")
            this.m_iStarLev = Convert.ToInt32(sqlDataReader[nameof (StarLev)].ToString());
          if (sqlDataReader[nameof (NotMustCount)].GetType().Name != "DBNull")
            this.m_iNotMustCount = Convert.ToInt32(sqlDataReader[nameof (NotMustCount)].ToString());
          if (sqlDataReader[nameof (Level2NeedMoney)].GetType().Name != "DBNull")
            this.m_iLevel2NeedMoney = Convert.ToInt32(sqlDataReader[nameof (Level2NeedMoney)].ToString());
          if (sqlDataReader[nameof (Level3NeedMoney)].GetType().Name != "DBNull")
            this.m_iLevel3NeedMoney = Convert.ToInt32(sqlDataReader[nameof (Level3NeedMoney)].ToString());
          if (sqlDataReader[nameof (Level4NeedMoney)].GetType().Name != "DBNull")
            this.m_iLevel4NeedMoney = Convert.ToInt32(sqlDataReader[nameof (Level4NeedMoney)].ToString());
          if (sqlDataReader[nameof (Level5NeedMoney)].GetType().Name != "DBNull")
            this.m_iLevel5NeedMoney = Convert.ToInt32(sqlDataReader[nameof (Level5NeedMoney)].ToString());
          this.m_iOldID = this.m_iID;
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
      string cmdText = "INSERT INTO [Quest] ([ID],[QuestID],[Title],[Detail],[Objective],[NeedMinLevel],[NeedMaxLevel],[PreQuestID],[NextQuestID],[IsOther],[CanRepeat],[RepeatInterval],[RepeatMax],[RewardGP],[RewardGold],[RewardBindMoney],[RewardOffer],[RewardRiches],[RewardBuffID],[RewardBuffDate],[RewardMoney],[Rands],[RandDouble],[TimeMode],[StartDate],[EndDate],[MapID],[AutoEquip],[OneKeyFinishNeedMoney],[Rank],[StarLev],[NotMustCount],[Level2NeedMoney],[Level3NeedMoney],[Level4NeedMoney],[Level5NeedMoney])  VALUES (@ID, @QuestID, @Title, @Detail, @Objective, @NeedMinLevel, @NeedMaxLevel, @PreQuestID, @NextQuestID, @IsOther, @CanRepeat, @RepeatInterval, @RepeatMax, @RewardGP, @RewardGold, @RewardBindMoney, @RewardOffer, @RewardRiches, @RewardBuffID, @RewardBuffDate, @RewardMoney, @Rands, @RandDouble, @TimeMode, @StartDate, @EndDate, @MapID, @AutoEquip, @OneKeyFinishNeedMoney, @Rank, @StarLev, @NotMustCount, @Level2NeedMoney, @Level3NeedMoney, @Level4NeedMoney, @Level5NeedMoney);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDetail != null)
          sqlCommand.Parameters.Add("@Detail", SqlDbType.NVarChar).Value = (object) this.m_strDetail;
        else
          sqlCommand.Parameters.Add("@Detail", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strObjective != null)
          sqlCommand.Parameters.Add("@Objective", SqlDbType.NVarChar).Value = (object) this.m_strObjective;
        else
          sqlCommand.Parameters.Add("@Objective", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@NeedMinLevel", SqlDbType.Int).Value = (object) this.m_iNeedMinLevel;
        sqlCommand.Parameters.Add("@NeedMaxLevel", SqlDbType.Int).Value = (object) this.m_iNeedMaxLevel;
        if (this.m_strPreQuestID != null)
          sqlCommand.Parameters.Add("@PreQuestID", SqlDbType.NVarChar).Value = (object) this.m_strPreQuestID;
        else
          sqlCommand.Parameters.Add("@PreQuestID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNextQuestID != null)
          sqlCommand.Parameters.Add("@NextQuestID", SqlDbType.NVarChar).Value = (object) this.m_strNextQuestID;
        else
          sqlCommand.Parameters.Add("@NextQuestID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsOther", SqlDbType.Int).Value = (object) this.m_iIsOther;
        sqlCommand.Parameters.Add("@CanRepeat", SqlDbType.Bit).Value = (object) this.m_bCanRepeat;
        sqlCommand.Parameters.Add("@RepeatInterval", SqlDbType.Int).Value = (object) this.m_iRepeatInterval;
        sqlCommand.Parameters.Add("@RepeatMax", SqlDbType.Int).Value = (object) this.m_iRepeatMax;
        sqlCommand.Parameters.Add("@RewardGP", SqlDbType.Int).Value = (object) this.m_iRewardGP;
        sqlCommand.Parameters.Add("@RewardGold", SqlDbType.Int).Value = (object) this.m_iRewardGold;
        sqlCommand.Parameters.Add("@RewardBindMoney", SqlDbType.Int).Value = (object) this.m_iRewardBindMoney;
        sqlCommand.Parameters.Add("@RewardOffer", SqlDbType.Int).Value = (object) this.m_iRewardOffer;
        sqlCommand.Parameters.Add("@RewardRiches", SqlDbType.Int).Value = (object) this.m_iRewardRiches;
        sqlCommand.Parameters.Add("@RewardBuffID", SqlDbType.Int).Value = (object) this.m_iRewardBuffID;
        sqlCommand.Parameters.Add("@RewardBuffDate", SqlDbType.Int).Value = (object) this.m_iRewardBuffDate;
        sqlCommand.Parameters.Add("@RewardMoney", SqlDbType.Int).Value = (object) this.m_iRewardMoney;
        sqlCommand.Parameters.Add("@Rands", SqlDbType.Decimal).Value = (object) this.m_Rands;
        sqlCommand.Parameters.Add("@RandDouble", SqlDbType.Int).Value = (object) this.m_iRandDouble;
        sqlCommand.Parameters.Add("@TimeMode", SqlDbType.Bit).Value = (object) this.m_bTimeMode;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MapID", SqlDbType.Int).Value = (object) this.m_iMapID;
        sqlCommand.Parameters.Add("@AutoEquip", SqlDbType.Bit).Value = (object) this.m_bAutoEquip;
        sqlCommand.Parameters.Add("@OneKeyFinishNeedMoney", SqlDbType.Int).Value = (object) this.m_iOneKeyFinishNeedMoney;
        if (this.m_strRank != null)
          sqlCommand.Parameters.Add("@Rank", SqlDbType.NVarChar).Value = (object) this.m_strRank;
        else
          sqlCommand.Parameters.Add("@Rank", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@StarLev", SqlDbType.Int).Value = (object) this.m_iStarLev;
        sqlCommand.Parameters.Add("@NotMustCount", SqlDbType.Int).Value = (object) this.m_iNotMustCount;
        sqlCommand.Parameters.Add("@Level2NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel2NeedMoney;
        sqlCommand.Parameters.Add("@Level3NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel3NeedMoney;
        sqlCommand.Parameters.Add("@Level4NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel4NeedMoney;
        sqlCommand.Parameters.Add("@Level5NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel5NeedMoney;
        sqlCommand.ExecuteScalar();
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
      string cmdText = "UPDATE [Quest] SET [ID] = @ID, [QuestID] = @QuestID, [Title] = @Title, [Detail] = @Detail, [Objective] = @Objective, [NeedMinLevel] = @NeedMinLevel, [NeedMaxLevel] = @NeedMaxLevel, [PreQuestID] = @PreQuestID, [NextQuestID] = @NextQuestID, [IsOther] = @IsOther, [CanRepeat] = @CanRepeat, [RepeatInterval] = @RepeatInterval, [RepeatMax] = @RepeatMax, [RewardGP] = @RewardGP, [RewardGold] = @RewardGold, [RewardBindMoney] = @RewardBindMoney, [RewardOffer] = @RewardOffer, [RewardRiches] = @RewardRiches, [RewardBuffID] = @RewardBuffID, [RewardBuffDate] = @RewardBuffDate, [RewardMoney] = @RewardMoney, [Rands] = @Rands, [RandDouble] = @RandDouble, [TimeMode] = @TimeMode, [StartDate] = @StartDate, [EndDate] = @EndDate, [MapID] = @MapID, [AutoEquip] = @AutoEquip, [OneKeyFinishNeedMoney] = @OneKeyFinishNeedMoney, [Rank] = @Rank, [StarLev] = @StarLev, [NotMustCount] = @NotMustCount, [Level2NeedMoney] = @Level2NeedMoney, [Level3NeedMoney] = @Level3NeedMoney, [Level4NeedMoney] = @Level4NeedMoney, [Level5NeedMoney] = @Level5NeedMoney WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDetail != null)
          sqlCommand.Parameters.Add("@Detail", SqlDbType.NVarChar).Value = (object) this.m_strDetail;
        else
          sqlCommand.Parameters.Add("@Detail", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strObjective != null)
          sqlCommand.Parameters.Add("@Objective", SqlDbType.NVarChar).Value = (object) this.m_strObjective;
        else
          sqlCommand.Parameters.Add("@Objective", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@NeedMinLevel", SqlDbType.Int).Value = (object) this.m_iNeedMinLevel;
        sqlCommand.Parameters.Add("@NeedMaxLevel", SqlDbType.Int).Value = (object) this.m_iNeedMaxLevel;
        if (this.m_strPreQuestID != null)
          sqlCommand.Parameters.Add("@PreQuestID", SqlDbType.NVarChar).Value = (object) this.m_strPreQuestID;
        else
          sqlCommand.Parameters.Add("@PreQuestID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNextQuestID != null)
          sqlCommand.Parameters.Add("@NextQuestID", SqlDbType.NVarChar).Value = (object) this.m_strNextQuestID;
        else
          sqlCommand.Parameters.Add("@NextQuestID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsOther", SqlDbType.Int).Value = (object) this.m_iIsOther;
        sqlCommand.Parameters.Add("@CanRepeat", SqlDbType.Bit).Value = (object) this.m_bCanRepeat;
        sqlCommand.Parameters.Add("@RepeatInterval", SqlDbType.Int).Value = (object) this.m_iRepeatInterval;
        sqlCommand.Parameters.Add("@RepeatMax", SqlDbType.Int).Value = (object) this.m_iRepeatMax;
        sqlCommand.Parameters.Add("@RewardGP", SqlDbType.Int).Value = (object) this.m_iRewardGP;
        sqlCommand.Parameters.Add("@RewardGold", SqlDbType.Int).Value = (object) this.m_iRewardGold;
        sqlCommand.Parameters.Add("@RewardBindMoney", SqlDbType.Int).Value = (object) this.m_iRewardBindMoney;
        sqlCommand.Parameters.Add("@RewardOffer", SqlDbType.Int).Value = (object) this.m_iRewardOffer;
        sqlCommand.Parameters.Add("@RewardRiches", SqlDbType.Int).Value = (object) this.m_iRewardRiches;
        sqlCommand.Parameters.Add("@RewardBuffID", SqlDbType.Int).Value = (object) this.m_iRewardBuffID;
        sqlCommand.Parameters.Add("@RewardBuffDate", SqlDbType.Int).Value = (object) this.m_iRewardBuffDate;
        sqlCommand.Parameters.Add("@RewardMoney", SqlDbType.Int).Value = (object) this.m_iRewardMoney;
        sqlCommand.Parameters.Add("@Rands", SqlDbType.Decimal).Value = (object) this.m_Rands;
        sqlCommand.Parameters.Add("@RandDouble", SqlDbType.Int).Value = (object) this.m_iRandDouble;
        sqlCommand.Parameters.Add("@TimeMode", SqlDbType.Bit).Value = (object) this.m_bTimeMode;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MapID", SqlDbType.Int).Value = (object) this.m_iMapID;
        sqlCommand.Parameters.Add("@AutoEquip", SqlDbType.Bit).Value = (object) this.m_bAutoEquip;
        sqlCommand.Parameters.Add("@OneKeyFinishNeedMoney", SqlDbType.Int).Value = (object) this.m_iOneKeyFinishNeedMoney;
        if (this.m_strRank != null)
          sqlCommand.Parameters.Add("@Rank", SqlDbType.NVarChar).Value = (object) this.m_strRank;
        else
          sqlCommand.Parameters.Add("@Rank", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@StarLev", SqlDbType.Int).Value = (object) this.m_iStarLev;
        sqlCommand.Parameters.Add("@NotMustCount", SqlDbType.Int).Value = (object) this.m_iNotMustCount;
        sqlCommand.Parameters.Add("@Level2NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel2NeedMoney;
        sqlCommand.Parameters.Add("@Level3NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel3NeedMoney;
        sqlCommand.Parameters.Add("@Level4NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel4NeedMoney;
        sqlCommand.Parameters.Add("@Level5NeedMoney", SqlDbType.Int).Value = (object) this.m_iLevel5NeedMoney;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_30;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_30;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_30:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Quest] WHERE 1=1  AND [ID] = @ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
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
        string[] strArray1 = new string[52];
        strArray1[0] = "INSERT INTO [Quest] ([ID],[QuestID],[Title],[Detail],[Objective],[NeedMinLevel],[NeedMaxLevel],[PreQuestID],[NextQuestID],[IsOther],[CanRepeat],[RepeatInterval],[RepeatMax],[RewardGP],[RewardGold],[RewardBindMoney],[RewardOffer],[RewardRiches],[RewardBuffID],[RewardBuffDate],[RewardMoney],[Rands],[RandDouble],[TimeMode],[StartDate],[EndDate])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int questId = this.QuestID;
        string str2 = "'" + (object) this.QuestID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        strArray1[5] = this.Title == null ? "NULL" : "N'" + this.Title + "'";
        strArray1[6] = ", ";
        strArray1[7] = this.Detail == null ? "NULL" : "N'" + this.Detail + "'";
        strArray1[8] = ", ";
        strArray1[9] = this.Objective == null ? "NULL" : "N'" + this.Objective + "'";
        strArray1[10] = ", ";
        string[] strArray4 = strArray1;
        int needMinLevel = this.NeedMinLevel;
        string str3 = "'" + (object) this.NeedMinLevel + "'";
        strArray4[11] = str3;
        strArray1[12] = ", ";
        string[] strArray5 = strArray1;
        int needMaxLevel = this.NeedMaxLevel;
        string str4 = "'" + (object) this.NeedMaxLevel + "'";
        strArray5[13] = str4;
        strArray1[14] = ", ";
        strArray1[15] = this.PreQuestID == null ? "NULL" : "N'" + this.PreQuestID + "'";
        strArray1[16] = ", ";
        strArray1[17] = this.NextQuestID == null ? "NULL" : "N'" + this.NextQuestID + "'";
        strArray1[18] = ", ";
        string[] strArray6 = strArray1;
        int isOther = this.IsOther;
        string str5 = "'" + (object) this.IsOther + "'";
        strArray6[19] = str5;
        strArray1[20] = ", ";
        string[] strArray7 = strArray1;
        int num1 = this.CanRepeat ? 1 : 0;
        string str6 = "N'" + (object) (this.CanRepeat ? 1 : 0) + "'";
        strArray7[21] = str6;
        strArray1[22] = ", ";
        string[] strArray8 = strArray1;
        int repeatInterval = this.RepeatInterval;
        string str7 = "'" + (object) this.RepeatInterval + "'";
        strArray8[23] = str7;
        strArray1[24] = ", ";
        string[] strArray9 = strArray1;
        int repeatMax = this.RepeatMax;
        string str8 = "'" + (object) this.RepeatMax + "'";
        strArray9[25] = str8;
        strArray1[26] = ", ";
        string[] strArray10 = strArray1;
        int rewardGp = this.RewardGP;
        string str9 = "'" + (object) this.RewardGP + "'";
        strArray10[27] = str9;
        strArray1[28] = ", ";
        string[] strArray11 = strArray1;
        int rewardGold = this.RewardGold;
        string str10 = "'" + (object) this.RewardGold + "'";
        strArray11[29] = str10;
        strArray1[30] = ", ";
        string[] strArray12 = strArray1;
        int rewardBindMoney = this.RewardBindMoney;
        string str11 = "'" + (object) this.RewardBindMoney + "'";
        strArray12[31] = str11;
        strArray1[32] = ", ";
        string[] strArray13 = strArray1;
        int rewardOffer = this.RewardOffer;
        string str12 = "'" + (object) this.RewardOffer + "'";
        strArray13[33] = str12;
        strArray1[34] = ", ";
        string[] strArray14 = strArray1;
        int rewardRiches = this.RewardRiches;
        string str13 = "'" + (object) this.RewardRiches + "'";
        strArray14[35] = str13;
        strArray1[36] = ", ";
        string[] strArray15 = strArray1;
        int rewardBuffId = this.RewardBuffID;
        string str14 = "'" + (object) this.RewardBuffID + "'";
        strArray15[37] = str14;
        strArray1[38] = ", ";
        string[] strArray16 = strArray1;
        int rewardBuffDate = this.RewardBuffDate;
        string str15 = "'" + (object) this.RewardBuffDate + "'";
        strArray16[39] = str15;
        strArray1[40] = ", ";
        string[] strArray17 = strArray1;
        int rewardMoney = this.RewardMoney;
        string str16 = "'" + (object) this.RewardMoney + "'";
        strArray17[41] = str16;
        strArray1[42] = ", ";
        string[] strArray18 = strArray1;
        double rands = this.Rands;
        string str17 = "'" + (object) this.Rands + "'";
        strArray18[43] = str17;
        strArray1[44] = ", ";
        string[] strArray19 = strArray1;
        int randDouble = this.RandDouble;
        string str18 = "'" + (object) this.RandDouble + "'";
        strArray19[45] = str18;
        strArray1[46] = ", ";
        string[] strArray20 = strArray1;
        int num2 = this.TimeMode ? 1 : 0;
        string str19 = "N'" + (object) (this.TimeMode ? 1 : 0) + "'";
        strArray20[47] = str19;
        strArray1[48] = ", ";
        string[] strArray21 = strArray1;
        DateTime startDate = this.StartDate;
        string str20 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray21[49] = str20;
        strArray1[50] = ", ";
        string[] strArray22 = strArray1;
        DateTime endDate = this.EndDate;
        string str21 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "')";
        strArray22[51] = str21;
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[75];
        objArray1[0] = (object) "UPDATE [Quest] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [QuestID] = ";
        object[] objArray3 = objArray1;
        int questId = this.QuestID;
        string str2 = "'" + (object) this.QuestID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Title] = ";
        objArray1[5] = this.Title == null ? (object) "NULL" : (object) ("N'" + this.Title + "'");
        objArray1[6] = (object) ", [Detail] = ";
        objArray1[7] = this.Detail == null ? (object) "NULL" : (object) ("N'" + this.Detail + "'");
        objArray1[8] = (object) ", [Objective] = ";
        objArray1[9] = this.Objective == null ? (object) "NULL" : (object) ("N'" + this.Objective + "'");
        objArray1[10] = (object) ", [NeedMinLevel] = ";
        object[] objArray4 = objArray1;
        int needMinLevel = this.NeedMinLevel;
        string str3 = "'" + (object) this.NeedMinLevel + "'";
        objArray4[11] = (object) str3;
        objArray1[12] = (object) ", [NeedMaxLevel] = ";
        object[] objArray5 = objArray1;
        int needMaxLevel = this.NeedMaxLevel;
        string str4 = "'" + (object) this.NeedMaxLevel + "'";
        objArray5[13] = (object) str4;
        objArray1[14] = (object) ", [PreQuestID] = ";
        objArray1[15] = this.PreQuestID == null ? (object) "NULL" : (object) ("N'" + this.PreQuestID + "'");
        objArray1[16] = (object) ", [NextQuestID] = ";
        objArray1[17] = this.NextQuestID == null ? (object) "NULL" : (object) ("N'" + this.NextQuestID + "'");
        objArray1[18] = (object) ", [IsOther] = ";
        object[] objArray6 = objArray1;
        int isOther = this.IsOther;
        string str5 = "'" + (object) this.IsOther + "'";
        objArray6[19] = (object) str5;
        objArray1[20] = (object) ", [CanRepeat] = ";
        object[] objArray7 = objArray1;
        int num1 = this.CanRepeat ? 1 : 0;
        string str6 = "N'" + (object) (this.CanRepeat ? 1 : 0) + "'";
        objArray7[21] = (object) str6;
        objArray1[22] = (object) ", [RepeatInterval] = ";
        object[] objArray8 = objArray1;
        int repeatInterval = this.RepeatInterval;
        string str7 = "'" + (object) this.RepeatInterval + "'";
        objArray8[23] = (object) str7;
        objArray1[24] = (object) ", [RepeatMax] = ";
        object[] objArray9 = objArray1;
        int repeatMax = this.RepeatMax;
        string str8 = "'" + (object) this.RepeatMax + "'";
        objArray9[25] = (object) str8;
        objArray1[26] = (object) ", [RewardGP] = ";
        object[] objArray10 = objArray1;
        int rewardGp = this.RewardGP;
        string str9 = "'" + (object) this.RewardGP + "'";
        objArray10[27] = (object) str9;
        objArray1[28] = (object) ", [RewardGold] = ";
        object[] objArray11 = objArray1;
        int rewardGold = this.RewardGold;
        string str10 = "'" + (object) this.RewardGold + "'";
        objArray11[29] = (object) str10;
        objArray1[30] = (object) ", [RewardBindMoney] = ";
        object[] objArray12 = objArray1;
        int rewardBindMoney = this.RewardBindMoney;
        string str11 = "'" + (object) this.RewardBindMoney + "'";
        objArray12[31] = (object) str11;
        objArray1[32] = (object) ", [RewardOffer] = ";
        object[] objArray13 = objArray1;
        int rewardOffer = this.RewardOffer;
        string str12 = "'" + (object) this.RewardOffer + "'";
        objArray13[33] = (object) str12;
        objArray1[34] = (object) ", [RewardRiches] = ";
        object[] objArray14 = objArray1;
        int rewardRiches = this.RewardRiches;
        string str13 = "'" + (object) this.RewardRiches + "'";
        objArray14[35] = (object) str13;
        objArray1[36] = (object) ", [RewardBuffID] = ";
        object[] objArray15 = objArray1;
        int rewardBuffId = this.RewardBuffID;
        string str14 = "'" + (object) this.RewardBuffID + "'";
        objArray15[37] = (object) str14;
        objArray1[38] = (object) ", [RewardBuffDate] = ";
        object[] objArray16 = objArray1;
        int rewardBuffDate = this.RewardBuffDate;
        string str15 = "'" + (object) this.RewardBuffDate + "'";
        objArray16[39] = (object) str15;
        objArray1[40] = (object) ", [RewardMoney] = ";
        object[] objArray17 = objArray1;
        int rewardMoney = this.RewardMoney;
        string str16 = "'" + (object) this.RewardMoney + "'";
        objArray17[41] = (object) str16;
        objArray1[42] = (object) ", [Rands] = ";
        object[] objArray18 = objArray1;
        double rands = this.Rands;
        string str17 = "'" + (object) this.Rands + "'";
        objArray18[43] = (object) str17;
        objArray1[44] = (object) ", [RandDouble] = ";
        object[] objArray19 = objArray1;
        int randDouble = this.RandDouble;
        string str18 = "'" + (object) this.RandDouble + "'";
        objArray19[45] = (object) str18;
        objArray1[46] = (object) ", [TimeMode] = ";
        object[] objArray20 = objArray1;
        int num2 = this.TimeMode ? 1 : 0;
        string str19 = "N'" + (object) (this.TimeMode ? 1 : 0) + "'";
        objArray20[47] = (object) str19;
        objArray1[48] = (object) ", [StartDate] = ";
        object[] objArray21 = objArray1;
        DateTime startDate = this.StartDate;
        string str20 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray21[49] = (object) str20;
        objArray1[50] = (object) ", [EndDate] = ";
        object[] objArray22 = objArray1;
        DateTime endDate = this.EndDate;
        string str21 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray22[51] = (object) str21;
        objArray1[52] = (object) ", [MapID] = ";
        object[] objArray23 = objArray1;
        int mapId = this.MapID;
        string str22 = "'" + (object) this.MapID + "'";
        objArray23[53] = (object) str22;
        objArray1[54] = (object) ", [AutoEquip] = ";
        object[] objArray24 = objArray1;
        int num3 = this.AutoEquip ? 1 : 0;
        string str23 = "N'" + (object) (this.AutoEquip ? 1 : 0) + "'";
        objArray24[55] = (object) str23;
        objArray1[56] = (object) ", [OneKeyFinishNeedMoney] = ";
        object[] objArray25 = objArray1;
        int keyFinishNeedMoney = this.OneKeyFinishNeedMoney;
        string str24 = "'" + (object) this.OneKeyFinishNeedMoney + "'";
        objArray25[57] = (object) str24;
        objArray1[58] = (object) ", [Rank] = ";
        objArray1[59] = this.Rank == null ? (object) "NULL" : (object) ("N'" + this.Rank + "'");
        objArray1[60] = (object) ", [StarLev] = ";
        object[] objArray26 = objArray1;
        int starLev = this.StarLev;
        string str25 = "'" + (object) this.StarLev + "'";
        objArray26[61] = (object) str25;
        objArray1[62] = (object) ", [NotMustCount] = ";
        object[] objArray27 = objArray1;
        int notMustCount = this.NotMustCount;
        string str26 = "'" + (object) this.NotMustCount + "'";
        objArray27[63] = (object) str26;
        objArray1[64] = (object) ", [Level2NeedMoney] = ";
        object[] objArray28 = objArray1;
        int level2NeedMoney = this.Level2NeedMoney;
        string str27 = "'" + (object) this.Level2NeedMoney + "'";
        objArray28[65] = (object) str27;
        objArray1[66] = (object) ", [Level3NeedMoney] = ";
        object[] objArray29 = objArray1;
        int level3NeedMoney = this.Level3NeedMoney;
        string str28 = "'" + (object) this.Level3NeedMoney + "'";
        objArray29[67] = (object) str28;
        objArray1[68] = (object) ", [Level4NeedMoney] = ";
        object[] objArray30 = objArray1;
        int level4NeedMoney = this.Level4NeedMoney;
        string str29 = "'" + (object) this.Level4NeedMoney + "'";
        objArray30[69] = (object) str29;
        objArray1[70] = (object) ", [Level5NeedMoney] = ";
        object[] objArray31 = objArray1;
        int level5NeedMoney = this.Level5NeedMoney;
        string str30 = "'" + (object) this.Level5NeedMoney + "'";
        objArray31[71] = (object) str30;
        objArray1[72] = (object) " WHERE ID = '";
        objArray1[73] = (object) this.m_iOldID;
        objArray1[74] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Quest] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
