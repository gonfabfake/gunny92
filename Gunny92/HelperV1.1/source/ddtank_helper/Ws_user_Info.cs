// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Ws_user_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Ws_user_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iid;
    private string m_strUserName;
    private string m_strPassword;
    private int m_iUserId;
    private string m_strEmail;
    private int m_iPhone;
    private int m_iCash;
    private int m_iSpinTime;
    private int m_iCurrentSpin;
    private string m_strOldUserName;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int id
    {
      get => this.m_iid;
      set => this.m_iid = value;
    }

    public string UserName
    {
      get => this.m_strUserName;
      set => this.m_strUserName = value;
    }

    public string Password
    {
      get => this.m_strPassword;
      set => this.m_strPassword = value;
    }

    public int UserId
    {
      get => this.m_iUserId;
      set => this.m_iUserId = value;
    }

    public string Email
    {
      get => this.m_strEmail;
      set => this.m_strEmail = value;
    }

    public int Phone
    {
      get => this.m_iPhone;
      set => this.m_iPhone = value;
    }

    public int Cash
    {
      get => this.m_iCash;
      set => this.m_iCash = value;
    }

    public int SpinTime
    {
      get => this.m_iSpinTime;
      set => this.m_iSpinTime = value;
    }

    public int CurrentSpin
    {
      get => this.m_iCurrentSpin;
      set => this.m_iCurrentSpin = value;
    }

    public Ws_user_Info()
    {
    }

    public Ws_user_Info(string _UserName)
    {
      string cmdText = "SELECT * FROM [Ws_user] WHERE 1=1 AND UserName=@UserName";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) _UserName;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (id)].GetType().Name != "DBNull")
            this.m_iid = Convert.ToInt32(sqlDataReader[nameof (id)].ToString());
          if (sqlDataReader[nameof (UserName)].GetType().Name != "DBNull")
            this.m_strUserName = sqlDataReader[nameof (UserName)].ToString();
          if (sqlDataReader[nameof (Password)].GetType().Name != "DBNull")
            this.m_strPassword = sqlDataReader[nameof (Password)].ToString();
          if (sqlDataReader[nameof (UserId)].GetType().Name != "DBNull")
            this.m_iUserId = Convert.ToInt32(sqlDataReader[nameof (UserId)].ToString());
          if (sqlDataReader[nameof (Email)].GetType().Name != "DBNull")
            this.m_strEmail = sqlDataReader[nameof (Email)].ToString();
          if (sqlDataReader[nameof (Phone)].GetType().Name != "DBNull")
            this.m_iPhone = Convert.ToInt32(sqlDataReader[nameof (Phone)].ToString());
          if (sqlDataReader[nameof (Cash)].GetType().Name != "DBNull")
            this.m_iCash = Convert.ToInt32(sqlDataReader[nameof (Cash)].ToString());
          if (sqlDataReader[nameof (SpinTime)].GetType().Name != "DBNull")
            this.m_iSpinTime = Convert.ToInt32(sqlDataReader[nameof (SpinTime)].ToString());
          if (sqlDataReader[nameof (CurrentSpin)].GetType().Name != "DBNull")
            this.m_iCurrentSpin = Convert.ToInt32(sqlDataReader[nameof (CurrentSpin)].ToString());
          this.m_strOldUserName = this.m_strUserName;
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
      string cmdText = "INSERT INTO [Ws_user] ([UserName],[Password],[UserId],[Email],[Phone],[Cash],[SpinTime],[CurrentSpin])  OUTPUT [INSERTED].[id] VALUES (@UserName, @Password, @UserId, @Email, @Phone, @Cash, @SpinTime, @CurrentSpin);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) this.m_iid;
        if (this.m_strUserName != null)
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) this.m_strUserName;
        else
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPassword != null)
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) this.m_strPassword;
        else
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = (object) this.m_iUserId;
        if (this.m_strEmail != null)
          sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar).Value = (object) this.m_strEmail;
        else
          sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Phone", SqlDbType.Int).Value = (object) this.m_iPhone;
        sqlCommand.Parameters.Add("@Cash", SqlDbType.Int).Value = (object) this.m_iCash;
        sqlCommand.Parameters.Add("@SpinTime", SqlDbType.Int).Value = (object) this.m_iSpinTime;
        sqlCommand.Parameters.Add("@CurrentSpin", SqlDbType.Int).Value = (object) this.m_iCurrentSpin;
        this.m_iid = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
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
      string cmdText = "UPDATE [Ws_user] SET [UserName] = @UserName, [Password] = @Password, [UserId] = @UserId, [Email] = @Email, [Phone] = @Phone, [Cash] = @Cash, [SpinTime] = @SpinTime, [CurrentSpin] = @CurrentSpin WHERE UserName = @OldUserName";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) this.m_iid;
        if (this.m_strUserName != null)
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) this.m_strUserName;
        else
          sqlCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPassword != null)
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) this.m_strPassword;
        else
          sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = (object) this.m_iUserId;
        if (this.m_strEmail != null)
          sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar).Value = (object) this.m_strEmail;
        else
          sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Phone", SqlDbType.Int).Value = (object) this.m_iPhone;
        sqlCommand.Parameters.Add("@Cash", SqlDbType.Int).Value = (object) this.m_iCash;
        sqlCommand.Parameters.Add("@SpinTime", SqlDbType.Int).Value = (object) this.m_iSpinTime;
        sqlCommand.Parameters.Add("@CurrentSpin", SqlDbType.Int).Value = (object) this.m_iCurrentSpin;
        sqlCommand.Parameters.Add("@OldUserName", SqlDbType.NVarChar).Value = (object) this.m_strOldUserName;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_15;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_15;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_15:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Ws_user] WHERE 1=1  AND [UserName] = @UserName";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@UserName", SqlDbType.Int).Value = (object) this.m_strUserName;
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
        string[] strArray1 = new string[17];
        strArray1[0] = "INSERT INTO [Ws_user] ([UserName],[Password],[UserId],[Email],[Phone],[Cash],[SpinTime],[CurrentSpin])  OUTPUT [INSERTED].[id] VALUES (";
        strArray1[1] = this.UserName == null ? "NULL" : "N'" + this.UserName + "'";
        strArray1[2] = ", ";
        strArray1[3] = this.Password =CHANGE_ME"NULL" : "N'" + this.Password + "'";
        strArray1[4] = ", ";
        string[] strArray2 = strArray1;
        int userId = this.UserId;
        string str1 = "'" + (object) this.UserId + "'";
        strArray2[5] = str1;
        strArray1[6] = ", ";
        strArray1[7] = this.Email == null ? "NULL" : "N'" + this.Email + "'";
        strArray1[8] = ", ";
        string[] strArray3 = strArray1;
        int phone = this.Phone;
        string str2 = "'" + (object) this.Phone + "'";
        strArray3[9] = str2;
        strArray1[10] = ", ";
        string[] strArray4 = strArray1;
        int cash = this.Cash;
        string str3 = "'" + (object) this.Cash + "'";
        strArray4[11] = str3;
        strArray1[12] = ", ";
        string[] strArray5 = strArray1;
        int spinTime = this.SpinTime;
        string str4 = "'" + (object) this.SpinTime + "'";
        strArray5[13] = str4;
        strArray1[14] = ", ";
        string[] strArray6 = strArray1;
        int currentSpin = this.CurrentSpin;
        string str5 = "'" + (object) this.CurrentSpin + "'";
        strArray6[15] = str5;
        strArray1[16] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        string[] strArray1 = new string[18];
        strArray1[0] = "UPDATE [Ws_user] SET [UserName] = ";
        strArray1[1] = this.UserName == null ? "NULL" : "N'" + this.UserName + "'";
        strArray1[2] = ", [Password] = ";
        strArray1[3] = this.Password =CHANGE_ME"NULL" : "N'" + this.Password + "'";
        strArray1[4] = ", [UserId] = ";
        string[] strArray2 = strArray1;
        int userId = this.UserId;
        string str1 = "'" + (object) this.UserId + "'";
        strArray2[5] = str1;
        strArray1[6] = ", [Email] = ";
        strArray1[7] = this.Email == null ? "NULL" : "N'" + this.Email + "'";
        strArray1[8] = ", [Phone] = ";
        string[] strArray3 = strArray1;
        int phone = this.Phone;
        string str2 = "'" + (object) this.Phone + "'";
        strArray3[9] = str2;
        strArray1[10] = ", [Cash] = ";
        string[] strArray4 = strArray1;
        int cash = this.Cash;
        string str3 = "'" + (object) this.Cash + "'";
        strArray4[11] = str3;
        strArray1[12] = ", [SpinTime] = ";
        string[] strArray5 = strArray1;
        int spinTime = this.SpinTime;
        string str4 = "'" + (object) this.SpinTime + "'";
        strArray5[13] = str4;
        strArray1[14] = ", [CurrentSpin] = ";
        string[] strArray6 = strArray1;
        int currentSpin = this.CurrentSpin;
        string str5 = "'" + (object) this.CurrentSpin + "'";
        strArray6[15] = str5;
        strArray1[16] = " WHERE UserName = ";
        strArray1[17] = this.m_strOldUserName == null ? "NULL" : "N'" + this.m_strOldUserName + "'";
        return string.Concat(strArray1);
      }
    }

    public string DeleteQuery => "DELETE FROM [Ws_user] WHERE 1=1  AND [UserName] = " + (this.UserName == null ? "NULL" : "N'" + this.UserName + "'");
  }
}
