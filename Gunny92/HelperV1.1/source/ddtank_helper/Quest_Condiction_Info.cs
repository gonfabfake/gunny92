// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Quest_Condiction_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Quest_Condiction_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iQuestID;
    private int m_iCondictionID;
    private string m_strCondictionTitle;
    private int m_iCondictionType;
    private int m_iPara1;
    private int m_iPara2;
    private bool m_bisOpitional;
    private int m_iOldCondictionID;
    private int m_iOldQuestID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int QuestID
    {
      get => this.m_iQuestID;
      set => this.m_iQuestID = value;
    }

    public int CondictionID
    {
      get => this.m_iCondictionID;
      set => this.m_iCondictionID = value;
    }

    public string CondictionTitle
    {
      get => this.m_strCondictionTitle;
      set => this.m_strCondictionTitle = value;
    }

    public int CondictionType
    {
      get => this.m_iCondictionType;
      set => this.m_iCondictionType = value;
    }

    public int Para1
    {
      get => this.m_iPara1;
      set => this.m_iPara1 = value;
    }

    public int Para2
    {
      get => this.m_iPara2;
      set => this.m_iPara2 = value;
    }

    public bool isOpitional
    {
      get => this.m_bisOpitional;
      set => this.m_bisOpitional = value;
    }

    public Quest_Condiction_Info()
    {
    }

    public Quest_Condiction_Info(int _QuestID)
    {
      string cmdText = "SELECT * FROM [Quest_Condiction] WHERE 1=1 AND QuestID=@QuestID";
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
          if (sqlDataReader[nameof (CondictionID)].GetType().Name != "DBNull")
            this.m_iCondictionID = Convert.ToInt32(sqlDataReader[nameof (CondictionID)].ToString());
          if (sqlDataReader[nameof (CondictionTitle)].GetType().Name != "DBNull")
            this.m_strCondictionTitle = sqlDataReader[nameof (CondictionTitle)].ToString();
          if (sqlDataReader[nameof (CondictionType)].GetType().Name != "DBNull")
            this.m_iCondictionType = Convert.ToInt32(sqlDataReader[nameof (CondictionType)].ToString());
          if (sqlDataReader[nameof (Para1)].GetType().Name != "DBNull")
            this.m_iPara1 = Convert.ToInt32(sqlDataReader[nameof (Para1)].ToString());
          if (sqlDataReader[nameof (Para2)].GetType().Name != "DBNull")
            this.m_iPara2 = Convert.ToInt32(sqlDataReader[nameof (Para2)].ToString());
          if (sqlDataReader[nameof (isOpitional)].GetType().Name != "DBNull")
            this.m_bisOpitional = (bool) sqlDataReader[nameof (isOpitional)];
          this.m_iOldCondictionID = this.m_iCondictionID;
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

    public Quest_Condiction_Info(int _QuestID, int _CondictionID)
    {
      string cmdText = "SELECT * FROM [Quest_Condiction] WHERE 1=1 AND QuestID=@QuestID and CondictionID = @CondictionID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) _QuestID;
        sqlCommand.Parameters.Add("@CondictionID", SqlDbType.Int).Value = (object) _CondictionID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (QuestID)].GetType().Name != "DBNull")
            this.m_iQuestID = Convert.ToInt32(sqlDataReader[nameof (QuestID)].ToString());
          if (sqlDataReader[nameof (CondictionID)].GetType().Name != "DBNull")
            this.m_iCondictionID = Convert.ToInt32(sqlDataReader[nameof (CondictionID)].ToString());
          if (sqlDataReader[nameof (CondictionTitle)].GetType().Name != "DBNull")
            this.m_strCondictionTitle = sqlDataReader[nameof (CondictionTitle)].ToString();
          if (sqlDataReader[nameof (CondictionType)].GetType().Name != "DBNull")
            this.m_iCondictionType = Convert.ToInt32(sqlDataReader[nameof (CondictionType)].ToString());
          if (sqlDataReader[nameof (Para1)].GetType().Name != "DBNull")
            this.m_iPara1 = Convert.ToInt32(sqlDataReader[nameof (Para1)].ToString());
          if (sqlDataReader[nameof (Para2)].GetType().Name != "DBNull")
            this.m_iPara2 = Convert.ToInt32(sqlDataReader[nameof (Para2)].ToString());
          if (sqlDataReader[nameof (isOpitional)].GetType().Name != "DBNull")
            this.m_bisOpitional = (bool) sqlDataReader[nameof (isOpitional)];
          this.m_iOldCondictionID = this.m_iCondictionID;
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
      string cmdText = "INSERT INTO [Quest_Condiction] ([QuestID],[CondictionID],[CondictionTitle],[CondictionType],[Para1],[Para2],[isOpitional])  VALUES (@QuestID, @CondictionID, @CondictionTitle, @CondictionType, @Para1, @Para2, @isOpitional);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        sqlCommand.Parameters.Add("@CondictionID", SqlDbType.Int).Value = (object) this.m_iCondictionID;
        if (this.m_strCondictionTitle != null)
          sqlCommand.Parameters.Add("@CondictionTitle", SqlDbType.NVarChar).Value = (object) this.m_strCondictionTitle;
        else
          sqlCommand.Parameters.Add("@CondictionTitle", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@CondictionType", SqlDbType.Int).Value = (object) this.m_iCondictionType;
        sqlCommand.Parameters.Add("@Para1", SqlDbType.Int).Value = (object) this.m_iPara1;
        sqlCommand.Parameters.Add("@Para2", SqlDbType.Int).Value = (object) this.m_iPara2;
        sqlCommand.Parameters.Add("@isOpitional", SqlDbType.Bit).Value = (object) this.m_bisOpitional;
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
      string cmdText = "UPDATE [Quest_Condiction] SET [QuestID] = @QuestID, [CondictionID] = @CondictionID, [CondictionTitle] = @CondictionTitle, [CondictionType] = @CondictionType, [Para1] = @Para1, [Para2] = @Para2, [isOpitional] = @isOpitional WHERE CondictionID = @OldCondictionID AND QuestID = @OldQuestID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@QuestID", SqlDbType.Int).Value = (object) this.m_iQuestID;
        sqlCommand.Parameters.Add("@CondictionID", SqlDbType.Int).Value = (object) this.m_iCondictionID;
        if (this.m_strCondictionTitle != null)
          sqlCommand.Parameters.Add("@CondictionTitle", SqlDbType.NVarChar).Value = (object) this.m_strCondictionTitle;
        else
          sqlCommand.Parameters.Add("@CondictionTitle", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@CondictionType", SqlDbType.Int).Value = (object) this.m_iCondictionType;
        sqlCommand.Parameters.Add("@Para1", SqlDbType.Int).Value = (object) this.m_iPara1;
        sqlCommand.Parameters.Add("@Para2", SqlDbType.Int).Value = (object) this.m_iPara2;
        sqlCommand.Parameters.Add("@isOpitional", SqlDbType.Bit).Value = (object) this.m_bisOpitional;
        sqlCommand.Parameters.Add("@OldCondictionID", SqlDbType.Int).Value = (object) this.m_iOldCondictionID;
        sqlCommand.Parameters.Add("@OldQuestID", SqlDbType.Int).Value = (object) this.m_iOldQuestID;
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
      string cmdText = "DELETE FROM [Quest_Condiction] WHERE 1=1  AND [CondictionID] = @CondictionID AND [QuestID] = @QuestID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@CondictionID", SqlDbType.Int).Value = (object) this.m_iCondictionID;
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
      string cmdText = "DELETE FROM [Quest_Condiction] WHERE 1=1 AND [QuestID] = @QuestID";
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
        string[] strArray1 = new string[15];
        strArray1[0] = "INSERT INTO [Quest_Condiction] ([QuestID],[CondictionID],[CondictionTitle],[CondictionType],[Para1],[Para2],[isOpitional])  VALUES (";
        string[] strArray2 = strArray1;
        int questId = this.QuestID;
        string str1 = "'" + (object) this.QuestID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int condictionId = this.CondictionID;
        string str2 = "'" + (object) this.CondictionID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        strArray1[5] = this.CondictionTitle == null ? "NULL" : "N'" + this.CondictionTitle + "'";
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int condictionType = this.CondictionType;
        string str3 = "'" + (object) this.CondictionType + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int para1 = this.Para1;
        string str4 = "'" + (object) this.Para1 + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int para2 = this.Para2;
        string str5 = "'" + (object) this.Para2 + "'";
        strArray6[11] = str5;
        strArray1[12] = ", ";
        string[] strArray7 = strArray1;
        int num = this.isOpitional ? 1 : 0;
        string str6 = "N'" + (object) (this.isOpitional ? 1 : 0) + "'";
        strArray7[13] = str6;
        strArray1[14] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[19];
        objArray1[0] = (object) "UPDATE [Quest_Condiction] SET [QuestID] = ";
        object[] objArray2 = objArray1;
        int questId = this.QuestID;
        string str1 = "'" + (object) this.QuestID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [CondictionID] = ";
        object[] objArray3 = objArray1;
        int condictionId = this.CondictionID;
        string str2 = "'" + (object) this.CondictionID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [CondictionTitle] = ";
        objArray1[5] = this.CondictionTitle == null ? (object) "NULL" : (object) ("N'" + this.CondictionTitle + "'");
        objArray1[6] = (object) ", [CondictionType] = ";
        object[] objArray4 = objArray1;
        int condictionType = this.CondictionType;
        string str3 = "'" + (object) this.CondictionType + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [Para1] = ";
        object[] objArray5 = objArray1;
        int para1 = this.Para1;
        string str4 = "'" + (object) this.Para1 + "'";
        objArray5[9] = (object) str4;
        objArray1[10] = (object) ", [Para2] = ";
        object[] objArray6 = objArray1;
        int para2 = this.Para2;
        string str5 = "'" + (object) this.Para2 + "'";
        objArray6[11] = (object) str5;
        objArray1[12] = (object) ", [isOpitional] = ";
        object[] objArray7 = objArray1;
        int num = this.isOpitional ? 1 : 0;
        string str6 = "N'" + (object) (this.isOpitional ? 1 : 0) + "'";
        objArray7[13] = (object) str6;
        objArray1[14] = (object) " WHERE CondictionID = '";
        objArray1[15] = (object) this.m_iOldCondictionID;
        objArray1[16] = (object) "' AND QuestID = '";
        objArray1[17] = (object) this.m_iOldQuestID;
        objArray1[18] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int condictionId = this.CondictionID;
        string str1 = "'" + (object) this.CondictionID + "'";
        int questId = this.QuestID;
        string str2 = "'" + (object) this.QuestID + "'";
        return "DELETE FROM [Quest_Condiction] WHERE 1=1  AND [CondictionID] = " + str1 + " AND [QuestID] = " + str2;
      }
    }
  }
}
