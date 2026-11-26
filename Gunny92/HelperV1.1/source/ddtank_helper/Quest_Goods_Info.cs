// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Quest_Goods_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Quest_Goods_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iQuestID;
    private int m_iRewardItemID;
    private bool m_bIsSelect;
    private int m_iRewardItemValid;
    private int m_iRewardItemCount1;
    private int m_iRewardItemCount2;
    private int m_iRewardItemCount3;
    private int m_iRewardItemCount4;
    private int m_iRewardItemCount5;
    private int m_iStrengthenLevel;
    private int m_iAttackCompose;
    private int m_iDefendCompose;
    private int m_iAgilityCompose;
    private int m_iLuckCompose;
    private bool m_bIsCount;
    private bool m_bIsBind;
    private int m_iOldQuestID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int QuestID
    {
      get => this.m_iQuestID;
      set => this.m_iQuestID = value;
    }

    public int RewardItemID
    {
      get => this.m_iRewardItemID;
      set => this.m_iRewardItemID = value;
    }

    public bool IsSelect
    {
      get => this.m_bIsSelect;
      set => this.m_bIsSelect = value;
    }

    public int RewardItemValid
    {
      get => this.m_iRewardItemValid;
      set => this.m_iRewardItemValid = value;
    }

    public int RewardItemCount1
    {
      get => this.m_iRewardItemCount1;
      set => this.m_iRewardItemCount1 = value;
    }

    public int RewardItemCount2
    {
      get => this.m_iRewardItemCount2;
      set => this.m_iRewardItemCount2 = value;
    }

    public int RewardItemCount3
    {
      get => this.m_iRewardItemCount3;
      set => this.m_iRewardItemCount3 = value;
    }

    public int RewardItemCount4
    {
      get => this.m_iRewardItemCount4;
      set => this.m_iRewardItemCount4 = value;
    }

    public int RewardItemCount5
    {
      get => this.m_iRewardItemCount5;
      set => this.m_iRewardItemCount5 = value;
    }

    public int StrengthenLevel
    {
      get => this.m_iStrengthenLevel;
      set => this.m_iStrengthenLevel = value;
    }

    public int AttackCompose
    {
      get => this.m_iAttackCompose;
      set => this.m_iAttackCompose = value;
    }

    public int DefendCompose
    {
      get => this.m_iDefendCompose;
      set => this.m_iDefendCompose = value;
    }

    public int AgilityCompose
    {
      get => this.m_iAgilityCompose;
      set => this.m_iAgilityCompose = value;
    }

    public int LuckCompose
    {
      get => this.m_iLuckCompose;
      set => this.m_iLuckCompose = value;
    }

    public bool IsCount
    {
      get => this.m_bIsCount;
      set => this.m_bIsCount = value;
    }

    public bool IsBind
    {
      get => this.m_bIsBind;
      set => this.m_bIsBind = value;
    }

    public Quest_Goods_Info()
    {
    }

    public Quest_Goods_Info(int _QuestID)
    {
      string cmdText = "SELECT * FROM [Quest_Goods] WHERE 1=1 AND QuestID=@QuestID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) _QuestID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (QuestID)].GetType().Name != "DBNull")
            this.m_iQuestID = Convert.ToInt32(sqlDataReader[nameof (QuestID)].ToString());
          if (sqlDataReader[nameof (RewardItemID)].GetType().Name != "DBNull")
            this.m_iRewardItemID = Convert.ToInt32(sqlDataReader[nameof (RewardItemID)].ToString());
          if (sqlDataReader[nameof (IsSelect)].GetType().Name != "DBNull")
            this.m_bIsSelect = (bool) sqlDataReader[nameof (IsSelect)];
          if (sqlDataReader[nameof (RewardItemValid)].GetType().Name != "DBNull")
            this.m_iRewardItemValid = Convert.ToInt32(sqlDataReader[nameof (RewardItemValid)].ToString());
          if (sqlDataReader[nameof (RewardItemCount1)].GetType().Name != "DBNull")
            this.m_iRewardItemCount1 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount1)].ToString());
          if (sqlDataReader[nameof (RewardItemCount2)].GetType().Name != "DBNull")
            this.m_iRewardItemCount2 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount2)].ToString());
          if (sqlDataReader[nameof (RewardItemCount3)].GetType().Name != "DBNull")
            this.m_iRewardItemCount3 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount3)].ToString());
          if (sqlDataReader[nameof (RewardItemCount4)].GetType().Name != "DBNull")
            this.m_iRewardItemCount4 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount4)].ToString());
          if (sqlDataReader[nameof (RewardItemCount5)].GetType().Name != "DBNull")
            this.m_iRewardItemCount5 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount5)].ToString());
          if (sqlDataReader[nameof (StrengthenLevel)].GetType().Name != "DBNull")
            this.m_iStrengthenLevel = Convert.ToInt32(sqlDataReader[nameof (StrengthenLevel)].ToString());
          if (sqlDataReader[nameof (AttackCompose)].GetType().Name != "DBNull")
            this.m_iAttackCompose = Convert.ToInt32(sqlDataReader[nameof (AttackCompose)].ToString());
          if (sqlDataReader[nameof (DefendCompose)].GetType().Name != "DBNull")
            this.m_iDefendCompose = Convert.ToInt32(sqlDataReader[nameof (DefendCompose)].ToString());
          if (sqlDataReader[nameof (AgilityCompose)].GetType().Name != "DBNull")
            this.m_iAgilityCompose = Convert.ToInt32(sqlDataReader[nameof (AgilityCompose)].ToString());
          if (sqlDataReader[nameof (LuckCompose)].GetType().Name != "DBNull")
            this.m_iLuckCompose = Convert.ToInt32(sqlDataReader[nameof (LuckCompose)].ToString());
          if (sqlDataReader[nameof (IsCount)].GetType().Name != "DBNull")
            this.m_bIsCount = (bool) sqlDataReader[nameof (IsCount)];
          if (sqlDataReader[nameof (IsBind)].GetType().Name != "DBNull")
            this.m_bIsBind = (bool) sqlDataReader[nameof (IsBind)];
          this.m_iOldQuestID = this.m_iQuestID;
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

    public Quest_Goods_Info(int _ItemID, int _QuestID)
    {
      string cmdText = "SELECT * FROM [Quest_Goods] WHERE 1=1 AND QuestID=@QuestID and RewardItemID = @RewardItemID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) _QuestID;
        sqlCommand.Parameters.Add("@RewardItemID", SqlDbType.Int).Value = (object) _ItemID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (QuestID)].GetType().Name != "DBNull")
            this.m_iQuestID = Convert.ToInt32(sqlDataReader[nameof (QuestID)].ToString());
          if (sqlDataReader[nameof (RewardItemID)].GetType().Name != "DBNull")
            this.m_iRewardItemID = Convert.ToInt32(sqlDataReader[nameof (RewardItemID)].ToString());
          if (sqlDataReader[nameof (IsSelect)].GetType().Name != "DBNull")
            this.m_bIsSelect = (bool) sqlDataReader[nameof (IsSelect)];
          if (sqlDataReader[nameof (RewardItemValid)].GetType().Name != "DBNull")
            this.m_iRewardItemValid = Convert.ToInt32(sqlDataReader[nameof (RewardItemValid)].ToString());
          if (sqlDataReader[nameof (RewardItemCount1)].GetType().Name != "DBNull")
            this.m_iRewardItemCount1 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount1)].ToString());
          if (sqlDataReader[nameof (RewardItemCount2)].GetType().Name != "DBNull")
            this.m_iRewardItemCount2 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount2)].ToString());
          if (sqlDataReader[nameof (RewardItemCount3)].GetType().Name != "DBNull")
            this.m_iRewardItemCount3 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount3)].ToString());
          if (sqlDataReader[nameof (RewardItemCount4)].GetType().Name != "DBNull")
            this.m_iRewardItemCount4 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount4)].ToString());
          if (sqlDataReader[nameof (RewardItemCount5)].GetType().Name != "DBNull")
            this.m_iRewardItemCount5 = Convert.ToInt32(sqlDataReader[nameof (RewardItemCount5)].ToString());
          if (sqlDataReader[nameof (StrengthenLevel)].GetType().Name != "DBNull")
            this.m_iStrengthenLevel = Convert.ToInt32(sqlDataReader[nameof (StrengthenLevel)].ToString());
          if (sqlDataReader[nameof (AttackCompose)].GetType().Name != "DBNull")
            this.m_iAttackCompose = Convert.ToInt32(sqlDataReader[nameof (AttackCompose)].ToString());
          if (sqlDataReader[nameof (DefendCompose)].GetType().Name != "DBNull")
            this.m_iDefendCompose = Convert.ToInt32(sqlDataReader[nameof (DefendCompose)].ToString());
          if (sqlDataReader[nameof (AgilityCompose)].GetType().Name != "DBNull")
            this.m_iAgilityCompose = Convert.ToInt32(sqlDataReader[nameof (AgilityCompose)].ToString());
          if (sqlDataReader[nameof (LuckCompose)].GetType().Name != "DBNull")
            this.m_iLuckCompose = Convert.ToInt32(sqlDataReader[nameof (LuckCompose)].ToString());
          if (sqlDataReader[nameof (IsCount)].GetType().Name != "DBNull")
            this.m_bIsCount = (bool) sqlDataReader[nameof (IsCount)];
          if (sqlDataReader[nameof (IsBind)].GetType().Name != "DBNull")
            this.m_bIsBind = (bool) sqlDataReader[nameof (IsBind)];
          this.m_iOldQuestID = this.m_iQuestID;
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
      string cmdText = "INSERT INTO [Quest_Goods] ([QuestID],[RewardItemID],[IsSelect],[RewardItemValid],[RewardItemCount1],[RewardItemCount2],[RewardItemCount3],[RewardItemCount4],[RewardItemCount5],[StrengthenLevel],[AttackCompose],[DefendCompose],[AgilityCompose],[LuckCompose],[IsCount],[IsBind])  VALUES (@QuestID, @RewardItemID, @IsSelect, @RewardItemValid, @RewardItemCount1, @RewardItemCount2, @RewardItemCount3, @RewardItemCount4, @RewardItemCount5, @StrengthenLevel, @AttackCompose, @DefendCompose, @AgilityCompose, @LuckCompose, @IsCount, @IsBind);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        sqlCommand.Parameters.Add("@RewardItemID", SqlDbType.Int).Value = (object) this.m_iRewardItemID;
        sqlCommand.Parameters.Add("@IsSelect", SqlDbType.Bit).Value = (object) this.m_bIsSelect;
        sqlCommand.Parameters.Add("@RewardItemValid", SqlDbType.Int).Value = (object) this.m_iRewardItemValid;
        sqlCommand.Parameters.Add("@RewardItemCount1", SqlDbType.Int).Value = (object) this.m_iRewardItemCount1;
        sqlCommand.Parameters.Add("@RewardItemCount2", SqlDbType.Int).Value = (object) this.m_iRewardItemCount2;
        sqlCommand.Parameters.Add("@RewardItemCount3", SqlDbType.Int).Value = (object) this.m_iRewardItemCount3;
        sqlCommand.Parameters.Add("@RewardItemCount4", SqlDbType.Int).Value = (object) this.m_iRewardItemCount4;
        sqlCommand.Parameters.Add("@RewardItemCount5", SqlDbType.Int).Value = (object) this.m_iRewardItemCount5;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@IsCount", SqlDbType.Bit).Value = (object) this.m_bIsCount;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Bit).Value = (object) this.m_bIsBind;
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
      string cmdText = "UPDATE [Quest_Goods] SET [QuestID] = @QuestID, [RewardItemID] = @RewardItemID, [IsSelect] = @IsSelect, [RewardItemValid] = @RewardItemValid, [RewardItemCount1] = @RewardItemCount1, [RewardItemCount2] = @RewardItemCount2, [RewardItemCount3] = @RewardItemCount3, [RewardItemCount4] = @RewardItemCount4, [RewardItemCount5] = @RewardItemCount5, [StrengthenLevel] = @StrengthenLevel, [AttackCompose] = @AttackCompose, [DefendCompose] = @DefendCompose, [AgilityCompose] = @AgilityCompose, [LuckCompose] = @LuckCompose, [IsCount] = @IsCount, [IsBind] = @IsBind WHERE QuestID = @OldQuestID and RewardItemID =" + (object) this.m_iRewardItemID;
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        sqlCommand.Parameters.Add("@RewardItemID", SqlDbType.Int).Value = (object) this.m_iRewardItemID;
        sqlCommand.Parameters.Add("@IsSelect", SqlDbType.Bit).Value = (object) this.m_bIsSelect;
        sqlCommand.Parameters.Add("@RewardItemValid", SqlDbType.Int).Value = (object) this.m_iRewardItemValid;
        sqlCommand.Parameters.Add("@RewardItemCount1", SqlDbType.Int).Value = (object) this.m_iRewardItemCount1;
        sqlCommand.Parameters.Add("@RewardItemCount2", SqlDbType.Int).Value = (object) this.m_iRewardItemCount2;
        sqlCommand.Parameters.Add("@RewardItemCount3", SqlDbType.Int).Value = (object) this.m_iRewardItemCount3;
        sqlCommand.Parameters.Add("@RewardItemCount4", SqlDbType.Int).Value = (object) this.m_iRewardItemCount4;
        sqlCommand.Parameters.Add("@RewardItemCount5", SqlDbType.Int).Value = (object) this.m_iRewardItemCount5;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@IsCount", SqlDbType.Bit).Value = (object) this.m_bIsCount;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Bit).Value = (object) this.m_bIsBind;
        sqlCommand.Parameters.Add("@OldQuestID", SqlDbType.Int).Value = (object) this.m_iOldQuestID;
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

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Quest_Goods] WHERE 1=1  AND [QuestID] = @QuestID and RewardItemID =" + (object) this.m_iRewardItemID;
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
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

    public bool DeleteAll()
    {
      string cmdText = "DELETE FROM [Quest_Goods] WHERE 1=1  AND [QuestID] = @QuestID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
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
        string[] strArray1 = new string[33];
        strArray1[0] = "INSERT INTO [Quest_Goods] ([QuestID],[RewardItemID],[IsSelect],[RewardItemValid],[RewardItemCount1],[RewardItemCount2],[RewardItemCount3],[RewardItemCount4],[RewardItemCount5],[StrengthenLevel],[AttackCompose],[DefendCompose],[AgilityCompose],[LuckCompose],[IsCount],[IsBind])  VALUES (";
        string[] strArray2 = strArray1;
        int questId = this.QuestID;
        string str1 = "'" + (object) this.QuestID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int rewardItemId = this.RewardItemID;
        string str2 = "'" + (object) this.RewardItemID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int num1 = this.IsSelect ? 1 : 0;
        string str3 = "N'" + (object) (this.IsSelect ? 1 : 0) + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int rewardItemValid = this.RewardItemValid;
        string str4 = "'" + (object) this.RewardItemValid + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int rewardItemCount1 = this.RewardItemCount1;
        string str5 = "'" + (object) this.RewardItemCount1 + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int rewardItemCount2 = this.RewardItemCount2;
        string str6 = "'" + (object) this.RewardItemCount2 + "'";
        strArray7[11] = str6;
        strArray1[12] = ", ";
        string[] strArray8 = strArray1;
        int rewardItemCount3 = this.RewardItemCount3;
        string str7 = "'" + (object) this.RewardItemCount3 + "'";
        strArray8[13] = str7;
        strArray1[14] = ", ";
        string[] strArray9 = strArray1;
        int rewardItemCount4 = this.RewardItemCount4;
        string str8 = "'" + (object) this.RewardItemCount4 + "'";
        strArray9[15] = str8;
        strArray1[16] = ", ";
        string[] strArray10 = strArray1;
        int rewardItemCount5 = this.RewardItemCount5;
        string str9 = "'" + (object) this.RewardItemCount5 + "'";
        strArray10[17] = str9;
        strArray1[18] = ", ";
        string[] strArray11 = strArray1;
        int strengthenLevel = this.StrengthenLevel;
        string str10 = "'" + (object) this.StrengthenLevel + "'";
        strArray11[19] = str10;
        strArray1[20] = ", ";
        string[] strArray12 = strArray1;
        int attackCompose = this.AttackCompose;
        string str11 = "'" + (object) this.AttackCompose + "'";
        strArray12[21] = str11;
        strArray1[22] = ", ";
        string[] strArray13 = strArray1;
        int defendCompose = this.DefendCompose;
        string str12 = "'" + (object) this.DefendCompose + "'";
        strArray13[23] = str12;
        strArray1[24] = ", ";
        string[] strArray14 = strArray1;
        int agilityCompose = this.AgilityCompose;
        string str13 = "'" + (object) this.AgilityCompose + "'";
        strArray14[25] = str13;
        strArray1[26] = ", ";
        string[] strArray15 = strArray1;
        int luckCompose = this.LuckCompose;
        string str14 = "'" + (object) this.LuckCompose + "'";
        strArray15[27] = str14;
        strArray1[28] = ", ";
        string[] strArray16 = strArray1;
        int num2 = this.IsCount ? 1 : 0;
        string str15 = "N'" + (object) (this.IsCount ? 1 : 0) + "'";
        strArray16[29] = str15;
        strArray1[30] = ", ";
        string[] strArray17 = strArray1;
        int num3 = this.IsBind ? 1 : 0;
        string str16 = "N'" + (object) (this.IsBind ? 1 : 0) + "'";
        strArray17[31] = str16;
        strArray1[32] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[35];
        objArray1[0] = (object) "UPDATE [Quest_Goods] SET [QuestID] = ";
        object[] objArray2 = objArray1;
        int questId = this.QuestID;
        string str1 = "'" + (object) this.QuestID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [RewardItemID] = ";
        object[] objArray3 = objArray1;
        int rewardItemId = this.RewardItemID;
        string str2 = "'" + (object) this.RewardItemID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [IsSelect] = ";
        object[] objArray4 = objArray1;
        int num1 = this.IsSelect ? 1 : 0;
        string str3 = "N'" + (object) (this.IsSelect ? 1 : 0) + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [RewardItemValid] = ";
        object[] objArray5 = objArray1;
        int rewardItemValid = this.RewardItemValid;
        string str4 = "'" + (object) this.RewardItemValid + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) ", [RewardItemCount1] = ";
        object[] objArray6 = objArray1;
        int rewardItemCount1 = this.RewardItemCount1;
        string str5 = "'" + (object) this.RewardItemCount1 + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) ", [RewardItemCount2] = ";
        object[] objArray7 = objArray1;
        int rewardItemCount2 = this.RewardItemCount2;
        string str6 = "'" + (object) this.RewardItemCount2 + "'";
        objArray7[11] = (object) str6;
        objArray1[12] = (object) ", [RewardItemCount3] = ";
        object[] objArray8 = objArray1;
        int rewardItemCount3 = this.RewardItemCount3;
        string str7 = "'" + (object) this.RewardItemCount3 + "'";
        objArray8[13] = (object) str7;
        objArray1[14] = (object) ", [RewardItemCount4] = ";
        object[] objArray9 = objArray1;
        int rewardItemCount4 = this.RewardItemCount4;
        string str8 = "'" + (object) this.RewardItemCount4 + "'";
        objArray9[15] = (object) str8;
        objArray1[16] = (object) ", [RewardItemCount5] = ";
        object[] objArray10 = objArray1;
        int rewardItemCount5 = this.RewardItemCount5;
        string str9 = "'" + (object) this.RewardItemCount5 + "'";
        objArray10[17] = (object) str9;
        objArray1[18] = (object) ", [StrengthenLevel] = ";
        object[] objArray11 = objArray1;
        int strengthenLevel = this.StrengthenLevel;
        string str10 = "'" + (object) this.StrengthenLevel + "'";
        objArray11[19] = (object) str10;
        objArray1[20] = (object) ", [AttackCompose] = ";
        object[] objArray12 = objArray1;
        int attackCompose = this.AttackCompose;
        string str11 = "'" + (object) this.AttackCompose + "'";
        objArray12[21] = (object) str11;
        objArray1[22] = (object) ", [DefendCompose] = ";
        object[] objArray13 = objArray1;
        int defendCompose = this.DefendCompose;
        string str12 = "'" + (object) this.DefendCompose + "'";
        objArray13[23] = (object) str12;
        objArray1[24] = (object) ", [AgilityCompose] = ";
        object[] objArray14 = objArray1;
        int agilityCompose = this.AgilityCompose;
        string str13 = "'" + (object) this.AgilityCompose + "'";
        objArray14[25] = (object) str13;
        objArray1[26] = (object) ", [LuckCompose] = ";
        object[] objArray15 = objArray1;
        int luckCompose = this.LuckCompose;
        string str14 = "'" + (object) this.LuckCompose + "'";
        objArray15[27] = (object) str14;
        objArray1[28] = (object) ", [IsCount] = ";
        object[] objArray16 = objArray1;
        int num2 = this.IsCount ? 1 : 0;
        string str15 = "N'" + (object) (this.IsCount ? 1 : 0) + "'";
        objArray16[29] = (object) str15;
        objArray1[30] = (object) ", [IsBind] = ";
        object[] objArray17 = objArray1;
        int num3 = this.IsBind ? 1 : 0;
        string str16 = "N'" + (object) (this.IsBind ? 1 : 0) + "'";
        objArray17[31] = (object) str16;
        objArray1[32] = (object) " WHERE QuestID = '";
        objArray1[33] = (object) this.m_iOldQuestID;
        objArray1[34] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int questId = this.QuestID;
        return "DELETE FROM [Quest_Goods] WHERE 1=1  AND [QuestID] = " + ("'" + (object) this.QuestID + "'");
      }
    }
  }
}
