// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Shop_Data
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Shop_Data
  {
    public static DataTable GetList() => new ConnectDataBase(ConnectDataBase.ConnectionString).Query("SELECT * FROM [Shop]");

    public static DataTable GetListByID(double dbID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE ID=@ID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@ID", SqlDbType.Float).Value = (object) dbID;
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

    public static DataTable GetListByShopID(double dbShopID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE ShopID=@ShopID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@ShopID", SqlDbType.Float).Value = (object) dbShopID;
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

    public static DataTable GetListByGroupID(double dbGroupID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE GroupID=@GroupID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@GroupID", SqlDbType.Float).Value = (object) dbGroupID;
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

    public static DataTable GetListByTemplateID(double dbTemplateID)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE TemplateID=@TemplateID";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@TemplateID", SqlDbType.Float).Value = (object) dbTemplateID;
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

    public static DataTable GetListByBuyType(double dbBuyType)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BuyType=@BuyType";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BuyType", SqlDbType.Float).Value = (object) dbBuyType;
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

    public static DataTable GetListByIsContinue(bool bIsContinue)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE IsContinue=@IsContinue";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@IsContinue", SqlDbType.Bit).Value = (object) bIsContinue;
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

    public static DataTable GetListByIsBind(double dbIsBind)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE IsBind=@IsBind";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@IsBind", SqlDbType.Float).Value = (object) dbIsBind;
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

    public static DataTable GetListByIsVouch(double dbIsVouch)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE IsVouch=@IsVouch";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@IsVouch", SqlDbType.Float).Value = (object) dbIsVouch;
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

    public static DataTable GetListByLabel(double dbLabel)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE Label=@Label";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Label", SqlDbType.Float).Value = (object) dbLabel;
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

    public static DataTable GetListByBeat(double dbBeat)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE Beat=@Beat";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Beat", SqlDbType.Float).Value = (object) dbBeat;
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

    public static DataTable GetListByAUnit(double dbAUnit)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE AUnit=@AUnit";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AUnit", SqlDbType.Float).Value = (object) dbAUnit;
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

    public static DataTable GetListByAPrice1(double dbAPrice1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE APrice1=@APrice1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@APrice1", SqlDbType.Float).Value = (object) dbAPrice1;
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

    public static DataTable GetListByAValue1(double dbAValue1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE AValue1=@AValue1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AValue1", SqlDbType.Float).Value = (object) dbAValue1;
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

    public static DataTable GetListByAPrice2(double dbAPrice2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE APrice2=@APrice2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@APrice2", SqlDbType.Float).Value = (object) dbAPrice2;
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

    public static DataTable GetListByAValue2(double dbAValue2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE AValue2=@AValue2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AValue2", SqlDbType.Float).Value = (object) dbAValue2;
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

    public static DataTable GetListByAPrice3(double dbAPrice3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE APrice3=@APrice3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@APrice3", SqlDbType.Float).Value = (object) dbAPrice3;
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

    public static DataTable GetListByAValue3(double dbAValue3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE AValue3=@AValue3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@AValue3", SqlDbType.Float).Value = (object) dbAValue3;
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

    public static DataTable GetListByBUnit(double dbBUnit)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BUnit=@BUnit";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BUnit", SqlDbType.Float).Value = (object) dbBUnit;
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

    public static DataTable GetListByBPrice1(double dbBPrice1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BPrice1=@BPrice1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BPrice1", SqlDbType.Float).Value = (object) dbBPrice1;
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

    public static DataTable GetListByBValue1(double dbBValue1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BValue1=@BValue1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BValue1", SqlDbType.Float).Value = (object) dbBValue1;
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

    public static DataTable GetListByBPrice2(double dbBPrice2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BPrice2=@BPrice2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BPrice2", SqlDbType.Float).Value = (object) dbBPrice2;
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

    public static DataTable GetListByBValue2(double dbBValue2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BValue2=@BValue2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BValue2", SqlDbType.Float).Value = (object) dbBValue2;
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

    public static DataTable GetListByBPrice3(double dbBPrice3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BPrice3=@BPrice3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BPrice3", SqlDbType.Float).Value = (object) dbBPrice3;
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

    public static DataTable GetListByBValue3(double dbBValue3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE BValue3=@BValue3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@BValue3", SqlDbType.Float).Value = (object) dbBValue3;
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

    public static DataTable GetListByCUnit(double dbCUnit)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CUnit=@CUnit";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CUnit", SqlDbType.Float).Value = (object) dbCUnit;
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

    public static DataTable GetListByCPrice1(double dbCPrice1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CPrice1=@CPrice1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CPrice1", SqlDbType.Float).Value = (object) dbCPrice1;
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

    public static DataTable GetListByCValue1(double dbCValue1)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CValue1=@CValue1";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CValue1", SqlDbType.Float).Value = (object) dbCValue1;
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

    public static DataTable GetListByCPrice2(double dbCPrice2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CPrice2=@CPrice2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CPrice2", SqlDbType.Float).Value = (object) dbCPrice2;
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

    public static DataTable GetListByCValue2(double dbCValue2)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CValue2=@CValue2";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CValue2", SqlDbType.Float).Value = (object) dbCValue2;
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

    public static DataTable GetListByCPrice3(double dbCPrice3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CPrice3=@CPrice3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CPrice3", SqlDbType.Float).Value = (object) dbCPrice3;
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

    public static DataTable GetListBySort(double dbSort)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE Sort=@Sort";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@Sort", SqlDbType.Float).Value = (object) dbSort;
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

    public static DataTable GetListByCValue3(double dbCValue3)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CValue3=@CValue3";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CValue3", SqlDbType.Float).Value = (object) dbCValue3;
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

    public static DataTable GetListByIsCheap(bool bIsCheap)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE IsCheap=@IsCheap";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@IsCheap", SqlDbType.Bit).Value = (object) bIsCheap;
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

    public static DataTable GetListByLimitCount(double dbLimitCount)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE LimitCount=@LimitCount";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@LimitCount", SqlDbType.Float).Value = (object) dbLimitCount;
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

    public static DataTable GetListByStartDate(DateTime dteStartDate)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE StartDate=@StartDate";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) dteStartDate;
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

    public static DataTable GetListByEndDate(DateTime dteEndDate)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE EndDate=@EndDate";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) dteEndDate;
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

    public static DataTable GetListByCanBuy(bool bCanBuy)
    {
      string connectionString = ConnectDataBase.ConnectionString;
      string cmdText = "SELECT * FROM [Shop] WHERE CanBuy=@CanBuy";
      SqlConnection connection = new SqlConnection(connectionString);
      connection.Open();
      try
      {
        SqlCommand selectCommand = new SqlCommand(cmdText, connection);
        selectCommand.CommandType = CommandType.Text;
        selectCommand.Parameters.Add("@CanBuy", SqlDbType.Bit).Value = (object) bCanBuy;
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
