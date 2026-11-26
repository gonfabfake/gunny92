// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Quest_Data
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Quest_Data
  {
    public static DataTable GetList() => new ConnectDataBase(ConnectDataBase.ConnectionString).Query("SELECT * FROM [Quest]");

    public static DataTable GetListByID(int iID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE ID=@ID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) iID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByQuestID(int iQuestID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE QuestID=@QuestID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) iQuestID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByTitle(string strTitle)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Title=@Title";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) strTitle;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByDetail(string strDetail)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Detail=@Detail";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Detail", SqlDbType.NVarChar).Value = (object) strDetail;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByObjective(string strObjective)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Objective=@Objective";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Objective", SqlDbType.NVarChar).Value = (object) strObjective;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByNeedMinLevel(int iNeedMinLevel)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE NeedMinLevel=@NeedMinLevel";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NeedMinLevel", SqlDbType.Int).Value = (object) iNeedMinLevel;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByNeedMaxLevel(int iNeedMaxLevel)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE NeedMaxLevel=@NeedMaxLevel";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NeedMaxLevel", SqlDbType.Int).Value = (object) iNeedMaxLevel;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByPreQuestID(string strPreQuestID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE PreQuestID=@PreQuestID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@PreQuestID", SqlDbType.NVarChar).Value = (object) strPreQuestID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByNextQuestID(string strNextQuestID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE NextQuestID=@NextQuestID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NextQuestID", SqlDbType.NVarChar).Value = (object) strNextQuestID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByIsOther(int iIsOther)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE IsOther=@IsOther";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@IsOther", SqlDbType.Int).Value = (object) iIsOther;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByCanRepeat(bool bCanRepeat)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE CanRepeat=@CanRepeat";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CanRepeat", SqlDbType.Bit).Value = (object) bCanRepeat;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRepeatInterval(int iRepeatInterval)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RepeatInterval=@RepeatInterval";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RepeatInterval", SqlDbType.Int).Value = (object) iRepeatInterval;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRepeatMax(int iRepeatMax)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RepeatMax=@RepeatMax";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RepeatMax", SqlDbType.Int).Value = (object) iRepeatMax;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardGP(int iRewardGP)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardGP=@RewardGP";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardGP", SqlDbType.Int).Value = (object) iRewardGP;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardGold(int iRewardGold)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardGold=@RewardGold";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardGold", SqlDbType.Int).Value = (object) iRewardGold;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardBindMoney(int iRewardBindMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardBindMoney=@RewardBindMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardBindMoney", SqlDbType.Int).Value = (object) iRewardBindMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardOffer(int iRewardOffer)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardOffer=@RewardOffer";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardOffer", SqlDbType.Int).Value = (object) iRewardOffer;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardRiches(int iRewardRiches)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardRiches=@RewardRiches";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardRiches", SqlDbType.Int).Value = (object) iRewardRiches;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardBuffID(int iRewardBuffID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardBuffID=@RewardBuffID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardBuffID", SqlDbType.Int).Value = (object) iRewardBuffID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardBuffDate(int iRewardBuffDate)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardBuffDate=@RewardBuffDate";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardBuffDate", SqlDbType.Int).Value = (object) iRewardBuffDate;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRewardMoney(int iRewardMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RewardMoney=@RewardMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RewardMoney", SqlDbType.Int).Value = (object) iRewardMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRands(double Rands)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Rands=@Rands";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Rands", SqlDbType.Decimal).Value = (object) Rands;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRandDouble(int iRandDouble)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE RandDouble=@RandDouble";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@RandDouble", SqlDbType.Int).Value = (object) iRandDouble;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByTimeMode(bool bTimeMode)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE TimeMode=@TimeMode";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@TimeMode", SqlDbType.Bit).Value = (object) bTimeMode;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByStartDate(DateTime dteStartDate)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE StartDate=@StartDate";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) dteStartDate;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByEndDate(DateTime dteEndDate)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE EndDate=@EndDate";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) dteEndDate;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByMapID(int iMapID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE MapID=@MapID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@MapID", SqlDbType.Int).Value = (object) iMapID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByAutoEquip(bool bAutoEquip)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE AutoEquip=@AutoEquip";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AutoEquip", SqlDbType.Bit).Value = (object) bAutoEquip;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByOneKeyFinishNeedMoney(int iOneKeyFinishNeedMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE OneKeyFinishNeedMoney=@OneKeyFinishNeedMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@OneKeyFinishNeedMoney", SqlDbType.Int).Value = (object) iOneKeyFinishNeedMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByRank(string strRank)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Rank=@Rank";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Rank", SqlDbType.NVarChar).Value = (object) strRank;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByStarLev(int iStarLev)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE StarLev=@StarLev";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@StarLev", SqlDbType.Int).Value = (object) iStarLev;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByNotMustCount(int iNotMustCount)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE NotMustCount=@NotMustCount";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NotMustCount", SqlDbType.Int).Value = (object) iNotMustCount;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByLevel2NeedMoney(int iLevel2NeedMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Level2NeedMoney=@Level2NeedMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Level2NeedMoney", SqlDbType.Int).Value = (object) iLevel2NeedMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByLevel3NeedMoney(int iLevel3NeedMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Level3NeedMoney=@Level3NeedMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Level3NeedMoney", SqlDbType.Int).Value = (object) iLevel3NeedMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByLevel4NeedMoney(int iLevel4NeedMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Level4NeedMoney=@Level4NeedMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Level4NeedMoney", SqlDbType.Int).Value = (object) iLevel4NeedMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByLevel5NeedMoney(int iLevel5NeedMoney)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Quest] WHERE Level5NeedMoney=@Level5NeedMoney";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Level5NeedMoney", SqlDbType.Int).Value = (object) iLevel5NeedMoney;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }
  }
}
