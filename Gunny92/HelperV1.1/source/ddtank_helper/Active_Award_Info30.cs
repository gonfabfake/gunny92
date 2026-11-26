// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Active_Award_Info30
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Active_Award_Info30
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private int m_iActiveID;
    private int m_iItemID;
    private int m_iCount;
    private int m_iValidDate;
    private int m_iStrengthenLevel;
    private int m_iAttackCompose;
    private int m_iDefendCompose;
    private int m_iLuckCompose;
    private int m_iAgilityCompose;
    private int m_iGold;
    private int m_iMoney;
    private int m_iSex = 1;
    private int m_iMark;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public int ActiveID
    {
      get => this.m_iActiveID;
      set => this.m_iActiveID = value;
    }

    public int ItemID
    {
      get => this.m_iItemID;
      set => this.m_iItemID = value;
    }

    public int Count
    {
      get => this.m_iCount;
      set => this.m_iCount = value;
    }

    public int ValidDate
    {
      get => this.m_iValidDate;
      set => this.m_iValidDate = value;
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

    public int LuckCompose
    {
      get => this.m_iLuckCompose;
      set => this.m_iLuckCompose = value;
    }

    public int AgilityCompose
    {
      get => this.m_iAgilityCompose;
      set => this.m_iAgilityCompose = value;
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

    public int Sex
    {
      get => this.m_iSex;
      set => this.m_iSex = value;
    }

    public int Mark
    {
      get => this.m_iMark;
      set => this.m_iMark = value;
    }

    public Active_Award_Info30()
    {
    }

    public Active_Award_Info30(int _ID)
    {
      string cmdText = "SELECT * FROM [Active_Award] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (ActiveID)].GetType().Name != "DBNull")
            this.m_iActiveID = Convert.ToInt32(sqlDataReader[nameof (ActiveID)].ToString());
          if (sqlDataReader[nameof (ItemID)].GetType().Name != "DBNull")
            this.m_iItemID = Convert.ToInt32(sqlDataReader[nameof (ItemID)].ToString());
          if (sqlDataReader[nameof (Count)].GetType().Name != "DBNull")
            this.m_iCount = Convert.ToInt32(sqlDataReader[nameof (Count)].ToString());
          if (sqlDataReader[nameof (ValidDate)].GetType().Name != "DBNull")
            this.m_iValidDate = Convert.ToInt32(sqlDataReader[nameof (ValidDate)].ToString());
          if (sqlDataReader[nameof (StrengthenLevel)].GetType().Name != "DBNull")
            this.m_iStrengthenLevel = Convert.ToInt32(sqlDataReader[nameof (StrengthenLevel)].ToString());
          if (sqlDataReader[nameof (AttackCompose)].GetType().Name != "DBNull")
            this.m_iAttackCompose = Convert.ToInt32(sqlDataReader[nameof (AttackCompose)].ToString());
          if (sqlDataReader[nameof (DefendCompose)].GetType().Name != "DBNull")
            this.m_iDefendCompose = Convert.ToInt32(sqlDataReader[nameof (DefendCompose)].ToString());
          if (sqlDataReader[nameof (LuckCompose)].GetType().Name != "DBNull")
            this.m_iLuckCompose = Convert.ToInt32(sqlDataReader[nameof (LuckCompose)].ToString());
          if (sqlDataReader[nameof (AgilityCompose)].GetType().Name != "DBNull")
            this.m_iAgilityCompose = Convert.ToInt32(sqlDataReader[nameof (AgilityCompose)].ToString());
          if (sqlDataReader[nameof (Gold)].GetType().Name != "DBNull")
            this.m_iGold = Convert.ToInt32(sqlDataReader[nameof (Gold)].ToString());
          if (sqlDataReader[nameof (Money)].GetType().Name != "DBNull")
            this.m_iMoney = Convert.ToInt32(sqlDataReader[nameof (Money)].ToString());
          if (sqlDataReader[nameof (Sex)].GetType().Name != "DBNull")
            this.m_iSex = Convert.ToInt32(sqlDataReader[nameof (Sex)].ToString());
          if (sqlDataReader[nameof (Mark)].GetType().Name != "DBNull")
            this.m_iMark = Convert.ToInt32(sqlDataReader[nameof (Mark)].ToString());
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
      string cmdText = "INSERT INTO [Active_Award] ([ActiveID],[ItemID],[Count],[ValidDate],[StrengthenLevel],[AttackCompose],[DefendCompose],[LuckCompose],[AgilityCompose],[Gold],[Money],[Sex],[Mark])  OUTPUT [INSERTED].[ID] VALUES (@ActiveID, @ItemID, @Count, @ValidDate, @StrengthenLevel, @AttackCompose, @DefendCompose, @LuckCompose, @AgilityCompose, @Gold, @Money, @Sex, @Mark);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) this.m_iItemID;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@ValidDate", SqlDbType.Int).Value = (object) this.m_iValidDate;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        sqlCommand.Parameters.Add("@Gold", SqlDbType.Int).Value = (object) this.m_iGold;
        sqlCommand.Parameters.Add("@Money", SqlDbType.Int).Value = (object) this.m_iMoney;
        sqlCommand.Parameters.Add("@Sex", SqlDbType.Int).Value = (object) this.m_iSex;
        sqlCommand.Parameters.Add("@Mark", SqlDbType.Int).Value = (object) this.m_iMark;
        this.m_iID = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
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
      string cmdText = "UPDATE [Active_Award] SET [ActiveID] = @ActiveID, [ItemID] = @ItemID, [Count] = @Count, [ValidDate] = @ValidDate, [StrengthenLevel] = @StrengthenLevel, [AttackCompose] = @AttackCompose, [DefendCompose] = @DefendCompose, [LuckCompose] = @LuckCompose, [AgilityCompose] = @AgilityCompose, [Gold] = @Gold, [Money] = @Money, [Sex] = @Sex, [Mark] = @Mark WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) this.m_iItemID;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@ValidDate", SqlDbType.Int).Value = (object) this.m_iValidDate;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        sqlCommand.Parameters.Add("@Gold", SqlDbType.Int).Value = (object) this.m_iGold;
        sqlCommand.Parameters.Add("@Money", SqlDbType.Int).Value = (object) this.m_iMoney;
        sqlCommand.Parameters.Add("@Sex", SqlDbType.Int).Value = (object) this.m_iSex;
        sqlCommand.Parameters.Add("@Mark", SqlDbType.Int).Value = (object) this.m_iMark;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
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
      string cmdText = "DELETE FROM [Active_Award] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[27];
        strArray1[0] = "INSERT INTO [Active_Award] ([ActiveID],[ItemID],[Count],[ValidDate],[StrengthenLevel],[AttackCompose],[DefendCompose],[LuckCompose],[AgilityCompose],[Gold],[Money],[Sex],[Mark])  OUTPUT [INSERTED].[ID] VALUES (";
        string[] strArray2 = strArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int itemId = this.ItemID;
        string str2 = "'" + (object) this.ItemID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int count = this.Count;
        string str3 = "'" + (object) this.Count + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int validDate = this.ValidDate;
        string str4 = "'" + (object) this.ValidDate + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int strengthenLevel = this.StrengthenLevel;
        string str5 = "'" + (object) this.StrengthenLevel + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int attackCompose = this.AttackCompose;
        string str6 = "'" + (object) this.AttackCompose + "'";
        strArray7[11] = str6;
        strArray1[12] = ", ";
        string[] strArray8 = strArray1;
        int defendCompose = this.DefendCompose;
        string str7 = "'" + (object) this.DefendCompose + "'";
        strArray8[13] = str7;
        strArray1[14] = ", ";
        string[] strArray9 = strArray1;
        int luckCompose = this.LuckCompose;
        string str8 = "'" + (object) this.LuckCompose + "'";
        strArray9[15] = str8;
        strArray1[16] = ", ";
        string[] strArray10 = strArray1;
        int agilityCompose = this.AgilityCompose;
        string str9 = "'" + (object) this.AgilityCompose + "'";
        strArray10[17] = str9;
        strArray1[18] = ", ";
        string[] strArray11 = strArray1;
        int gold = this.Gold;
        string str10 = "'" + (object) this.Gold + "'";
        strArray11[19] = str10;
        strArray1[20] = ", ";
        string[] strArray12 = strArray1;
        int money = this.Money;
        string str11 = "'" + (object) this.Money + "'";
        strArray12[21] = str11;
        strArray1[22] = ", ";
        string[] strArray13 = strArray1;
        int sex = this.Sex;
        string str12 = "'" + (object) this.Sex + "'";
        strArray13[23] = str12;
        strArray1[24] = ", ";
        string[] strArray14 = strArray1;
        int mark = this.Mark;
        string str13 = "'" + (object) this.Mark + "'";
        strArray14[25] = str13;
        strArray1[26] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[29];
        objArray1[0] = (object) "UPDATE [Active_Award] SET [ActiveID] = ";
        object[] objArray2 = objArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [ItemID] = ";
        object[] objArray3 = objArray1;
        int itemId = this.ItemID;
        string str2 = "'" + (object) this.ItemID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Count] = ";
        object[] objArray4 = objArray1;
        int count = this.Count;
        string str3 = "'" + (object) this.Count + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [ValidDate] = ";
        object[] objArray5 = objArray1;
        int validDate = this.ValidDate;
        string str4 = "'" + (object) this.ValidDate + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) ", [StrengthenLevel] = ";
        object[] objArray6 = objArray1;
        int strengthenLevel = this.StrengthenLevel;
        string str5 = "'" + (object) this.StrengthenLevel + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) ", [AttackCompose] = ";
        object[] objArray7 = objArray1;
        int attackCompose = this.AttackCompose;
        string str6 = "'" + (object) this.AttackCompose + "'";
        objArray7[11] = (object) str6;
        objArray1[12] = (object) ", [DefendCompose] = ";
        object[] objArray8 = objArray1;
        int defendCompose = this.DefendCompose;
        string str7 = "'" + (object) this.DefendCompose + "'";
        objArray8[13] = (object) str7;
        objArray1[14] = (object) ", [LuckCompose] = ";
        object[] objArray9 = objArray1;
        int luckCompose = this.LuckCompose;
        string str8 = "'" + (object) this.LuckCompose + "'";
        objArray9[15] = (object) str8;
        objArray1[16] = (object) ", [AgilityCompose] = ";
        object[] objArray10 = objArray1;
        int agilityCompose = this.AgilityCompose;
        string str9 = "'" + (object) this.AgilityCompose + "'";
        objArray10[17] = (object) str9;
        objArray1[18] = (object) ", [Gold] = ";
        object[] objArray11 = objArray1;
        int gold = this.Gold;
        string str10 = "'" + (object) this.Gold + "'";
        objArray11[19] = (object) str10;
        objArray1[20] = (object) ", [Money] = ";
        object[] objArray12 = objArray1;
        int money = this.Money;
        string str11 = "'" + (object) this.Money + "'";
        objArray12[21] = (object) str11;
        objArray1[22] = (object) ", [Sex] = ";
        object[] objArray13 = objArray1;
        int sex = this.Sex;
        string str12 = "'" + (object) this.Sex + "'";
        objArray13[23] = (object) str12;
        objArray1[24] = (object) ", [Mark] = ";
        object[] objArray14 = objArray1;
        int mark = this.Mark;
        string str13 = "'" + (object) this.Mark + "'";
        objArray14[25] = (object) str13;
        objArray1[26] = (object) " WHERE ID = '";
        objArray1[27] = (object) this.m_iOldID;
        objArray1[28] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Active_Award] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
