// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Pve_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Pve_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private int m_iType;
    private int m_iLevelLimits;
    private string m_strSimpleTemplateIds;
    private string m_strNormalTemplateIds;
    private string m_strHardTemplateIds;
    private string m_strTerrorTemplateIds;
    private string m_strPic;
    private string m_strDescription;
    private string m_strSimpleGameScript;
    private string m_strNormalGameScript;
    private string m_strHardGameScript;
    private string m_strTerrorGameScript;
    private int m_iOrdering;
    private string m_strAdviceTips;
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

    public int Type
    {
      get => this.m_iType;
      set => this.m_iType = value;
    }

    public int LevelLimits
    {
      get => this.m_iLevelLimits;
      set => this.m_iLevelLimits = value;
    }

    public string SimpleTemplateIds
    {
      get => this.m_strSimpleTemplateIds;
      set => this.m_strSimpleTemplateIds = value;
    }

    public string NormalTemplateIds
    {
      get => this.m_strNormalTemplateIds;
      set => this.m_strNormalTemplateIds = value;
    }

    public string HardTemplateIds
    {
      get => this.m_strHardTemplateIds;
      set => this.m_strHardTemplateIds = value;
    }

    public string TerrorTemplateIds
    {
      get => this.m_strTerrorTemplateIds;
      set => this.m_strTerrorTemplateIds = value;
    }

    public string Pic
    {
      get => this.m_strPic;
      set => this.m_strPic = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public string SimpleGameScript
    {
      get => this.m_strSimpleGameScript;
      set => this.m_strSimpleGameScript = value;
    }

    public string NormalGameScript
    {
      get => this.m_strNormalGameScript;
      set => this.m_strNormalGameScript = value;
    }

    public string HardGameScript
    {
      get => this.m_strHardGameScript;
      set => this.m_strHardGameScript = value;
    }

    public string TerrorGameScript
    {
      get => this.m_strTerrorGameScript;
      set => this.m_strTerrorGameScript = value;
    }

    public int Ordering
    {
      get => this.m_iOrdering;
      set => this.m_iOrdering = value;
    }

    public string AdviceTips
    {
      get => this.m_strAdviceTips;
      set => this.m_strAdviceTips = value;
    }

    public Pve_Info_Info()
    {
    }

    public Pve_Info_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Pve_Info] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (LevelLimits)].GetType().Name != "DBNull")
            this.m_iLevelLimits = Convert.ToInt32(sqlDataReader[nameof (LevelLimits)].ToString());
          if (sqlDataReader[nameof (SimpleTemplateIds)].GetType().Name != "DBNull")
            this.m_strSimpleTemplateIds = sqlDataReader[nameof (SimpleTemplateIds)].ToString();
          if (sqlDataReader[nameof (NormalTemplateIds)].GetType().Name != "DBNull")
            this.m_strNormalTemplateIds = sqlDataReader[nameof (NormalTemplateIds)].ToString();
          if (sqlDataReader[nameof (HardTemplateIds)].GetType().Name != "DBNull")
            this.m_strHardTemplateIds = sqlDataReader[nameof (HardTemplateIds)].ToString();
          if (sqlDataReader[nameof (TerrorTemplateIds)].GetType().Name != "DBNull")
            this.m_strTerrorTemplateIds = sqlDataReader[nameof (TerrorTemplateIds)].ToString();
          if (sqlDataReader[nameof (Pic)].GetType().Name != "DBNull")
            this.m_strPic = sqlDataReader[nameof (Pic)].ToString();
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (SimpleGameScript)].GetType().Name != "DBNull")
            this.m_strSimpleGameScript = sqlDataReader[nameof (SimpleGameScript)].ToString();
          if (sqlDataReader[nameof (NormalGameScript)].GetType().Name != "DBNull")
            this.m_strNormalGameScript = sqlDataReader[nameof (NormalGameScript)].ToString();
          if (sqlDataReader[nameof (HardGameScript)].GetType().Name != "DBNull")
            this.m_strHardGameScript = sqlDataReader[nameof (HardGameScript)].ToString();
          if (sqlDataReader[nameof (TerrorGameScript)].GetType().Name != "DBNull")
            this.m_strTerrorGameScript = sqlDataReader[nameof (TerrorGameScript)].ToString();
          if (sqlDataReader[nameof (Ordering)].GetType().Name != "DBNull")
            this.m_iOrdering = Convert.ToInt32(sqlDataReader[nameof (Ordering)].ToString());
          if (sqlDataReader[nameof (AdviceTips)].GetType().Name != "DBNull")
            this.m_strAdviceTips = sqlDataReader[nameof (AdviceTips)].ToString();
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
      string cmdText = "INSERT INTO [Pve_Info] ([ID],[Name],[Type],[LevelLimits],[SimpleTemplateIds],[NormalTemplateIds],[HardTemplateIds],[TerrorTemplateIds],[Pic],[Description],[SimpleGameScript],[NormalGameScript],[HardGameScript],[TerrorGameScript],[Ordering],[AdviceTips])  VALUES (@ID, @Name, @Type, @LevelLimits, @SimpleTemplateIds, @NormalTemplateIds, @HardTemplateIds, @TerrorTemplateIds, @Pic, @Description, @SimpleGameScript, @NormalGameScript, @HardGameScript, @TerrorGameScript, @Ordering, @AdviceTips);";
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
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@LevelLimits", SqlDbType.Int).Value = (object) this.m_iLevelLimits;
        if (this.m_strSimpleTemplateIds != null)
          sqlCommand.Parameters.Add("@SimpleTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strSimpleTemplateIds;
        else
          sqlCommand.Parameters.Add("@SimpleTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNormalTemplateIds != null)
          sqlCommand.Parameters.Add("@NormalTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strNormalTemplateIds;
        else
          sqlCommand.Parameters.Add("@NormalTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strHardTemplateIds != null)
          sqlCommand.Parameters.Add("@HardTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strHardTemplateIds;
        else
          sqlCommand.Parameters.Add("@HardTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strTerrorTemplateIds != null)
          sqlCommand.Parameters.Add("@TerrorTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strTerrorTemplateIds;
        else
          sqlCommand.Parameters.Add("@TerrorTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSimpleGameScript != null)
          sqlCommand.Parameters.Add("@SimpleGameScript", SqlDbType.NVarChar).Value = (object) this.m_strSimpleGameScript;
        else
          sqlCommand.Parameters.Add("@SimpleGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNormalGameScript != null)
          sqlCommand.Parameters.Add("@NormalGameScript", SqlDbType.NVarChar).Value = (object) this.m_strNormalGameScript;
        else
          sqlCommand.Parameters.Add("@NormalGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strHardGameScript != null)
          sqlCommand.Parameters.Add("@HardGameScript", SqlDbType.NVarChar).Value = (object) this.m_strHardGameScript;
        else
          sqlCommand.Parameters.Add("@HardGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strTerrorGameScript != null)
          sqlCommand.Parameters.Add("@TerrorGameScript", SqlDbType.NVarChar).Value = (object) this.m_strTerrorGameScript;
        else
          sqlCommand.Parameters.Add("@TerrorGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Ordering", SqlDbType.Int).Value = (object) this.m_iOrdering;
        if (this.m_strAdviceTips != null)
          sqlCommand.Parameters.Add("@AdviceTips", SqlDbType.NVarChar).Value = (object) this.m_strAdviceTips;
        else
          sqlCommand.Parameters.Add("@AdviceTips", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Pve_Info] SET [ID] = @ID, [Name] = @Name, [Type] = @Type, [LevelLimits] = @LevelLimits, [SimpleTemplateIds] = @SimpleTemplateIds, [NormalTemplateIds] = @NormalTemplateIds, [HardTemplateIds] = @HardTemplateIds, [TerrorTemplateIds] = @TerrorTemplateIds, [Pic] = @Pic, [Description] = @Description, [SimpleGameScript] = @SimpleGameScript, [NormalGameScript] = @NormalGameScript, [HardGameScript] = @HardGameScript, [TerrorGameScript] = @TerrorGameScript, [Ordering] = @Ordering, [AdviceTips] = @AdviceTips WHERE ID = @OldID";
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
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@LevelLimits", SqlDbType.Int).Value = (object) this.m_iLevelLimits;
        if (this.m_strSimpleTemplateIds != null)
          sqlCommand.Parameters.Add("@SimpleTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strSimpleTemplateIds;
        else
          sqlCommand.Parameters.Add("@SimpleTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNormalTemplateIds != null)
          sqlCommand.Parameters.Add("@NormalTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strNormalTemplateIds;
        else
          sqlCommand.Parameters.Add("@NormalTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strHardTemplateIds != null)
          sqlCommand.Parameters.Add("@HardTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strHardTemplateIds;
        else
          sqlCommand.Parameters.Add("@HardTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strTerrorTemplateIds != null)
          sqlCommand.Parameters.Add("@TerrorTemplateIds", SqlDbType.NVarChar).Value = (object) this.m_strTerrorTemplateIds;
        else
          sqlCommand.Parameters.Add("@TerrorTemplateIds", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSimpleGameScript != null)
          sqlCommand.Parameters.Add("@SimpleGameScript", SqlDbType.NVarChar).Value = (object) this.m_strSimpleGameScript;
        else
          sqlCommand.Parameters.Add("@SimpleGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strNormalGameScript != null)
          sqlCommand.Parameters.Add("@NormalGameScript", SqlDbType.NVarChar).Value = (object) this.m_strNormalGameScript;
        else
          sqlCommand.Parameters.Add("@NormalGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strHardGameScript != null)
          sqlCommand.Parameters.Add("@HardGameScript", SqlDbType.NVarChar).Value = (object) this.m_strHardGameScript;
        else
          sqlCommand.Parameters.Add("@HardGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strTerrorGameScript != null)
          sqlCommand.Parameters.Add("@TerrorGameScript", SqlDbType.NVarChar).Value = (object) this.m_strTerrorGameScript;
        else
          sqlCommand.Parameters.Add("@TerrorGameScript", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Ordering", SqlDbType.Int).Value = (object) this.m_iOrdering;
        if (this.m_strAdviceTips != null)
          sqlCommand.Parameters.Add("@AdviceTips", SqlDbType.NVarChar).Value = (object) this.m_strAdviceTips;
        else
          sqlCommand.Parameters.Add("@AdviceTips", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_42;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_42;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_42:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Pve_Info] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[33];
        strArray1[0] = "INSERT INTO [Pve_Info] ([ID],[Name],[Type],[LevelLimits],[SimpleTemplateIds],[NormalTemplateIds],[HardTemplateIds],[TerrorTemplateIds],[Pic],[Description],[SimpleGameScript],[NormalGameScript],[HardGameScript],[TerrorGameScript],[Ordering],[AdviceTips])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        string[] strArray3 = strArray1;
        int type = this.Type;
        string str2 = "'" + (object) this.Type + "'";
        strArray3[5] = str2;
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int levelLimits = this.LevelLimits;
        string str3 = "'" + (object) this.LevelLimits + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        strArray1[9] = this.SimpleTemplateIds == null ? "NULL" : "N'" + this.SimpleTemplateIds + "'";
        strArray1[10] = ", ";
        strArray1[11] = this.NormalTemplateIds == null ? "NULL" : "N'" + this.NormalTemplateIds + "'";
        strArray1[12] = ", ";
        strArray1[13] = this.HardTemplateIds == null ? "NULL" : "N'" + this.HardTemplateIds + "'";
        strArray1[14] = ", ";
        strArray1[15] = this.TerrorTemplateIds == null ? "NULL" : "N'" + this.TerrorTemplateIds + "'";
        strArray1[16] = ", ";
        strArray1[17] = this.Pic == null ? "NULL" : "N'" + this.Pic + "'";
        strArray1[18] = ", ";
        strArray1[19] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[20] = ", ";
        strArray1[21] = this.SimpleGameScript == null ? "NULL" : "N'" + this.SimpleGameScript + "'";
        strArray1[22] = ", ";
        strArray1[23] = this.NormalGameScript == null ? "NULL" : "N'" + this.NormalGameScript + "'";
        strArray1[24] = ", ";
        strArray1[25] = this.HardGameScript == null ? "NULL" : "N'" + this.HardGameScript + "'";
        strArray1[26] = ", ";
        strArray1[27] = this.TerrorGameScript == null ? "NULL" : "N'" + this.TerrorGameScript + "'";
        strArray1[28] = ", ";
        string[] strArray5 = strArray1;
        int ordering = this.Ordering;
        string str4 = "'" + (object) this.Ordering + "'";
        strArray5[29] = str4;
        strArray1[30] = ", ";
        strArray1[31] = this.AdviceTips == null ? "NULL" : "N'" + this.AdviceTips + "'";
        strArray1[32] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[35];
        objArray1[0] = (object) "UPDATE [Pve_Info] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [Type] = ";
        object[] objArray3 = objArray1;
        int type = this.Type;
        string str2 = "'" + (object) this.Type + "'";
        objArray3[5] = (object) str2;
        objArray1[6] = (object) ", [LevelLimits] = ";
        object[] objArray4 = objArray1;
        int levelLimits = this.LevelLimits;
        string str3 = "'" + (object) this.LevelLimits + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [SimpleTemplateIds] = ";
        objArray1[9] = this.SimpleTemplateIds == null ? (object) "NULL" : (object) ("N'" + this.SimpleTemplateIds + "'");
        objArray1[10] = (object) ", [NormalTemplateIds] = ";
        objArray1[11] = this.NormalTemplateIds == null ? (object) "NULL" : (object) ("N'" + this.NormalTemplateIds + "'");
        objArray1[12] = (object) ", [HardTemplateIds] = ";
        objArray1[13] = this.HardTemplateIds == null ? (object) "NULL" : (object) ("N'" + this.HardTemplateIds + "'");
        objArray1[14] = (object) ", [TerrorTemplateIds] = ";
        objArray1[15] = this.TerrorTemplateIds == null ? (object) "NULL" : (object) ("N'" + this.TerrorTemplateIds + "'");
        objArray1[16] = (object) ", [Pic] = ";
        objArray1[17] = this.Pic == null ? (object) "NULL" : (object) ("N'" + this.Pic + "'");
        objArray1[18] = (object) ", [Description] = ";
        objArray1[19] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[20] = (object) ", [SimpleGameScript] = ";
        objArray1[21] = this.SimpleGameScript == null ? (object) "NULL" : (object) ("N'" + this.SimpleGameScript + "'");
        objArray1[22] = (object) ", [NormalGameScript] = ";
        objArray1[23] = this.NormalGameScript == null ? (object) "NULL" : (object) ("N'" + this.NormalGameScript + "'");
        objArray1[24] = (object) ", [HardGameScript] = ";
        objArray1[25] = this.HardGameScript == null ? (object) "NULL" : (object) ("N'" + this.HardGameScript + "'");
        objArray1[26] = (object) ", [TerrorGameScript] = ";
        objArray1[27] = this.TerrorGameScript == null ? (object) "NULL" : (object) ("N'" + this.TerrorGameScript + "'");
        objArray1[28] = (object) ", [Ordering] = ";
        object[] objArray5 = objArray1;
        int ordering = this.Ordering;
        string str4 = "'" + (object) this.Ordering + "'";
        objArray5[29] = (object) str4;
        objArray1[30] = (object) ", [AdviceTips] = ";
        objArray1[31] = this.AdviceTips == null ? (object) "NULL" : (object) ("N'" + this.AdviceTips + "'");
        objArray1[32] = (object) " WHERE ID = '";
        objArray1[33] = (object) this.m_iOldID;
        objArray1[34] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Pve_Info] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
