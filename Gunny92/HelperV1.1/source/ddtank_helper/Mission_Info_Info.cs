// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Mission_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Mission_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iId;
    private string m_strName;
    private int m_iTotalCount;
    private int m_iTotalTurn;
    private string m_strScript;
    private string m_strSuccess;
    private string m_strFailure;
    private string m_strDescription;
    private int m_iIncrementDelay;
    private int m_iDelay;
    private string m_strTitle;
    private int m_iParam1;
    private int m_iParam2;
    private int m_iOldId;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int Id
    {
      get => this.m_iId;
      set => this.m_iId = value;
    }

    public string Name
    {
      get => this.m_strName;
      set => this.m_strName = value;
    }

    public int TotalCount
    {
      get => this.m_iTotalCount;
      set => this.m_iTotalCount = value;
    }

    public int TotalTurn
    {
      get => this.m_iTotalTurn;
      set => this.m_iTotalTurn = value;
    }

    public string Script
    {
      get => this.m_strScript;
      set => this.m_strScript = value;
    }

    public string Success
    {
      get => this.m_strSuccess;
      set => this.m_strSuccess = value;
    }

    public string Failure
    {
      get => this.m_strFailure;
      set => this.m_strFailure = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public int IncrementDelay
    {
      get => this.m_iIncrementDelay;
      set => this.m_iIncrementDelay = value;
    }

    public int Delay
    {
      get => this.m_iDelay;
      set => this.m_iDelay = value;
    }

    public string Title
    {
      get => this.m_strTitle;
      set => this.m_strTitle = value;
    }

    public int Param1
    {
      get => this.m_iParam1;
      set => this.m_iParam1 = value;
    }

    public int Param2
    {
      get => this.m_iParam2;
      set => this.m_iParam2 = value;
    }

    public Mission_Info_Info()
    {
    }

    public Mission_Info_Info(int _Id)
    {
      string cmdText = "SELECT * FROM [Mission_Info] WHERE 1=1 AND Id=@Id";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) _Id;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (Id)].GetType().Name != "DBNull")
            this.m_iId = Convert.ToInt32(sqlDataReader[nameof (Id)].ToString());
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (TotalCount)].GetType().Name != "DBNull")
            this.m_iTotalCount = Convert.ToInt32(sqlDataReader[nameof (TotalCount)].ToString());
          if (sqlDataReader[nameof (TotalTurn)].GetType().Name != "DBNull")
            this.m_iTotalTurn = Convert.ToInt32(sqlDataReader[nameof (TotalTurn)].ToString());
          if (sqlDataReader[nameof (Script)].GetType().Name != "DBNull")
            this.m_strScript = sqlDataReader[nameof (Script)].ToString();
          if (sqlDataReader[nameof (Success)].GetType().Name != "DBNull")
            this.m_strSuccess = sqlDataReader[nameof (Success)].ToString();
          if (sqlDataReader[nameof (Failure)].GetType().Name != "DBNull")
            this.m_strFailure = sqlDataReader[nameof (Failure)].ToString();
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (IncrementDelay)].GetType().Name != "DBNull")
            this.m_iIncrementDelay = Convert.ToInt32(sqlDataReader[nameof (IncrementDelay)].ToString());
          if (sqlDataReader[nameof (Delay)].GetType().Name != "DBNull")
            this.m_iDelay = Convert.ToInt32(sqlDataReader[nameof (Delay)].ToString());
          if (sqlDataReader[nameof (Title)].GetType().Name != "DBNull")
            this.m_strTitle = sqlDataReader[nameof (Title)].ToString();
          if (sqlDataReader[nameof (Param1)].GetType().Name != "DBNull")
            this.m_iParam1 = Convert.ToInt32(sqlDataReader[nameof (Param1)].ToString());
          if (sqlDataReader[nameof (Param2)].GetType().Name != "DBNull")
            this.m_iParam2 = Convert.ToInt32(sqlDataReader[nameof (Param2)].ToString());
          this.m_iOldId = this.m_iId;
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
      string cmdText = "INSERT INTO [Mission_Info] ([Id],[Name],[TotalCount],[TotalTurn],[Script],[Success],[Failure],[Description],[IncrementDelay],[Delay],[Title],[Param1],[Param2])  VALUES (@Id, @Name, @TotalCount, @TotalTurn, @Script, @Success, @Failure, @Description, @IncrementDelay, @Delay, @Title, @Param1, @Param2);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) this.m_iId;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@TotalCount", SqlDbType.Int).Value = (object) this.m_iTotalCount;
        sqlCommand.Parameters.Add("@TotalTurn", SqlDbType.Int).Value = (object) this.m_iTotalTurn;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSuccess != null)
          sqlCommand.Parameters.Add("@Success", SqlDbType.NVarChar).Value = (object) this.m_strSuccess;
        else
          sqlCommand.Parameters.Add("@Success", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strFailure != null)
          sqlCommand.Parameters.Add("@Failure", SqlDbType.NVarChar).Value = (object) this.m_strFailure;
        else
          sqlCommand.Parameters.Add("@Failure", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IncrementDelay", SqlDbType.Int).Value = (object) this.m_iIncrementDelay;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Param1", SqlDbType.Int).Value = (object) this.m_iParam1;
        sqlCommand.Parameters.Add("@Param2", SqlDbType.Int).Value = (object) this.m_iParam2;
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
      string cmdText = "UPDATE [Mission_Info] SET [Id] = @Id, [Name] = @Name, [TotalCount] = @TotalCount, [TotalTurn] = @TotalTurn, [Script] = @Script, [Success] = @Success, [Failure] = @Failure, [Description] = @Description, [IncrementDelay] = @IncrementDelay, [Delay] = @Delay, [Title] = @Title, [Param1] = @Param1, [Param2] = @Param2 WHERE Id = @OldId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) this.m_iId;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@TotalCount", SqlDbType.Int).Value = (object) this.m_iTotalCount;
        sqlCommand.Parameters.Add("@TotalTurn", SqlDbType.Int).Value = (object) this.m_iTotalTurn;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSuccess != null)
          sqlCommand.Parameters.Add("@Success", SqlDbType.NVarChar).Value = (object) this.m_strSuccess;
        else
          sqlCommand.Parameters.Add("@Success", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strFailure != null)
          sqlCommand.Parameters.Add("@Failure", SqlDbType.NVarChar).Value = (object) this.m_strFailure;
        else
          sqlCommand.Parameters.Add("@Failure", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IncrementDelay", SqlDbType.Int).Value = (object) this.m_iIncrementDelay;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Param1", SqlDbType.Int).Value = (object) this.m_iParam1;
        sqlCommand.Parameters.Add("@Param2", SqlDbType.Int).Value = (object) this.m_iParam2;
        sqlCommand.Parameters.Add("@OldId", SqlDbType.Int).Value = (object) this.m_iOldId;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_24;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_24;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_24:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Mission_Info] WHERE 1=1  AND [Id] = @Id";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) this.m_iId;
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
        strArray1[0] = "INSERT INTO [Mission_Info] ([Id],[Name],[TotalCount],[TotalTurn],[Script],[Success],[Failure],[Description],[IncrementDelay],[Delay],[Title],[Param1],[Param2])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.Id;
        string str1 = "'" + (object) this.Id + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        string[] strArray3 = strArray1;
        int totalCount = this.TotalCount;
        string str2 = "'" + (object) this.TotalCount + "'";
        strArray3[5] = str2;
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int totalTurn = this.TotalTurn;
        string str3 = "'" + (object) this.TotalTurn + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        strArray1[9] = this.Script == null ? "NULL" : "N'" + this.Script + "'";
        strArray1[10] = ", ";
        strArray1[11] = this.Success == null ? "NULL" : "N'" + this.Success + "'";
        strArray1[12] = ", ";
        strArray1[13] = this.Failure == null ? "NULL" : "N'" + this.Failure + "'";
        strArray1[14] = ", ";
        strArray1[15] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[16] = ", ";
        string[] strArray5 = strArray1;
        int incrementDelay = this.IncrementDelay;
        string str4 = "'" + (object) this.IncrementDelay + "'";
        strArray5[17] = str4;
        strArray1[18] = ", ";
        string[] strArray6 = strArray1;
        int delay = this.Delay;
        string str5 = "'" + (object) this.Delay + "'";
        strArray6[19] = str5;
        strArray1[20] = ", ";
        strArray1[21] = this.Title == null ? "NULL" : "N'" + this.Title + "'";
        strArray1[22] = ", ";
        string[] strArray7 = strArray1;
        int num1 = this.Param1;
        string str6 = "'" + (object) this.Param1 + "'";
        strArray7[23] = str6;
        strArray1[24] = ", ";
        string[] strArray8 = strArray1;
        int num2 = this.Param2;
        string str7 = "'" + (object) this.Param2 + "'";
        strArray8[25] = str7;
        strArray1[26] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[29];
        objArray1[0] = (object) "UPDATE [Mission_Info] SET [Id] = ";
        object[] objArray2 = objArray1;
        int id = this.Id;
        string str1 = "'" + (object) this.Id + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [TotalCount] = ";
        object[] objArray3 = objArray1;
        int totalCount = this.TotalCount;
        string str2 = "'" + (object) this.TotalCount + "'";
        objArray3[5] = (object) str2;
        objArray1[6] = (object) ", [TotalTurn] = ";
        object[] objArray4 = objArray1;
        int totalTurn = this.TotalTurn;
        string str3 = "'" + (object) this.TotalTurn + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [Script] = ";
        objArray1[9] = this.Script == null ? (object) "NULL" : (object) ("N'" + this.Script + "'");
        objArray1[10] = (object) ", [Success] = ";
        objArray1[11] = this.Success == null ? (object) "NULL" : (object) ("N'" + this.Success + "'");
        objArray1[12] = (object) ", [Failure] = ";
        objArray1[13] = this.Failure == null ? (object) "NULL" : (object) ("N'" + this.Failure + "'");
        objArray1[14] = (object) ", [Description] = ";
        objArray1[15] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[16] = (object) ", [IncrementDelay] = ";
        object[] objArray5 = objArray1;
        int incrementDelay = this.IncrementDelay;
        string str4 = "'" + (object) this.IncrementDelay + "'";
        objArray5[17] = (object) str4;
        objArray1[18] = (object) ", [Delay] = ";
        object[] objArray6 = objArray1;
        int delay = this.Delay;
        string str5 = "'" + (object) this.Delay + "'";
        objArray6[19] = (object) str5;
        objArray1[20] = (object) ", [Title] = ";
        objArray1[21] = this.Title == null ? (object) "NULL" : (object) ("N'" + this.Title + "'");
        objArray1[22] = (object) ", [Param1] = ";
        object[] objArray7 = objArray1;
        int num1 = this.Param1;
        string str6 = "'" + (object) this.Param1 + "'";
        objArray7[23] = (object) str6;
        objArray1[24] = (object) ", [Param2] = ";
        object[] objArray8 = objArray1;
        int num2 = this.Param2;
        string str7 = "'" + (object) this.Param2 + "'";
        objArray8[25] = (object) str7;
        objArray1[26] = (object) " WHERE Id = '";
        objArray1[27] = (object) this.m_iOldId;
        objArray1[28] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.Id;
        return "DELETE FROM [Mission_Info] WHERE 1=1  AND [Id] = " + ("'" + (object) this.Id + "'");
      }
    }
  }
}
