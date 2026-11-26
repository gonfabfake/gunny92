// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Pve_Info_Data
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Pve_Info_Data
  {
    public static DataTable GetList() => new ConnectDataBase(ConnectDataBase.ConnectionString).Query("SELECT * FROM [Pve_Info]");

    public static DataTable GetListByID(int iID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE ID=@ID";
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

    public static DataTable GetListByName(string strName)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE Name=@Name";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) strName;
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

    public static DataTable GetListByType(int iType)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE Type=@Type";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) iType;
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

    public static DataTable GetListByLevelLimits(int iLevelLimits)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE LevelLimits=@LevelLimits";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@LevelLimits", SqlDbType.Int).Value = (object) iLevelLimits;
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

    public static DataTable GetListBySimpleTemplateIds(string strSimpleTemplateIds)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE SimpleTemplateIds=@SimpleTemplateIds";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@SimpleTemplateIds", SqlDbType.NVarChar).Value = (object) strSimpleTemplateIds;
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

    public static DataTable GetListByNormalTemplateIds(string strNormalTemplateIds)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE NormalTemplateIds=@NormalTemplateIds";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NormalTemplateIds", SqlDbType.NVarChar).Value = (object) strNormalTemplateIds;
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

    public static DataTable GetListByHardTemplateIds(string strHardTemplateIds)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE HardTemplateIds=@HardTemplateIds";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@HardTemplateIds", SqlDbType.NVarChar).Value = (object) strHardTemplateIds;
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

    public static DataTable GetListByTerrorTemplateIds(string strTerrorTemplateIds)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE TerrorTemplateIds=@TerrorTemplateIds";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@TerrorTemplateIds", SqlDbType.NVarChar).Value = (object) strTerrorTemplateIds;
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

    public static DataTable GetListByPic(string strPic)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE Pic=@Pic";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) strPic;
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

    public static DataTable GetListByDescription(string strDescription)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE Description=@Description";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) strDescription;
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

    public static DataTable GetListBySimpleGameScript(string strSimpleGameScript)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE SimpleGameScript=@SimpleGameScript";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@SimpleGameScript", SqlDbType.NVarChar).Value = (object) strSimpleGameScript;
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

    public static DataTable GetListByNormalGameScript(string strNormalGameScript)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE NormalGameScript=@NormalGameScript";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@NormalGameScript", SqlDbType.NVarChar).Value = (object) strNormalGameScript;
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

    public static DataTable GetListByHardGameScript(string strHardGameScript)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE HardGameScript=@HardGameScript";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@HardGameScript", SqlDbType.NVarChar).Value = (object) strHardGameScript;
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

    public static DataTable GetListByTerrorGameScript(string strTerrorGameScript)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE TerrorGameScript=@TerrorGameScript";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@TerrorGameScript", SqlDbType.NVarChar).Value = (object) strTerrorGameScript;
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

    public static DataTable GetListByOrdering(int iOrdering)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE Ordering=@Ordering";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Ordering", SqlDbType.Int).Value = (object) iOrdering;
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

    public static DataTable GetListByAdviceTips(string strAdviceTips)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Pve_Info] WHERE AdviceTips=@AdviceTips";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AdviceTips", SqlDbType.NVarChar).Value = (object) strAdviceTips;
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
