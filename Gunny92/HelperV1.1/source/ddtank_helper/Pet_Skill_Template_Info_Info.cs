// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Pet_Skill_Template_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Pet_Skill_Template_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iPetTemplateID;
    private int m_iKindID;
    private int m_iGetType;
    private int m_iSkillID;
    private int m_iSkillBookID;
    private int m_iMinLevel;
    private string m_strDeleteSkillIDs;
    private int m_iID;
    private int m_iOldID;
    private int m_iOldSkillID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int PetTemplateID
    {
      get => this.m_iPetTemplateID;
      set => this.m_iPetTemplateID = value;
    }

    public int KindID
    {
      get => this.m_iKindID;
      set => this.m_iKindID = value;
    }

    public int GetType
    {
      get => this.m_iGetType;
      set => this.m_iGetType = value;
    }

    public int SkillID
    {
      get => this.m_iSkillID;
      set => this.m_iSkillID = value;
    }

    public int SkillBookID
    {
      get => this.m_iSkillBookID;
      set => this.m_iSkillBookID = value;
    }

    public int MinLevel
    {
      get => this.m_iMinLevel;
      set => this.m_iMinLevel = value;
    }

    public string DeleteSkillIDs
    {
      get => this.m_strDeleteSkillIDs;
      set => this.m_strDeleteSkillIDs = value;
    }

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public Pet_Skill_Template_Info_Info()
    {
    }

    public Pet_Skill_Template_Info_Info(int _ID, int _SkillID)
    {
      string cmdText = "SELECT * FROM [Pet_Skill_Template_Info] WHERE 1=1 AND ID=@ID AND SkillID=@SkillID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) _ID;
        sqlCommand.Parameters.Add("@SkillID", SqlDbType.Int).Value = (object) _SkillID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (PetTemplateID)].GetType().Name != "DBNull")
            this.m_iPetTemplateID = Convert.ToInt32(sqlDataReader[nameof (PetTemplateID)].ToString());
          if (sqlDataReader[nameof (KindID)].GetType().Name != "DBNull")
            this.m_iKindID = Convert.ToInt32(sqlDataReader[nameof (KindID)].ToString());
          if (sqlDataReader[nameof (GetType)].GetType().Name != "DBNull")
            this.m_iGetType = Convert.ToInt32(sqlDataReader[nameof (GetType)].ToString());
          if (sqlDataReader[nameof (SkillID)].GetType().Name != "DBNull")
            this.m_iSkillID = Convert.ToInt32(sqlDataReader[nameof (SkillID)].ToString());
          if (sqlDataReader[nameof (SkillBookID)].GetType().Name != "DBNull")
            this.m_iSkillBookID = Convert.ToInt32(sqlDataReader[nameof (SkillBookID)].ToString());
          if (sqlDataReader[nameof (MinLevel)].GetType().Name != "DBNull")
            this.m_iMinLevel = Convert.ToInt32(sqlDataReader[nameof (MinLevel)].ToString());
          if (sqlDataReader[nameof (DeleteSkillIDs)].GetType().Name != "DBNull")
            this.m_strDeleteSkillIDs = sqlDataReader[nameof (DeleteSkillIDs)].ToString();
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_iID = Convert.ToInt32(sqlDataReader[nameof (ID)].ToString());
          this.m_iOldID = this.m_iID;
          this.m_iOldSkillID = this.m_iSkillID;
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

    public Pet_Skill_Template_Info_Info(int _SkillID)
    {
      string cmdText = "SELECT * FROM [Pet_Skill_Template_Info] WHERE 1=1 AND SkillID=@SkillID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@SkillID", SqlDbType.Int).Value = (object) _SkillID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (PetTemplateID)].GetType().Name != "DBNull")
            this.m_iPetTemplateID = Convert.ToInt32(sqlDataReader[nameof (PetTemplateID)].ToString());
          if (sqlDataReader[nameof (KindID)].GetType().Name != "DBNull")
            this.m_iKindID = Convert.ToInt32(sqlDataReader[nameof (KindID)].ToString());
          if (sqlDataReader[nameof (GetType)].GetType().Name != "DBNull")
            this.m_iGetType = Convert.ToInt32(sqlDataReader[nameof (GetType)].ToString());
          if (sqlDataReader[nameof (SkillID)].GetType().Name != "DBNull")
            this.m_iSkillID = Convert.ToInt32(sqlDataReader[nameof (SkillID)].ToString());
          if (sqlDataReader[nameof (SkillBookID)].GetType().Name != "DBNull")
            this.m_iSkillBookID = Convert.ToInt32(sqlDataReader[nameof (SkillBookID)].ToString());
          if (sqlDataReader[nameof (MinLevel)].GetType().Name != "DBNull")
            this.m_iMinLevel = Convert.ToInt32(sqlDataReader[nameof (MinLevel)].ToString());
          if (sqlDataReader[nameof (DeleteSkillIDs)].GetType().Name != "DBNull")
            this.m_strDeleteSkillIDs = sqlDataReader[nameof (DeleteSkillIDs)].ToString();
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_iID = Convert.ToInt32(sqlDataReader[nameof (ID)].ToString());
          this.m_iOldID = this.m_iID;
          this.m_iOldSkillID = this.m_iSkillID;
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
      string cmdText = "INSERT INTO [Pet_Skill_Template_Info] ([PetTemplateID],[KindID],[GetType],[SkillID],[SkillBookID],[MinLevel],[DeleteSkillIDs], OUTPUT [INSERTED].[ID] VALUES (@PetTemplateID, @KindID, @GetType, @SkillID, @SkillBookID, @MinLevel, @DeleteSkillIDs, );";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@PetTemplateID", SqlDbType.Int).Value = (object) this.m_iPetTemplateID;
        sqlCommand.Parameters.Add("@KindID", SqlDbType.Int).Value = (object) this.m_iKindID;
        sqlCommand.Parameters.Add("@GetType", SqlDbType.Int).Value = (object) this.m_iGetType;
        sqlCommand.Parameters.Add("@SkillID", SqlDbType.Int).Value = (object) this.m_iSkillID;
        sqlCommand.Parameters.Add("@SkillBookID", SqlDbType.Int).Value = (object) this.m_iSkillBookID;
        sqlCommand.Parameters.Add("@MinLevel", SqlDbType.Int).Value = (object) this.m_iMinLevel;
        if (this.m_strDeleteSkillIDs != null)
          sqlCommand.Parameters.Add("@DeleteSkillIDs", SqlDbType.NVarChar).Value = (object) this.m_strDeleteSkillIDs;
        else
          sqlCommand.Parameters.Add("@DeleteSkillIDs", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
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
      string cmdText = "UPDATE [Pet_Skill_Template_Info] SET [PetTemplateID] = @PetTemplateID, [KindID] = @KindID, [GetType] = @GetType, [SkillID] = @SkillID, [SkillBookID] = @SkillBookID, [MinLevel] = @MinLevel, [DeleteSkillIDs] = @DeleteSkillIDs, [ID] = @ID WHERE ID = @OldID AND SkillID = @OldSkillID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@PetTemplateID", SqlDbType.Int).Value = (object) this.m_iPetTemplateID;
        sqlCommand.Parameters.Add("@KindID", SqlDbType.Int).Value = (object) this.m_iKindID;
        sqlCommand.Parameters.Add("@GetType", SqlDbType.Int).Value = (object) this.m_iGetType;
        sqlCommand.Parameters.Add("@SkillID", SqlDbType.Int).Value = (object) this.m_iSkillID;
        sqlCommand.Parameters.Add("@SkillBookID", SqlDbType.Int).Value = (object) this.m_iSkillBookID;
        sqlCommand.Parameters.Add("@MinLevel", SqlDbType.Int).Value = (object) this.m_iMinLevel;
        if (this.m_strDeleteSkillIDs != null)
          sqlCommand.Parameters.Add("@DeleteSkillIDs", SqlDbType.NVarChar).Value = (object) this.m_strDeleteSkillIDs;
        else
          sqlCommand.Parameters.Add("@DeleteSkillIDs", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        sqlCommand.Parameters.Add("@OldSkillID", SqlDbType.Int).Value = (object) this.m_iOldSkillID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_9;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_9;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_9:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Pet_Skill_Template_Info] WHERE 1=1  AND [ID] = @ID AND [SkillID] = @SkillID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@SkillID", SqlDbType.Int).Value = (object) this.m_iSkillID;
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
        string[] strArray1 = new string[15];
        strArray1[0] = "INSERT INTO [Pet_Skill_Template_Info] ([PetTemplateID],[KindID],[GetType],[SkillID],[SkillBookID],[MinLevel],[DeleteSkillIDs]) VALUES (";
        string[] strArray2 = strArray1;
        int petTemplateId = this.PetTemplateID;
        string str1 = "'" + (object) this.PetTemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int kindId = this.KindID;
        string str2 = "'" + (object) this.KindID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int getType = this.GetType;
        string str3 = "'" + (object) this.GetType + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int skillId = this.SkillID;
        string str4 = "'" + (object) this.SkillID + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int skillBookId = this.SkillBookID;
        string str5 = "'" + (object) this.SkillBookID + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int minLevel = this.MinLevel;
        string str6 = "'" + (object) this.MinLevel + "'";
        strArray7[11] = str6;
        strArray1[12] = ", ";
        strArray1[13] = this.DeleteSkillIDs == null ? "NULL" : "N'" + this.DeleteSkillIDs + "'";
        strArray1[14] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[21];
        objArray1[0] = (object) "UPDATE [Pet_Skill_Template_Info] SET [PetTemplateID] = ";
        object[] objArray2 = objArray1;
        int petTemplateId = this.PetTemplateID;
        string str1 = "'" + (object) this.PetTemplateID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [KindID] = ";
        object[] objArray3 = objArray1;
        int kindId = this.KindID;
        string str2 = "'" + (object) this.KindID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [GetType] = ";
        object[] objArray4 = objArray1;
        int getType = this.GetType;
        string str3 = "'" + (object) this.GetType + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [SkillID] = ";
        object[] objArray5 = objArray1;
        int skillId = this.SkillID;
        string str4 = "'" + (object) this.SkillID + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) ", [SkillBookID] = ";
        object[] objArray6 = objArray1;
        int skillBookId = this.SkillBookID;
        string str5 = "'" + (object) this.SkillBookID + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) ", [MinLevel] = ";
        object[] objArray7 = objArray1;
        int minLevel = this.MinLevel;
        string str6 = "'" + (object) this.MinLevel + "'";
        objArray7[11] = (object) str6;
        objArray1[12] = (object) ", [DeleteSkillIDs] = ";
        objArray1[13] = this.DeleteSkillIDs == null ? (object) "NULL" : (object) ("N'" + this.DeleteSkillIDs + "'");
        objArray1[14] = (object) ", [ID] = ";
        object[] objArray8 = objArray1;
        int id = this.ID;
        string str7 = "'" + (object) this.ID + "'";
        objArray8[15] = (object) str7;
        objArray1[16] = (object) " WHERE ID = '";
        objArray1[17] = (object) this.m_iOldID;
        objArray1[18] = (object) "' AND SkillID = '";
        objArray1[19] = (object) this.m_iOldSkillID;
        objArray1[20] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        int skillId = this.SkillID;
        string str2 = "'" + (object) this.SkillID + "'";
        return "DELETE FROM [Pet_Skill_Template_Info] WHERE 1=1  AND [ID] = " + str1 + " AND [SkillID] = " + str2;
      }
    }
  }
}
