// Decompiled with JetBrains decompiler
// Type: ddtank_helper.ShopGoodsShowList_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class ShopGoodsShowList_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iType;
    private int m_iShopId;
    private int m_iOldShopId;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int Type
    {
      get => this.m_iType;
      set => this.m_iType = value;
    }

    public int ShopId
    {
      get => this.m_iShopId;
      set => this.m_iShopId = value;
    }

    public ShopGoodsShowList_Info()
    {
    }

    public ShopGoodsShowList_Info(int _ShopId)
    {
      string cmdText = "SELECT * FROM [ShopGoodsShowList] WHERE 1=1 AND ShopId=@ShopId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int).Value = (object) _ShopId;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (ShopId)].GetType().Name != "DBNull")
            this.m_iShopId = Convert.ToInt32(sqlDataReader[nameof (ShopId)].ToString());
          this.m_iOldShopId = this.m_iShopId;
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
      string cmdText = "INSERT INTO [ShopGoodsShowList] ([Type],[ShopId])  VALUES (@Type, @ShopId);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int).Value = (object) this.m_iShopId;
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
      string cmdText = "UPDATE [ShopGoodsShowList] SET [Type] = @Type, [ShopId] = @ShopId WHERE ShopId = @OldShopId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int).Value = (object) this.m_iShopId;
        sqlCommand.Parameters.Add("@OldShopId", SqlDbType.Int).Value = (object) this.m_iOldShopId;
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
      string cmdText = "DELETE FROM [ShopGoodsShowList] WHERE 1=1  AND [ShopId] = @ShopId";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int).Value = (object) this.m_iShopId;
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
        string[] strArray1 = new string[5]
        {
          "INSERT INTO [ShopGoodsShowList] ([Type],[ShopId])  VALUES (",
          null,
          null,
          null,
          null
        };
        string[] strArray2 = strArray1;
        int type = this.Type;
        string str1 = "'" + (object) this.Type + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int shopId = this.ShopId;
        string str2 = "'" + (object) this.ShopId + "'";
        strArray3[3] = str2;
        strArray1[4] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[7];
        objArray1[0] = (object) "UPDATE [ShopGoodsShowList] SET [Type] = ";
        object[] objArray2 = objArray1;
        int type = this.Type;
        string str1 = "'" + (object) this.Type + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [ShopId] = ";
        object[] objArray3 = objArray1;
        int shopId = this.ShopId;
        string str2 = "'" + (object) this.ShopId + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) " WHERE ShopId = '";
        objArray1[5] = (object) this.m_iOldShopId;
        objArray1[6] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int shopId = this.ShopId;
        return "DELETE FROM [ShopGoodsShowList] WHERE 1=1  AND [ShopId] = " + ("'" + (object) this.ShopId + "'");
      }
    }
  }
}
