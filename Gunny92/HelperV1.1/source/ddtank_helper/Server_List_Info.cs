// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Server_List_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Server_List_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private string m_strIP;
    private int m_iPort;
    private int m_iState;
    private int m_iOnline;
    private int m_iTotal;
    private int m_iRoom;
    private string m_strRemark;
    private string m_strRSA;
    private int m_iMustLevel;
    private int m_iLowestLevel;
    private bool m_bNewerServer;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public string Name
    {
      get => this.m_strName;
      set => this.m_strName = value;
    }

    public string IP
    {
      get => this.m_strIP;
      set => this.m_strIP = value;
    }

    public int Port
    {
      get => this.m_iPort;
      set => this.m_iPort = value;
    }

    public int State
    {
      get => this.m_iState;
      set => this.m_iState = value;
    }

    public int Online
    {
      get => this.m_iOnline;
      set => this.m_iOnline = value;
    }

    public int Total
    {
      get => this.m_iTotal;
      set => this.m_iTotal = value;
    }

    public int Room
    {
      get => this.m_iRoom;
      set => this.m_iRoom = value;
    }

    public string Remark
    {
      get => this.m_strRemark;
      set => this.m_strRemark = value;
    }

    public string RSA
    {
      get => this.m_strRSA;
      set => this.m_strRSA = value;
    }

    public int MustLevel
    {
      get => this.m_iMustLevel;
      set => this.m_iMustLevel = value;
    }

    public int LowestLevel
    {
      get => this.m_iLowestLevel;
      set => this.m_iLowestLevel = value;
    }

    public bool NewerServer
    {
      get => this.m_bNewerServer;
      set => this.m_bNewerServer = value;
    }

    public Server_List_Info()
    {
    }

    public Server_List_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Server_List] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_iID = Convert.ToInt32(sqlDataReader[nameof (ID)].ToString());
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (IP)].GetType().Name != "DBNull")
            this.m_strIP = sqlDataReader[nameof (IP)].ToString();
          if (sqlDataReader[nameof (Port)].GetType().Name != "DBNull")
            this.m_iPort = Convert.ToInt32(sqlDataReader[nameof (Port)].ToString());
          if (sqlDataReader[nameof (State)].GetType().Name != "DBNull")
            this.m_iState = Convert.ToInt32(sqlDataReader[nameof (State)].ToString());
          if (sqlDataReader[nameof (Online)].GetType().Name != "DBNull")
            this.m_iOnline = Convert.ToInt32(sqlDataReader[nameof (Online)].ToString());
          if (sqlDataReader[nameof (Total)].GetType().Name != "DBNull")
            this.m_iTotal = Convert.ToInt32(sqlDataReader[nameof (Total)].ToString());
          if (sqlDataReader[nameof (Room)].GetType().Name != "DBNull")
            this.m_iRoom = Convert.ToInt32(sqlDataReader[nameof (Room)].ToString());
          if (sqlDataReader[nameof (Remark)].GetType().Name != "DBNull")
            this.m_strRemark = sqlDataReader[nameof (Remark)].ToString();
          if (sqlDataReader[nameof (RSA)].GetType().Name != "DBNull")
            this.m_strRSA = sqlDataReader[nameof (RSA)].ToString();
          if (sqlDataReader[nameof (MustLevel)].GetType().Name != "DBNull")
            this.m_iMustLevel = Convert.ToInt32(sqlDataReader[nameof (MustLevel)].ToString());
          if (sqlDataReader[nameof (LowestLevel)].GetType().Name != "DBNull")
            this.m_iLowestLevel = Convert.ToInt32(sqlDataReader[nameof (LowestLevel)].ToString());
          if (sqlDataReader[nameof (NewerServer)].GetType().Name != "DBNull")
            this.m_bNewerServer = (bool) sqlDataReader[nameof (NewerServer)];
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
      string cmdText = "INSERT INTO [Server_List] ([ID],[Name],[IP],[Port],[State],[Online],[Total],[Room],[Remark],[RSA],[MustLevel],[LowestLevel],[NewerServer])  VALUES (@ID, @Name, @IP, @Port, @State, @Online, @Total, @Room, @Remark, @RSA, @MustLevel, @LowestLevel, @NewerServer);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strIP != null)
          sqlCommand.Parameters.Add("@IP", SqlDbType.NVarChar).Value = (object) this.m_strIP;
        else
          sqlCommand.Parameters.Add("@IP", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Port", SqlDbType.Int).Value = (object) this.m_iPort;
        sqlCommand.Parameters.Add("@State", SqlDbType.Int).Value = (object) this.m_iState;
        sqlCommand.Parameters.Add("@Online", SqlDbType.Int).Value = (object) this.m_iOnline;
        sqlCommand.Parameters.Add("@Total", SqlDbType.Int).Value = (object) this.m_iTotal;
        sqlCommand.Parameters.Add("@Room", SqlDbType.Int).Value = (object) this.m_iRoom;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strRSA != null)
          sqlCommand.Parameters.Add("@RSA", SqlDbType.NVarChar).Value = (object) this.m_strRSA;
        else
          sqlCommand.Parameters.Add("@RSA", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MustLevel", SqlDbType.Int).Value = (object) this.m_iMustLevel;
        sqlCommand.Parameters.Add("@LowestLevel", SqlDbType.Int).Value = (object) this.m_iLowestLevel;
        sqlCommand.Parameters.Add("@NewerServer", SqlDbType.Bit).Value = (object) this.m_bNewerServer;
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
      string cmdText = "UPDATE [Server_List] SET [ID] = @ID, [Name] = @Name, [IP] = @IP, [Port] = @Port, [State] = @State, [Online] = @Online, [Total] = @Total, [Room] = @Room, [Remark] = @Remark, [RSA] = @RSA, [MustLevel] = @MustLevel, [LowestLevel] = @LowestLevel, [NewerServer] = @NewerServer WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strIP != null)
          sqlCommand.Parameters.Add("@IP", SqlDbType.NVarChar).Value = (object) this.m_strIP;
        else
          sqlCommand.Parameters.Add("@IP", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Port", SqlDbType.Int).Value = (object) this.m_iPort;
        sqlCommand.Parameters.Add("@State", SqlDbType.Int).Value = (object) this.m_iState;
        sqlCommand.Parameters.Add("@Online", SqlDbType.Int).Value = (object) this.m_iOnline;
        sqlCommand.Parameters.Add("@Total", SqlDbType.Int).Value = (object) this.m_iTotal;
        sqlCommand.Parameters.Add("@Room", SqlDbType.Int).Value = (object) this.m_iRoom;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strRSA != null)
          sqlCommand.Parameters.Add("@RSA", SqlDbType.NVarChar).Value = (object) this.m_strRSA;
        else
          sqlCommand.Parameters.Add("@RSA", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MustLevel", SqlDbType.Int).Value = (object) this.m_iMustLevel;
        sqlCommand.Parameters.Add("@LowestLevel", SqlDbType.Int).Value = (object) this.m_iLowestLevel;
        sqlCommand.Parameters.Add("@NewerServer", SqlDbType.Bit).Value = (object) this.m_bNewerServer;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_18;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_18;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_18:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Server_List] WHERE 1=1  AND [ID] = @ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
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
        string[] strArray1 = new string[27];
        strArray1[0] = "INSERT INTO [Server_List] ([ID],[Name],[IP],[Port],[State],[Online],[Total],[Room],[Remark],[RSA],[MustLevel],[LowestLevel],[NewerServer])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.IP == null ? "NULL" : "N'" + this.IP + "'";
        strArray1[6] = ", ";
        string[] strArray3 = strArray1;
        int port = this.Port;
        string str2 = "'" + (object) this.Port + "'";
        strArray3[7] = str2;
        strArray1[8] = ", ";
        string[] strArray4 = strArray1;
        int state = this.State;
        string str3 = "'" + (object) this.State + "'";
        strArray4[9] = str3;
        strArray1[10] = ", ";
        string[] strArray5 = strArray1;
        int online = this.Online;
        string str4 = "'" + (object) this.Online + "'";
        strArray5[11] = str4;
        strArray1[12] = ", ";
        string[] strArray6 = strArray1;
        int total = this.Total;
        string str5 = "'" + (object) this.Total + "'";
        strArray6[13] = str5;
        strArray1[14] = ", ";
        string[] strArray7 = strArray1;
        int room = this.Room;
        string str6 = "'" + (object) this.Room + "'";
        strArray7[15] = str6;
        strArray1[16] = ", ";
        strArray1[17] = this.Remark == null ? "NULL" : "N'" + this.Remark + "'";
        strArray1[18] = ", ";
        strArray1[19] = this.RSA == null ? "NULL" : "N'" + this.RSA + "'";
        strArray1[20] = ", ";
        string[] strArray8 = strArray1;
        int mustLevel = this.MustLevel;
        string str7 = "'" + (object) this.MustLevel + "'";
        strArray8[21] = str7;
        strArray1[22] = ", ";
        string[] strArray9 = strArray1;
        int lowestLevel = this.LowestLevel;
        string str8 = "'" + (object) this.LowestLevel + "'";
        strArray9[23] = str8;
        strArray1[24] = ", ";
        string[] strArray10 = strArray1;
        int num = this.NewerServer ? 1 : 0;
        string str9 = "N'" + (object) (this.NewerServer ? 1 : 0) + "'";
        strArray10[25] = str9;
        strArray1[26] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[29];
        objArray1[0] = (object) "UPDATE [Server_List] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [IP] = ";
        objArray1[5] = this.IP == null ? (object) "NULL" : (object) ("N'" + this.IP + "'");
        objArray1[6] = (object) ", [Port] = ";
        object[] objArray3 = objArray1;
        int port = this.Port;
        string str2 = "'" + (object) this.Port + "'";
        objArray3[7] = (object) str2;
        objArray1[8] = (object) ", [State] = ";
        object[] objArray4 = objArray1;
        int state = this.State;
        string str3 = "'" + (object) this.State + "'";
        objArray4[9] = (object) str3;
        objArray1[10] = (object) ", [Online] = ";
        object[] objArray5 = objArray1;
        int online = this.Online;
        string str4 = "'" + (object) this.Online + "'";
        objArray5[11] = (object) str4;
        objArray1[12] = (object) ", [Total] = ";
        object[] objArray6 = objArray1;
        int total = this.Total;
        string str5 = "'" + (object) this.Total + "'";
        objArray6[13] = (object) str5;
        objArray1[14] = (object) ", [Room] = ";
        object[] objArray7 = objArray1;
        int room = this.Room;
        string str6 = "'" + (object) this.Room + "'";
        objArray7[15] = (object) str6;
        objArray1[16] = (object) ", [Remark] = ";
        objArray1[17] = this.Remark == null ? (object) "NULL" : (object) ("N'" + this.Remark + "'");
        objArray1[18] = (object) ", [RSA] = ";
        objArray1[19] = this.RSA == null ? (object) "NULL" : (object) ("N'" + this.RSA + "'");
        objArray1[20] = (object) ", [MustLevel] = ";
        object[] objArray8 = objArray1;
        int mustLevel = this.MustLevel;
        string str7 = "'" + (object) this.MustLevel + "'";
        objArray8[21] = (object) str7;
        objArray1[22] = (object) ", [LowestLevel] = ";
        object[] objArray9 = objArray1;
        int lowestLevel = this.LowestLevel;
        string str8 = "'" + (object) this.LowestLevel + "'";
        objArray9[23] = (object) str8;
        objArray1[24] = (object) ", [NewerServer] = ";
        object[] objArray10 = objArray1;
        int num = this.NewerServer ? 1 : 0;
        string str9 = "N'" + (object) (this.NewerServer ? 1 : 0) + "'";
        objArray10[25] = (object) str9;
        objArray1[26] = (object) " WHERE ID = '";
        objArray1[27] = (object) this.m_iOldID;
        objArray1[28] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Server_List] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
