// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Shop_Goods_Categorys_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Shop_Goods_Categorys_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private string m_strRemark;
    private int m_iPlace;
    private string m_strName;
    private int m_iID;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public string Remark
    {
      get => this.m_strRemark;
      set => this.m_strRemark = value;
    }

    public int Place
    {
      get => this.m_iPlace;
      set => this.m_iPlace = value;
    }

    public string Name
    {
      get => this.m_strName;
      set => this.m_strName = value;
    }

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public Shop_Goods_Categorys_Info()
    {
    }

    public Shop_Goods_Categorys_Info(int _ID)
    {
      string cmdText = "SELECT * FROM Shop_Goods_Categorys WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (Remark)].GetType().Name != "DBNull")
            this.m_strRemark = sqlDataReader[nameof (Remark)].ToString();
          if (sqlDataReader[nameof (Place)].GetType().Name != "DBNull")
            this.m_iPlace = Convert.ToInt32(sqlDataReader[nameof (Place)].ToString());
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_iID = Convert.ToInt32(sqlDataReader[nameof (ID)].ToString());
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
      string cmdText = "INSERT INTO Shop_Goods_Categorys (Remark,Place,Name,ID)  VALUES (@Remark, @Place, @Name, @ID);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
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

    public bool Update()
    {
      string cmdText = "UPDATE Shop_Goods_Categorys SET Remark=@Remark, Place=@Place, Name=@Name, ID=@ID WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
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
      string cmdText = "DELETE FROM Shop_Goods_Categorys WHERE 1=1  AND ID=@ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.NVarChar).Value = (object) this.m_iID;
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
  }
}
