// Decompiled with JetBrains decompiler
// Type: ddtank_helper.shop_item_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class shop_item_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iid;
    private int m_iPrice;
    private int m_iCategoryID;
    private string m_strnotice;
    private int m_iIssell;
    private int m_iStrengThenlevel;
    private int m_iOldid;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int id
    {
      get => this.m_iid;
      set => this.m_iid = value;
    }

    public int Price
    {
      get => this.m_iPrice;
      set => this.m_iPrice = value;
    }

    public int CategoryID
    {
      get => this.m_iCategoryID;
      set => this.m_iCategoryID = value;
    }

    public string notice
    {
      get => this.m_strnotice;
      set => this.m_strnotice = value;
    }

    public int Issell
    {
      get => this.m_iIssell;
      set => this.m_iIssell = value;
    }

    public int StrengThenlevel
    {
      get => this.m_iStrengThenlevel;
      set => this.m_iStrengThenlevel = value;
    }

    public shop_item_Info()
    {
    }

    public shop_item_Info(int _id)
    {
      string cmdText = "SELECT * FROM [shop_item] WHERE 1=1 AND id=@id";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) _id;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (id)].GetType().Name != "DBNull")
            this.m_iid = Convert.ToInt32(sqlDataReader[nameof (id)].ToString());
          if (sqlDataReader[nameof (Price)].GetType().Name != "DBNull")
            this.m_iPrice = Convert.ToInt32(sqlDataReader[nameof (Price)].ToString());
          if (sqlDataReader[nameof (CategoryID)].GetType().Name != "DBNull")
            this.m_iCategoryID = Convert.ToInt32(sqlDataReader[nameof (CategoryID)].ToString());
          if (sqlDataReader[nameof (notice)].GetType().Name != "DBNull")
            this.m_strnotice = sqlDataReader[nameof (notice)].ToString();
          if (sqlDataReader[nameof (Issell)].GetType().Name != "DBNull")
            this.m_iIssell = Convert.ToInt32(sqlDataReader[nameof (Issell)].ToString());
          if (sqlDataReader[nameof (StrengThenlevel)].GetType().Name != "DBNull")
            this.m_iStrengThenlevel = Convert.ToInt32(sqlDataReader[nameof (StrengThenlevel)].ToString());
          this.m_iOldid = this.m_iid;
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
      string cmdText = "INSERT INTO [shop_item] ([id],[Price],[CategoryID],[notice],[Issell],[StrengThenlevel])  VALUES (@id, @Price, @CategoryID, @notice, @Issell, @StrengThenlevel);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) this.m_iid;
        sqlCommand.Parameters.Add("@Price", SqlDbType.Int).Value = (object) this.m_iPrice;
        sqlCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object) this.m_iCategoryID;
        if (this.m_strnotice != null)
          sqlCommand.Parameters.Add("@notice", SqlDbType.NVarChar).Value = (object) this.m_strnotice;
        else
          sqlCommand.Parameters.Add("@notice", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Issell", SqlDbType.Int).Value = (object) this.m_iIssell;
        sqlCommand.Parameters.Add("@StrengThenlevel", SqlDbType.Int).Value = (object) this.m_iStrengThenlevel;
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
      string cmdText = "UPDATE [shop_item] SET [id] = @id, [Price] = @Price, [CategoryID] = @CategoryID, [notice] = @notice, [Issell] = @Issell, [StrengThenlevel] = @StrengThenlevel WHERE id = @Oldid";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) this.m_iid;
        sqlCommand.Parameters.Add("@Price", SqlDbType.Int).Value = (object) this.m_iPrice;
        sqlCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object) this.m_iCategoryID;
        if (this.m_strnotice != null)
          sqlCommand.Parameters.Add("@notice", SqlDbType.NVarChar).Value = (object) this.m_strnotice;
        else
          sqlCommand.Parameters.Add("@notice", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Issell", SqlDbType.Int).Value = (object) this.m_iIssell;
        sqlCommand.Parameters.Add("@StrengThenlevel", SqlDbType.Int).Value = (object) this.m_iStrengThenlevel;
        sqlCommand.Parameters.Add("@Oldid", SqlDbType.Int).Value = (object) this.m_iOldid;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_9;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_9;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_9:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [shop_item] WHERE 1=1  AND [id] = @id";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = (object) this.m_iid;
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
        strArray1[0] = "INSERT INTO [shop_item] ([id],[Price],[CategoryID],[notice],[Issell],[StrengThenlevel])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.id;
        string str1 = "'" + (object) this.id + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int price = this.Price;
        string str2 = "'" + (object) this.Price + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        int categoryId = this.CategoryID;
        string str3 = "'" + (object) this.CategoryID + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        strArray1[7] = this.notice == null ? "NULL" : "N'" + this.notice + "'";
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int issell = this.Issell;
        string str4 = "'" + (object) this.Issell + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int strengThenlevel = this.StrengThenlevel;
        string str5 = "'" + (object) this.StrengThenlevel + "'";
        strArray6[11] = str5;
        strArray1[12] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[15];
        objArray1[0] = (object) "UPDATE [shop_item] SET [id] = ";
        object[] objArray2 = objArray1;
        int id = this.id;
        string str1 = "'" + (object) this.id + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Price] = ";
        object[] objArray3 = objArray1;
        int price = this.Price;
        string str2 = "'" + (object) this.Price + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [CategoryID] = ";
        object[] objArray4 = objArray1;
        int categoryId = this.CategoryID;
        string str3 = "'" + (object) this.CategoryID + "'";
        objArray4[5] = (object) str3;
        objArray1[6] = (object) ", [notice] = ";
        objArray1[7] = this.notice == null ? (object) "NULL" : (object) ("N'" + this.notice + "'");
        objArray1[8] = (object) ", [Issell] = ";
        object[] objArray5 = objArray1;
        int issell = this.Issell;
        string str4 = "'" + (object) this.Issell + "'";
        objArray5[9] = (object) str4;
        objArray1[10] = (object) ", [StrengThenlevel] = ";
        object[] objArray6 = objArray1;
        int strengThenlevel = this.StrengThenlevel;
        string str5 = "'" + (object) this.StrengThenlevel + "'";
        objArray6[11] = (object) str5;
        objArray1[12] = (object) " WHERE id = '";
        objArray1[13] = (object) this.m_iOldid;
        objArray1[14] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.id;
        return "DELETE FROM [shop_item] WHERE 1=1  AND [id] = " + ("'" + (object) this.id + "'");
      }
    }
  }
}
