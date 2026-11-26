// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Spin_Item_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Spin_Item_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iSpinID;
    private int m_iTemplateID;
    private int m_iStrengthen;
    private int m_iOption;
    private int m_iCount;
    private int m_iValid;
    private int m_iOldSpinID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int SpinID
    {
      get => this.m_iSpinID;
      set => this.m_iSpinID = value;
    }

    public int TemplateID
    {
      get => this.m_iTemplateID;
      set => this.m_iTemplateID = value;
    }

    public int Strengthen
    {
      get => this.m_iStrengthen;
      set => this.m_iStrengthen = value;
    }

    public int Option
    {
      get => this.m_iOption;
      set => this.m_iOption = value;
    }

    public int Count
    {
      get => this.m_iCount;
      set => this.m_iCount = value;
    }

    public int Valid
    {
      get => this.m_iValid;
      set => this.m_iValid = value;
    }

    public Spin_Item_Info()
    {
    }

    public Spin_Item_Info(int _SpinID)
    {
      string cmdText = "SELECT * FROM [Spin_Item] WHERE 1=1 AND SpinID=@SpinID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@SpinID", SqlDbType.Int).Value = (object) _SpinID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (SpinID)].GetType().Name != "DBNull")
            this.m_iSpinID = Convert.ToInt32(sqlDataReader[nameof (SpinID)].ToString());
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof (TemplateID)].ToString());
          if (sqlDataReader[nameof (Strengthen)].GetType().Name != "DBNull")
            this.m_iStrengthen = Convert.ToInt32(sqlDataReader[nameof (Strengthen)].ToString());
          if (sqlDataReader[nameof (Option)].GetType().Name != "DBNull")
            this.m_iOption = Convert.ToInt32(sqlDataReader[nameof (Option)].ToString());
          if (sqlDataReader[nameof (Count)].GetType().Name != "DBNull")
            this.m_iCount = Convert.ToInt32(sqlDataReader[nameof (Count)].ToString());
          if (sqlDataReader[nameof (Valid)].GetType().Name != "DBNull")
            this.m_iValid = Convert.ToInt32(sqlDataReader[nameof (Valid)].ToString());
          this.m_iOldSpinID = this.m_iSpinID;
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
      string cmdText = "INSERT INTO [Spin_Item] ([TemplateID],[Strengthen],[Option],[Count],[Valid])  OUTPUT [INSERTED].[SpinID] VALUES (@TemplateID, @Strengthen, @Option, @Count, @Valid);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@SpinID", SqlDbType.Int).Value = (object) this.m_iSpinID;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Strengthen", SqlDbType.Int).Value = (object) this.m_iStrengthen;
        sqlCommand.Parameters.Add("@Option", SqlDbType.Int).Value = (object) this.m_iOption;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@Valid", SqlDbType.Int).Value = (object) this.m_iValid;
        this.m_iSpinID = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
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
      string cmdText = "UPDATE [Spin_Item] SET [TemplateID] = @TemplateID, [Strengthen] = @Strengthen, [Option] = @Option, [Count] = @Count, [Valid] = @Valid WHERE SpinID = @OldSpinID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@SpinID", SqlDbType.Int).Value = (object) this.m_iSpinID;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Strengthen", SqlDbType.Int).Value = (object) this.m_iStrengthen;
        sqlCommand.Parameters.Add("@Option", SqlDbType.Int).Value = (object) this.m_iOption;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@Valid", SqlDbType.Int).Value = (object) this.m_iValid;
        sqlCommand.Parameters.Add("@OldSpinID", SqlDbType.Int).Value = (object) this.m_iOldSpinID;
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
      string cmdText = "DELETE FROM [Spin_Item] WHERE 1=1  AND [SpinID] = @SpinID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@SpinID", SqlDbType.Int).Value = (object) this.m_iSpinID;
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
        strArray1[0] = "INSERT INTO [Spin_Item] ([TemplateID],[Strengthen],[Option],[Count],[Valid])  OUTPUT [INSERTED].[SpinID] VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int strengthen = this.Strengthen;
        string str2 = "'" + (object) this.Strengthen + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int option = this.Option;
        string str3 = "'" + (object) this.Option + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        int count = this.Count;
        string str4 = "'" + (object) this.Count + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        int valid = this.Valid;
        string str5 = "'" + (object) this.Valid + "'";
        strArray6[9] = str5;
        strArray1[10] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[13];
        objArray1[0] = (object) "UPDATE [Spin_Item] SET [TemplateID] = ";
        object[] objArray2 = objArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Strengthen] = ";
        object[] objArray3 = objArray1;
        int strengthen = this.Strengthen;
        string str2 = "'" + (object) this.Strengthen + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Option] = ";
        object[] objArray4 = objArray1;
        int option = this.Option;
        string str3 = "'" + (object) this.Option + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [Count] = ";
        object[] objArray5 = objArray1;
        int count = this.Count;
        string str4 = "'" + (object) this.Count + "'";
        objArray5[7] = (object) str4;
        objArray1[8] = (object) ", [Valid] = ";
        object[] objArray6 = objArray1;
        int valid = this.Valid;
        string str5 = "'" + (object) this.Valid + "'";
        objArray6[9] = (object) str5;
        objArray1[10] = (object) " WHERE SpinID = '";
        objArray1[11] = (object) this.m_iOldSpinID;
        objArray1[12] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int spinId = this.SpinID;
        return "DELETE FROM [Spin_Item] WHERE 1=1  AND [SpinID] = " + ("'" + (object) this.SpinID + "'");
      }
    }
  }
}
