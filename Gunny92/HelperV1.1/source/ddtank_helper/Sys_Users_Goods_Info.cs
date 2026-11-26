// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Sys_Users_Goods_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Sys_Users_Goods_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iItemID;
    private int m_iUserID;
    private int m_iBagType;
    private int m_iTemplateID;
    private int m_iPlace;
    private int m_iCount;
    private bool m_bIsJudge;
    private string m_strColor;
    private bool m_bIsExist;
    private int m_iStrengthenLevel;
    private int m_iAttackCompose;
    private int m_iDefendCompose;
    private int m_iLuckCompose;
    private int m_iAgilityCompose;
    private string m_strSkin;
    private bool m_bIsBinds;
    private bool m_bIsUsed;
    private DateTime m_dteBeginDate;
    private int m_iValidDate;
    private DateTime m_dteRemoveDate;
    private int m_iRemoveType;
    private int m_iHole1;
    private int m_iHole2;
    private int m_iHole3;
    private int m_iHole4;
    private int m_iHole5;
    private int m_iHole6;
    private int m_iStrengthenTimes;
    private int m_iHole5Level;
    private int m_iHole5Exp;
    private int m_iHole6Level;
    private int m_iHole6Exp;
    private int m_iStrengthenRefineryLevel;
    private int m_iOldItemID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public int ItemID
    {
      get => this.m_iItemID;
      set => this.m_iItemID = value;
    }

    public int UserID
    {
      get => this.m_iUserID;
      set => this.m_iUserID = value;
    }

    public int BagType
    {
      get => this.m_iBagType;
      set => this.m_iBagType = value;
    }

    public int TemplateID
    {
      get => this.m_iTemplateID;
      set => this.m_iTemplateID = value;
    }

    public int Place
    {
      get => this.m_iPlace;
      set => this.m_iPlace = value;
    }

    public int Count
    {
      get => this.m_iCount;
      set => this.m_iCount = value;
    }

    public bool IsJudge
    {
      get => this.m_bIsJudge;
      set => this.m_bIsJudge = value;
    }

    public string Color
    {
      get => this.m_strColor;
      set => this.m_strColor = value;
    }

    public bool IsExist
    {
      get => this.m_bIsExist;
      set => this.m_bIsExist = value;
    }

    public int StrengthenLevel
    {
      get => this.m_iStrengthenLevel;
      set => this.m_iStrengthenLevel = value;
    }

    public int AttackCompose
    {
      get => this.m_iAttackCompose;
      set => this.m_iAttackCompose = value;
    }

    public int DefendCompose
    {
      get => this.m_iDefendCompose;
      set => this.m_iDefendCompose = value;
    }

    public int LuckCompose
    {
      get => this.m_iLuckCompose;
      set => this.m_iLuckCompose = value;
    }

    public int AgilityCompose
    {
      get => this.m_iAgilityCompose;
      set => this.m_iAgilityCompose = value;
    }

    public string Skin
    {
      get => this.m_strSkin;
      set => this.m_strSkin = value;
    }

    public bool IsBinds
    {
      get => this.m_bIsBinds;
      set => this.m_bIsBinds = value;
    }

    public bool IsUsed
    {
      get => this.m_bIsUsed;
      set => this.m_bIsUsed = value;
    }

    public DateTime BeginDate
    {
      get => this.m_dteBeginDate;
      set => this.m_dteBeginDate = value;
    }

    public int ValidDate
    {
      get => this.m_iValidDate;
      set => this.m_iValidDate = value;
    }

    public DateTime RemoveDate
    {
      get => this.m_dteRemoveDate;
      set => this.m_dteRemoveDate = value;
    }

    public int RemoveType
    {
      get => this.m_iRemoveType;
      set => this.m_iRemoveType = value;
    }

    public int Hole1
    {
      get => this.m_iHole1;
      set => this.m_iHole1 = value;
    }

    public int Hole2
    {
      get => this.m_iHole2;
      set => this.m_iHole2 = value;
    }

    public int Hole3
    {
      get => this.m_iHole3;
      set => this.m_iHole3 = value;
    }

    public int Hole4
    {
      get => this.m_iHole4;
      set => this.m_iHole4 = value;
    }

    public int Hole5
    {
      get => this.m_iHole5;
      set => this.m_iHole5 = value;
    }

    public int Hole6
    {
      get => this.m_iHole6;
      set => this.m_iHole6 = value;
    }

    public int StrengthenTimes
    {
      get => this.m_iStrengthenTimes;
      set => this.m_iStrengthenTimes = value;
    }

    public int Hole5Level
    {
      get => this.m_iHole5Level;
      set => this.m_iHole5Level = value;
    }

    public int Hole5Exp
    {
      get => this.m_iHole5Exp;
      set => this.m_iHole5Exp = value;
    }

    public int Hole6Level
    {
      get => this.m_iHole6Level;
      set => this.m_iHole6Level = value;
    }

    public int Hole6Exp
    {
      get => this.m_iHole6Exp;
      set => this.m_iHole6Exp = value;
    }

    public int StrengthenRefineryLevel
    {
      get => this.m_iStrengthenRefineryLevel;
      set => this.m_iStrengthenRefineryLevel = value;
    }

    public Sys_Users_Goods_Info()
    {
    }

    public Sys_Users_Goods_Info(int _ItemID)
    {
      string cmdText = "SELECT * FROM Sys_Users_Goods WHERE 1=1 AND ItemID=@ItemID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) _ItemID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (ItemID)].GetType().Name != "DBNull")
            this.m_iItemID = Convert.ToInt32(sqlDataReader[nameof (ItemID)].ToString());
          if (sqlDataReader[nameof (UserID)].GetType().Name != "DBNull")
            this.m_iUserID = Convert.ToInt32(sqlDataReader[nameof (UserID)].ToString());
          if (sqlDataReader[nameof (BagType)].GetType().Name != "DBNull")
            this.m_iBagType = Convert.ToInt32(sqlDataReader[nameof (BagType)].ToString());
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_iTemplateID = Convert.ToInt32(sqlDataReader[nameof (TemplateID)].ToString());
          if (sqlDataReader[nameof (Place)].GetType().Name != "DBNull")
            this.m_iPlace = Convert.ToInt32(sqlDataReader[nameof (Place)].ToString());
          if (sqlDataReader[nameof (Count)].GetType().Name != "DBNull")
            this.m_iCount = Convert.ToInt32(sqlDataReader[nameof (Count)].ToString());
          if (sqlDataReader[nameof (IsJudge)].GetType().Name != "DBNull")
            this.m_bIsJudge = (bool) sqlDataReader[nameof (IsJudge)];
          if (sqlDataReader[nameof (Color)].GetType().Name != "DBNull")
            this.m_strColor = sqlDataReader[nameof (Color)].ToString();
          if (sqlDataReader[nameof (IsExist)].GetType().Name != "DBNull")
            this.m_bIsExist = (bool) sqlDataReader[nameof (IsExist)];
          if (sqlDataReader[nameof (StrengthenLevel)].GetType().Name != "DBNull")
            this.m_iStrengthenLevel = Convert.ToInt32(sqlDataReader[nameof (StrengthenLevel)].ToString());
          if (sqlDataReader[nameof (AttackCompose)].GetType().Name != "DBNull")
            this.m_iAttackCompose = Convert.ToInt32(sqlDataReader[nameof (AttackCompose)].ToString());
          if (sqlDataReader[nameof (DefendCompose)].GetType().Name != "DBNull")
            this.m_iDefendCompose = Convert.ToInt32(sqlDataReader[nameof (DefendCompose)].ToString());
          if (sqlDataReader[nameof (LuckCompose)].GetType().Name != "DBNull")
            this.m_iLuckCompose = Convert.ToInt32(sqlDataReader[nameof (LuckCompose)].ToString());
          if (sqlDataReader[nameof (AgilityCompose)].GetType().Name != "DBNull")
            this.m_iAgilityCompose = Convert.ToInt32(sqlDataReader[nameof (AgilityCompose)].ToString());
          if (sqlDataReader[nameof (Skin)].GetType().Name != "DBNull")
            this.m_strSkin = sqlDataReader[nameof (Skin)].ToString();
          if (sqlDataReader[nameof (IsBinds)].GetType().Name != "DBNull")
            this.m_bIsBinds = (bool) sqlDataReader[nameof (IsBinds)];
          if (sqlDataReader[nameof (IsUsed)].GetType().Name != "DBNull")
            this.m_bIsUsed = (bool) sqlDataReader[nameof (IsUsed)];
          if (sqlDataReader[nameof (BeginDate)].GetType().Name != "DBNull")
            this.m_dteBeginDate = (DateTime) sqlDataReader[nameof (BeginDate)];
          if (sqlDataReader[nameof (ValidDate)].GetType().Name != "DBNull")
            this.m_iValidDate = Convert.ToInt32(sqlDataReader[nameof (ValidDate)].ToString());
          if (sqlDataReader[nameof (RemoveDate)].GetType().Name != "DBNull")
            this.m_dteRemoveDate = (DateTime) sqlDataReader[nameof (RemoveDate)];
          if (sqlDataReader[nameof (RemoveType)].GetType().Name != "DBNull")
            this.m_iRemoveType = Convert.ToInt32(sqlDataReader[nameof (RemoveType)].ToString());
          if (sqlDataReader[nameof (Hole1)].GetType().Name != "DBNull")
            this.m_iHole1 = Convert.ToInt32(sqlDataReader[nameof (Hole1)].ToString());
          if (sqlDataReader[nameof (Hole2)].GetType().Name != "DBNull")
            this.m_iHole2 = Convert.ToInt32(sqlDataReader[nameof (Hole2)].ToString());
          if (sqlDataReader[nameof (Hole3)].GetType().Name != "DBNull")
            this.m_iHole3 = Convert.ToInt32(sqlDataReader[nameof (Hole3)].ToString());
          if (sqlDataReader[nameof (Hole4)].GetType().Name != "DBNull")
            this.m_iHole4 = Convert.ToInt32(sqlDataReader[nameof (Hole4)].ToString());
          if (sqlDataReader[nameof (Hole5)].GetType().Name != "DBNull")
            this.m_iHole5 = Convert.ToInt32(sqlDataReader[nameof (Hole5)].ToString());
          if (sqlDataReader[nameof (Hole6)].GetType().Name != "DBNull")
            this.m_iHole6 = Convert.ToInt32(sqlDataReader[nameof (Hole6)].ToString());
          if (sqlDataReader[nameof (StrengthenTimes)].GetType().Name != "DBNull")
            this.m_iStrengthenTimes = Convert.ToInt32(sqlDataReader[nameof (StrengthenTimes)].ToString());
          if (sqlDataReader[nameof (Hole5Level)].GetType().Name != "DBNull")
            this.m_iHole5Level = Convert.ToInt32(sqlDataReader[nameof (Hole5Level)].ToString());
          if (sqlDataReader[nameof (Hole5Exp)].GetType().Name != "DBNull")
            this.m_iHole5Exp = Convert.ToInt32(sqlDataReader[nameof (Hole5Exp)].ToString());
          if (sqlDataReader[nameof (Hole6Level)].GetType().Name != "DBNull")
            this.m_iHole6Level = Convert.ToInt32(sqlDataReader[nameof (Hole6Level)].ToString());
          if (sqlDataReader[nameof (Hole6Exp)].GetType().Name != "DBNull")
            this.m_iHole6Exp = Convert.ToInt32(sqlDataReader[nameof (Hole6Exp)].ToString());
          if (sqlDataReader[nameof (StrengthenRefineryLevel)].GetType().Name != "DBNull")
            this.m_iStrengthenRefineryLevel = Convert.ToInt32(sqlDataReader[nameof (StrengthenRefineryLevel)].ToString());
          this.m_iOldItemID = this.m_iItemID;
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
      string cmdText = "INSERT INTO Sys_Users_Goods (ItemID,UserID,BagType,TemplateID,Place,Count,IsJudge,Color,IsExist,StrengthenLevel,AttackCompose,DefendCompose,LuckCompose,AgilityCompose,Skin,IsBinds,IsUsed,BeginDate,ValidDate,RemoveDate,RemoveType,Hole1,Hole2,Hole3,Hole4,Hole5,Hole6,StrengthenTimes,Hole5Level,Hole5Exp,Hole6Level,Hole6Exp,StrengthenRefineryLevel)  VALUES (@ItemID, @UserID, @BagType, @TemplateID, @Place, @Count, @IsJudge, @Color, @IsExist, @StrengthenLevel, @AttackCompose, @DefendCompose, @LuckCompose, @AgilityCompose, @Skin, @IsBinds, @IsUsed, @BeginDate, @ValidDate, @RemoveDate, @RemoveType, @Hole1, @Hole2, @Hole3, @Hole4, @Hole5, @Hole6, @StrengthenTimes, @Hole5Level, @Hole5Exp, @Hole6Level, @Hole6Exp, @StrengthenRefineryLevel);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) this.m_iItemID;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@BagType", SqlDbType.Int).Value = (object) this.m_iBagType;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@IsJudge", SqlDbType.Bit).Value = (object) this.m_bIsJudge;
        if (this.m_strColor != null)
          sqlCommand.Parameters.Add("@Color", SqlDbType.NVarChar).Value = (object) this.m_strColor;
        else
          sqlCommand.Parameters.Add("@Color", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsExist", SqlDbType.Bit).Value = (object) this.m_bIsExist;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        if (this.m_strSkin != null)
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) this.m_strSkin;
        else
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsBinds", SqlDbType.Bit).Value = (object) this.m_bIsBinds;
        sqlCommand.Parameters.Add("@IsUsed", SqlDbType.Bit).Value = (object) this.m_bIsUsed;
        if (this.m_dteBeginDate != new DateTime())
          sqlCommand.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = (object) this.m_dteBeginDate;
        else
          sqlCommand.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ValidDate", SqlDbType.Int).Value = (object) this.m_iValidDate;
        if (this.m_dteRemoveDate != new DateTime())
          sqlCommand.Parameters.Add("@RemoveDate", SqlDbType.DateTime).Value = (object) this.m_dteRemoveDate;
        else
          sqlCommand.Parameters.Add("@RemoveDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RemoveType", SqlDbType.Int).Value = (object) this.m_iRemoveType;
        sqlCommand.Parameters.Add("@Hole1", SqlDbType.Int).Value = (object) this.m_iHole1;
        sqlCommand.Parameters.Add("@Hole2", SqlDbType.Int).Value = (object) this.m_iHole2;
        sqlCommand.Parameters.Add("@Hole3", SqlDbType.Int).Value = (object) this.m_iHole3;
        sqlCommand.Parameters.Add("@Hole4", SqlDbType.Int).Value = (object) this.m_iHole4;
        sqlCommand.Parameters.Add("@Hole5", SqlDbType.Int).Value = (object) this.m_iHole5;
        sqlCommand.Parameters.Add("@Hole6", SqlDbType.Int).Value = (object) this.m_iHole6;
        sqlCommand.Parameters.Add("@StrengthenTimes", SqlDbType.Int).Value = (object) this.m_iStrengthenTimes;
        sqlCommand.Parameters.Add("@Hole5Level", SqlDbType.Int).Value = (object) this.m_iHole5Level;
        sqlCommand.Parameters.Add("@Hole5Exp", SqlDbType.Int).Value = (object) this.m_iHole5Exp;
        sqlCommand.Parameters.Add("@Hole6Level", SqlDbType.Int).Value = (object) this.m_iHole6Level;
        sqlCommand.Parameters.Add("@Hole6Exp", SqlDbType.Int).Value = (object) this.m_iHole6Exp;
        sqlCommand.Parameters.Add("@StrengthenRefineryLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenRefineryLevel;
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

    public bool Update()
    {
      string cmdText = "UPDATE Sys_Users_Goods SET UserID=@UserID, BagType=@BagType, TemplateID=@TemplateID, Place=@Place, Count=@Count, IsJudge=@IsJudge, Color=@Color, IsExist=@IsExist, StrengthenLevel=@StrengthenLevel, AttackCompose=@AttackCompose, DefendCompose=@DefendCompose, LuckCompose=@LuckCompose, AgilityCompose=@AgilityCompose, Skin=@Skin, IsBinds=@IsBinds, IsUsed=@IsUsed, BeginDate=@BeginDate, ValidDate=@ValidDate, RemoveDate=@RemoveDate, RemoveType=@RemoveType, Hole1=@Hole1, Hole2=@Hole2, Hole3=@Hole3, Hole4=@Hole4, Hole5=@Hole5, Hole6=@Hole6, StrengthenTimes=@StrengthenTimes, Hole5Level=@Hole5Level, Hole5Exp=@Hole5Exp, Hole6Level=@Hole6Level, Hole6Exp=@Hole6Exp, StrengthenRefineryLevel=@StrengthenRefineryLevel WHERE ItemID = @OldItemID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) this.m_iItemID;
        sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object) this.m_iUserID;
        sqlCommand.Parameters.Add("@BagType", SqlDbType.Int).Value = (object) this.m_iBagType;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        sqlCommand.Parameters.Add("@Place", SqlDbType.Int).Value = (object) this.m_iPlace;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@IsJudge", SqlDbType.Bit).Value = (object) this.m_bIsJudge;
        if (this.m_strColor != null)
          sqlCommand.Parameters.Add("@Color", SqlDbType.NVarChar).Value = (object) this.m_strColor;
        else
          sqlCommand.Parameters.Add("@Color", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsExist", SqlDbType.Bit).Value = (object) this.m_bIsExist;
        sqlCommand.Parameters.Add("@StrengthenLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenLevel;
        sqlCommand.Parameters.Add("@AttackCompose", SqlDbType.Int).Value = (object) this.m_iAttackCompose;
        sqlCommand.Parameters.Add("@DefendCompose", SqlDbType.Int).Value = (object) this.m_iDefendCompose;
        sqlCommand.Parameters.Add("@LuckCompose", SqlDbType.Int).Value = (object) this.m_iLuckCompose;
        sqlCommand.Parameters.Add("@AgilityCompose", SqlDbType.Int).Value = (object) this.m_iAgilityCompose;
        if (this.m_strSkin != null)
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) this.m_strSkin;
        else
          sqlCommand.Parameters.Add("@Skin", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@IsBinds", SqlDbType.Bit).Value = (object) this.m_bIsBinds;
        sqlCommand.Parameters.Add("@IsUsed", SqlDbType.Bit).Value = (object) this.m_bIsUsed;
        if (this.m_dteBeginDate != new DateTime())
          sqlCommand.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = (object) this.m_dteBeginDate;
        else
          sqlCommand.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ValidDate", SqlDbType.Int).Value = (object) this.m_iValidDate;
        if (this.m_dteRemoveDate != new DateTime())
          sqlCommand.Parameters.Add("@RemoveDate", SqlDbType.DateTime).Value = (object) this.m_dteRemoveDate;
        else
          sqlCommand.Parameters.Add("@RemoveDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RemoveType", SqlDbType.Int).Value = (object) this.m_iRemoveType;
        sqlCommand.Parameters.Add("@Hole1", SqlDbType.Int).Value = (object) this.m_iHole1;
        sqlCommand.Parameters.Add("@Hole2", SqlDbType.Int).Value = (object) this.m_iHole2;
        sqlCommand.Parameters.Add("@Hole3", SqlDbType.Int).Value = (object) this.m_iHole3;
        sqlCommand.Parameters.Add("@Hole4", SqlDbType.Int).Value = (object) this.m_iHole4;
        sqlCommand.Parameters.Add("@Hole5", SqlDbType.Int).Value = (object) this.m_iHole5;
        sqlCommand.Parameters.Add("@Hole6", SqlDbType.Int).Value = (object) this.m_iHole6;
        sqlCommand.Parameters.Add("@StrengthenTimes", SqlDbType.Int).Value = (object) this.m_iStrengthenTimes;
        sqlCommand.Parameters.Add("@Hole5Level", SqlDbType.Int).Value = (object) this.m_iHole5Level;
        sqlCommand.Parameters.Add("@Hole5Exp", SqlDbType.Int).Value = (object) this.m_iHole5Exp;
        sqlCommand.Parameters.Add("@Hole6Level", SqlDbType.Int).Value = (object) this.m_iHole6Level;
        sqlCommand.Parameters.Add("@Hole6Exp", SqlDbType.Int).Value = (object) this.m_iHole6Exp;
        sqlCommand.Parameters.Add("@StrengthenRefineryLevel", SqlDbType.Int).Value = (object) this.m_iStrengthenRefineryLevel;
        sqlCommand.Parameters.Add("@OldItemID", SqlDbType.Int).Value = (object) this.m_iOldItemID;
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
      string cmdText = "UPDATE Sys_Users_Goods SET BagType = -1 WHERE 1=1  AND ItemID=@ItemID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object) this.m_iItemID;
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
  }
}
