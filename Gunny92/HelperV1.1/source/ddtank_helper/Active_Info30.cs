// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Active_Info30
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Active_Info30
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iActiveID;
    private string m_strTitle;
    private string m_strDescription;
    private string m_strContent;
    private string m_strAwardContent;
    private int m_iHasKey;
    private DateTime m_dteStartDate;
    private DateTime m_dteEndDate;
    private bool m_bIsOnly;
    private int m_iType;
    private string m_strActionTimeContent;
    private int m_iOldActiveID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ActiveID
    {
      get => this.m_iActiveID;
      set => this.m_iActiveID = value;
    }

    public string Title
    {
      get => this.m_strTitle;
      set => this.m_strTitle = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public string Content
    {
      get => this.m_strContent;
      set => this.m_strContent = value;
    }

    public string AwardContent
    {
      get => this.m_strAwardContent;
      set => this.m_strAwardContent = value;
    }

    public int HasKey
    {
      get => this.m_iHasKey;
      set => this.m_iHasKey = value;
    }

    public DateTime StartDate
    {
      get => this.m_dteStartDate;
      set => this.m_dteStartDate = value;
    }

    public DateTime EndDate
    {
      get => this.m_dteEndDate;
      set => this.m_dteEndDate = value;
    }

    public bool IsOnly
    {
      get => this.m_bIsOnly;
      set => this.m_bIsOnly = value;
    }

    public int Type
    {
      get => this.m_iType;
      set => this.m_iType = value;
    }

    public string ActionTimeContent
    {
      get => this.m_strActionTimeContent;
      set => this.m_strActionTimeContent = value;
    }

    public Active_Info30()
    {
    }

    public Active_Info30(int _ActiveID)
    {
      string cmdText = "SELECT * FROM [Active] WHERE 1=1 AND ActiveID=@ActiveID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) _ActiveID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (ActiveID)].GetType().Name != "DBNull")
            this.m_iActiveID = Convert.ToInt32(sqlDataReader[nameof (ActiveID)].ToString());
          if (sqlDataReader[nameof (Title)].GetType().Name != "DBNull")
            this.m_strTitle = sqlDataReader[nameof (Title)].ToString();
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (Content)].GetType().Name != "DBNull")
            this.m_strContent = sqlDataReader[nameof (Content)].ToString();
          if (sqlDataReader[nameof (AwardContent)].GetType().Name != "DBNull")
            this.m_strAwardContent = sqlDataReader[nameof (AwardContent)].ToString();
          if (sqlDataReader[nameof (HasKey)].GetType().Name != "DBNull")
            this.m_iHasKey = Convert.ToInt32(sqlDataReader[nameof (HasKey)].ToString());
          if (sqlDataReader[nameof (StartDate)].GetType().Name != "DBNull")
            this.m_dteStartDate = (DateTime) sqlDataReader[nameof (StartDate)];
          if (sqlDataReader[nameof (EndDate)].GetType().Name != "DBNull")
            this.m_dteEndDate = (DateTime) sqlDataReader[nameof (EndDate)];
          if (sqlDataReader[nameof (IsOnly)].GetType().Name != "DBNull")
            this.m_bIsOnly = Convert.ToBoolean(sqlDataReader[nameof (IsOnly)]);
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (ActionTimeContent)].GetType().Name != "DBNull")
            this.m_strActionTimeContent = sqlDataReader[nameof (ActionTimeContent)].ToString();
          this.m_iOldActiveID = this.m_iActiveID;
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
      string cmdText = "INSERT INTO [Active] ([ActiveID],[Title],[Description],[Content],[AwardContent],[HasKey],[StartDate],[EndDate],[IsOnly],[Type],[ActionTimeContent])  VALUES (@ActiveID, @Title, @Description, @Content, @AwardContent, @HasKey, @StartDate, @EndDate, @IsOnly, @Type, @ActionTimeContent);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strContent != null)
          sqlCommand.Parameters.Add("@Content", SqlDbType.NVarChar).Value = (object) this.m_strContent;
        else
          sqlCommand.Parameters.Add("@Content", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strAwardContent != null)
          sqlCommand.Parameters.Add("@AwardContent", SqlDbType.NVarChar).Value = (object) this.m_strAwardContent;
        else
          sqlCommand.Parameters.Add("@AwardContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@HasKey", SqlDbType.Int).Value = (object) this.m_iHasKey;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsOnly", SqlDbType.Bit).Value = (object) this.m_bIsOnly;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strActionTimeContent != null)
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) this.m_strActionTimeContent;
        else
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Active] SET [ActiveID] = @ActiveID, [Title] = @Title, [Description] = @Description, [Content] = @Content, [AwardContent] = @AwardContent, [HasKey] = @HasKey, [StartDate] = @StartDate, [EndDate] = @EndDate, [IsOnly] = @IsOnly, [Type] = @Type, [ActionTimeContent] = @ActionTimeContent WHERE ActiveID = @OldActiveID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
        if (this.m_strTitle != null)
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) this.m_strTitle;
        else
          sqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strContent != null)
          sqlCommand.Parameters.Add("@Content", SqlDbType.NVarChar).Value = (object) this.m_strContent;
        else
          sqlCommand.Parameters.Add("@Content", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strAwardContent != null)
          sqlCommand.Parameters.Add("@AwardContent", SqlDbType.NVarChar).Value = (object) this.m_strAwardContent;
        else
          sqlCommand.Parameters.Add("@AwardContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@HasKey", SqlDbType.Int).Value = (object) this.m_iHasKey;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsOnly", SqlDbType.Bit).Value = (object) this.m_bIsOnly;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strActionTimeContent != null)
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) this.m_strActionTimeContent;
        else
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldActiveID", SqlDbType.Int).Value = (object) this.m_iOldActiveID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_27;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_27;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_27:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Active] WHERE 1=1  AND [ActiveID] = @ActiveID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ActiveID", SqlDbType.Int).Value = (object) this.m_iActiveID;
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
        string[] strArray1 = new string[23];
        strArray1[0] = "INSERT INTO [Active] ([ActiveID],[Title],[Description],[Content],[AwardContent],[HasKey],[StartDate],[EndDate],[IsOnly],[Type],[ActionTimeContent])  VALUES (";
        string[] strArray2 = strArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Title == null ? "NULL" : "N'" + this.Title + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[6] = ", ";
        strArray1[7] = this.Content == null ? "NULL" : "N'" + this.Content + "'";
        strArray1[8] = ", ";
        strArray1[9] = this.AwardContent == null ? "NULL" : "N'" + this.AwardContent + "'";
        strArray1[10] = ", ";
        string[] strArray3 = strArray1;
        int hasKey = this.HasKey;
        string str2 = "'" + (object) this.HasKey + "'";
        strArray3[11] = str2;
        strArray1[12] = ", ";
        string[] strArray4 = strArray1;
        DateTime startDate = this.StartDate;
        string str3 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray4[13] = str3;
        strArray1[14] = ", ";
        string[] strArray5 = strArray1;
        DateTime endDate = this.EndDate;
        string str4 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray5[15] = str4;
        strArray1[16] = ", ";
        string[] strArray6 = strArray1;
        int num = this.IsOnly ? 1 : 0;
        string str5 = "N'" + (object) (this.IsOnly ? 1 : 0) + "'";
        strArray6[17] = str5;
        strArray1[18] = ", ";
        string[] strArray7 = strArray1;
        int type = this.Type;
        string str6 = "'" + (object) this.Type + "'";
        strArray7[19] = str6;
        strArray1[20] = ", ";
        strArray1[21] = this.ActionTimeContent == null ? "NULL" : "N'" + this.ActionTimeContent + "'";
        strArray1[22] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[25];
        objArray1[0] = (object) "UPDATE [Active] SET [ActiveID] = ";
        object[] objArray2 = objArray1;
        int activeId = this.ActiveID;
        string str1 = "'" + (object) this.ActiveID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Title] = ";
        objArray1[3] = this.Title == null ? (object) "NULL" : (object) ("N'" + this.Title + "'");
        objArray1[4] = (object) ", [Description] = ";
        objArray1[5] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[6] = (object) ", [Content] = ";
        objArray1[7] = this.Content == null ? (object) "NULL" : (object) ("N'" + this.Content + "'");
        objArray1[8] = (object) ", [AwardContent] = ";
        objArray1[9] = this.AwardContent == null ? (object) "NULL" : (object) ("N'" + this.AwardContent + "'");
        objArray1[10] = (object) ", [HasKey] = ";
        object[] objArray3 = objArray1;
        int hasKey = this.HasKey;
        string str2 = "'" + (object) this.HasKey + "'";
        objArray3[11] = (object) str2;
        objArray1[12] = (object) ", [StartDate] = ";
        object[] objArray4 = objArray1;
        DateTime startDate = this.StartDate;
        string str3 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray4[13] = (object) str3;
        objArray1[14] = (object) ", [EndDate] = ";
        object[] objArray5 = objArray1;
        DateTime endDate = this.EndDate;
        string str4 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray5[15] = (object) str4;
        objArray1[16] = (object) ", [IsOnly] = ";
        object[] objArray6 = objArray1;
        int num = this.IsOnly ? 1 : 0;
        string str5 = "N'" + (object) (this.IsOnly ? 1 : 0) + "'";
        objArray6[17] = (object) str5;
        objArray1[18] = (object) ", [Type] = ";
        object[] objArray7 = objArray1;
        int type = this.Type;
        string str6 = "'" + (object) this.Type + "'";
        objArray7[19] = (object) str6;
        objArray1[20] = (object) ", [ActionTimeContent] = ";
        objArray1[21] = this.ActionTimeContent == null ? (object) "NULL" : (object) ("N'" + this.ActionTimeContent + "'");
        objArray1[22] = (object) " WHERE ActiveID = '";
        objArray1[23] = (object) this.m_iOldActiveID;
        objArray1[24] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int activeId = this.ActiveID;
        return "DELETE FROM [Active] WHERE 1=1  AND [ActiveID] = " + ("'" + (object) this.ActiveID + "'");
      }
    }
  }
}
