// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Drop_Condiction_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Drop_Condiction_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iDropID;
    private int m_iCondictionType;
    private string m_strPara1;
    private string m_strPara2;
    private int m_iOldDropID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int DropID
    {
      get => this.m_iDropID;
      set => this.m_iDropID = value;
    }

    public int CondictionType
    {
      get => this.m_iCondictionType;
      set => this.m_iCondictionType = value;
    }

    public string Para1
    {
      get => this.m_strPara1;
      set => this.m_strPara1 = value;
    }

    public string Para2
    {
      get => this.m_strPara2;
      set => this.m_strPara2 = value;
    }

    public Drop_Condiction_Info()
    {
    }

    public Drop_Condiction_Info(int _DropID)
    {
      string cmdText = "SELECT * FROM [Drop_Condiction] WHERE 1=1 AND DropID=@DropID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@DropID", SqlDbType.Int).Value = (object) _DropID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (DropID)].GetType().Name != "DBNull")
            this.m_iDropID = Convert.ToInt32(sqlDataReader[nameof (DropID)].ToString());
          if (sqlDataReader[nameof (CondictionType)].GetType().Name != "DBNull")
            this.m_iCondictionType = Convert.ToInt32(sqlDataReader[nameof (CondictionType)].ToString());
          if (sqlDataReader[nameof (Para1)].GetType().Name != "DBNull")
            this.m_strPara1 = sqlDataReader[nameof (Para1)].ToString();
          if (sqlDataReader[nameof (Para2)].GetType().Name != "DBNull")
            this.m_strPara2 = sqlDataReader[nameof (Para2)].ToString();
          this.m_iOldDropID = this.m_iDropID;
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
      string cmdText = "INSERT INTO [Drop_Condiction] ([DropID],[CondictionType],[Para1],[Para2])  VALUES (@DropID, @CondictionType, @Para1, @Para2);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@DropID", SqlDbType.Int).Value = (object) this.m_iDropID;
        sqlCommand.Parameters.Add("@CondictionType", SqlDbType.Int).Value = (object) this.m_iCondictionType;
        if (this.m_strPara1 != null)
          sqlCommand.Parameters.Add("@Para1", SqlDbType.NVarChar).Value = (object) this.m_strPara1;
        else
          sqlCommand.Parameters.Add("@Para1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPara2 != null)
          sqlCommand.Parameters.Add("@Para2", SqlDbType.NVarChar).Value = (object) this.m_strPara2;
        else
          sqlCommand.Parameters.Add("@Para2", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Drop_Condiction] SET [DropID] = @DropID, [CondictionType] = @CondictionType, [Para1] = @Para1, [Para2] = @Para2 WHERE DropID = @OldDropID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@DropID", SqlDbType.Int).Value = (object) this.m_iDropID;
        sqlCommand.Parameters.Add("@CondictionType", SqlDbType.Int).Value = (object) this.m_iCondictionType;
        if (this.m_strPara1 != null)
          sqlCommand.Parameters.Add("@Para1", SqlDbType.NVarChar).Value = (object) this.m_strPara1;
        else
          sqlCommand.Parameters.Add("@Para1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPara2 != null)
          sqlCommand.Parameters.Add("@Para2", SqlDbType.NVarChar).Value = (object) this.m_strPara2;
        else
          sqlCommand.Parameters.Add("@Para2", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldDropID", SqlDbType.Int).Value = (object) this.m_iOldDropID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_12;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_12;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_12:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Drop_Condiction] WHERE 1=1  AND [DropID] = @DropID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@DropID", SqlDbType.Int).Value = (object) this.m_iDropID;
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
        string[] strArray1 = new string[9];
        strArray1[0] = "INSERT INTO [Drop_Condiction] ([DropID],[CondictionType],[Para1],[Para2])  VALUES (";
        string[] strArray2 = strArray1;
        int dropId = this.DropID;
        string str1 = "'" + (object) this.DropID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int condictionType = this.CondictionType;
        string str2 = "'" + (object) this.CondictionType + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        strArray1[5] = this.Para1 == null ? "NULL" : "N'" + this.Para1 + "'";
        strArray1[6] = ", ";
        strArray1[7] = this.Para2 == null ? "NULL" : "N'" + this.Para2 + "'";
        strArray1[8] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[11];
        objArray1[0] = (object) "UPDATE [Drop_Condiction] SET [DropID] = ";
        object[] objArray2 = objArray1;
        int dropId = this.DropID;
        string str1 = "'" + (object) this.DropID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [CondictionType] = ";
        object[] objArray3 = objArray1;
        int condictionType = this.CondictionType;
        string str2 = "'" + (object) this.CondictionType + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Para1] = ";
        objArray1[5] = this.Para1 == null ? (object) "NULL" : (object) ("N'" + this.Para1 + "'");
        objArray1[6] = (object) ", [Para2] = ";
        objArray1[7] = this.Para2 == null ? (object) "NULL" : (object) ("N'" + this.Para2 + "'");
        objArray1[8] = (object) " WHERE DropID = '";
        objArray1[9] = (object) this.m_iOldDropID;
        objArray1[10] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int dropId = this.DropID;
        return "DELETE FROM [Drop_Condiction] WHERE 1=1  AND [DropID] = " + ("'" + (object) this.DropID + "'");
      }
    }
  }
}
