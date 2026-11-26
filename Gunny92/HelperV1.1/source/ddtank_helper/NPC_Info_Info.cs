// Decompiled with JetBrains decompiler
// Type: ddtank_helper.NPC_Info_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class NPC_Info_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private int m_iLevel;
    private int m_iCamp;
    private int m_iType;
    private int m_iX;
    private int m_iY;
    private int m_iWidth;
    private int m_iHeight;
    private int m_iBlood;
    private int m_iMoveMin;
    private int m_iMoveMax;
    private int m_iBaseDamage;
    private int m_iBaseGuard;
    private int m_iDefence;
    private int m_iAgility;
    private int m_iLucky;
    private int m_iAttack;
    private string m_strModelID;
    private string m_strResourcesPath;
    private string m_strDropRate;
    private int m_iExperience;
    private int m_iDelay;
    private int m_iImmunity;
    private int m_iAlert;
    private int m_iRange;
    private int m_iPreserve;
    private string m_strScript;
    private int m_iFireX;
    private int m_iFireY;
    private int m_iDropId;
    private int m_iCurrentBallId;
    private int m_ispeed;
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

    public int Level
    {
      get => this.m_iLevel;
      set => this.m_iLevel = value;
    }

    public int Camp
    {
      get => this.m_iCamp;
      set => this.m_iCamp = value;
    }

    public int Type
    {
      get => this.m_iType;
      set => this.m_iType = value;
    }

    public int X
    {
      get => this.m_iX;
      set => this.m_iX = value;
    }

    public int Y
    {
      get => this.m_iY;
      set => this.m_iY = value;
    }

    public int Width
    {
      get => this.m_iWidth;
      set => this.m_iWidth = value;
    }

    public int Height
    {
      get => this.m_iHeight;
      set => this.m_iHeight = value;
    }

    public int Blood
    {
      get => this.m_iBlood;
      set => this.m_iBlood = value;
    }

    public int MoveMin
    {
      get => this.m_iMoveMin;
      set => this.m_iMoveMin = value;
    }

    public int MoveMax
    {
      get => this.m_iMoveMax;
      set => this.m_iMoveMax = value;
    }

    public int BaseDamage
    {
      get => this.m_iBaseDamage;
      set => this.m_iBaseDamage = value;
    }

    public int BaseGuard
    {
      get => this.m_iBaseGuard;
      set => this.m_iBaseGuard = value;
    }

    public int Defence
    {
      get => this.m_iDefence;
      set => this.m_iDefence = value;
    }

    public int Agility
    {
      get => this.m_iAgility;
      set => this.m_iAgility = value;
    }

    public int Lucky
    {
      get => this.m_iLucky;
      set => this.m_iLucky = value;
    }

    public int Attack
    {
      get => this.m_iAttack;
      set => this.m_iAttack = value;
    }

    public string ModelID
    {
      get => this.m_strModelID;
      set => this.m_strModelID = value;
    }

    public string ResourcesPath
    {
      get => this.m_strResourcesPath;
      set => this.m_strResourcesPath = value;
    }

    public string DropRate
    {
      get => this.m_strDropRate;
      set => this.m_strDropRate = value;
    }

    public int Experience
    {
      get => this.m_iExperience;
      set => this.m_iExperience = value;
    }

    public int Delay
    {
      get => this.m_iDelay;
      set => this.m_iDelay = value;
    }

    public int Immunity
    {
      get => this.m_iImmunity;
      set => this.m_iImmunity = value;
    }

    public int Alert
    {
      get => this.m_iAlert;
      set => this.m_iAlert = value;
    }

    public int Range
    {
      get => this.m_iRange;
      set => this.m_iRange = value;
    }

    public int Preserve
    {
      get => this.m_iPreserve;
      set => this.m_iPreserve = value;
    }

    public string Script
    {
      get => this.m_strScript;
      set => this.m_strScript = value;
    }

    public int FireX
    {
      get => this.m_iFireX;
      set => this.m_iFireX = value;
    }

    public int FireY
    {
      get => this.m_iFireY;
      set => this.m_iFireY = value;
    }

    public int DropId
    {
      get => this.m_iDropId;
      set => this.m_iDropId = value;
    }

    public int CurrentBallId
    {
      get => this.m_iCurrentBallId;
      set => this.m_iCurrentBallId = value;
    }

    public int speed
    {
      get => this.m_ispeed;
      set => this.m_ispeed = value;
    }

    public NPC_Info_Info()
    {
    }

    public NPC_Info_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [NPC_Info] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (Level)].GetType().Name != "DBNull")
            this.m_iLevel = Convert.ToInt32(sqlDataReader[nameof (Level)].ToString());
          if (sqlDataReader[nameof (Camp)].GetType().Name != "DBNull")
            this.m_iCamp = Convert.ToInt32(sqlDataReader[nameof (Camp)].ToString());
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (X)].GetType().Name != "DBNull")
            this.m_iX = Convert.ToInt32(sqlDataReader[nameof (X)].ToString());
          if (sqlDataReader[nameof (Y)].GetType().Name != "DBNull")
            this.m_iY = Convert.ToInt32(sqlDataReader[nameof (Y)].ToString());
          if (sqlDataReader[nameof (Width)].GetType().Name != "DBNull")
            this.m_iWidth = Convert.ToInt32(sqlDataReader[nameof (Width)].ToString());
          if (sqlDataReader[nameof (Height)].GetType().Name != "DBNull")
            this.m_iHeight = Convert.ToInt32(sqlDataReader[nameof (Height)].ToString());
          if (sqlDataReader[nameof (Blood)].GetType().Name != "DBNull")
            this.m_iBlood = Convert.ToInt32(sqlDataReader[nameof (Blood)].ToString());
          if (sqlDataReader[nameof (MoveMin)].GetType().Name != "DBNull")
            this.m_iMoveMin = Convert.ToInt32(sqlDataReader[nameof (MoveMin)].ToString());
          if (sqlDataReader[nameof (MoveMax)].GetType().Name != "DBNull")
            this.m_iMoveMax = Convert.ToInt32(sqlDataReader[nameof (MoveMax)].ToString());
          if (sqlDataReader[nameof (BaseDamage)].GetType().Name != "DBNull")
            this.m_iBaseDamage = Convert.ToInt32(sqlDataReader[nameof (BaseDamage)].ToString());
          if (sqlDataReader[nameof (BaseGuard)].GetType().Name != "DBNull")
            this.m_iBaseGuard = Convert.ToInt32(sqlDataReader[nameof (BaseGuard)].ToString());
          if (sqlDataReader[nameof (Defence)].GetType().Name != "DBNull")
            this.m_iDefence = Convert.ToInt32(sqlDataReader[nameof (Defence)].ToString());
          if (sqlDataReader[nameof (Agility)].GetType().Name != "DBNull")
            this.m_iAgility = Convert.ToInt32(sqlDataReader[nameof (Agility)].ToString());
          if (sqlDataReader[nameof (Lucky)].GetType().Name != "DBNull")
            this.m_iLucky = Convert.ToInt32(sqlDataReader[nameof (Lucky)].ToString());
          if (sqlDataReader[nameof (Attack)].GetType().Name != "DBNull")
            this.m_iAttack = Convert.ToInt32(sqlDataReader[nameof (Attack)].ToString());
          if (sqlDataReader[nameof (ModelID)].GetType().Name != "DBNull")
            this.m_strModelID = sqlDataReader[nameof (ModelID)].ToString();
          if (sqlDataReader[nameof (ResourcesPath)].GetType().Name != "DBNull")
            this.m_strResourcesPath = sqlDataReader[nameof (ResourcesPath)].ToString();
          if (sqlDataReader[nameof (DropRate)].GetType().Name != "DBNull")
            this.m_strDropRate = sqlDataReader[nameof (DropRate)].ToString();
          if (sqlDataReader[nameof (Experience)].GetType().Name != "DBNull")
            this.m_iExperience = Convert.ToInt32(sqlDataReader[nameof (Experience)].ToString());
          if (sqlDataReader[nameof (Delay)].GetType().Name != "DBNull")
            this.m_iDelay = Convert.ToInt32(sqlDataReader[nameof (Delay)].ToString());
          if (sqlDataReader[nameof (Immunity)].GetType().Name != "DBNull")
            this.m_iImmunity = Convert.ToInt32(sqlDataReader[nameof (Immunity)].ToString());
          if (sqlDataReader[nameof (Alert)].GetType().Name != "DBNull")
            this.m_iAlert = Convert.ToInt32(sqlDataReader[nameof (Alert)].ToString());
          if (sqlDataReader[nameof (Range)].GetType().Name != "DBNull")
            this.m_iRange = Convert.ToInt32(sqlDataReader[nameof (Range)].ToString());
          if (sqlDataReader[nameof (Preserve)].GetType().Name != "DBNull")
            this.m_iPreserve = Convert.ToInt32(sqlDataReader[nameof (Preserve)].ToString());
          if (sqlDataReader[nameof (Script)].GetType().Name != "DBNull")
            this.m_strScript = sqlDataReader[nameof (Script)].ToString();
          if (sqlDataReader[nameof (FireX)].GetType().Name != "DBNull")
            this.m_iFireX = Convert.ToInt32(sqlDataReader[nameof (FireX)].ToString());
          if (sqlDataReader[nameof (FireY)].GetType().Name != "DBNull")
            this.m_iFireY = Convert.ToInt32(sqlDataReader[nameof (FireY)].ToString());
          if (sqlDataReader[nameof (DropId)].GetType().Name != "DBNull")
            this.m_iDropId = Convert.ToInt32(sqlDataReader[nameof (DropId)].ToString());
          if (sqlDataReader[nameof (CurrentBallId)].GetType().Name != "DBNull")
            this.m_iCurrentBallId = Convert.ToInt32(sqlDataReader[nameof (CurrentBallId)].ToString());
          if (sqlDataReader[nameof (speed)].GetType().Name != "DBNull")
            this.m_ispeed = Convert.ToInt32(sqlDataReader[nameof (speed)].ToString());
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
      string cmdText = "INSERT INTO [NPC_Info] ([ID],[Name],[Level],[Camp],[Type],[X],[Y],[Width],[Height],[Blood],[MoveMin],[MoveMax],[BaseDamage],[BaseGuard],[Defence],[Agility],[Lucky],[Attack],[ModelID],[ResourcesPath],[DropRate],[Experience],[Delay],[Immunity],[Alert],[Range],[Preserve],[Script],[FireX],[FireY],[DropId],[CurrentBallId],[speed])  VALUES (@ID, @Name, @Level, @Camp, @Type, @X, @Y, @Width, @Height, @Blood, @MoveMin, @MoveMax, @BaseDamage, @BaseGuard, @Defence, @Agility, @Lucky, @Attack, @ModelID, @ResourcesPath, @DropRate, @Experience, @Delay, @Immunity, @Alert, @Range, @Preserve, @Script, @FireX, @FireY, @DropId, @CurrentBallId, @speed);";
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
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@Camp", SqlDbType.Int).Value = (object) this.m_iCamp;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@X", SqlDbType.Int).Value = (object) this.m_iX;
        sqlCommand.Parameters.Add("@Y", SqlDbType.Int).Value = (object) this.m_iY;
        sqlCommand.Parameters.Add("@Width", SqlDbType.Int).Value = (object) this.m_iWidth;
        sqlCommand.Parameters.Add("@Height", SqlDbType.Int).Value = (object) this.m_iHeight;
        sqlCommand.Parameters.Add("@Blood", SqlDbType.Int).Value = (object) this.m_iBlood;
        sqlCommand.Parameters.Add("@MoveMin", SqlDbType.Int).Value = (object) this.m_iMoveMin;
        sqlCommand.Parameters.Add("@MoveMax", SqlDbType.Int).Value = (object) this.m_iMoveMax;
        sqlCommand.Parameters.Add("@BaseDamage", SqlDbType.Int).Value = (object) this.m_iBaseDamage;
        sqlCommand.Parameters.Add("@BaseGuard", SqlDbType.Int).Value = (object) this.m_iBaseGuard;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Lucky", SqlDbType.Int).Value = (object) this.m_iLucky;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        if (this.m_strModelID != null)
          sqlCommand.Parameters.Add("@ModelID", SqlDbType.NVarChar).Value = (object) this.m_strModelID;
        else
          sqlCommand.Parameters.Add("@ModelID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strResourcesPath != null)
          sqlCommand.Parameters.Add("@ResourcesPath", SqlDbType.NVarChar).Value = (object) this.m_strResourcesPath;
        else
          sqlCommand.Parameters.Add("@ResourcesPath", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDropRate != null)
          sqlCommand.Parameters.Add("@DropRate", SqlDbType.NVarChar).Value = (object) this.m_strDropRate;
        else
          sqlCommand.Parameters.Add("@DropRate", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Experience", SqlDbType.Int).Value = (object) this.m_iExperience;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@Immunity", SqlDbType.Int).Value = (object) this.m_iImmunity;
        sqlCommand.Parameters.Add("@Alert", SqlDbType.Int).Value = (object) this.m_iAlert;
        sqlCommand.Parameters.Add("@Range", SqlDbType.Int).Value = (object) this.m_iRange;
        sqlCommand.Parameters.Add("@Preserve", SqlDbType.Int).Value = (object) this.m_iPreserve;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@FireX", SqlDbType.Int).Value = (object) this.m_iFireX;
        sqlCommand.Parameters.Add("@FireY", SqlDbType.Int).Value = (object) this.m_iFireY;
        sqlCommand.Parameters.Add("@DropId", SqlDbType.Int).Value = (object) this.m_iDropId;
        sqlCommand.Parameters.Add("@CurrentBallId", SqlDbType.Int).Value = (object) this.m_iCurrentBallId;
        sqlCommand.Parameters.Add("@speed", SqlDbType.Int).Value = (object) this.m_ispeed;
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
      string cmdText = "UPDATE [NPC_Info] SET [ID] = @ID, [Name] = @Name, [Level] = @Level, [Camp] = @Camp, [Type] = @Type, [X] = @X, [Y] = @Y, [Width] = @Width, [Height] = @Height, [Blood] = @Blood, [MoveMin] = @MoveMin, [MoveMax] = @MoveMax, [BaseDamage] = @BaseDamage, [BaseGuard] = @BaseGuard, [Defence] = @Defence, [Agility] = @Agility, [Lucky] = @Lucky, [Attack] = @Attack, [ModelID] = @ModelID, [ResourcesPath] = @ResourcesPath, [DropRate] = @DropRate, [Experience] = @Experience, [Delay] = @Delay, [Immunity] = @Immunity, [Alert] = @Alert, [Range] = @Range, [Preserve] = @Preserve, [Script] = @Script, [FireX] = @FireX, [FireY] = @FireY, [DropId] = @DropId, [CurrentBallId] = @CurrentBallId, [speed] = @speed WHERE ID = @OldID";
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
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@Camp", SqlDbType.Int).Value = (object) this.m_iCamp;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        sqlCommand.Parameters.Add("@X", SqlDbType.Int).Value = (object) this.m_iX;
        sqlCommand.Parameters.Add("@Y", SqlDbType.Int).Value = (object) this.m_iY;
        sqlCommand.Parameters.Add("@Width", SqlDbType.Int).Value = (object) this.m_iWidth;
        sqlCommand.Parameters.Add("@Height", SqlDbType.Int).Value = (object) this.m_iHeight;
        sqlCommand.Parameters.Add("@Blood", SqlDbType.Int).Value = (object) this.m_iBlood;
        sqlCommand.Parameters.Add("@MoveMin", SqlDbType.Int).Value = (object) this.m_iMoveMin;
        sqlCommand.Parameters.Add("@MoveMax", SqlDbType.Int).Value = (object) this.m_iMoveMax;
        sqlCommand.Parameters.Add("@BaseDamage", SqlDbType.Int).Value = (object) this.m_iBaseDamage;
        sqlCommand.Parameters.Add("@BaseGuard", SqlDbType.Int).Value = (object) this.m_iBaseGuard;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Lucky", SqlDbType.Int).Value = (object) this.m_iLucky;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        if (this.m_strModelID != null)
          sqlCommand.Parameters.Add("@ModelID", SqlDbType.NVarChar).Value = (object) this.m_strModelID;
        else
          sqlCommand.Parameters.Add("@ModelID", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strResourcesPath != null)
          sqlCommand.Parameters.Add("@ResourcesPath", SqlDbType.NVarChar).Value = (object) this.m_strResourcesPath;
        else
          sqlCommand.Parameters.Add("@ResourcesPath", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDropRate != null)
          sqlCommand.Parameters.Add("@DropRate", SqlDbType.NVarChar).Value = (object) this.m_strDropRate;
        else
          sqlCommand.Parameters.Add("@DropRate", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Experience", SqlDbType.Int).Value = (object) this.m_iExperience;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@Immunity", SqlDbType.Int).Value = (object) this.m_iImmunity;
        sqlCommand.Parameters.Add("@Alert", SqlDbType.Int).Value = (object) this.m_iAlert;
        sqlCommand.Parameters.Add("@Range", SqlDbType.Int).Value = (object) this.m_iRange;
        sqlCommand.Parameters.Add("@Preserve", SqlDbType.Int).Value = (object) this.m_iPreserve;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@FireX", SqlDbType.Int).Value = (object) this.m_iFireX;
        sqlCommand.Parameters.Add("@FireY", SqlDbType.Int).Value = (object) this.m_iFireY;
        sqlCommand.Parameters.Add("@DropId", SqlDbType.Int).Value = (object) this.m_iDropId;
        sqlCommand.Parameters.Add("@CurrentBallId", SqlDbType.Int).Value = (object) this.m_iCurrentBallId;
        sqlCommand.Parameters.Add("@speed", SqlDbType.Int).Value = (object) this.m_ispeed;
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
      string cmdText = "DELETE FROM [NPC_Info] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[67];
        strArray1[0] = "INSERT INTO [NPC_Info] ([ID],[Name],[Level],[Camp],[Type],[X],[Y],[Width],[Height],[Blood],[MoveMin],[MoveMax],[BaseDamage],[BaseGuard],[Defence],[Agility],[Lucky],[Attack],[ModelID],[ResourcesPath],[DropRate],[Experience],[Delay],[Immunity],[Alert],[Range],[Preserve],[Script],[FireX],[FireY],[DropId],[CurrentBallId],[speed])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        string[] strArray3 = strArray1;
        int level = this.Level;
        string str2 = "'" + (object) this.Level + "'";
        strArray3[5] = str2;
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int camp = this.Camp;
        string str3 = "'" + (object) this.Camp + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int type = this.Type;
        string str4 = "'" + (object) this.Type + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int x = this.X;
        string str5 = "'" + (object) this.X + "'";
        strArray6[11] = str5;
        strArray1[12] = ", ";
        string[] strArray7 = strArray1;
        int y = this.Y;
        string str6 = "'" + (object) this.Y + "'";
        strArray7[13] = str6;
        strArray1[14] = ", ";
        string[] strArray8 = strArray1;
        int width = this.Width;
        string str7 = "'" + (object) this.Width + "'";
        strArray8[15] = str7;
        strArray1[16] = ", ";
        string[] strArray9 = strArray1;
        int height = this.Height;
        string str8 = "'" + (object) this.Height + "'";
        strArray9[17] = str8;
        strArray1[18] = ", ";
        string[] strArray10 = strArray1;
        int blood = this.Blood;
        string str9 = "'" + (object) this.Blood + "'";
        strArray10[19] = str9;
        strArray1[20] = ", ";
        string[] strArray11 = strArray1;
        int moveMin = this.MoveMin;
        string str10 = "'" + (object) this.MoveMin + "'";
        strArray11[21] = str10;
        strArray1[22] = ", ";
        string[] strArray12 = strArray1;
        int moveMax = this.MoveMax;
        string str11 = "'" + (object) this.MoveMax + "'";
        strArray12[23] = str11;
        strArray1[24] = ", ";
        string[] strArray13 = strArray1;
        int baseDamage = this.BaseDamage;
        string str12 = "'" + (object) this.BaseDamage + "'";
        strArray13[25] = str12;
        strArray1[26] = ", ";
        string[] strArray14 = strArray1;
        int baseGuard = this.BaseGuard;
        string str13 = "'" + (object) this.BaseGuard + "'";
        strArray14[27] = str13;
        strArray1[28] = ", ";
        string[] strArray15 = strArray1;
        int defence = this.Defence;
        string str14 = "'" + (object) this.Defence + "'";
        strArray15[29] = str14;
        strArray1[30] = ", ";
        string[] strArray16 = strArray1;
        int agility = this.Agility;
        string str15 = "'" + (object) this.Agility + "'";
        strArray16[31] = str15;
        strArray1[32] = ", ";
        string[] strArray17 = strArray1;
        int lucky = this.Lucky;
        string str16 = "'" + (object) this.Lucky + "'";
        strArray17[33] = str16;
        strArray1[34] = ", ";
        string[] strArray18 = strArray1;
        int attack = this.Attack;
        string str17 = "'" + (object) this.Attack + "'";
        strArray18[35] = str17;
        strArray1[36] = ", ";
        strArray1[37] = this.ModelID == null ? "NULL" : "N'" + this.ModelID + "'";
        strArray1[38] = ", ";
        strArray1[39] = this.ResourcesPath == null ? "NULL" : "N'" + this.ResourcesPath + "'";
        strArray1[40] = ", ";
        strArray1[41] = this.DropRate == null ? "NULL" : "N'" + this.DropRate + "'";
        strArray1[42] = ", ";
        string[] strArray19 = strArray1;
        int experience = this.Experience;
        string str18 = "'" + (object) this.Experience + "'";
        strArray19[43] = str18;
        strArray1[44] = ", ";
        string[] strArray20 = strArray1;
        int delay = this.Delay;
        string str19 = "'" + (object) this.Delay + "'";
        strArray20[45] = str19;
        strArray1[46] = ", ";
        string[] strArray21 = strArray1;
        int immunity = this.Immunity;
        string str20 = "'" + (object) this.Immunity + "'";
        strArray21[47] = str20;
        strArray1[48] = ", ";
        string[] strArray22 = strArray1;
        int alert = this.Alert;
        string str21 = "'" + (object) this.Alert + "'";
        strArray22[49] = str21;
        strArray1[50] = ", ";
        string[] strArray23 = strArray1;
        int range = this.Range;
        string str22 = "'" + (object) this.Range + "'";
        strArray23[51] = str22;
        strArray1[52] = ", ";
        string[] strArray24 = strArray1;
        int preserve = this.Preserve;
        string str23 = "'" + (object) this.Preserve + "'";
        strArray24[53] = str23;
        strArray1[54] = ", ";
        strArray1[55] = this.Script == null ? "NULL" : "N'" + this.Script + "'";
        strArray1[56] = ", ";
        string[] strArray25 = strArray1;
        int fireX = this.FireX;
        string str24 = "'" + (object) this.FireX + "'";
        strArray25[57] = str24;
        strArray1[58] = ", ";
        string[] strArray26 = strArray1;
        int fireY = this.FireY;
        string str25 = "'" + (object) this.FireY + "'";
        strArray26[59] = str25;
        strArray1[60] = ", ";
        string[] strArray27 = strArray1;
        int dropId = this.DropId;
        string str26 = "'" + (object) this.DropId + "'";
        strArray27[61] = str26;
        strArray1[62] = ", ";
        string[] strArray28 = strArray1;
        int currentBallId = this.CurrentBallId;
        string str27 = "'" + (object) this.CurrentBallId + "'";
        strArray28[63] = str27;
        strArray1[64] = ", ";
        string[] strArray29 = strArray1;
        int speed = this.speed;
        string str28 = "'" + (object) this.speed + "'";
        strArray29[65] = str28;
        strArray1[66] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[69];
        objArray1[0] = (object) "UPDATE [NPC_Info] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [Level] = ";
        object[] objArray3 = objArray1;
        int level = this.Level;
        string str2 = "'" + (object) this.Level + "'";
        objArray3[5] = (object) str2;
        objArray1[6] = (object) ", [Camp] = ";
        object[] objArray4 = objArray1;
        int camp = this.Camp;
        string str3 = "'" + (object) this.Camp + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [Type] = ";
        object[] objArray5 = objArray1;
        int type = this.Type;
        string str4 = "'" + (object) this.Type + "'";
        objArray5[9] = (object) str4;
        objArray1[10] = (object) ", [X] = ";
        object[] objArray6 = objArray1;
        int x = this.X;
        string str5 = "'" + (object) this.X + "'";
        objArray6[11] = (object) str5;
        objArray1[12] = (object) ", [Y] = ";
        object[] objArray7 = objArray1;
        int y = this.Y;
        string str6 = "'" + (object) this.Y + "'";
        objArray7[13] = (object) str6;
        objArray1[14] = (object) ", [Width] = ";
        object[] objArray8 = objArray1;
        int width = this.Width;
        string str7 = "'" + (object) this.Width + "'";
        objArray8[15] = (object) str7;
        objArray1[16] = (object) ", [Height] = ";
        object[] objArray9 = objArray1;
        int height = this.Height;
        string str8 = "'" + (object) this.Height + "'";
        objArray9[17] = (object) str8;
        objArray1[18] = (object) ", [Blood] = ";
        object[] objArray10 = objArray1;
        int blood = this.Blood;
        string str9 = "'" + (object) this.Blood + "'";
        objArray10[19] = (object) str9;
        objArray1[20] = (object) ", [MoveMin] = ";
        object[] objArray11 = objArray1;
        int moveMin = this.MoveMin;
        string str10 = "'" + (object) this.MoveMin + "'";
        objArray11[21] = (object) str10;
        objArray1[22] = (object) ", [MoveMax] = ";
        object[] objArray12 = objArray1;
        int moveMax = this.MoveMax;
        string str11 = "'" + (object) this.MoveMax + "'";
        objArray12[23] = (object) str11;
        objArray1[24] = (object) ", [BaseDamage] = ";
        object[] objArray13 = objArray1;
        int baseDamage = this.BaseDamage;
        string str12 = "'" + (object) this.BaseDamage + "'";
        objArray13[25] = (object) str12;
        objArray1[26] = (object) ", [BaseGuard] = ";
        object[] objArray14 = objArray1;
        int baseGuard = this.BaseGuard;
        string str13 = "'" + (object) this.BaseGuard + "'";
        objArray14[27] = (object) str13;
        objArray1[28] = (object) ", [Defence] = ";
        object[] objArray15 = objArray1;
        int defence = this.Defence;
        string str14 = "'" + (object) this.Defence + "'";
        objArray15[29] = (object) str14;
        objArray1[30] = (object) ", [Agility] = ";
        object[] objArray16 = objArray1;
        int agility = this.Agility;
        string str15 = "'" + (object) this.Agility + "'";
        objArray16[31] = (object) str15;
        objArray1[32] = (object) ", [Lucky] = ";
        object[] objArray17 = objArray1;
        int lucky = this.Lucky;
        string str16 = "'" + (object) this.Lucky + "'";
        objArray17[33] = (object) str16;
        objArray1[34] = (object) ", [Attack] = ";
        object[] objArray18 = objArray1;
        int attack = this.Attack;
        string str17 = "'" + (object) this.Attack + "'";
        objArray18[35] = (object) str17;
        objArray1[36] = (object) ", [ModelID] = ";
        objArray1[37] = this.ModelID == null ? (object) "NULL" : (object) ("N'" + this.ModelID + "'");
        objArray1[38] = (object) ", [ResourcesPath] = ";
        objArray1[39] = this.ResourcesPath == null ? (object) "NULL" : (object) ("N'" + this.ResourcesPath + "'");
        objArray1[40] = (object) ", [DropRate] = ";
        objArray1[41] = this.DropRate == null ? (object) "NULL" : (object) ("N'" + this.DropRate + "'");
        objArray1[42] = (object) ", [Experience] = ";
        object[] objArray19 = objArray1;
        int experience = this.Experience;
        string str18 = "'" + (object) this.Experience + "'";
        objArray19[43] = (object) str18;
        objArray1[44] = (object) ", [Delay] = ";
        object[] objArray20 = objArray1;
        int delay = this.Delay;
        string str19 = "'" + (object) this.Delay + "'";
        objArray20[45] = (object) str19;
        objArray1[46] = (object) ", [Immunity] = ";
        object[] objArray21 = objArray1;
        int immunity = this.Immunity;
        string str20 = "'" + (object) this.Immunity + "'";
        objArray21[47] = (object) str20;
        objArray1[48] = (object) ", [Alert] = ";
        object[] objArray22 = objArray1;
        int alert = this.Alert;
        string str21 = "'" + (object) this.Alert + "'";
        objArray22[49] = (object) str21;
        objArray1[50] = (object) ", [Range] = ";
        object[] objArray23 = objArray1;
        int range = this.Range;
        string str22 = "'" + (object) this.Range + "'";
        objArray23[51] = (object) str22;
        objArray1[52] = (object) ", [Preserve] = ";
        object[] objArray24 = objArray1;
        int preserve = this.Preserve;
        string str23 = "'" + (object) this.Preserve + "'";
        objArray24[53] = (object) str23;
        objArray1[54] = (object) ", [Script] = ";
        objArray1[55] = this.Script == null ? (object) "NULL" : (object) ("N'" + this.Script + "'");
        objArray1[56] = (object) ", [FireX] = ";
        object[] objArray25 = objArray1;
        int fireX = this.FireX;
        string str24 = "'" + (object) this.FireX + "'";
        objArray25[57] = (object) str24;
        objArray1[58] = (object) ", [FireY] = ";
        object[] objArray26 = objArray1;
        int fireY = this.FireY;
        string str25 = "'" + (object) this.FireY + "'";
        objArray26[59] = (object) str25;
        objArray1[60] = (object) ", [DropId] = ";
        object[] objArray27 = objArray1;
        int dropId = this.DropId;
        string str26 = "'" + (object) this.DropId + "'";
        objArray27[61] = (object) str26;
        objArray1[62] = (object) ", [CurrentBallId] = ";
        object[] objArray28 = objArray1;
        int currentBallId = this.CurrentBallId;
        string str27 = "'" + (object) this.CurrentBallId + "'";
        objArray28[63] = (object) str27;
        objArray1[64] = (object) ", [speed] = ";
        object[] objArray29 = objArray1;
        int speed = this.speed;
        string str28 = "'" + (object) this.speed + "'";
        objArray29[65] = (object) str28;
        objArray1[66] = (object) " WHERE ID = '";
        objArray1[67] = (object) this.m_iOldID;
        objArray1[68] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [NPC_Info] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
