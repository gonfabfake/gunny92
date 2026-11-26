// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Sys_Users_Pet_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Sys_Users_Pet_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private int m_iTemplateID;
    private string m_strName;
    private int m_iUserID;
    private int m_iAttack;
    private int m_iDefence;
    private int m_iLuck;
    private int m_iAgility;
    private int m_iBlood;
    private int m_iDamage;
    private int m_iGuard;
    private int m_iAttackGrow;
    private int m_iDefenceGrow;
    private int m_iLuckGrow;
    private int m_iAgilityGrow;
    private int m_iBloodGrow;
    private int m_iDamageGrow;
    private int m_iGuardGrow;
    private int m_iLevel;
    private int m_iGP;
    private int m_iMaxGP;
    private int m_iHunger;
    private int m_iPetHappyStar;
    private int m_iMP;
    private bool m_bIsEquip;
    private int m_iPlace;
    private bool m_bIsExit;
    private string m_strSkill;
    private string m_strSkillEquip;
    private int m_iOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ID
    {
      get => this.m_iID;
      set => this.m_iID = value;
    }

    public int TemplateID
    {
      get => this.m_iTemplateID;
      set => this.m_iTemplateID = value;
    }

    public string Name
    {
      get => this.m_strName;
      set => this.m_strName = value;
    }

    public int UserID
    {
      get => this.m_iUserID;
      set => this.m_iUserID = value;
    }

    public int Attack
    {
      get => this.m_iAttack;
      set => this.m_iAttack = value;
    }

    public int Defence
    {
      get => this.m_iDefence;
      set => this.m_iDefence = value;
    }

    public int Luck
    {
      get => this.m_iLuck;
      set => this.m_iLuck = value;
    }

    public int Agility
    {
      get => this.m_iAgility;
      set => this.m_iAgility = value;
    }

    public int Blood
    {
      get => this.m_iBlood;
      set => this.m_iBlood = value;
    }

    public int Damage
    {
      get => this.m_iDamage;
      set => this.m_iDamage = value;
    }

    public int Guard
    {
      get => this.m_iGuard;
      set => this.m_iGuard = value;
    }

    public int AttackGrow
    {
      get => this.m_iAttackGrow;
      set => this.m_iAttackGrow = value;
    }

    public int DefenceGrow
    {
      get => this.m_iDefenceGrow;
      set => this.m_iDefenceGrow = value;
    }

    public int LuckGrow
    {
      get => this.m_iLuckGrow;
      set => this.m_iLuckGrow = value;
    }

    public int AgilityGrow
    {
      get => this.m_iAgilityGrow;
      set => this.m_iAgilityGrow = value;
    }

    public int BloodGrow
    {
      get => this.m_iBloodGrow;
      set => this.m_iBloodGrow = value;
    }

    public int DamageGrow
    {
      get => this.m_iDamageGrow;
      set => this.m_iDamageGrow = value;
    }

    public int GuardGrow
    {
      get => this.m_iGuardGrow;
      set => this.m_iGuardGrow = value;
    }

    public int Level
    {
      get => this.m_iLevel;
      set => this.m_iLevel = value;
    }

    public int GP
    {
      get => this.m_iGP;
      set => this.m_iGP = value;
    }

    public int MaxGP
    {
      get => this.m_iMaxGP;
      set => this.m_iMaxGP = value;
    }

    public int Hunger
    {
      get => this.m_iHunger;
      set => this.m_iHunger = value;
    }

    public int PetHappyStar
    {
      get => this.m_iPetHappyStar;
      set => this.m_iPetHappyStar = value;
    }

    public int MP
    {
      get => this.m_iMP;
      set => this.m_iMP = value;
    }

    public bool IsEquip
    {
      get => this.m_bIsEquip;
      set => this.m_bIsEquip = value;
    }

    public int Place
    {
      get => this.m_iPlace;
      set => this.m_iPlace = value;
    }

    public bool IsExit
    {
      get => this.m_bIsExit;
      set => this.m_bIsExit = value;
    }

    public string Skill
    {
      get => this.m_strSkill;
      set => this.m_strSkill = value;
    }

    public string SkillEquip
    {
      get => this.m_strSkillEquip;
      set => this.m_strSkillEquip = value;
    }

    public Sys_Users_Pet_Info()
    {
    }

    public Sys_Users_Pet_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Sys_Users_Pet] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof (TemplateID)].ToString());
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (UserID)].GetType().Name != "DBNull")
            this.m_iUserID = Convert.ToInt32(sqlDataReader[nameof (UserID)].ToString());
          if (sqlDataReader[nameof (Attack)].GetType().Name != "DBNull")
            this.m_iAttack = Convert.ToInt32(sqlDataReader[nameof (Attack)].ToString());
          if (sqlDataReader[nameof (Defence)].GetType().Name != "DBNull")
            this.m_iDefence = Convert.ToInt32(sqlDataReader[nameof (Defence)].ToString());
          if (sqlDataReader[nameof (Luck)].GetType().Name != "DBNull")
            this.m_iLuck = Convert.ToInt32(sqlDataReader[nameof (Luck)].ToString());
          if (sqlDataReader[nameof (Agility)].GetType().Name != "DBNull")
            this.m_iAgility = Convert.ToInt32(sqlDataReader[nameof (Agility)].ToString());
          if (sqlDataReader[nameof (Blood)].GetType().Name != "DBNull")
            this.m_iBlood = Convert.ToInt32(sqlDataReader[nameof (Blood)].ToString());
          if (sqlDataReader[nameof (Damage)].GetType().Name != "DBNull")
            this.m_iDamage = Convert.ToInt32(sqlDataReader[nameof (Damage)].ToString());
          if (sqlDataReader[nameof (Guard)].GetType().Name != "DBNull")
            this.m_iGuard = Convert.ToInt32(sqlDataReader[nameof (Guard)].ToString());
          if (sqlDataReader[nameof (AttackGrow)].GetType().Name != "DBNull")
            this.m_iAttackGrow = Convert.ToInt32(sqlDataReader[nameof (AttackGrow)].ToString());
          if (sqlDataReader[nameof (DefenceGrow)].GetType().Name != "DBNull")
            this.m_iDefenceGrow = Convert.ToInt32(sqlDataReader[nameof (DefenceGrow)].ToString());
          if (sqlDataReader[nameof (LuckGrow)].GetType().Name != "DBNull")
            this.m_iLuckGrow = Convert.ToInt32(sqlDataReader[nameof (LuckGrow)].ToString());
          if (sqlDataReader[nameof (AgilityGrow)].GetType().Name != "DBNull")
            this.m_iAgilityGrow = Convert.ToInt32(sqlDataReader[nameof (AgilityGrow)].ToString());
          if (sqlDataReader[nameof (BloodGrow)].GetType().Name != "DBNull")
            this.m_iBloodGrow = Convert.ToInt32(sqlDataReader[nameof (BloodGrow)].ToString());
          if (sqlDataReader[nameof (DamageGrow)].GetType().Name != "DBNull")
            this.m_iDamageGrow = Convert.ToInt32(sqlDataReader[nameof (DamageGrow)].ToString());
          if (sqlDataReader[nameof (GuardGrow)].GetType().Name != "DBNull")
            this.m_iGuardGrow = Convert.ToInt32(sqlDataReader[nameof (GuardGrow)].ToString());
          if (sqlDataReader[nameof (Level)].GetType().Name != "DBNull")
            this.m_iLevel = Convert.ToInt32(sqlDataReader[nameof (Level)].ToString());
          if (sqlDataReader[nameof (GP)].GetType().Name != "DBNull")
            this.m_iGP = Convert.ToInt32(sqlDataReader[nameof (GP)].ToString());
          if (sqlDataReader[nameof (MaxGP)].GetType().Name != "DBNull")
            this.m_iMaxGP = Convert.ToInt32(sqlDataReader[nameof (MaxGP)].ToString());
          if (sqlDataReader[nameof (Hunger)].GetType().Name != "DBNull")
            this.m_iHunger = Convert.ToInt32(sqlDataReader[nameof (Hunger)].ToString());
          if (sqlDataReader[nameof (PetHappyStar)].GetType().Name != "DBNull")
            this.m_iPetHappyStar = Convert.ToInt32(sqlDataReader[nameof (PetHappyStar)].ToString());
          if (sqlDataReader[nameof (MP)].GetType().Name != "DBNull")
            this.m_iMP = Convert.ToInt32(sqlDataReader[nameof (MP)].ToString());
          if (sqlDataReader[nameof (IsEquip)].GetType().Name != "DBNull")
            this.m_bIsEquip = (bool) sqlDataReader[nameof (IsEquip)];
          if (sqlDataReader[nameof (Place)].GetType().Name != "DBNull")
            this.m_iPlace = Convert.ToInt32(sqlDataReader[nameof (Place)].ToString());
          if (sqlDataReader[nameof (IsExit)].GetType().Name != "DBNull")
            this.m_bIsExit = (bool) sqlDataReader[nameof (IsExit)];
          if (sqlDataReader[nameof (Skill)].GetType().Name != "DBNull")
            this.m_strSkill = sqlDataReader[nameof (Skill)].ToString();
          if (sqlDataReader[nameof (SkillEquip)].GetType().Name != "DBNull")
            this.m_strSkillEquip = sqlDataReader[nameof (SkillEquip)].ToString();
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
      string cmdText = "INSERT INTO [Sys_Users_Pet] ([ID],[TemplateID],[Name],[UserID],[Attack],[Defence],[Luck],[Agility],[Blood],[Damage],[Guard],[AttackGrow],[DefenceGrow],[LuckGrow],[AgilityGrow],[BloodGrow],[DamageGrow],[GuardGrow],[Level],[GP],[MaxGP],[Hunger],[PetHappyStar],[MP],[IsEquip],[Place],[IsExit],[Skill],[SkillEquip])  VALUES (@ID, @TemplateID, @Name, @UserID, @Attack, @Defence, @Luck, @Agility, @Blood, @Damage, @Guard, @AttackGrow, @DefenceGrow, @LuckGrow, @AgilityGrow, @BloodGrow, @DamageGrow, @GuardGrow, @Level, @GP, @MaxGP, @Hunger, @PetHappyStar, @MP, @IsEquip, @Place, @IsExit, @Skill, @SkillEquip);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Luck", SqlDbType.Int).Value = (object) this.m_iLuck;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Blood", SqlDbType.Int).Value = (object) this.m_iBlood;
        sqlCommand.Parameters.Add("@Damage", SqlDbType.Int).Value = (object) this.m_iDamage;
        sqlCommand.Parameters.Add("@Guard", SqlDbType.Int).Value = (object) this.m_iGuard;
        sqlCommand.Parameters.Add("@AttackGrow", SqlDbType.Int).Value = (object) this.m_iAttackGrow;
        sqlCommand.Parameters.Add("@DefenceGrow", SqlDbType.Int).Value = (object) this.m_iDefenceGrow;
        sqlCommand.Parameters.Add("@LuckGrow", SqlDbType.Int).Value = (object) this.m_iLuckGrow;
        sqlCommand.Parameters.Add("@AgilityGrow", SqlDbType.Int).Value = (object) this.m_iAgilityGrow;
        sqlCommand.Parameters.Add("@BloodGrow", SqlDbType.Int).Value = (object) this.m_iBloodGrow;
        sqlCommand.Parameters.Add("@DamageGrow", SqlDbType.Int).Value = (object) this.m_iDamageGrow;
        sqlCommand.Parameters.Add("@GuardGrow", SqlDbType.Int).Value = (object) this.m_iGuardGrow;
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@GP", SqlDbType.Int).Value = (object) this.m_iGP;
        sqlCommand.Parameters.Add("@MaxGP", SqlDbType.Int).Value = (object) this.m_iMaxGP;
        sqlCommand.Parameters.Add("@Hunger", SqlDbType.Int).Value = (object) this.m_iHunger;
        sqlCommand.Parameters.Add("@PetHappyStar", SqlDbType.Int).Value = (object) this.m_iPetHappyStar;
        sqlCommand.Parameters.Add("@MP", SqlDbType.Int).Value = (object) this.m_iMP;
        sqlCommand.Parameters.Add("@IsEquip", SqlDbType.Bit).Value = (object) this.m_bIsEquip;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        sqlCommand.Parameters.Add("@IsExit", SqlDbType.Bit).Value = (object) this.m_bIsExit;
        if (this.m_strSkill != null)
          sqlCommand.Parameters.Add("@Skill", SqlDbType.NVarChar).Value = (object) this.m_strSkill;
        else
          sqlCommand.Parameters.Add("@Skill", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSkillEquip != null)
          sqlCommand.Parameters.Add("@SkillEquip", SqlDbType.NVarChar).Value = (object) this.m_strSkillEquip;
        else
          sqlCommand.Parameters.Add("@SkillEquip", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Sys_Users_Pet] SET [TemplateID] = @TemplateID, [Name] = @Name, [UserID] = @UserID, [Attack] = @Attack, [Defence] = @Defence, [Luck] = @Luck, [Agility] = @Agility, [Blood] = @Blood, [Damage] = @Damage, [Guard] = @Guard, [AttackGrow] = @AttackGrow, [DefenceGrow] = @DefenceGrow, [LuckGrow] = @LuckGrow, [AgilityGrow] = @AgilityGrow, [BloodGrow] = @BloodGrow, [DamageGrow] = @DamageGrow, [GuardGrow] = @GuardGrow, [Level] = @Level, [GP] = @GP, [MaxGP] = @MaxGP, [Hunger] = @Hunger, [PetHappyStar] = @PetHappyStar, [MP] = @MP, [IsEquip] = @IsEquip, [Place] = @Place, [IsExit] = @IsExit, [Skill] = @Skill, [SkillEquip] = @SkillEquip WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Luck", SqlDbType.Int).Value = (object) this.m_iLuck;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Blood", SqlDbType.Int).Value = (object) this.m_iBlood;
        sqlCommand.Parameters.Add("@Damage", SqlDbType.Int).Value = (object) this.m_iDamage;
        sqlCommand.Parameters.Add("@Guard", SqlDbType.Int).Value = (object) this.m_iGuard;
        sqlCommand.Parameters.Add("@AttackGrow", SqlDbType.Int).Value = (object) this.m_iAttackGrow;
        sqlCommand.Parameters.Add("@DefenceGrow", SqlDbType.Int).Value = (object) this.m_iDefenceGrow;
        sqlCommand.Parameters.Add("@LuckGrow", SqlDbType.Int).Value = (object) this.m_iLuckGrow;
        sqlCommand.Parameters.Add("@AgilityGrow", SqlDbType.Int).Value = (object) this.m_iAgilityGrow;
        sqlCommand.Parameters.Add("@BloodGrow", SqlDbType.Int).Value = (object) this.m_iBloodGrow;
        sqlCommand.Parameters.Add("@DamageGrow", SqlDbType.Int).Value = (object) this.m_iDamageGrow;
        sqlCommand.Parameters.Add("@GuardGrow", SqlDbType.Int).Value = (object) this.m_iGuardGrow;
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@GP", SqlDbType.Int).Value = (object) this.m_iGP;
        sqlCommand.Parameters.Add("@MaxGP", SqlDbType.Int).Value = (object) this.m_iMaxGP;
        sqlCommand.Parameters.Add("@Hunger", SqlDbType.Int).Value = (object) this.m_iHunger;
        sqlCommand.Parameters.Add("@PetHappyStar", SqlDbType.Int).Value = (object) this.m_iPetHappyStar;
        sqlCommand.Parameters.Add("@MP", SqlDbType.Int).Value = (object) this.m_iMP;
        sqlCommand.Parameters.Add("@IsEquip", SqlDbType.Bit).Value = (object) this.m_bIsEquip;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        sqlCommand.Parameters.Add("@IsExit", SqlDbType.Bit).Value = (object) this.m_bIsExit;
        if (this.m_strSkill != null)
          sqlCommand.Parameters.Add("@Skill", SqlDbType.NVarChar).Value = (object) this.m_strSkill;
        else
          sqlCommand.Parameters.Add("@Skill", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strSkillEquip != null)
          sqlCommand.Parameters.Add("@SkillEquip", SqlDbType.NVarChar).Value = (object) this.m_strSkillEquip;
        else
          sqlCommand.Parameters.Add("@SkillEquip", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "DELETE FROM [Sys_Users_Pet] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[59];
        strArray1[0] = "INSERT INTO [Sys_Users_Pet] ([ID],[TemplateID],[Name],[UserID],[Attack],[Defence],[Luck],[Agility],[Blood],[Damage],[Guard],[AttackGrow],[DefenceGrow],[LuckGrow],[AgilityGrow],[BloodGrow],[DamageGrow],[GuardGrow],[Level],[GP],[MaxGP],[Hunger],[PetHappyStar],[MP],[IsEquip],[Place],[IsExit],[Skill],[SkillEquip])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        int templateId = this.TemplateID;
        string str2 = "'" + (object) this.TemplateID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        strArray1[5] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int userId = this.UserID;
        string str3 = "'" + (object) this.UserID + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        string[] strArray5 = strArray1;
        int attack1 = this.Attack;
        string str4 = "'" + (object) this.Attack + "'";
        strArray5[9] = str4;
        strArray1[10] = ", ";
        string[] strArray6 = strArray1;
        int defence1 = this.Defence;
        string str5 = "'" + (object) this.Defence + "'";
        strArray6[11] = str5;
        strArray1[12] = ", ";
        string[] strArray7 = strArray1;
        int luck1 = this.Luck;
        string str6 = "'" + (object) this.Luck + "'";
        strArray7[13] = str6;
        strArray1[14] = ", ";
        string[] strArray8 = strArray1;
        int agility1 = this.Agility;
        string str7 = "'" + (object) this.Agility + "'";
        strArray8[15] = str7;
        strArray1[16] = ", ";
        string[] strArray9 = strArray1;
        int blood1 = this.Blood;
        string str8 = "'" + (object) this.Blood + "'";
        strArray9[17] = str8;
        strArray1[18] = ", ";
        string[] strArray10 = strArray1;
        int damage1 = this.Damage;
        string str9 = "'" + (object) this.Damage + "'";
        strArray10[19] = str9;
        strArray1[20] = ", ";
        string[] strArray11 = strArray1;
        int guard1 = this.Guard;
        string str10 = "'" + (object) this.Guard + "'";
        strArray11[21] = str10;
        strArray1[22] = ", ";
        string[] strArray12 = strArray1;
        int attack2 = this.Attack;
        string str11 = "'" + (object) this.Attack + "'";
        strArray12[23] = str11;
        strArray1[24] = "Grow, ";
        string[] strArray13 = strArray1;
        int defence2 = this.Defence;
        string str12 = "'" + (object) this.Defence + "'";
        strArray13[25] = str12;
        strArray1[26] = "Grow, ";
        string[] strArray14 = strArray1;
        int luck2 = this.Luck;
        string str13 = "'" + (object) this.Luck + "'";
        strArray14[27] = str13;
        strArray1[28] = "Grow, ";
        string[] strArray15 = strArray1;
        int agility2 = this.Agility;
        string str14 = "'" + (object) this.Agility + "'";
        strArray15[29] = str14;
        strArray1[30] = "Grow, ";
        string[] strArray16 = strArray1;
        int blood2 = this.Blood;
        string str15 = "'" + (object) this.Blood + "'";
        strArray16[31] = str15;
        strArray1[32] = "Grow, ";
        string[] strArray17 = strArray1;
        int damage2 = this.Damage;
        string str16 = "'" + (object) this.Damage + "'";
        strArray17[33] = str16;
        strArray1[34] = "Grow, ";
        string[] strArray18 = strArray1;
        int guard2 = this.Guard;
        string str17 = "'" + (object) this.Guard + "'";
        strArray18[35] = str17;
        strArray1[36] = "Grow, ";
        string[] strArray19 = strArray1;
        int level = this.Level;
        string str18 = "'" + (object) this.Level + "'";
        strArray19[37] = str18;
        strArray1[38] = ", ";
        string[] strArray20 = strArray1;
        int gp = this.GP;
        string str19 = "'" + (object) this.GP + "'";
        strArray20[39] = str19;
        strArray1[40] = ", ";
        string[] strArray21 = strArray1;
        int maxGp = this.MaxGP;
        string str20 = "'" + (object) this.MaxGP + "'";
        strArray21[41] = str20;
        strArray1[42] = ", ";
        string[] strArray22 = strArray1;
        int hunger = this.Hunger;
        string str21 = "'" + (object) this.Hunger + "'";
        strArray22[43] = str21;
        strArray1[44] = ", ";
        string[] strArray23 = strArray1;
        int petHappyStar = this.PetHappyStar;
        string str22 = "'" + (object) this.PetHappyStar + "'";
        strArray23[45] = str22;
        strArray1[46] = ", ";
        string[] strArray24 = strArray1;
        int mp = this.MP;
        string str23 = "'" + (object) this.MP + "'";
        strArray24[47] = str23;
        strArray1[48] = ", ";
        string[] strArray25 = strArray1;
        int num1 = this.IsEquip ? 1 : 0;
        string str24 = "N'" + (object) (this.IsEquip ? 1 : 0) + "'";
        strArray25[49] = str24;
        strArray1[50] = ", ";
        string[] strArray26 = strArray1;
        int place = this.Place;
        string str25 = "'" + (object) this.Place + "'";
        strArray26[51] = str25;
        strArray1[52] = ", ";
        string[] strArray27 = strArray1;
        int num2 = this.IsExit ? 1 : 0;
        string str26 = "N'" + (object) (this.IsExit ? 1 : 0) + "'";
        strArray27[53] = str26;
        strArray1[54] = ", ";
        strArray1[55] = this.Skill == null ? "NULL" : "N'" + this.Skill + "'";
        strArray1[56] = ", ";
        strArray1[57] = this.Skill == null ? "NULL" : "N'" + this.Skill + "'";
        strArray1[58] = "Equip);";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[61];
        objArray1[0] = (object) "UPDATE [Sys_Users_Pet] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [TemplateID] = ";
        object[] objArray3 = objArray1;
        int templateId = this.TemplateID;
        string str2 = "'" + (object) this.TemplateID + "'";
        objArray3[3] = (object) str2;
        objArray1[4] = (object) ", [Name] = ";
        objArray1[5] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[6] = (object) ", [UserID] = ";
        object[] objArray4 = objArray1;
        int userId = this.UserID;
        string str3 = "'" + (object) this.UserID + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [Attack] = ";
        object[] objArray5 = objArray1;
        int attack1 = this.Attack;
        string str4 = "'" + (object) this.Attack + "'";
        objArray5[9] = (object) str4;
        objArray1[10] = (object) ", [Defence] = ";
        object[] objArray6 = objArray1;
        int defence1 = this.Defence;
        string str5 = "'" + (object) this.Defence + "'";
        objArray6[11] = (object) str5;
        objArray1[12] = (object) ", [Luck] = ";
        object[] objArray7 = objArray1;
        int luck1 = this.Luck;
        string str6 = "'" + (object) this.Luck + "'";
        objArray7[13] = (object) str6;
        objArray1[14] = (object) ", [Agility] = ";
        object[] objArray8 = objArray1;
        int agility1 = this.Agility;
        string str7 = "'" + (object) this.Agility + "'";
        objArray8[15] = (object) str7;
        objArray1[16] = (object) ", [Blood] = ";
        object[] objArray9 = objArray1;
        int blood1 = this.Blood;
        string str8 = "'" + (object) this.Blood + "'";
        objArray9[17] = (object) str8;
        objArray1[18] = (object) ", [Damage] = ";
        object[] objArray10 = objArray1;
        int damage1 = this.Damage;
        string str9 = "'" + (object) this.Damage + "'";
        objArray10[19] = (object) str9;
        objArray1[20] = (object) ", [Guard] = ";
        object[] objArray11 = objArray1;
        int guard1 = this.Guard;
        string str10 = "'" + (object) this.Guard + "'";
        objArray11[21] = (object) str10;
        objArray1[22] = (object) ", [AttackGrow] = ";
        object[] objArray12 = objArray1;
        int attack2 = this.Attack;
        string str11 = "'" + (object) this.Attack + "'";
        objArray12[23] = (object) str11;
        objArray1[24] = (object) "Grow, [DefenceGrow] = ";
        object[] objArray13 = objArray1;
        int defence2 = this.Defence;
        string str12 = "'" + (object) this.Defence + "'";
        objArray13[25] = (object) str12;
        objArray1[26] = (object) "Grow, [LuckGrow] = ";
        object[] objArray14 = objArray1;
        int luck2 = this.Luck;
        string str13 = "'" + (object) this.Luck + "'";
        objArray14[27] = (object) str13;
        objArray1[28] = (object) "Grow, [AgilityGrow] = ";
        object[] objArray15 = objArray1;
        int agility2 = this.Agility;
        string str14 = "'" + (object) this.Agility + "'";
        objArray15[29] = (object) str14;
        objArray1[30] = (object) "Grow, [BloodGrow] = ";
        object[] objArray16 = objArray1;
        int blood2 = this.Blood;
        string str15 = "'" + (object) this.Blood + "'";
        objArray16[31] = (object) str15;
        objArray1[32] = (object) "Grow, [DamageGrow] = ";
        object[] objArray17 = objArray1;
        int damage2 = this.Damage;
        string str16 = "'" + (object) this.Damage + "'";
        objArray17[33] = (object) str16;
        objArray1[34] = (object) "Grow, [GuardGrow] = ";
        object[] objArray18 = objArray1;
        int guard2 = this.Guard;
        string str17 = "'" + (object) this.Guard + "'";
        objArray18[35] = (object) str17;
        objArray1[36] = (object) "Grow, [Level] = ";
        object[] objArray19 = objArray1;
        int level = this.Level;
        string str18 = "'" + (object) this.Level + "'";
        objArray19[37] = (object) str18;
        objArray1[38] = (object) ", [GP] = ";
        object[] objArray20 = objArray1;
        int gp = this.GP;
        string str19 = "'" + (object) this.GP + "'";
        objArray20[39] = (object) str19;
        objArray1[40] = (object) ", [MaxGP] = ";
        object[] objArray21 = objArray1;
        int maxGp = this.MaxGP;
        string str20 = "'" + (object) this.MaxGP + "'";
        objArray21[41] = (object) str20;
        objArray1[42] = (object) ", [Hunger] = ";
        object[] objArray22 = objArray1;
        int hunger = this.Hunger;
        string str21 = "'" + (object) this.Hunger + "'";
        objArray22[43] = (object) str21;
        objArray1[44] = (object) ", [PetHappyStar] = ";
        object[] objArray23 = objArray1;
        int petHappyStar = this.PetHappyStar;
        string str22 = "'" + (object) this.PetHappyStar + "'";
        objArray23[45] = (object) str22;
        objArray1[46] = (object) ", [MP] = ";
        object[] objArray24 = objArray1;
        int mp = this.MP;
        string str23 = "'" + (object) this.MP + "'";
        objArray24[47] = (object) str23;
        objArray1[48] = (object) ", [IsEquip] = ";
        object[] objArray25 = objArray1;
        int num1 = this.IsEquip ? 1 : 0;
        string str24 = "N'" + (object) (this.IsEquip ? 1 : 0) + "'";
        objArray25[49] = (object) str24;
        objArray1[50] = (object) ", [Place] = ";
        object[] objArray26 = objArray1;
        int place = this.Place;
        string str25 = "'" + (object) this.Place + "'";
        objArray26[51] = (object) str25;
        objArray1[52] = (object) ", [IsExit] = ";
        object[] objArray27 = objArray1;
        int num2 = this.IsExit ? 1 : 0;
        string str26 = "N'" + (object) (this.IsExit ? 1 : 0) + "'";
        objArray27[53] = (object) str26;
        objArray1[54] = (object) ", [Skill] = ";
        objArray1[55] = this.Skill == null ? (object) "NULL" : (object) ("N'" + this.Skill + "'");
        objArray1[56] = (object) ", [SkillEquip] = ";
        objArray1[57] = this.Skill == null ? (object) "NULL" : (object) ("N'" + this.Skill + "'");
        objArray1[58] = (object) "Equip WHERE ID = '";
        objArray1[59] = (object) this.m_iOldID;
        objArray1[60] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Sys_Users_Pet] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
