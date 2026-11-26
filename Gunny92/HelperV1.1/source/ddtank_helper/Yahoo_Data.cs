// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Yahoo_Data
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Yahoo_Data
  {
    public static DataTable GetList() => new ConnectDataBase(ConnectDataBase.ConnectionString).Query("SELECT * FROM [Yahoo]");

    public static DataTable GetListByID(int iID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Yahoo] WHERE ID=@ID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) iID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByNickName(string strNickName)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Yahoo] WHERE NickName=@NickName";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) strNickName;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByAwardID(int iAwardID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Yahoo] WHERE AwardID=@AwardID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AwardID", SqlDbType.Int).Value = (object) iAwardID;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByAwardIDAndNickName(int iAwardID, string nickname)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Yahoo] WHERE AwardID=@AwardID and NickName=@NickName";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AwardID", SqlDbType.Int).Value = (object) iAwardID;
        selectCommand.Parameters.Add("@NickName", SqlDbType.NVarChar).Value = (object) nickname;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }

    public static DataTable GetListByCode(string strCode)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Yahoo] WHERE Code=@Code";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Code", SqlDbType.NVarChar).Value = (object) strCode;
        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
        DataTable dataTable = new DataTable();
        sqlDataAdapter.Fill(dataTable);
        selectCommand.Dispose();
        return dataTable;
      }
      catch
      {
        return (DataTable) null;
      }
    }
  }
}
