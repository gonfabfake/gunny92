// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Rune_Template_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Rune_Template_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iTemplateID;
    private int m_iNextTemplateID;
    private string m_strName;
    private int m_iBaseLevel;
    private int m_iMaxLevel;
    private int m_iType1;
    private string m_strAttribute1;
    private int m_iTurn1;
    private int m_iRate1;
    private int m_iType2;
    private string m_strAttribute2;
    private int m_iTurn2;
    private int m_iRate2;
    private int m_iType3;
    private string m_strAttribute3;
    private int m_iTurn3;
    private int m_iRate3;
    private int m_iOldTemplateID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int TemplateID
    {
      get => this.m_iTemplateID;
      set => this.m_iTemplateID = value;
    }

    public int NextTemplateID
    {
      get => this.m_iNextTemplateID;
      set => this.m_iNextTemplateID = value;
    }

    public string Name
    {
      get => this.m_strName;
      set => this.m_strName = value;
    }

    public int BaseLevel
    {
      get => this.m_iBaseLevel;
      set => this.m_iBaseLevel = value;
    }

    public int MaxLevel
    {
      get => this.m_iMaxLevel;
      set => this.m_iMaxLevel = value;
    }

    public int Type1
    {
      get => this.m_iType1;
      set => this.m_iType1 = value;
    }

    public string Attribute1
    {
      get => this.m_strAttribute1;
      set => this.m_strAttribute1 = value;
    }

    public int Turn1
    {
      get => this.m_iTurn1;
      set => this.m_iTurn1 = value;
    }

    public int Rate1
    {
      get => this.m_iRate1;
      set => this.m_iRate1 = value;
    }

    public int Type2
    {
      get => this.m_iType2;
      set => this.m_iType2 = value;
    }

    public string Attribute2
    {
      get => this.m_strAttribute2;
      set => this.m_strAttribute2 = value;
    }

    public int Turn2
    {
      get => this.m_iTurn2;
      set => this.m_iTurn2 = value;
    }

    public int Rate2
    {
      get => this.m_iRate2;
      set => this.m_iRate2 = value;
    }

    public int Type3
    {
      get => this.m_iType3;
      set => this.m_iType3 = value;
    }

    public string Attribute3
    {
      get => this.m_strAttribute3;
      set => this.m_strAttribute3 = value;
    }

    public int Turn3
    {
      get => this.m_iTurn3;
      set => this.m_iTurn3 = value;
    }

    public int Rate3
    {
      get => this.m_iRate3;
      set => this.m_iRate3 = value;
    }

    public Rune_Template_Info()
    {
    }

    public Rune_Template_Info(int _TemplateID)
    {
      string cmdText = "SELECT * FROM [Rune_Template] WHERE 1=1 AND TemplateID=@TemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) _TemplateID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof (TemplateID)].ToString());
          if (sqlDataReader[nameof (NextTemplateID)].GetType().Name != "DBNull")
            this.m_iNextTemplateID = Convert.ToInt32(sqlDataReader[nameof (NextTemplateID)].ToString());
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (BaseLevel)].GetType().Name != "DBNull")
            this.m_iBaseLevel = Convert.ToInt32(sqlDataReader[nameof (BaseLevel)].ToString());
          if (sqlDataReader[nameof (MaxLevel)].GetType().Name != "DBNull")
            this.m_iMaxLevel = Convert.ToInt32(sqlDataReader[nameof (MaxLevel)].ToString());
          if (sqlDataReader[nameof (Type1)].GetType().Name != "DBNull")
            this.m_iType1 = Convert.ToInt32(sqlDataReader[nameof (Type1)].ToString());
          if (sqlDataReader[nameof (Attribute1)].GetType().Name != "DBNull")
            this.m_strAttribute1 = sqlDataReader[nameof (Attribute1)].ToString();
          if (sqlDataReader[nameof (Turn1)].GetType().Name != "DBNull")
            this.m_iTurn1 = Convert.ToInt32(sqlDataReader[nameof (Turn1)].ToString());
          if (sqlDataReader[nameof (Rate1)].GetType().Name != "DBNull")
            this.m_iRate1 = Convert.ToInt32(sqlDataReader[nameof (Rate1)].ToString());
          if (sqlDataReader[nameof (Type2)].GetType().Name != "DBNull")
            this.m_iType2 = Convert.ToInt32(sqlDataReader[nameof (Type2)].ToString());
          if (sqlDataReader[nameof (Attribute2)].GetType().Name != "DBNull")
            this.m_strAttribute2 = sqlDataReader[nameof (Attribute2)].ToString();
          if (sqlDataReader[nameof (Turn2)].GetType().Name != "DBNull")
            this.m_iTurn2 = Convert.ToInt32(sqlDataReader[nameof (Turn2)].ToString());
          if (sqlDataReader[nameof (Rate2)].GetType().Name != "DBNull")
            this.m_iRate2 = Convert.ToInt32(sqlDataReader[nameof (Rate2)].ToString());
          if (sqlDataReader[nameof (Type3)].GetType().Name != "DBNull")
            this.m_iType3 = Convert.ToInt32(sqlDataReader[nameof (Type3)].ToString());
          if (sqlDataReader[nameof (Attribute3)].GetType().Name != "DBNull")
            this.m_strAttribute3 = sqlDataReader[nameof (Attribute3)].ToString();
          if (sqlDataReader[nameof (Turn3)].GetType().Name != "DBNull")
            this.m_iTurn3 = Convert.ToInt32(sqlDataReader[nameof (Turn3)].ToString());
          if (sqlDataReader[nameof (Rate3)].GetType().Name != "DBNull")
            this.m_iRate3 = Convert.ToInt32(sqlDataReader[nameof (Rate3)].ToString());
          this.m_iOldTemplateID = this.m_iTemplateID;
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
      string cmdText = "INSERT INTO [Rune_Template] ([TemplateID],[NextTemplateID],[Name],[BaseLevel],[MaxLevel],[Type1],[Attribute1],[Turn1],[Rate1],[Type2],[Attribute2],[Turn2],[Rate2],[Type3],[Attribute3],[Turn3],[Rate3])  VALUES (@TemplateID, @NextTemplateID, @Name, @BaseLevel, @MaxLevel, @Type1, @Attribute1, @Turn1, @Rate1, @Type2, @Attribute2, @Turn2, @Rate2, @Type3, @Attribute3, @Turn3, @Rate3);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@NextTemplateID", SqlDbType.Int).Value = (object) this.m_iNextTemplateID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@BaseLevel", SqlDbType.Int).Value = (object) this.m_iBaseLevel;
        sqlCommand.Parameters.Add("@MaxLevel", SqlDbType.Int).Value = (object) this.m_iMaxLevel;
        sqlCommand.Parameters.Add("@Type1", SqlDbType.Int).Value = (object) this.m_iType1;
        if (this.m_strAttribute1 != null)
          sqlCommand.Parameters.Add("@Attribute1", SqlDbType.NVarChar).Value = (object) this.m_strAttribute1;
        else
          sqlCommand.Parameters.Add("@Attribute1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn1", SqlDbType.Int).Value = (object) this.m_iTurn1;
        sqlCommand.Parameters.Add("@Rate1", SqlDbType.Int).Value = (object) this.m_iRate1;
        sqlCommand.Parameters.Add("@Type2", SqlDbType.Int).Value = (object) this.m_iType2;
        if (this.m_strAttribute2 != null)
          sqlCommand.Parameters.Add("@Attribute2", SqlDbType.NVarChar).Value = (object) this.m_strAttribute2;
        else
          sqlCommand.Parameters.Add("@Attribute2", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn2", SqlDbType.Int).Value = (object) this.m_iTurn2;
        sqlCommand.Parameters.Add("@Rate2", SqlDbType.Int).Value = (object) this.m_iRate2;
        sqlCommand.Parameters.Add("@Type3", SqlDbType.Int).Value = (object) this.m_iType3;
        if (this.m_strAttribute3 != null)
          sqlCommand.Parameters.Add("@Attribute3", SqlDbType.NVarChar).Value = (object) this.m_strAttribute3;
        else
          sqlCommand.Parameters.Add("@Attribute3", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn3", SqlDbType.Int).Value = (object) this.m_iTurn3;
        sqlCommand.Parameters.Add("@Rate3", SqlDbType.Int).Value = (object) this.m_iRate3;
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
      string cmdText = "UPDATE [Rune_Template] SET [TemplateID] = @TemplateID, [NextTemplateID] = @NextTemplateID, [Name] = @Name, [BaseLevel] = @BaseLevel, [MaxLevel] = @MaxLevel, [Type1] = @Type1, [Attribute1] = @Attribute1, [Turn1] = @Turn1, [Rate1] = @Rate1, [Type2] = @Type2, [Attribute2] = @Attribute2, [Turn2] = @Turn2, [Rate2] = @Rate2, [Type3] = @Type3, [Attribute3] = @Attribute3, [Turn3] = @Turn3, [Rate3] = @Rate3 WHERE TemplateID = @OldTemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@NextTemplateID", SqlDbType.Int).Value = (object) this.m_iNextTemplateID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@BaseLevel", SqlDbType.Int).Value = (object) this.m_iBaseLevel;
        sqlCommand.Parameters.Add("@MaxLevel", SqlDbType.Int).Value = (object) this.m_iMaxLevel;
        sqlCommand.Parameters.Add("@Type1", SqlDbType.Int).Value = (object) this.m_iType1;
        if (this.m_strAttribute1 != null)
          sqlCommand.Parameters.Add("@Attribute1", SqlDbType.NVarChar).Value = (object) this.m_strAttribute1;
        else
          sqlCommand.Parameters.Add("@Attribute1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn1", SqlDbType.Int).Value = (object) this.m_iTurn1;
        sqlCommand.Parameters.Add("@Rate1", SqlDbType.Int).Value = (object) this.m_iRate1;
        sqlCommand.Parameters.Add("@Type2", SqlDbType.Int).Value = (object) this.m_iType2;
        if (this.m_strAttribute2 != null)
          sqlCommand.Parameters.Add("@Attribute2", SqlDbType.NVarChar).Value = (object) this.m_strAttribute2;
        else
          sqlCommand.Parameters.Add("@Attribute2", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn2", SqlDbType.Int).Value = (object) this.m_iTurn2;
        sqlCommand.Parameters.Add("@Rate2", SqlDbType.Int).Value = (object) this.m_iRate2;
        sqlCommand.Parameters.Add("@Type3", SqlDbType.Int).Value = (object) this.m_iType3;
        if (this.m_strAttribute3 != null)
          sqlCommand.Parameters.Add("@Attribute3", SqlDbType.NVarChar).Value = (object) this.m_strAttribute3;
        else
          sqlCommand.Parameters.Add("@Attribute3", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Turn3", SqlDbType.Int).Value = (object) this.m_iTurn3;
        sqlCommand.Parameters.Add("@Rate3", SqlDbType.Int).Value = (object) this.m_iRate3;
        sqlCommand.Parameters.Add("@OldTemplateID", SqlDbType.Int).Value = (object) this.m_iOldTemplateID;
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
      string cmdText = "DELETE FROM [Rune_Template] WHERE 1=1  AND [TemplateID] = @TemplateID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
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
        string[] strArray1 = new string[35];
        strArray1[0] = "INSERT INTO [Rune_Template] ([TemplateID],[NextTemplateID],[Name],[BaseLevel],[MaxLevel],[Type1],[Attribute1],[Turn1],[Rate1],[Type2],[Attribute2],[Turn2],[Rate2],[Type3],[Attribute3],[Turn3],[Rate3])  VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int nextTemplateId = this.NextTemplateID;
        string str2 = "'" + (object) this.NextTemplateID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        strArray1[5] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int baseLevel = this.BaseLevel;
        string str3 = "'" + (object) this.BaseLevel + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int maxLevel = this.MaxLevel;
        string str4 = "'" + (object) this.MaxLevel + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int type1 = this.Type1;
        string str5 = "'" + (object) this.Type1 + "'";
        strArray6[11] = str5;
        strArray1[12] = ", ";
        strArray1[13] = this.Attribute1 == null ? "NULL" : "N'" + this.Attribute1 + "'";
        strArray1[14] = ", ";
        string[] strArray7 = strArray1;
        int turn1 = this.Turn1;
        string str6 = "'" + (object) this.Turn1 + "'";
        strArray7[15] = str6;
        strArray1[16] = ", ";
        string[] strArray8 = strArray1;
        int rate1 = this.Rate1;
        string str7 = "'" + (object) this.Rate1 + "'";
        strArray8[17] = str7;
        strArray1[18] = ", ";
        string[] strArray9 = strArray1;
        int type2 = this.Type2;
        string str8 = "'" + (object) this.Type2 + "'";
        strArray9[19] = str8;
        strArray1[20] = ", ";
        strArray1[21] = this.Attribute2 == null ? "NULL" : "N'" + this.Attribute2 + "'";
        strArray1[22] = ", ";
        string[] strArray10 = strArray1;
        int turn2 = this.Turn2;
        string str9 = "'" + (object) this.Turn2 + "'";
        strArray10[23] = str9;
        strArray1[24] = ", ";
        string[] strArray11 = strArray1;
        int rate2 = this.Rate2;
        string str10 = "'" + (object) this.Rate2 + "'";
        strArray11[25] = str10;
        strArray1[26] = ", ";
        string[] strArray12 = strArray1;
        int type3 = this.Type3;
        string str11 = "'" + (object) this.Type3 + "'";
        strArray12[27] = str11;
        strArray1[28] = ", ";
        strArray1[29] = this.Attribute3 == null ? "NULL" : "N'" + this.Attribute3 + "'";
        strArray1[30] = ", ";
        string[] strArray13 = strArray1;
        int turn3 = this.Turn3;
        string str12 = "'" + (object) this.Turn3 + "'";
        strArray13[31] = str12;
        strArray1[32] = ", ";
        string[] strArray14 = strArray1;
        int rate3 = this.Rate3;
        string str13 = "'" + (object) this.Rate3 + "'";
        strArray14[33] = str13;
        strArray1[34] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[37];
        objArray1[0] = (object) "UPDATE [Rune_Template] SET [TemplateID] = ";
        object[] objArray2 = objArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [NextTemplateID] = ";
        object[] objArray3 = objArray1;
        int nextTemplateId = this.NextTemplateID;
        string str2 = "'" + (object) this.NextTemplateID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Name] = ";
        objArray1[5] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[6] = (object) ", [BaseLevel] = ";
        object[] objArray4 = objArray1;
        int baseLevel = this.BaseLevel;
        string str3 = "'" + (object) this.BaseLevel + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [MaxLevel] = ";
        object[] objArray5 = objArray1;
        int maxLevel = this.MaxLevel;
        string str4 = "'" + (object) this.MaxLevel + "'";
        objArray5[9] = (object) str4;
        objArray1[10] = (object) ", [Type1] = ";
        object[] objArray6 = objArray1;
        int type1 = this.Type1;
        string str5 = "'" + (object) this.Type1 + "'";
        objArray6[11] = (object) str5;
        objArray1[12] = (object) ", [Attribute1] = ";
        objArray1[13] = this.Attribute1 == null ? (object) "NULL" : (object) ("N'" + this.Attribute1 + "'");
        objArray1[14] = (object) ", [Turn1] = ";
        object[] objArray7 = objArray1;
        int turn1 = this.Turn1;
        string str6 = "'" + (object) this.Turn1 + "'";
        objArray7[15] = (object) str6;
        objArray1[16] = (object) ", [Rate1] = ";
        object[] objArray8 = objArray1;
        int rate1 = this.Rate1;
        string str7 = "'" + (object) this.Rate1 + "'";
        objArray8[17] = (object) str7;
        objArray1[18] = (object) ", [Type2] = ";
        object[] objArray9 = objArray1;
        int type2 = this.Type2;
        string str8 = "'" + (object) this.Type2 + "'";
        objArray9[19] = (object) str8;
        objArray1[20] = (object) ", [Attribute2] = ";
        objArray1[21] = this.Attribute2 == null ? (object) "NULL" : (object) ("N'" + this.Attribute2 + "'");
        objArray1[22] = (object) ", [Turn2] = ";
        object[] objArray10 = objArray1;
        int turn2 = this.Turn2;
        string str9 = "'" + (object) this.Turn2 + "'";
        objArray10[23] = (object) str9;
        objArray1[24] = (object) ", [Rate2] = ";
        object[] objArray11 = objArray1;
        int rate2 = this.Rate2;
        string str10 = "'" + (object) this.Rate2 + "'";
        objArray11[25] = (object) str10;
        objArray1[26] = (object) ", [Type3] = ";
        object[] objArray12 = objArray1;
        int type3 = this.Type3;
        string str11 = "'" + (object) this.Type3 + "'";
        objArray12[27] = (object) str11;
        objArray1[28] = (object) ", [Attribute3] = ";
        objArray1[29] = this.Attribute3 == null ? (object) "NULL" : (object) ("N'" + this.Attribute3 + "'");
        objArray1[30] = (object) ", [Turn3] = ";
        object[] objArray13 = objArray1;
        int turn3 = this.Turn3;
        string str12 = "'" + (object) this.Turn3 + "'";
        objArray13[31] = (object) str12;
        objArray1[32] = (object) ", [Rate3] = ";
        object[] objArray14 = objArray1;
        int rate3 = this.Rate3;
        string str13 = "'" + (object) this.Rate3 + "'";
        objArray14[33] = (object) str13;
        objArray1[34] = (object) " WHERE TemplateID = '";
        objArray1[35] = (object) this.m_iOldTemplateID;
        objArray1[36] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int templateId = this.TemplateID;
        return "DELETE FROM [Rune_Template] WHERE 1=1  AND [TemplateID] = " + ("'" + (object) this.TemplateID + "'");
      }
    }
  }
}
