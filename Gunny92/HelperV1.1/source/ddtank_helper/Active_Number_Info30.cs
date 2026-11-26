// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Active_Number_Info30
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Active_Number_Info30
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private string m_strAwardID;
    private int m_iActiveID;
    private bool m_bPullDown;
    private DateTime m_dteGetDate;
    private int m_iUserID;
    private int m_iMark;
    private string m_strOldAwardID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public string AwardID
    {
      get => this.m_strAwardID;
      set => this.m_strAwardID = value;
    }

    public int ActiveID
    {
      get => this.m_iActiveID;
      set => this.m_iActiveID = value;
    }

    public bool PullDown
    {
      get => this.m_bPullDown;
      set => this.m_bPullDown = value;
    }

    public DateTime GetDate
    {
      get => this.m_dteGetDate;
      set => this.m_dteGetDate = value;
    }

    public int UserID
    {
      get => this.m_iUserID;
      set => this.m_iUserID = value;
    }

    public int Mark
    {
      get => this.m_iMark;
      set => this.m_iMark = value;
    }

    public Active_Number_Info30()
    {
    }

    public Active_Number_Info30(int _ActiveID)
    {
      string cmdText = "SELECT * FROM [Active_Number] WHERE 1=1 AND ActiveID=@ActiveID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.NVarChar).Value = (object) this.ActiveID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (AwardID)].GetType().Name != "DBNull")
            this.m_strAwardID = sqlDataReader[nameof (AwardID)].ToString();
          if (sqlDataReader[nameof (ActiveID)].GetType().Name != "DBNull")
            this.m_iActiveID = Convert.ToInt32(sqlDataReader[nameof (ActiveID)].ToString());
          if (sqlDataReader[nameof (PullDown)].GetType().Name != "DBNull")
            this.m_bPullDown = (bool) sqlDataReader[nameof (PullDown)];
          if (sqlDataReader[nameof (GetDate)].GetType().Name != "DBNull")
            this.m_dteGetDate = (DateTime) sqlDataReader[nameof (GetDate)];
          if (sqlDataReader[nameof (UserID)].GetType().Name != "DBNull")
            this.m_iUserID = Convert.ToInt32(sqlDataReader[nameof (UserID)].ToString());
          if (sqlDataReader[nameof (Mark)].GetType().Name != "DBNull")
            this.m_iMark = Convert.ToInt32(sqlDataReader[nameof (Mark)].ToString());
          this.m_strOldAwardID = this.m_strAwardID;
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
      string cmdText = "INSERT INTO [Active_Number] ([AwardID],[ActiveID],[PullDown],[GetDate],[UserID],[Mark])  VALUES (@AwardID, @ActiveID, @PullDown, @GetDate, @UserID, @Mark);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        if (this.m_strAwardID != null)
          sqlCommand.Parameters.Add("@AwardID", SqlDbType.NVarChar).Value = (object) this.m_strAwardID;
        else
          sqlCommand.Parameters.Add("@AwardID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        sqlCommand.Parameters.Add("@PullDown", SqlDbType.Bit).Value = (object) this.m_bPullDown;
        if (this.m_dteGetDate != new DateTime())
          sqlCommand.Parameters.Add("@GetDate", SqlDbType.DateTime).Value = (object) this.m_dteGetDate;
        else
          sqlCommand.Parameters.Add("@GetDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@Mark", SqlDbType.Int).Value = (object) this.m_iMark;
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
      string cmdText = "UPDATE [Active_Number] SET [AwardID] = @AwardID, [ActiveID] = @ActiveID, [PullDown] = @PullDown, [GetDate] = @GetDate, [UserID] = @UserID, [Mark] = @Mark WHERE AwardID = @OldAwardID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        if (this.m_strAwardID != null)
          sqlCommand.Parameters.Add("@AwardID", SqlDbType.NVarChar).Value = (object) this.m_strAwardID;
        else
          sqlCommand.Parameters.Add("@AwardID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        sqlCommand.Parameters.Add("@PullDown", SqlDbType.Bit).Value = (object) this.m_bPullDown;
        if (this.m_dteGetDate != new DateTime())
          sqlCommand.Parameters.Add("@GetDate", SqlDbType.DateTime).Value = (object) this.m_dteGetDate;
        else
          sqlCommand.Parameters.Add("@GetDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@Mark", SqlDbType.Int).Value = (object) this.m_iMark;
        sqlCommand.Parameters.Add("@OldAwardID", SqlDbType.NVarChar).Value = (object) this.m_strOldAwardID;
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
      string cmdText = "DELETE FROM [Active_Number] WHERE 1=1  AND [AwardID] = @AwardID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@AwardID", SqlDbType.NVarChar).Value = (object) this.m_strAwardID;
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
        string[] strArray1 = new string[13];
        strArray1[0] = "INSERT INTO [Active_Number] ([AwardID],[ActiveID],[PullDown],[GetDate],[UserID],[Mark])  VALUES (";
        strArray1[1] = this.AwardID == null ? "NULL" : "N'" + this.AwardID + "'";
        strArray1[2] = ", ";
        string[] strArray2 = strArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        strArray2[3] = str1;
        strArray1[4] = ", ";
        string[] strArray3 = strArray1;
        int num = this.PullDown ? 1 : 0;
        string str2 = "N'" + (object) (this.PullDown ? 1 : 0) + "'";
        strArray3[5] = str2;
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        DateTime getDate = this.GetDate;
        string str3 = "'" + this.GetDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int userId = this.UserID;
        string str4 = "'" + (object) this.UserID + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int mark = this.Mark;
        string str5 = "'" + (object) this.Mark + "'";
        strArray6[11] = str5;
        strArray1[12] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        string[] strArray1 = new string[14];
        strArray1[0] = "UPDATE [Active_Number] SET [AwardID] = ";
        strArray1[1] = this.AwardID == null ? "NULL" : "N'" + this.AwardID + "'";
        strArray1[2] = ", [ActiveID] = ";
        string[] strArray2 = strArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        strArray2[3] = str1;
        strArray1[4] = ", [PullDown] = ";
        string[] strArray3 = strArray1;
        int num = this.PullDown ? 1 : 0;
        string str2 = "N'" + (object) (this.PullDown ? 1 : 0) + "'";
        strArray3[5] = str2;
        strArray1[6] = ", [GetDate] = ";
        string[] strArray4 = strArray1;
        DateTime getDate = this.GetDate;
        string str3 = "'" + this.GetDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray4[7] = str3;
        strArray1[8] = ", [UserID] = ";
        string[] strArray5 = strArray1;
        int userId = this.UserID;
        string str4 = "'" + (object) this.UserID + "'";
        strArray5[9] = str4;
        strArray1[10] = ", [Mark] = ";
        string[] strArray6 = strArray1;
        int mark = this.Mark;
        string str5 = "'" + (object) this.Mark + "'";
        strArray6[11] = str5;
        strArray1[12] = " WHERE AwardID = ";
        strArray1[13] = this.m_strOldAwardID == null ? "NULL" : "N'" + this.m_strOldAwardID + "'";
        return string.Concat(strArray1);
      }
    }

    public string DeleteQuery => "DELETE FROM [Active_Number] WHERE 1=1  AND [AwardID] = " + (this.AwardID == null ? "NULL" : "N'" + this.AwardID + "'");
  }
}
