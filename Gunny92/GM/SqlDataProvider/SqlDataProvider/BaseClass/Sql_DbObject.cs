// Decompiled with JetBrains decompiler
// Type: SqlDataProvider.BaseClass.Sql_DbObject
// Assembly: SqlDataProvider, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 6DBC1054-2D22-4129-849E-7F357A14221A
// Assembly location: D:\DDT36\GM\GM.Service\GM.Service\bin\Debug\SqlDataProvider.dll

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SqlDataProvider.BaseClass
{
  public sealed class Sql_DbObject : IDisposable
  {
    private SqlConnection _SqlConnection;
    private SqlCommand _SqlCommand;
    private SqlDataAdapter _SqlDataAdapter;

    public Sql_DbObject() => this._SqlConnection = new SqlConnection();

    public Sql_DbObject(string Path_Source, string Conn_DB)
    {
      string str = Path_Source;
      if (!(str == "WebConfig"))
      {
        if (!(str == "File"))
        {
          if (str == "AppConfig")
            this._SqlConnection = new SqlConnection(ConfigurationManager.AppSettings[Conn_DB]);
          else
            this._SqlConnection = new SqlConnection(Conn_DB);
        }
        else
          this._SqlConnection = new SqlConnection(Conn_DB);
      }
      else
        this._SqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings[Conn_DB].ConnectionString);
    }

    private static bool OpenConnection(SqlConnection _SqlConnection)
    {
      bool flag;
      try
      {
        if (_SqlConnection.State != ConnectionState.Open)
        {
          _SqlConnection.Open();
          flag = true;
        }
        else
          flag = true;
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("打开数据库连接错误:" + ex.Message.Trim());
        flag = false;
      }
      return flag;
    }

    public bool Exesqlcomm(string Sqlcomm)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.CommandType = CommandType.Text;
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandText = Sqlcomm;
        this._SqlCommand.ExecuteNonQuery();
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行sql语句: " + Sqlcomm + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public bool Exesqlcomm(string Sqlcomm, SqlParameter[] SqlParameters)
    {
      string msgError = "";
      return this.Exesqlcomm(Sqlcomm, SqlParameters, ref msgError);
    }

    public bool Exesqlcomm(string Sqlcomm, SqlParameter[] SqlParameters, ref string msgError)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      int num = 0;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.CommandType = CommandType.Text;
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandText = Sqlcomm;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlCommand.ExecuteNonQuery();
      }
      catch (SqlException ex)
      {
        msgError = "Execute sql statement: " + Sqlcomm + " Error information: " + ex.Message.Trim();
        ApplicationLog.WriteError(msgError);
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return num == 0;
    }

    public int GetRecordCount(string Sqlcomm)
    {
      int num = 0;
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        num = 0;
      }
      else
      {
        try
        {
          this._SqlCommand = new SqlCommand();
          this._SqlCommand.Connection = this._SqlConnection;
          this._SqlCommand.CommandType = CommandType.Text;
          this._SqlCommand.CommandText = Sqlcomm;
          num = this._SqlCommand.ExecuteScalar() != null ? (int) this._SqlCommand.ExecuteScalar() : 0;
        }
        catch (SqlException ex)
        {
          ApplicationLog.WriteError("执行sql语句: " + Sqlcomm + "错误信息为: " + ex.Message.Trim());
        }
        finally
        {
          this._SqlConnection.Close();
          this.Dispose(true);
        }
      }
      return num;
    }

    public DataTable GetDataTableBySqlcomm(string TableName, string Sqlcomm)
    {
      DataTable dataTable = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return dataTable;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.Text;
        this._SqlCommand.CommandText = Sqlcomm;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行sql语句: " + Sqlcomm + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataTable;
    }

    public DataSet GetDataSetBySqlcomm(string TableName, string Sqlcomm)
    {
      DataSet dataSet = new DataSet();
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return dataSet;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.Text;
        this._SqlCommand.CommandText = Sqlcomm;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataSet);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行Sql语句：" + Sqlcomm + "错误信息为：" + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataSet;
    }

    public bool FillSqlDataReader(ref SqlDataReader Sdr, string SqlComm)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        SqlCommand sqlCommand = new SqlCommand();
        sqlCommand.Connection = this._SqlConnection;
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.CommandText = SqlComm;
        this._SqlCommand = sqlCommand;
        Sdr = this._SqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
        return true;
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行Sql语句：" + SqlComm + "错误信息为：" + ex.Message.Trim());
      }
      finally
      {
        this.Dispose(true);
      }
      return false;
    }

    public DataTable GetDataTableBySqlcomm(
      string TableName,
      string Sqlcomm,
      int StartRecordNo,
      int PageSize)
    {
      DataTable table = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        table.Dispose();
        this.Dispose(true);
        return table;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.Text;
        this._SqlCommand.CommandText = Sqlcomm;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        SqlDataAdapter sqlDataAdapter = this._SqlDataAdapter;
        DataSet dataSet = new DataSet();
        dataSet.Tables.Add(table);
        int startRecord = StartRecordNo;
        int maxRecords = PageSize;
        string srcTable = TableName;
        sqlDataAdapter.Fill(dataSet, startRecord, maxRecords, srcTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行sql语句: " + Sqlcomm + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return table;
    }

    public bool RunProcedure(string ProcedureName, SqlParameter[] SqlParameters)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlCommand.ExecuteNonQuery();
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public bool RunProcedure(string ProcedureName)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        this._SqlCommand.ExecuteNonQuery();
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public bool GetReader(ref SqlDataReader ResultDataReader, string ProcedureName)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        ResultDataReader = this._SqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      return true;
    }

    public bool GetReader(
      ref SqlDataReader ResultDataReader,
      string ProcedureName,
      SqlParameter[] SqlParameters)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        ResultDataReader = this._SqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      return true;
    }

    public DataSet GetDataSet(string ProcedureName, SqlParameter[] SqlParameters)
    {
      DataSet dataSet = new DataSet();
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        dataSet.Dispose();
        return dataSet;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataSet);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程：" + ProcedureName + "错信信息为：" + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataSet;
    }

    public bool GetDataSet(
      ref DataSet ResultDataSet,
      ref int row_total,
      string TableName,
      string ProcedureName,
      int StartRecordNo,
      int PageSize,
      SqlParameter[] SqlParameters)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        row_total = 0;
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        DataSet dataSet = new DataSet();
        row_total = this._SqlDataAdapter.Fill(dataSet);
        this._SqlDataAdapter.Fill(ResultDataSet, StartRecordNo, PageSize, TableName);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程：" + ProcedureName + "错误信息为：" + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public DataSet GetDateSet(
      string DatesetName,
      string ProcedureName,
      SqlParameter[] SqlParameters)
    {
      DataSet dataSet = new DataSet(DatesetName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        dataSet.Dispose();
        return dataSet;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataSet);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程：" + ProcedureName + "错信信息为：" + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataSet;
    }

    public DataTable GetDataTable(
      string TableName,
      string ProcedureName,
      SqlParameter[] SqlParameters)
    {
      return this.GetDataTable(TableName, ProcedureName, SqlParameters, -1);
    }

    public DataTable GetDataTable(
      string TableName,
      string ProcedureName,
      SqlParameter[] SqlParameters,
      int commandTimeout)
    {
      DataTable dataTable = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        dataTable.Dispose();
        this.Dispose(true);
        return dataTable;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        if (commandTimeout >= 0)
          this._SqlCommand.CommandTimeout = commandTimeout;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataTable;
    }

    public DataTable GetDataTable(string TableName, string ProcedureName)
    {
      DataTable dataTable = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        dataTable.Dispose();
        this.Dispose(true);
        return dataTable;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        this._SqlDataAdapter.Fill(dataTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return dataTable;
    }

    public DataTable GetDataTable(
      string TableName,
      string ProcedureName,
      int StartRecordNo,
      int PageSize)
    {
      DataTable table = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        table.Dispose();
        this.Dispose(true);
        return table;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        SqlDataAdapter sqlDataAdapter = this._SqlDataAdapter;
        DataSet dataSet = new DataSet();
        dataSet.Tables.Add(table);
        int startRecord = StartRecordNo;
        int maxRecords = PageSize;
        string srcTable = TableName;
        sqlDataAdapter.Fill(dataSet, startRecord, maxRecords, srcTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return table;
    }

    public DataTable GetDataTable(
      string TableName,
      string ProcedureName,
      SqlParameter[] SqlParameters,
      int StartRecordNo,
      int PageSize)
    {
      DataTable table = new DataTable(TableName);
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
      {
        table.Dispose();
        this.Dispose(true);
        return table;
      }
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        SqlDataAdapter sqlDataAdapter = this._SqlDataAdapter;
        DataSet dataSet = new DataSet();
        dataSet.Tables.Add(table);
        int startRecord = StartRecordNo;
        int maxRecords = PageSize;
        string srcTable = TableName;
        sqlDataAdapter.Fill(dataSet, startRecord, maxRecords, srcTable);
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return table;
    }

    public bool GetDataTable(
      ref DataTable ResultTable,
      string TableName,
      string ProcedureName,
      int StartRecordNo,
      int PageSize)
    {
      ResultTable = (DataTable) null;
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        DataSet dataSet = new DataSet();
        dataSet.Tables.Add(ResultTable);
        this._SqlDataAdapter.Fill(dataSet, StartRecordNo, PageSize, TableName);
        ResultTable = dataSet.Tables[TableName];
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public bool GetDataTable(
      ref DataTable ResultTable,
      string TableName,
      string ProcedureName,
      int StartRecordNo,
      int PageSize,
      SqlParameter[] SqlParameters)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlDataAdapter = new SqlDataAdapter();
        this._SqlDataAdapter.SelectCommand = this._SqlCommand;
        DataSet dataSet = new DataSet();
        dataSet.Tables.Add(ResultTable);
        this._SqlDataAdapter.Fill(dataSet, StartRecordNo, PageSize, TableName);
        ResultTable = dataSet.Tables[TableName];
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
      return true;
    }

    public void Dispose()
    {
      this.Dispose(true);
      GC.SuppressFinalize((object) true);
    }

    private void Dispose(bool disposing)
    {
      if (!disposing || this._SqlDataAdapter == null)
        return;
      if (this._SqlDataAdapter.SelectCommand != null)
      {
        if (this._SqlCommand.Connection != null)
          this._SqlDataAdapter.SelectCommand.Connection.Dispose();
        this._SqlDataAdapter.SelectCommand.Dispose();
      }
      this._SqlDataAdapter.Dispose();
      this._SqlDataAdapter = (SqlDataAdapter) null;
    }

    public void BeginRunProcedure(string ProcedureName, SqlParameter[] SqlParameters)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return;
      try
      {
        this._SqlCommand = new SqlCommand();
        this._SqlCommand.Connection = this._SqlConnection;
        this._SqlCommand.CommandType = CommandType.StoredProcedure;
        this._SqlCommand.CommandText = ProcedureName;
        foreach (SqlParameter sqlParameter in SqlParameters)
          this._SqlCommand.Parameters.Add(sqlParameter);
        this._SqlCommand.BeginExecuteNonQuery();
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行存储过程: " + ProcedureName + "错误信息为: " + ex.Message.Trim());
      }
      finally
      {
        this._SqlConnection.Close();
        this.Dispose(true);
      }
    }

    public bool SetDataTable(
      DataTable dataTable,
      string desTableName,
      List<SqlBulkCopyColumnMapping> mapping)
    {
      if (!Sql_DbObject.OpenConnection(this._SqlConnection))
        return false;
      SqlBulkCopy sqlBulkCopy = (SqlBulkCopy) null;
      try
      {
        sqlBulkCopy = new SqlBulkCopy(this._SqlConnection, SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.UseInternalTransaction, (SqlTransaction) null);
        sqlBulkCopy.DestinationTableName = desTableName;
        sqlBulkCopy.NotifyAfter = dataTable.Rows.Count;
        if (mapping != null)
        {
          foreach (SqlBulkCopyColumnMapping bulkCopyColumnMapping in mapping)
            sqlBulkCopy.ColumnMappings.Add(bulkCopyColumnMapping);
        }
        sqlBulkCopy.WriteToServer(dataTable);
        return true;
      }
      catch (SqlException ex)
      {
        ApplicationLog.WriteError("执行SqlBulk写入时发生错误，错误信息为: " + ex.Message.Trim());
        return false;
      }
      finally
      {
        sqlBulkCopy?.Close();
        this._SqlConnection.Close();
        this.Dispose(true);
      }
    }
  }
}
