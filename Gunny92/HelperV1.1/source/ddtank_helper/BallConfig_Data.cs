// Decompiled with JetBrains decompiler
// Type: ddtank_helper.BallConfig_Data
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class BallConfig_Data
  {
    public static DataTable GetList() => new ConnectDataBase(ConnectDataBase.ConnectionString).Query("SELECT * FROM [BallConfig]");

    public static DataTable GetListByTemplateID(int iTemplateID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [BallConfig] WHERE TemplateID=@TemplateID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) iTemplateID;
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

    public static DataTable GetListByCommon(int iCommon)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [BallConfig] WHERE Common=@Common";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Common", SqlDbType.Int).Value = (object) iCommon;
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

    public static DataTable GetListByCommonAddWound(int iCommonAddWound)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [BallConfig] WHERE CommonAddWound=@CommonAddWound";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CommonAddWound", SqlDbType.Int).Value = (object) iCommonAddWound;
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

    public static DataTable GetListByCommonMultiBall(int iCommonMultiBall)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [BallConfig] WHERE CommonMultiBall=@CommonMultiBall";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CommonMultiBall", SqlDbType.Int).Value = (object) iCommonMultiBall;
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

    public static DataTable GetListBySpecial(int iSpecial)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [BallConfig] WHERE Special=@Special";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Special", SqlDbType.Int).Value = (object) iSpecial;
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
