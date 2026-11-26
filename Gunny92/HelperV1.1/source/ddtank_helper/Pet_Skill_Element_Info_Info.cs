// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Pet_Skill_Element_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Pet_Skill_Element_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private string m_strEffectPic;
    private string m_strDescription;
    private int m_iPic;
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

    public string EffectPic
    {
      get => this.m_strEffectPic;
      set => this.m_strEffectPic = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public int Pic
    {
      get => this.m_iPic;
      set => this.m_iPic = value;
    }

    public Pet_Skill_Element_Info_Info()
    {
    }

    public Pet_Skill_Element_Info_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Pet_Skill_Element_Info] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (EffectPic)].GetType().Name != "DBNull")
            this.m_strEffectPic = sqlDataReader[nameof (EffectPic)].ToString();
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (Pic)].GetType().Name != "DBNull")
            this.m_iPic = Convert.ToInt32(sqlDataReader[nameof (Pic)].ToString());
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
      string cmdText = "INSERT INTO [Pet_Skill_Element_Info] ([ID],[Name],[EffectPic],[Description],[Pic])  VALUES (@ID, @Name, @EffectPic, @Description, @Pic);";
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
        if (this.m_strEffectPic != null)
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) this.m_strEffectPic;
        else
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Pic", SqlDbType.Int).Value = (object) this.m_iPic;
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
      string cmdText = "UPDATE [Pet_Skill_Element_Info] SET [ID] = @ID, [Name] = @Name, [EffectPic] = @EffectPic, [Description] = @Description, [Pic] = @Pic WHERE ID = @OldID";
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
        if (this.m_strEffectPic != null)
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) this.m_strEffectPic;
        else
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Pic", SqlDbType.Int).Value = (object) this.m_iPic;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_15;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_15;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_15:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Pet_Skill_Element_Info] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[11];
        strArray1[0] = "INSERT INTO [Pet_Skill_Element_Info] ([ID],[Name],[EffectPic],[Description],[Pic])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.EffectPic == null ? "NULL" : "N'" + this.EffectPic + "'";
        strArray1[6] = ", ";
        strArray1[7] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[8] = ", ";
        string[] strArray3 = strArray1;
        int pic = this.Pic;
        string str2 = "'" + (object) this.Pic + "'";
        strArray3[9] = str2;
        strArray1[10] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[13];
        objArray1[0] = (object) "UPDATE [Pet_Skill_Element_Info] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [EffectPic] = ";
        objArray1[5] = this.EffectPic == null ? (object) "NULL" : (object) ("N'" + this.EffectPic + "'");
        objArray1[6] = (object) ", [Description] = ";
        objArray1[7] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[8] = (object) ", [Pic] = ";
        object[] objArray3 = objArray1;
        int pic = this.Pic;
        string str2 = "'" + (object) this.Pic + "'";
        objArray3[9] = (object) str2;
        objArray1[10] = (object) " WHERE ID = '";
        objArray1[11] = (object) this.m_iOldID;
        objArray1[12] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Pet_Skill_Element_Info] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
