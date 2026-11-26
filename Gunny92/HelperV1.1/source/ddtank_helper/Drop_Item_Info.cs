// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Drop_Item_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Drop_Item_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iId;
    private int m_iDropId;
    private int m_iItemId;
    private int m_iValueDate;
    private bool m_bIsBind;
    private int m_iRandom;
    private int m_iBeginData;
    private int m_iEndData;
    private bool m_bIsTips;
    private bool m_bIsLogs;
    private int m_iOldDropId;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int Id
    {
      get => this.m_iId;
      set => this.m_iId = value;
    }

    public int DropId
    {
      get => this.m_iDropId;
      set => this.m_iDropId = value;
    }

    public int ItemId
    {
      get => this.m_iItemId;
      set => this.m_iItemId = value;
    }

    public int ValueDate
    {
      get => this.m_iValueDate;
      set => this.m_iValueDate = value;
    }

    public bool IsBind
    {
      get => this.m_bIsBind;
      set => this.m_bIsBind = value;
    }

    public int Random
    {
      get => this.m_iRandom;
      set => this.m_iRandom = value;
    }

    public int BeginData
    {
      get => this.m_iBeginData;
      set => this.m_iBeginData = value;
    }

    public int EndData
    {
      get => this.m_iEndData;
      set => this.m_iEndData = value;
    }

    public bool IsTips
    {
      get => this.m_bIsTips;
      set => this.m_bIsTips = value;
    }

    public bool IsLogs
    {
      get => this.m_bIsLogs;
      set => this.m_bIsLogs = value;
    }

    public Drop_Item_Info()
    {
    }

    public Drop_Item_Info(int _DropId)
    {
      string cmdText = "SELECT * FROM [Drop_Item] WHERE 1=1 AND DropId=@DropId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@DropId", SqlDbType.Int).Value = (object) _DropId;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (Id)].GetType().Name != "DBNull")
            this.m_iId = Convert.ToInt32(sqlDataReader[nameof (Id)].ToString());
          if (sqlDataReader[nameof (DropId)].GetType().Name != "DBNull")
            this.m_iDropId = Convert.ToInt32(sqlDataReader[nameof (DropId)].ToString());
          if (sqlDataReader[nameof (ItemId)].GetType().Name != "DBNull")
            this.m_iItemId = Convert.ToInt32(sqlDataReader[nameof (ItemId)].ToString());
          if (sqlDataReader[nameof (ValueDate)].GetType().Name != "DBNull")
            this.m_iValueDate = Convert.ToInt32(sqlDataReader[nameof (ValueDate)].ToString());
          if (sqlDataReader[nameof (IsBind)].GetType().Name != "DBNull")
            this.m_bIsBind = (bool) sqlDataReader[nameof (IsBind)];
          if (sqlDataReader[nameof (Random)].GetType().Name != "DBNull")
            this.m_iRandom = Convert.ToInt32(sqlDataReader[nameof (Random)].ToString());
          if (sqlDataReader[nameof (BeginData)].GetType().Name != "DBNull")
            this.m_iBeginData = Convert.ToInt32(sqlDataReader[nameof (BeginData)].ToString());
          if (sqlDataReader[nameof (EndData)].GetType().Name != "DBNull")
            this.m_iEndData = Convert.ToInt32(sqlDataReader[nameof (EndData)].ToString());
          if (sqlDataReader[nameof (IsTips)].GetType().Name != "DBNull")
            this.m_bIsTips = (bool) sqlDataReader[nameof (IsTips)];
          if (sqlDataReader[nameof (IsLogs)].GetType().Name != "DBNull")
            this.m_bIsLogs = (bool) sqlDataReader[nameof (IsLogs)];
          this.m_iOldDropId = this.m_iDropId;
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

    public Drop_Item_Info(int _TemplateID, int _DropID)
    {
      string cmdText = "SELECT * FROM [Drop_Item] WHERE DropId = " + (object) _DropID + " AND ItemId=@ItemId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = (object) _TemplateID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (Id)].GetType().Name != "DBNull")
            this.m_iId = Convert.ToInt32(sqlDataReader[nameof (Id)].ToString());
          if (sqlDataReader[nameof (DropId)].GetType().Name != "DBNull")
            this.m_iDropId = Convert.ToInt32(sqlDataReader[nameof (DropId)].ToString());
          if (sqlDataReader[nameof (ItemId)].GetType().Name != "DBNull")
            this.m_iItemId = Convert.ToInt32(sqlDataReader[nameof (ItemId)].ToString());
          if (sqlDataReader[nameof (ValueDate)].GetType().Name != "DBNull")
            this.m_iValueDate = Convert.ToInt32(sqlDataReader[nameof (ValueDate)].ToString());
          if (sqlDataReader[nameof (IsBind)].GetType().Name != "DBNull")
            this.m_bIsBind = (bool) sqlDataReader[nameof (IsBind)];
          if (sqlDataReader[nameof (Random)].GetType().Name != "DBNull")
            this.m_iRandom = Convert.ToInt32(sqlDataReader[nameof (Random)].ToString());
          if (sqlDataReader[nameof (BeginData)].GetType().Name != "DBNull")
            this.m_iBeginData = Convert.ToInt32(sqlDataReader[nameof (BeginData)].ToString());
          if (sqlDataReader[nameof (EndData)].GetType().Name != "DBNull")
            this.m_iEndData = Convert.ToInt32(sqlDataReader[nameof (EndData)].ToString());
          if (sqlDataReader[nameof (IsTips)].GetType().Name != "DBNull")
            this.m_bIsTips = (bool) sqlDataReader[nameof (IsTips)];
          if (sqlDataReader[nameof (IsLogs)].GetType().Name != "DBNull")
            this.m_bIsLogs = (bool) sqlDataReader[nameof (IsLogs)];
          this.m_iOldDropId = this.m_iDropId;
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
      string cmdText = "INSERT INTO [Drop_Item] (ID, [DropId],[ItemId],[ValueDate],[IsBind],[Random],[BeginData],[EndData],[IsTips],[IsLogs])  OUTPUT [INSERTED].[Id] VALUES (" + (object) (new ham().SelectSQL("Id", "Drop_Item") + 1) + ",@DropId, @ItemId, @ValueDate, @IsBind, @Random, @BeginData, @EndData, @IsTips, @IsLogs);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) this.m_iId;
        sqlCommand.Parameters.Add("@DropId", SqlDbType.Int).Value = (object) this.m_iDropId;
        sqlCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = (object) this.m_iItemId;
        sqlCommand.Parameters.Add("@ValueDate", SqlDbType.Int).Value = (object) this.m_iValueDate;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Bit).Value = (object) this.m_bIsBind;
        sqlCommand.Parameters.Add("@Random", SqlDbType.Int).Value = (object) this.m_iRandom;
        sqlCommand.Parameters.Add("@BeginData", SqlDbType.Int).Value = (object) this.m_iBeginData;
        sqlCommand.Parameters.Add("@EndData", SqlDbType.Int).Value = (object) this.m_iEndData;
        sqlCommand.Parameters.Add("@IsTips", SqlDbType.Bit).Value = (object) this.m_bIsTips;
        sqlCommand.Parameters.Add("@IsLogs", SqlDbType.Bit).Value = (object) this.m_bIsLogs;
        this.m_iId = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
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
      string cmdText = "UPDATE [Drop_Item] SET [DropId] = @DropId, [ItemId] = @ItemId, [ValueDate] = @ValueDate, [IsBind] = @IsBind, [Random] = @Random, [BeginData] = @BeginData, [EndData] = @EndData, [IsTips] = @IsTips, [IsLogs] = @IsLogs WHERE DropId = @DropId and ItemId =@ItemId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = (object) this.m_iId;
        sqlCommand.Parameters.Add("@DropId", SqlDbType.Int).Value = (object) this.m_iDropId;
        sqlCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = (object) this.m_iItemId;
        sqlCommand.Parameters.Add("@ValueDate", SqlDbType.Int).Value = (object) this.m_iValueDate;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Bit).Value = (object) this.m_bIsBind;
        sqlCommand.Parameters.Add("@Random", SqlDbType.Int).Value = (object) this.m_iRandom;
        sqlCommand.Parameters.Add("@BeginData", SqlDbType.Int).Value = (object) this.m_iBeginData;
        sqlCommand.Parameters.Add("@EndData", SqlDbType.Int).Value = (object) this.m_iEndData;
        sqlCommand.Parameters.Add("@IsTips", SqlDbType.Bit).Value = (object) this.m_bIsTips;
        sqlCommand.Parameters.Add("@IsLogs", SqlDbType.Bit).Value = (object) this.m_bIsLogs;
        sqlCommand.Parameters.Add("@OldDropId", SqlDbType.Int).Value = (object) this.m_iOldDropId;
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
      string cmdText = "DELETE FROM [Drop_Item] WHERE 1=1  AND [ItemId] = " + (object) this.m_iItemId + " and DropId = " + (object) this.m_iDropId;
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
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
      string cmdText = "DELETE FROM [Drop_Item] WHERE 1=1  AND DropId = " + (object) this.m_iDropId;
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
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
        string[] strArray1 = new string[19];
        strArray1[0] = "INSERT INTO [Drop_Item] ([DropId],[ItemId],[ValueDate],[IsBind],[Random],[BeginData],[EndData],[IsTips],[IsLogs])  OUTPUT [INSERTED].[Id] VALUES (";
        string[] strArray2 = strArray1;
        int dropId = this.DropId;
        string str1 = "'" + (object) this.DropId + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int itemId = this.ItemId;
        string str2 = "'" + (object) this.ItemId + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int valueDate = this.ValueDate;
        string str3 = "'" + (object) this.ValueDate + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int num1 = this.IsBind ? 1 : 0;
        string str4 = "N'" + (object) (this.IsBind ? 1 : 0) + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int random = this.Random;
        string str5 = "'" + (object) this.Random + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int beginData = this.BeginData;
        string str6 = "'" + (object) this.BeginData + "'";
        strArray7[11] = str6;
        strArray1[12] = ", ";
        string[] strArray8 = strArray1;
        int endData = this.EndData;
        string str7 = "'" + (object) this.EndData + "'";
        strArray8[13] = str7;
        strArray1[14] = ", ";
        string[] strArray9 = strArray1;
        int num2 = this.IsTips ? 1 : 0;
        string str8 = "N'" + (object) (this.IsTips ? 1 : 0) + "'";
        strArray9[15] = str8;
        strArray1[16] = ", ";
        string[] strArray10 = strArray1;
        int num3 = this.IsLogs ? 1 : 0;
        string str9 = "N'" + (object) (this.IsLogs ? 1 : 0) + "'";
        strArray10[17] = str9;
        strArray1[18] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[21];
        objArray1[0] = (object) "UPDATE [Drop_Item] SET [DropId] = ";
        object[] objArray2 = objArray1;
        int dropId = this.DropId;
        string str1 = "'" + (object) this.DropId + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [ItemId] = ";
        object[] objArray3 = objArray1;
        int itemId = this.ItemId;
        string str2 = "'" + (object) this.ItemId + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [ValueDate] = ";
        object[] objArray4 = objArray1;
        int valueDate = this.ValueDate;
        string str3 = "'" + (object) this.ValueDate + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [IsBind] = ";
        object[] objArray5 = objArray1;
        int num1 = this.IsBind ? 1 : 0;
        string str4 = "N'" + (object) (this.IsBind ? 1 : 0) + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) ", [Random] = ";
        object[] objArray6 = objArray1;
        int random = this.Random;
        string str5 = "'" + (object) this.Random + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) ", [BeginData] = ";
        object[] objArray7 = objArray1;
        int beginData = this.BeginData;
        string str6 = "'" + (object) this.BeginData + "'";
        objArray7[11] = (object) str6;
        objArray1[12] = (object) ", [EndData] = ";
        object[] objArray8 = objArray1;
        int endData = this.EndData;
        string str7 = "'" + (object) this.EndData + "'";
        objArray8[13] = (object) str7;
        objArray1[14] = (object) ", [IsTips] = ";
        object[] objArray9 = objArray1;
        int num2 = this.IsTips ? 1 : 0;
        string str8 = "N'" + (object) (this.IsTips ? 1 : 0) + "'";
        objArray9[15] = (object) str8;
        objArray1[16] = (object) ", [IsLogs] = ";
        object[] objArray10 = objArray1;
        int num3 = this.IsLogs ? 1 : 0;
        string str9 = "N'" + (object) (this.IsLogs ? 1 : 0) + "'";
        objArray10[17] = (object) str9;
        objArray1[18] = (object) " WHERE DropId = '";
        objArray1[19] = (object) this.m_iOldDropId;
        objArray1[20] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int dropId = this.DropId;
        return "DELETE FROM [Drop_Item] WHERE 1=1  AND [DropId] = " + ("'" + (object) this.DropId + "'");
      }
    }
  }
}
