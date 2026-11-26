// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Pet_Skill_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Pet_Skill_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private string m_strElementIDs;
    private string m_strDescription;
    private int m_iBallType;
    private int m_iNewBallID;
    private int m_iCostMP;
    private int m_iPic;
    private string m_strAction;
    private string m_strEffectPic;
    private int m_iDelay;
    private int m_iColdDown;
    private int m_iGameType;
    private int m_iProbability;
    private int m_iDamage;
    private int m_iDamageCrit;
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

    public string ElementIDs
    {
      get => this.m_strElementIDs;
      set => this.m_strElementIDs = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public int BallType
    {
      get => this.m_iBallType;
      set => this.m_iBallType = value;
    }

    public int NewBallID
    {
      get => this.m_iNewBallID;
      set => this.m_iNewBallID = value;
    }

    public int CostMP
    {
      get => this.m_iCostMP;
      set => this.m_iCostMP = value;
    }

    public int Pic
    {
      get => this.m_iPic;
      set => this.m_iPic = value;
    }

    public string Action
    {
      get => this.m_strAction;
      set => this.m_strAction = value;
    }

    public string EffectPic
    {
      get => this.m_strEffectPic;
      set => this.m_strEffectPic = value;
    }

    public int Delay
    {
      get => this.m_iDelay;
      set => this.m_iDelay = value;
    }

    public int ColdDown
    {
      get => this.m_iColdDown;
      set => this.m_iColdDown = value;
    }

    public int GameType
    {
      get => this.m_iGameType;
      set => this.m_iGameType = value;
    }

    public int Probability
    {
      get => this.m_iProbability;
      set => this.m_iProbability = value;
    }

    public int Damage
    {
      get => this.m_iDamage;
      set => this.m_iDamage = value;
    }

    public int DamageCrit
    {
      get => this.m_iDamageCrit;
      set => this.m_iDamageCrit = value;
    }

    public Pet_Skill_Info_Info()
    {
    }

    public Pet_Skill_Info_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Pet_Skill_Info] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (ElementIDs)].GetType().Name != "DBNull")
            this.m_strElementIDs = sqlDataReader[nameof (ElementIDs)].ToString();
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (BallType)].GetType().Name != "DBNull")
            this.m_iBallType = Convert.ToInt32(sqlDataReader[nameof (BallType)].ToString());
          if (sqlDataReader[nameof (NewBallID)].GetType().Name != "DBNull")
            this.m_iNewBallID = Convert.ToInt32(sqlDataReader[nameof (NewBallID)].ToString());
          if (sqlDataReader[nameof (CostMP)].GetType().Name != "DBNull")
            this.m_iCostMP = Convert.ToInt32(sqlDataReader[nameof (CostMP)].ToString());
          if (sqlDataReader[nameof (Pic)].GetType().Name != "DBNull")
            this.m_iPic = Convert.ToInt32(sqlDataReader[nameof (Pic)].ToString());
          if (sqlDataReader[nameof (Action)].GetType().Name != "DBNull")
            this.m_strAction = sqlDataReader[nameof (Action)].ToString();
          if (sqlDataReader[nameof (EffectPic)].GetType().Name != "DBNull")
            this.m_strEffectPic = sqlDataReader[nameof (EffectPic)].ToString();
          if (sqlDataReader[nameof (Delay)].GetType().Name != "DBNull")
            this.m_iDelay = Convert.ToInt32(sqlDataReader[nameof (Delay)].ToString());
          if (sqlDataReader[nameof (ColdDown)].GetType().Name != "DBNull")
            this.m_iColdDown = Convert.ToInt32(sqlDataReader[nameof (ColdDown)].ToString());
          if (sqlDataReader[nameof (GameType)].GetType().Name != "DBNull")
            this.m_iGameType = Convert.ToInt32(sqlDataReader[nameof (GameType)].ToString());
          if (sqlDataReader[nameof (Probability)].GetType().Name != "DBNull")
            this.m_iProbability = Convert.ToInt32(sqlDataReader[nameof (Probability)].ToString());
          if (sqlDataReader[nameof (Damage)].GetType().Name != "DBNull")
            this.m_iDamage = Convert.ToInt32(sqlDataReader[nameof (Damage)].ToString());
          if (sqlDataReader[nameof (DamageCrit)].GetType().Name != "DBNull")
            this.m_iDamageCrit = Convert.ToInt32(sqlDataReader[nameof (DamageCrit)].ToString());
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
      string cmdText = "INSERT INTO [Pet_Skill_Info] ([ID],[Name],[ElementIDs],[Description],[BallType],[NewBallID],[CostMP],[Pic],[Action],[EffectPic],[Delay],[ColdDown],[GameType],[Probability],[Damage],[DamageCrit])  VALUES (@ID, @Name, @ElementIDs, @Description, @BallType, @NewBallID, @CostMP, @Pic, @Action, @EffectPic, @Delay, @ColdDown, @GameType, @Probability, @Damage, @DamageCrit);";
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
        if (this.m_strElementIDs != null)
          sqlCommand.Parameters.Add("@ElementIDs", SqlDbType.NVarChar).Value = (object) this.m_strElementIDs;
        else
          sqlCommand.Parameters.Add("@ElementIDs", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@BallType", SqlDbType.Int).Value = (object) this.m_iBallType;
        sqlCommand.Parameters.Add("@NewBallID", SqlDbType.Int).Value = (object) this.m_iNewBallID;
        sqlCommand.Parameters.Add("@CostMP", SqlDbType.Int).Value = (object) this.m_iCostMP;
        sqlCommand.Parameters.Add("@Pic", SqlDbType.Int).Value = (object) this.m_iPic;
        if (this.m_strAction != null)
          sqlCommand.Parameters.Add("@Action", SqlDbType.NVarChar).Value = (object) this.m_strAction;
        else
          sqlCommand.Parameters.Add("@Action", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strEffectPic != null)
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) this.m_strEffectPic;
        else
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@ColdDown", SqlDbType.Int).Value = (object) this.m_iColdDown;
        sqlCommand.Parameters.Add("@GameType", SqlDbType.Int).Value = (object) this.m_iGameType;
        sqlCommand.Parameters.Add("@Probability", SqlDbType.Int).Value = (object) this.m_iProbability;
        sqlCommand.Parameters.Add("@Damage", SqlDbType.Int).Value = (object) this.m_iDamage;
        sqlCommand.Parameters.Add("@DamageCrit", SqlDbType.Int).Value = (object) this.m_iDamageCrit;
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
      string cmdText = "UPDATE [Pet_Skill_Info] SET [ID] = @ID, [Name] = @Name, [ElementIDs] = @ElementIDs, [Description] = @Description, [BallType] = @BallType, [NewBallID] = @NewBallID, [CostMP] = @CostMP, [Pic] = @Pic, [Action] = @Action, [EffectPic] = @EffectPic, [Delay] = @Delay, [ColdDown] = @ColdDown, [GameType] = @GameType, [Probability] = @Probability, [Damage] = @Damage, [DamageCrit] = @DamageCrit WHERE ID = @OldID";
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
        if (this.m_strElementIDs != null)
          sqlCommand.Parameters.Add("@ElementIDs", SqlDbType.NVarChar).Value = (object) this.m_strElementIDs;
        else
          sqlCommand.Parameters.Add("@ElementIDs", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@BallType", SqlDbType.Int).Value = (object) this.m_iBallType;
        sqlCommand.Parameters.Add("@NewBallID", SqlDbType.Int).Value = (object) this.m_iNewBallID;
        sqlCommand.Parameters.Add("@CostMP", SqlDbType.Int).Value = (object) this.m_iCostMP;
        sqlCommand.Parameters.Add("@Pic", SqlDbType.Int).Value = (object) this.m_iPic;
        if (this.m_strAction != null)
          sqlCommand.Parameters.Add("@Action", SqlDbType.NVarChar).Value = (object) this.m_strAction;
        else
          sqlCommand.Parameters.Add("@Action", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strEffectPic != null)
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) this.m_strEffectPic;
        else
          sqlCommand.Parameters.Add("@EffectPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@ColdDown", SqlDbType.Int).Value = (object) this.m_iColdDown;
        sqlCommand.Parameters.Add("@GameType", SqlDbType.Int).Value = (object) this.m_iGameType;
        sqlCommand.Parameters.Add("@Probability", SqlDbType.Int).Value = (object) this.m_iProbability;
        sqlCommand.Parameters.Add("@Damage", SqlDbType.Int).Value = (object) this.m_iDamage;
        sqlCommand.Parameters.Add("@DamageCrit", SqlDbType.Int).Value = (object) this.m_iDamageCrit;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_21;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_21;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_21:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Pet_Skill_Info] WHERE 1=1  AND [ID] = @ID";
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
        strArray1[0] = "INSERT INTO [Pet_Skill_Info] ([ID],[Name],[ElementIDs],[Description],[BallType],[NewBallID],[CostMP],[Pic],[Action],[EffectPic],[Delay],[ColdDown],[GameType],[Probability],[Damage],[DamageCrit])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.ElementIDs == null ? "NULL" : "N'" + this.ElementIDs + "'";
        strArray1[6] = ", ";
        strArray1[7] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[8] = ", ";
        string[] strArray3 = strArray1;
        int ballType = this.BallType;
        string str2 = "'" + (object) this.BallType + "'";
        strArray3[9] = str2;
        strArray1[10] = ", ";
        string[] strArray4 = strArray1;
        int newBallId = this.NewBallID;
        string str3 = "'" + (object) this.NewBallID + "'";
        strArray4[11] = str3;
        strArray1[12] = ", ";
        string[] strArray5 = strArray1;
        int costMp = this.CostMP;
        string str4 = "'" + (object) this.CostMP + "'";
        strArray5[13] = str4;
        strArray1[14] = ", ";
        string[] strArray6 = strArray1;
        int pic = this.Pic;
        string str5 = "'" + (object) this.Pic + "'";
        strArray6[15] = str5;
        strArray1[16] = ", ";
        strArray1[17] = this.Action == null ? "NULL" : "N'" + this.Action + "'";
        strArray1[18] = ", ";
        strArray1[19] = this.EffectPic == null ? "NULL" : "N'" + this.EffectPic + "'";
        strArray1[20] = ", ";
        string[] strArray7 = strArray1;
        int delay = this.Delay;
        string str6 = "'" + (object) this.Delay + "'";
        strArray7[21] = str6;
        strArray1[22] = ", ";
        string[] strArray8 = strArray1;
        int coldDown = this.ColdDown;
        string str7 = "'" + (object) this.ColdDown + "'";
        strArray8[23] = str7;
        strArray1[24] = ", ";
        string[] strArray9 = strArray1;
        int gameType = this.GameType;
        string str8 = "'" + (object) this.GameType + "'";
        strArray9[25] = str8;
        strArray1[26] = ", ";
        string[] strArray10 = strArray1;
        int probability = this.Probability;
        string str9 = "'" + (object) this.Probability + "'";
        strArray10[27] = str9;
        strArray1[28] = ", ";
        string[] strArray11 = strArray1;
        int damage1 = this.Damage;
        string str10 = "'" + (object) this.Damage + "'";
        strArray11[29] = str10;
        strArray1[30] = ", ";
        string[] strArray12 = strArray1;
        int damage2 = this.Damage;
        string str11 = "'" + (object) this.Damage + "'";
        strArray12[31] = str11;
        strArray1[32] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[35];
        objArray1[0] = (object) "UPDATE [Pet_Skill_Info] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [ElementIDs] = ";
        objArray1[5] = this.ElementIDs == null ? (object) "NULL" : (object) ("N'" + this.ElementIDs + "'");
        objArray1[6] = (object) ", [Description] = ";
        objArray1[7] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[8] = (object) ", [BallType] = ";
        object[] objArray3 = objArray1;
        int ballType = this.BallType;
        string str2 = "'" + (object) this.BallType + "'";
        objArray3[9] = (object) str2;
        objArray1[10] = (object) ", [NewBallID] = ";
        object[] objArray4 = objArray1;
        int newBallId = this.NewBallID;
        string str3 = "'" + (object) this.NewBallID + "'";
        objArray4[11] = (object) str3;
        objArray1[12] = (object) ", [CostMP] = ";
        object[] objArray5 = objArray1;
        int costMp = this.CostMP;
        string str4 = "'" + (object) this.CostMP + "'";
        objArray5[13] = (object) str4;
        objArray1[14] = (object) ", [Pic] = ";
        object[] objArray6 = objArray1;
        int pic = this.Pic;
        string str5 = "'" + (object) this.Pic + "'";
        objArray6[15] = (object) str5;
        objArray1[16] = (object) ", [Action] = ";
        objArray1[17] = this.Action == null ? (object) "NULL" : (object) ("N'" + this.Action + "'");
        objArray1[18] = (object) ", [EffectPic] = ";
        objArray1[19] = this.EffectPic == null ? (object) "NULL" : (object) ("N'" + this.EffectPic + "'");
        objArray1[20] = (object) ", [Delay] = ";
        object[] objArray7 = objArray1;
        int delay = this.Delay;
        string str6 = "'" + (object) this.Delay + "'";
        objArray7[21] = (object) str6;
        objArray1[22] = (object) ", [ColdDown] = ";
        object[] objArray8 = objArray1;
        int coldDown = this.ColdDown;
        string str7 = "'" + (object) this.ColdDown + "'";
        objArray8[23] = (object) str7;
        objArray1[24] = (object) ", [GameType] = ";
        object[] objArray9 = objArray1;
        int gameType = this.GameType;
        string str8 = "'" + (object) this.GameType + "'";
        objArray9[25] = (object) str8;
        objArray1[26] = (object) ", [Probability] = ";
        object[] objArray10 = objArray1;
        int probability = this.Probability;
        string str9 = "'" + (object) this.Probability + "'";
        objArray10[27] = (object) str9;
        objArray1[28] = (object) ", [Damage] = ";
        object[] objArray11 = objArray1;
        int damage1 = this.Damage;
        string str10 = "'" + (object) this.Damage + "'";
        objArray11[29] = (object) str10;
        objArray1[30] = (object) ", [DamageCrit] = ";
        object[] objArray12 = objArray1;
        int damage2 = this.Damage;
        string str11 = "'" + (object) this.Damage + "'";
        objArray12[31] = (object) str11;
        objArray1[32] = (object) "Crit WHERE ID = '";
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
        return "DELETE FROM [Pet_Skill_Info] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
