// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Yahoo_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Yahoo_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strNickName;
    private int m_iAwardID;
    private string m_strCode;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public string NickName
    {
      get => this.m_strNickName;
      set => this.m_strNickName = value;
    }

    public int AwardID
    {
      get => this.m_iAwardID;
      set => this.m_iAwardID = value;
    }

    public string Code
    {
      get => this.m_strCode;
      set => this.m_strCode = value;
    }

    public Yahoo_Info()
    {
    }

    public Yahoo_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Yahoo] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (NickName)].GetType().Name != "DBNull")
            this.m_strNickName = sqlDataReader[nameof (NickName)].ToString();
          if (sqlDataReader[nameof (AwardID)].GetType().Name != "DBNull")
            this.m_iAwardID = Convert.ToInt32(sqlDataReader[nameof (AwardID)].ToString());
          if (sqlDataReader[nameof (Code)].GetType().Name != "DBNull")
            this.m_strCode = sqlDataReader[nameof (Code)].ToString();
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
      string cmdText = "INSERT INTO [Yahoo] ([NickName],[AwardID],[Code])  OUTPUT [INSERTED].[ID] VALUES (@NickName, @AwardID, @Code);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        if (this.m_strNickName != null)
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) this.m_strNickName;
        else
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@AwardID", SqlDbType.Int).Value = (object) this.m_iAwardID;
        if (this.m_strCode != null)
          sqlCommand.Parameters.Add("@Code", SqlDbType.NVarChar).Value = (object) this.m_strCode;
        else
          sqlCommand.Parameters.Add("@Code", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Yahoo] SET [NickName] = @NickName, [AwardID] = @AwardID, [Code] = @Code WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        if (this.m_strNickName != null)
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) this.m_strNickName;
        else
          sqlCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@AwardID", SqlDbType.Int).Value = (object) this.m_iAwardID;
        if (this.m_strCode != null)
          sqlCommand.Parameters.Add("@Code", SqlDbType.NVarChar).Value = (object) this.m_strCode;
        else
          sqlCommand.Parameters.Add("@Code", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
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
      string cmdText = "DELETE FROM [Yahoo] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[7]
        {
          "INSERT INTO [Yahoo] ([NickName],[AwardID],[Code])  OUTPUT [INSERTED].[ID] VALUES (",
          this.NickName == null ? "NULL" : "N'" + this.NickName + "'",
          ", ",
          null,
          null,
          null,
          null
        };
        string[] strArray2 = strArray1;
        int awardId = this.AwardID;
        string str = "'" + (object) this.AwardID + "'";
        strArray2[3] = str;
        strArray1[4] = ", ";
        strArray1[5] = this.Code == null ? "NULL" : "N'" + this.Code + "'";
        strArray1[6] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[9];
        objArray1[0] = (object) "UPDATE [Yahoo] SET [NickName] = ";
        objArray1[1] = this.NickName == null ? (object) "NULL" : (object) ("N'" + this.NickName + "'");
        objArray1[2] = (object) ", [AwardID] = ";
        object[] objArray2 = objArray1;
        int awardId = this.AwardID;
        string str = "'" + (object) this.AwardID + "'";
        objArray2[3] = (object) str;
        objArray1[4] = (object) ", [Code] = ";
        objArray1[5] = this.Code == null ? (object) "NULL" : (object) ("N'" + this.Code + "'");
        objArray1[6] = (object) " WHERE ID = '";
        objArray1[7] = (object) this.m_iOldID;
        objArray1[8] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Yahoo] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
