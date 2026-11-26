// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Active_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Active_Info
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
    private int m_iIsOnly;
    private int m_iType;
    private string m_strActionTimeContent;
    private bool m_bIsAdvance;
    private string m_strGoodsExchangeTypes;
    private string m_strGoodsExchangeNum;
    private string m_strlimitType;
    private string m_strlimitValue;
    private bool m_bIsShow;
    private int m_iActiveType;
    private int m_iIconID;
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

    public int IsOnly
    {
      get => this.m_iIsOnly;
      set => this.m_iIsOnly = value;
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

    public bool IsAdvance
    {
      get => this.m_bIsAdvance;
      set => this.m_bIsAdvance = value;
    }

    public string GoodsExchangeTypes
    {
      get => this.m_strGoodsExchangeTypes;
      set => this.m_strGoodsExchangeTypes = value;
    }

    public string GoodsExchangeNum
    {
      get => this.m_strGoodsExchangeNum;
      set => this.m_strGoodsExchangeNum = value;
    }

    public string limitType
    {
      get => this.m_strlimitType;
      set => this.m_strlimitType = value;
    }

    public string limitValue
    {
      get => this.m_strlimitValue;
      set => this.m_strlimitValue = value;
    }

    public bool IsShow
    {
      get => this.m_bIsShow;
      set => this.m_bIsShow = value;
    }

    public int ActiveType
    {
      get => this.m_iActiveType;
      set => this.m_iActiveType = value;
    }

    public int IconID
    {
      get => this.m_iIconID;
      set => this.m_iIconID = value;
    }

    public Active_Info()
    {
    }

    public Active_Info(int _ActiveID)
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
            this.m_iIsOnly = Convert.ToInt32(sqlDataReader[nameof (IsOnly)].ToString());
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (ActionTimeContent)].GetType().Name != "DBNull")
            this.m_strActionTimeContent = sqlDataReader[nameof (ActionTimeContent)].ToString();
          if (sqlDataReader[nameof (IsAdvance)].GetType().Name != "DBNull")
            this.m_bIsAdvance = (bool) sqlDataReader[nameof (IsAdvance)];
          if (sqlDataReader[nameof (GoodsExchangeTypes)].GetType().Name != "DBNull")
            this.m_strGoodsExchangeTypes = sqlDataReader[nameof (GoodsExchangeTypes)].ToString();
          if (sqlDataReader[nameof (GoodsExchangeNum)].GetType().Name != "DBNull")
            this.m_strGoodsExchangeNum = sqlDataReader[nameof (GoodsExchangeNum)].ToString();
          if (sqlDataReader[nameof (limitType)].GetType().Name != "DBNull")
            this.m_strlimitType = sqlDataReader[nameof (limitType)].ToString();
          if (sqlDataReader[nameof (limitValue)].GetType().Name != "DBNull")
            this.m_strlimitValue = sqlDataReader[nameof (limitValue)].ToString();
          if (sqlDataReader[nameof (IsShow)].GetType().Name != "DBNull")
            this.m_bIsShow = (bool) sqlDataReader[nameof (IsShow)];
          if (sqlDataReader[nameof (ActiveType)].GetType().Name != "DBNull")
            this.m_iActiveType = Convert.ToInt32(sqlDataReader[nameof (ActiveType)].ToString());
          if (sqlDataReader[nameof (IconID)].GetType().Name != "DBNull")
            this.m_iIconID = Convert.ToInt32(sqlDataReader[nameof (IconID)].ToString());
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
      string cmdText = "INSERT INTO [Active] ([ActiveID],[Title],[Description],[Content],[AwardContent],[HasKey],[StartDate],[EndDate],[IsOnly],[Type],[ActionTimeContent],[IsAdvance],[GoodsExchangeTypes],[GoodsExchangeNum],[limitType],[limitValue],[IsShow],[ActiveType],[IconID])  VALUES (@ActiveID, @Title, @Description, @Content, @AwardContent, @HasKey, @StartDate, @EndDate, @IsOnly, @Type, @ActionTimeContent, @IsAdvance, @GoodsExchangeTypes, @GoodsExchangeNum, @limitType, @limitValue, @IsShow, @ActiveType, @IconID);";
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
        sqlCommand.Parameters.Add("@IsOnly", SqlDbType.Int).Value = (object) this.m_iIsOnly;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strActionTimeContent != null)
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) this.m_strActionTimeContent;
        else
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsAdvance", SqlDbType.Bit).Value = (object) this.m_bIsAdvance;
        if (this.m_strGoodsExchangeTypes != null)
          sqlCommand.Parameters.Add("@GoodsExchangeTypes", SqlDbType.NVarChar).Value = (object) this.m_strGoodsExchangeTypes;
        else
          sqlCommand.Parameters.Add("@GoodsExchangeTypes", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strGoodsExchangeNum != null)
          sqlCommand.Parameters.Add("@GoodsExchangeNum", SqlDbType.NVarChar).Value = (object) this.m_strGoodsExchangeNum;
        else
          sqlCommand.Parameters.Add("@GoodsExchangeNum", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strlimitType != null)
          sqlCommand.Parameters.Add("@limitType", SqlDbType.NVarChar).Value = (object) this.m_strlimitType;
        else
          sqlCommand.Parameters.Add("@limitType", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strlimitValue != null)
          sqlCommand.Parameters.Add("@limitValue", SqlDbType.NVarChar).Value = (object) this.m_strlimitValue;
        else
          sqlCommand.Parameters.Add("@limitValue", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsShow", SqlDbType.Bit).Value = (object) this.m_bIsShow;
        sqlCommand.Parameters.Add("@ActiveType", SqlDbType.Int).Value = (object) this.m_iActiveType;
        sqlCommand.Parameters.Add("@IconID", SqlDbType.Int).Value = (object) this.m_iIconID;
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
      string cmdText = "UPDATE [Active] SET [ActiveID] = @ActiveID, [Title] = @Title, [Description] = @Description, [Content] = @Content, [AwardContent] = @AwardContent, [HasKey] = @HasKey, [StartDate] = @StartDate, [EndDate] = @EndDate, [IsOnly] = @IsOnly, [Type] = @Type, [ActionTimeContent] = @ActionTimeContent, [IsAdvance] = @IsAdvance, [GoodsExchangeTypes] = @GoodsExchangeTypes, [GoodsExchangeNum] = @GoodsExchangeNum, [limitType] = @limitType, [limitValue] = @limitValue, [IsShow] = @IsShow, [ActiveType] = @ActiveType, [IconID] = @IconID WHERE ActiveID = @OldActiveID";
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
        sqlCommand.Parameters.Add("@IsOnly", SqlDbType.Int).Value = (object) this.m_iIsOnly;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strActionTimeContent != null)
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) this.m_strActionTimeContent;
        else
          sqlCommand.Parameters.Add("@ActionTimeContent", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsAdvance", SqlDbType.Bit).Value = (object) this.m_bIsAdvance;
        if (this.m_strGoodsExchangeTypes != null)
          sqlCommand.Parameters.Add("@GoodsExchangeTypes", SqlDbType.NVarChar).Value = (object) this.m_strGoodsExchangeTypes;
        else
          sqlCommand.Parameters.Add("@GoodsExchangeTypes", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strGoodsExchangeNum != null)
          sqlCommand.Parameters.Add("@GoodsExchangeNum", SqlDbType.NVarChar).Value = (object) this.m_strGoodsExchangeNum;
        else
          sqlCommand.Parameters.Add("@GoodsExchangeNum", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strlimitType != null)
          sqlCommand.Parameters.Add("@limitType", SqlDbType.NVarChar).Value = (object) this.m_strlimitType;
        else
          sqlCommand.Parameters.Add("@limitType", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strlimitValue != null)
          sqlCommand.Parameters.Add("@limitValue", SqlDbType.NVarChar).Value = (object) this.m_strlimitValue;
        else
          sqlCommand.Parameters.Add("@limitValue", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsShow", SqlDbType.Bit).Value = (object) this.m_bIsShow;
        sqlCommand.Parameters.Add("@ActiveType", SqlDbType.Int).Value = (object) this.m_iActiveType;
        sqlCommand.Parameters.Add("@IconID", SqlDbType.Int).Value = (object) this.m_iIconID;
        sqlCommand.Parameters.Add("@OldActiveID", SqlDbType.Int).Value = (object) this.m_iOldActiveID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_39;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_39;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_39:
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
        string[] strArray1 = new string[39];
        strArray1[0] = "INSERT INTO [Active] ([ActiveID],[Title],[Description],[Content],[AwardContent],[HasKey],[StartDate],[EndDate],[IsOnly],[Type],[ActionTimeContent],[IsAdvance],[GoodsExchangeTypes],[GoodsExchangeNum],[limitType],[limitValue],[IsShow],[ActiveType],[IconID])  VALUES (";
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
        int isOnly = this.IsOnly;
        string str5 = "'" + (object) this.IsOnly + "'";
        strArray6[17] = str5;
        strArray1[18] = ", ";
        string[] strArray7 = strArray1;
        int type = this.Type;
        string str6 = "'" + (object) this.Type + "'";
        strArray7[19] = str6;
        strArray1[20] = ", ";
        strArray1[21] = this.ActionTimeContent == null ? "NULL" : "N'" + this.ActionTimeContent + "'";
        strArray1[22] = ", ";
        string[] strArray8 = strArray1;
        int num1 = this.IsAdvance ? 1 : 0;
        string str7 = "N'" + (object) (this.IsAdvance ? 1 : 0) + "'";
        strArray8[23] = str7;
        strArray1[24] = ", ";
        strArray1[25] = this.GoodsExchangeTypes == null ? "NULL" : "N'" + this.GoodsExchangeTypes + "'";
        strArray1[26] = ", ";
        strArray1[27] = this.GoodsExchangeNum == null ? "NULL" : "N'" + this.GoodsExchangeNum + "'";
        strArray1[28] = ", ";
        strArray1[29] = this.limitType == null ? "NULL" : "N'" + this.limitType + "'";
        strArray1[30] = ", ";
        strArray1[31] = this.limitValue == null ? "NULL" : "N'" + this.limitValue + "'";
        strArray1[32] = ", ";
        string[] strArray9 = strArray1;
        int num2 = this.IsShow ? 1 : 0;
        string str8 = "N'" + (object) (this.IsShow ? 1 : 0) + "'";
        strArray9[33] = str8;
        strArray1[34] = ", ";
        string[] strArray10 = strArray1;
        int activeType = this.ActiveType;
        string str9 = "'" + (object) this.ActiveType + "'";
        strArray10[35] = str9;
        strArray1[36] = ", ";
        string[] strArray11 = strArray1;
        int iconId = this.IconID;
        string str10 = "'" + (object) this.IconID + "'";
        strArray11[37] = str10;
        strArray1[38] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[41];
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
        int isOnly = this.IsOnly;
        string str5 = "'" + (object) this.IsOnly + "'";
        objArray6[17] = (object) str5;
        objArray1[18] = (object) ", [Type] = ";
        object[] objArray7 = objArray1;
        int type = this.Type;
        string str6 = "'" + (object) this.Type + "'";
        objArray7[19] = (object) str6;
        objArray1[20] = (object) ", [ActionTimeContent] = ";
        objArray1[21] = this.ActionTimeContent == null ? (object) "NULL" : (object) ("N'" + this.ActionTimeContent + "'");
        objArray1[22] = (object) ", [IsAdvance] = ";
        object[] objArray8 = objArray1;
        int num1 = this.IsAdvance ? 1 : 0;
        string str7 = "N'" + (object) (this.IsAdvance ? 1 : 0) + "'";
        objArray8[23] = (object) str7;
        objArray1[24] = (object) ", [GoodsExchangeTypes] = ";
        objArray1[25] = this.GoodsExchangeTypes == null ? (object) "NULL" : (object) ("N'" + this.GoodsExchangeTypes + "'");
        objArray1[26] = (object) ", [GoodsExchangeNum] = ";
        objArray1[27] = this.GoodsExchangeNum == null ? (object) "NULL" : (object) ("N'" + this.GoodsExchangeNum + "'");
        objArray1[28] = (object) ", [limitType] = ";
        objArray1[29] = this.limitType == null ? (object) "NULL" : (object) ("N'" + this.limitType + "'");
        objArray1[30] = (object) ", [limitValue] = ";
        objArray1[31] = this.limitValue == null ? (object) "NULL" : (object) ("N'" + this.limitValue + "'");
        objArray1[32] = (object) ", [IsShow] = ";
        object[] objArray9 = objArray1;
        int num2 = this.IsShow ? 1 : 0;
        string str8 = "N'" + (object) (this.IsShow ? 1 : 0) + "'";
        objArray9[33] = (object) str8;
        objArray1[34] = (object) ", [ActiveType] = ";
        object[] objArray10 = objArray1;
        int activeType = this.ActiveType;
        string str9 = "'" + (object) this.ActiveType + "'";
        objArray10[35] = (object) str9;
        objArray1[36] = (object) ", [IconID] = ";
        object[] objArray11 = objArray1;
        int iconId = this.IconID;
        string str10 = "'" + (object) this.IconID + "'";
        objArray11[37] = (object) str10;
        objArray1[38] = (object) " WHERE ActiveID = '";
        objArray1[39] = (object) this.m_iOldActiveID;
        objArray1[40] = (object) "'";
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
