// Decompiled with JetBrains decompiler
// Type: ddtank_helper.BallConfig_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class BallConfig_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iTemplateID;
    private int m_iCommon;
    private int m_iCommonAddWound;
    private int m_iCommonMultiBall;
    private int m_iSpecial;
    private int m_iOldTemplateID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int TemplateID
    {
      get => this.m_iTemplateID;
      set => this.m_iTemplateID = value;
    }

    public int Common
    {
      get => this.m_iCommon;
      set => this.m_iCommon = value;
    }

    public int CommonAddWound
    {
      get => this.m_iCommonAddWound;
      set => this.m_iCommonAddWound = value;
    }

    public int CommonMultiBall
    {
      get => this.m_iCommonMultiBall;
      set => this.m_iCommonMultiBall = value;
    }

    public int Special
    {
      get => this.m_iSpecial;
      set => this.m_iSpecial = value;
    }

    public BallConfig_Info()
    {
    }

    public BallConfig_Info(int _TemplateID)
    {
      string cmdText = "SELECT * FROM [BallConfig] WHERE 1=1 AND TemplateID=@TemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) _TemplateID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof (TemplateID)].ToString());
          if (sqlDataReader[nameof (Common)].GetType().Name != "DBNull")
            this.m_iCommon = Convert.ToInt32(sqlDataReader[nameof (Common)].ToString());
          if (sqlDataReader[nameof (CommonAddWound)].GetType().Name != "DBNull")
            this.m_iCommonAddWound = Convert.ToInt32(sqlDataReader[nameof (CommonAddWound)].ToString());
          if (sqlDataReader[nameof (CommonMultiBall)].GetType().Name != "DBNull")
            this.m_iCommonMultiBall = Convert.ToInt32(sqlDataReader[nameof (CommonMultiBall)].ToString());
          if (sqlDataReader[nameof (Special)].GetType().Name != "DBNull")
            this.m_iSpecial = Convert.ToInt32(sqlDataReader[nameof (Special)].ToString());
          this.m_iOldTemplateID = this.m_iTemplateID;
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
      string cmdText = "INSERT INTO [BallConfig] ([TemplateID],[Common],[CommonAddWound],[CommonMultiBall],[Special])  VALUES (@TemplateID, @Common, @CommonAddWound, @CommonMultiBall, @Special);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Common", SqlDbType.Int).Value = (object) this.m_iCommon;
        sqlCommand.Parameters.Add("@CommonAddWound", SqlDbType.Int).Value = (object) this.m_iCommonAddWound;
        sqlCommand.Parameters.Add("@CommonMultiBall", SqlDbType.Int).Value = (object) this.m_iCommonMultiBall;
        sqlCommand.Parameters.Add("@Special", SqlDbType.Int).Value = (object) this.m_iSpecial;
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
      string cmdText = "UPDATE [BallConfig] SET [TemplateID] = @TemplateID, [Common] = @Common, [CommonAddWound] = @CommonAddWound, [CommonMultiBall] = @CommonMultiBall, [Special] = @Special WHERE TemplateID = @OldTemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Common", SqlDbType.Int).Value = (object) this.m_iCommon;
        sqlCommand.Parameters.Add("@CommonAddWound", SqlDbType.Int).Value = (object) this.m_iCommonAddWound;
        sqlCommand.Parameters.Add("@CommonMultiBall", SqlDbType.Int).Value = (object) this.m_iCommonMultiBall;
        sqlCommand.Parameters.Add("@Special", SqlDbType.Int).Value = (object) this.m_iSpecial;
        sqlCommand.Parameters.Add("@OldTemplateID", SqlDbType.Int).Value = (object) this.m_iOldTemplateID;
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
      string cmdText = "DELETE FROM [BallConfig] WHERE 1=1  AND [TemplateID] = @TemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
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
        string[] strArray1 = new string[11];
        strArray1[0] = "INSERT INTO [BallConfig] ([TemplateID],[Common],[CommonAddWound],[CommonMultiBall],[Special])  VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int common = this.Common;
        string str2 = "'" + (object) this.Common + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int commonAddWound = this.CommonAddWound;
        string str3 = "'" + (object) this.CommonAddWound + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int commonMultiBall = this.CommonMultiBall;
        string str4 = "'" + (object) this.CommonMultiBall + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int special = this.Special;
        string str5 = "'" + (object) this.Special + "'";
        strArray6[9] = str5;
        strArray1[10] = ");";
        return string.Concat(strArray1);
      }
    }

    public string InsertQuery2
    {
      get
      {
        string[] strArray1 = new string[13];
        strArray1[0] = "INSERT INTO [BallConfig] ([TemplateID],[Common],[CommonAddWound],[CommonMultiBall],[Special], [SpecialII])  VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int common = this.Common;
        string str2 = "'" + (object) this.Common + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int commonAddWound = this.CommonAddWound;
        string str3 = "'" + (object) this.CommonAddWound + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int commonMultiBall = this.CommonMultiBall;
        string str4 = "'" + (object) this.CommonMultiBall + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int special1 = this.Special;
        string str5 = "'" + (object) this.Special + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int special2 = this.Special;
        string str6 = "'" + (object) this.Special + "'";
        strArray7[11] = str6;
        strArray1[12] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[13];
        objArray1[0] = (object) "UPDATE [BallConfig] SET [TemplateID] = ";
        object[] objArray2 = objArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Common] = ";
        object[] objArray3 = objArray1;
        int common1 = this.Common;
        string str2 = "'" + (object) this.Common + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [CommonAddWound] = ";
        object[] objArray4 = objArray1;
        int common2 = this.Common;
        string str3 = "'" + (object) this.Common + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) "AddWound, [CommonMultiBall] = ";
        object[] objArray5 = objArray1;
        int common3 = this.Common;
        string str4 = "'" + (object) this.Common + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) "MultiBall, [Special] = ";
        object[] objArray6 = objArray1;
        int special = this.Special;
        string str5 = "'" + (object) this.Special + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) " WHERE TemplateID = '";
        objArray1[11] = (object) this.m_iOldTemplateID;
        objArray1[12] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int templateId = this.TemplateID;
        return "DELETE FROM [BallConfig] WHERE 1=1  AND [TemplateID] = " + ("'" + (object) this.TemplateID + "'");
      }
    }
  }
}
