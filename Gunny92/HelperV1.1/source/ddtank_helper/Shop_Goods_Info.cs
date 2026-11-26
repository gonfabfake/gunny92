// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Shop_Goods_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Shop_Goods_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iTemplateID;
    private string m_strName;
    private string m_strRemark;
    private int m_iCategoryID;
    private int m_iAttack;
    private int m_iDefence;
    private int m_iAgility;
    private int m_iLuck;
    private int m_iLevel;
    private int m_iQuality;
    private string m_strPic;
    private int m_iMaxCount;
    private int m_iNeedSex;
    private int m_iNeedLevel;
    private bool m_bCanStrengthen;
    private bool m_bCanCompose;
    private bool m_bCanDrop;
    private bool m_bCanEquip;
    private bool m_bCanUse;
    private bool m_bCanDelete;
    private string m_strScript;
    private string m_strData;
    private string m_strColors;
    private int m_iProperty1;
    private int m_iProperty2;
    private int m_iProperty3;
    private int m_iProperty4;
    private int m_iProperty5;
    private int m_iProperty6;
    private int m_iProperty7;
    private int m_iProperty8;
    private int m_iValid;
    private int m_iCount;
    private int m_iBindType;
    private int m_iFusionType;
    private int m_iFusionRate;
    private int m_iFusionNeedRate;
    private string m_strHole;
    private int m_iRefineryLevel;
    private int m_iReclaimValue;
    private int m_iReclaimType;
    private int m_iCanRecycle;
    private int m_iFloorPrice;
    private int m_iSuitId;
    private string m_strDescription;
    private DateTime m_dteAddTime;
    private int m_iOldTemplateID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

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

    public string Remark
    {
      get => this.m_strRemark;
      set => this.m_strRemark = value;
    }

    public int CategoryID
    {
      get => this.m_iCategoryID;
      set => this.m_iCategoryID = value;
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

    public int Agility
    {
      get => this.m_iAgility;
      set => this.m_iAgility = value;
    }

    public int Luck
    {
      get => this.m_iLuck;
      set => this.m_iLuck = value;
    }

    public int Level
    {
      get => this.m_iLevel;
      set => this.m_iLevel = value;
    }

    public int Quality
    {
      get => this.m_iQuality;
      set => this.m_iQuality = value;
    }

    public string Pic
    {
      get => this.m_strPic;
      set => this.m_strPic = value;
    }

    public int MaxCount
    {
      get => this.m_iMaxCount;
      set => this.m_iMaxCount = value;
    }

    public int NeedSex
    {
      get => this.m_iNeedSex;
      set => this.m_iNeedSex = value;
    }

    public int NeedLevel
    {
      get => this.m_iNeedLevel;
      set => this.m_iNeedLevel = value;
    }

    public bool CanStrengthen
    {
      get => this.m_bCanStrengthen;
      set => this.m_bCanStrengthen = value;
    }

    public bool CanCompose
    {
      get => this.m_bCanCompose;
      set => this.m_bCanCompose = value;
    }

    public bool CanDrop
    {
      get => this.m_bCanDrop;
      set => this.m_bCanDrop = value;
    }

    public bool CanEquip
    {
      get => this.m_bCanEquip;
      set => this.m_bCanEquip = value;
    }

    public bool CanUse
    {
      get => this.m_bCanUse;
      set => this.m_bCanUse = value;
    }

    public bool CanDelete
    {
      get => this.m_bCanDelete;
      set => this.m_bCanDelete = value;
    }

    public string Script
    {
      get => this.m_strScript;
      set => this.m_strScript = value;
    }

    public string Data
    {
      get => this.m_strData;
      set => this.m_strData = value;
    }

    public string Colors
    {
      get => this.m_strColors;
      set => this.m_strColors = value;
    }

    public int Property1
    {
      get => this.m_iProperty1;
      set => this.m_iProperty1 = value;
    }

    public int Property2
    {
      get => this.m_iProperty2;
      set => this.m_iProperty2 = value;
    }

    public int Property3
    {
      get => this.m_iProperty3;
      set => this.m_iProperty3 = value;
    }

    public int Property4
    {
      get => this.m_iProperty4;
      set => this.m_iProperty4 = value;
    }

    public int Property5
    {
      get => this.m_iProperty5;
      set => this.m_iProperty5 = value;
    }

    public int Property6
    {
      get => this.m_iProperty6;
      set => this.m_iProperty6 = value;
    }

    public int Property7
    {
      get => this.m_iProperty7;
      set => this.m_iProperty7 = value;
    }

    public int Property8
    {
      get => this.m_iProperty8;
      set => this.m_iProperty8 = value;
    }

    public int Valid
    {
      get => this.m_iValid;
      set => this.m_iValid = value;
    }

    public int Count
    {
      get => this.m_iCount;
      set => this.m_iCount = value;
    }

    public int BindType
    {
      get => this.m_iBindType;
      set => this.m_iBindType = value;
    }

    public int FusionType
    {
      get => this.m_iFusionType;
      set => this.m_iFusionType = value;
    }

    public int FusionRate
    {
      get => this.m_iFusionRate;
      set => this.m_iFusionRate = value;
    }

    public int FusionNeedRate
    {
      get => this.m_iFusionNeedRate;
      set => this.m_iFusionNeedRate = value;
    }

    public string Hole
    {
      get => this.m_strHole;
      set => this.m_strHole = value;
    }

    public int RefineryLevel
    {
      get => this.m_iRefineryLevel;
      set => this.m_iRefineryLevel = value;
    }

    public int ReclaimValue
    {
      get => this.m_iReclaimValue;
      set => this.m_iReclaimValue = value;
    }

    public int ReclaimType
    {
      get => this.m_iReclaimType;
      set => this.m_iReclaimType = value;
    }

    public int CanRecycle
    {
      get => this.m_iCanRecycle;
      set => this.m_iCanRecycle = value;
    }

    public int FloorPrice
    {
      get => this.m_iFloorPrice;
      set => this.m_iFloorPrice = value;
    }

    public int SuitId
    {
      get => this.m_iSuitId;
      set => this.m_iSuitId = value;
    }

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public DateTime AddTime
    {
      get => this.m_dteAddTime;
      set => this.m_dteAddTime = value;
    }

    public Shop_Goods_Info()
    {
    }

    public Shop_Goods_Info(int _TemplateID)
    {
      string cmdText = "SELECT * FROM [Shop_Goods] WHERE 1=1 AND TemplateID=@TemplateID";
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
          if (sqlDataReader[nameof (Name)].GetType().Name != "DBNull")
            this.m_strName = sqlDataReader[nameof (Name)].ToString();
          if (sqlDataReader[nameof (Remark)].GetType().Name != "DBNull")
            this.m_strRemark = sqlDataReader[nameof (Remark)].ToString();
          if (sqlDataReader[nameof (CategoryID)].GetType().Name != "DBNull")
            this.m_iCategoryID = Convert.ToInt32(sqlDataReader[nameof (CategoryID)].ToString());
          if (sqlDataReader[nameof (Attack)].GetType().Name != "DBNull")
            this.m_iAttack = Convert.ToInt32(sqlDataReader[nameof (Attack)].ToString());
          if (sqlDataReader[nameof (Defence)].GetType().Name != "DBNull")
            this.m_iDefence = Convert.ToInt32(sqlDataReader[nameof (Defence)].ToString());
          if (sqlDataReader[nameof (Agility)].GetType().Name != "DBNull")
            this.m_iAgility = Convert.ToInt32(sqlDataReader[nameof (Agility)].ToString());
          if (sqlDataReader[nameof (Luck)].GetType().Name != "DBNull")
            this.m_iLuck = Convert.ToInt32(sqlDataReader[nameof (Luck)].ToString());
          if (sqlDataReader[nameof (Level)].GetType().Name != "DBNull")
            this.m_iLevel = Convert.ToInt32(sqlDataReader[nameof (Level)].ToString());
          if (sqlDataReader[nameof (Quality)].GetType().Name != "DBNull")
            this.m_iQuality = Convert.ToInt32(sqlDataReader[nameof (Quality)].ToString());
          if (sqlDataReader[nameof (Pic)].GetType().Name != "DBNull")
            this.m_strPic = sqlDataReader[nameof (Pic)].ToString();
          if (sqlDataReader[nameof (MaxCount)].GetType().Name != "DBNull")
            this.m_iMaxCount = Convert.ToInt32(sqlDataReader[nameof (MaxCount)].ToString());
          if (sqlDataReader[nameof (NeedSex)].GetType().Name != "DBNull")
            this.m_iNeedSex = Convert.ToInt32(sqlDataReader[nameof (NeedSex)].ToString());
          if (sqlDataReader[nameof (NeedLevel)].GetType().Name != "DBNull")
            this.m_iNeedLevel = Convert.ToInt32(sqlDataReader[nameof (NeedLevel)].ToString());
          if (sqlDataReader[nameof (CanStrengthen)].GetType().Name != "DBNull")
            this.m_bCanStrengthen = (bool) sqlDataReader[nameof (CanStrengthen)];
          if (sqlDataReader[nameof (CanCompose)].GetType().Name != "DBNull")
            this.m_bCanCompose = (bool) sqlDataReader[nameof (CanCompose)];
          if (sqlDataReader[nameof (CanDrop)].GetType().Name != "DBNull")
            this.m_bCanDrop = (bool) sqlDataReader[nameof (CanDrop)];
          if (sqlDataReader[nameof (CanEquip)].GetType().Name != "DBNull")
            this.m_bCanEquip = (bool) sqlDataReader[nameof (CanEquip)];
          if (sqlDataReader[nameof (CanUse)].GetType().Name != "DBNull")
            this.m_bCanUse = (bool) sqlDataReader[nameof (CanUse)];
          if (sqlDataReader[nameof (CanDelete)].GetType().Name != "DBNull")
            this.m_bCanDelete = (bool) sqlDataReader[nameof (CanDelete)];
          if (sqlDataReader[nameof (Script)].GetType().Name != "DBNull")
            this.m_strScript = sqlDataReader[nameof (Script)].ToString();
          if (sqlDataReader[nameof (Data)].GetType().Name != "DBNull")
            this.m_strData = sqlDataReader[nameof (Data)].ToString();
          if (sqlDataReader[nameof (Colors)].GetType().Name != "DBNull")
            this.m_strColors = sqlDataReader[nameof (Colors)].ToString();
          if (sqlDataReader[nameof (Property1)].GetType().Name != "DBNull")
            this.m_iProperty1 = Convert.ToInt32(sqlDataReader[nameof (Property1)].ToString());
          if (sqlDataReader[nameof (Property2)].GetType().Name != "DBNull")
            this.m_iProperty2 = Convert.ToInt32(sqlDataReader[nameof (Property2)].ToString());
          if (sqlDataReader[nameof (Property3)].GetType().Name != "DBNull")
            this.m_iProperty3 = Convert.ToInt32(sqlDataReader[nameof (Property3)].ToString());
          if (sqlDataReader[nameof (Property4)].GetType().Name != "DBNull")
            this.m_iProperty4 = Convert.ToInt32(sqlDataReader[nameof (Property4)].ToString());
          if (sqlDataReader[nameof (Property5)].GetType().Name != "DBNull")
            this.m_iProperty5 = Convert.ToInt32(sqlDataReader[nameof (Property5)].ToString());
          if (sqlDataReader[nameof (Property6)].GetType().Name != "DBNull")
            this.m_iProperty6 = Convert.ToInt32(sqlDataReader[nameof (Property6)].ToString());
          if (sqlDataReader[nameof (Property7)].GetType().Name != "DBNull")
            this.m_iProperty7 = Convert.ToInt32(sqlDataReader[nameof (Property7)].ToString());
          if (sqlDataReader[nameof (Property8)].GetType().Name != "DBNull")
            this.m_iProperty8 = Convert.ToInt32(sqlDataReader[nameof (Property8)].ToString());
          if (sqlDataReader[nameof (Valid)].GetType().Name != "DBNull")
            this.m_iValid = Convert.ToInt32(sqlDataReader[nameof (Valid)].ToString());
          if (sqlDataReader[nameof (Count)].GetType().Name != "DBNull")
            this.m_iCount = Convert.ToInt32(sqlDataReader[nameof (Count)].ToString());
          if (sqlDataReader[nameof (BindType)].GetType().Name != "DBNull")
            this.m_iBindType = Convert.ToInt32(sqlDataReader[nameof (BindType)].ToString());
          if (sqlDataReader[nameof (FusionType)].GetType().Name != "DBNull")
            this.m_iFusionType = Convert.ToInt32(sqlDataReader[nameof (FusionType)].ToString());
          if (sqlDataReader[nameof (FusionRate)].GetType().Name != "DBNull")
            this.m_iFusionRate = Convert.ToInt32(sqlDataReader[nameof (FusionRate)].ToString());
          if (sqlDataReader[nameof (FusionNeedRate)].GetType().Name != "DBNull")
            this.m_iFusionNeedRate = Convert.ToInt32(sqlDataReader[nameof (FusionNeedRate)].ToString());
          if (sqlDataReader[nameof (Hole)].GetType().Name != "DBNull")
            this.m_strHole = sqlDataReader[nameof (Hole)].ToString();
          if (sqlDataReader[nameof (RefineryLevel)].GetType().Name != "DBNull")
            this.m_iRefineryLevel = Convert.ToInt32(sqlDataReader[nameof (RefineryLevel)].ToString());
          if (sqlDataReader[nameof (ReclaimValue)].GetType().Name != "DBNull")
            this.m_iReclaimValue = Convert.ToInt32(sqlDataReader[nameof (ReclaimValue)].ToString());
          if (sqlDataReader[nameof (ReclaimType)].GetType().Name != "DBNull")
            this.m_iReclaimType = Convert.ToInt32(sqlDataReader[nameof (ReclaimType)].ToString());
          if (sqlDataReader[nameof (CanRecycle)].GetType().Name != "DBNull")
            this.m_iCanRecycle = Convert.ToInt32(sqlDataReader[nameof (CanRecycle)].ToString());
          if (sqlDataReader[nameof (FloorPrice)].GetType().Name != "DBNull")
            this.m_iFloorPrice = Convert.ToInt32(sqlDataReader[nameof (FloorPrice)].ToString());
          if (sqlDataReader[nameof (SuitId)].GetType().Name != "DBNull")
            this.m_iSuitId = Convert.ToInt32(sqlDataReader[nameof (SuitId)].ToString());
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (AddTime)].GetType().Name != "DBNull")
            this.m_dteAddTime = (DateTime) sqlDataReader[nameof (AddTime)];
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
      string cmdText = "INSERT INTO [Shop_Goods] ([TemplateID],[Name],[Remark],[CategoryID],[Attack],[Defence],[Agility],[Luck],[Level],[Quality],[Pic],[MaxCount],[NeedSex],[NeedLevel],[CanStrengthen],[CanCompose],[CanDrop],[CanEquip],[CanUse],[CanDelete],[Script],[Data],[Colors],[Property1],[Property2],[Property3],[Property4],[Property5],[Property6],[Property7],[Property8],[Valid],[Count],[BindType],[FusionType],[FusionRate],[FusionNeedRate],[Hole],[RefineryLevel],[ReclaimValue],[ReclaimType],[CanRecycle],[FloorPrice],[SuitId],[Description],[AddTime])  VALUES (@TemplateID, @Name, @Remark, @CategoryID, @Attack, @Defence, @Agility, @Luck, @Level, @Quality, @Pic, @MaxCount, @NeedSex, @NeedLevel, @CanStrengthen, @CanCompose, @CanDrop, @CanEquip, @CanUse, @CanDelete, @Script, @Data, @Colors, @Property1, @Property2, @Property3, @Property4, @Property5, @Property6, @Property7, @Property8, @Valid, @Count, @BindType, @FusionType, @FusionRate, @FusionNeedRate, @Hole, @RefineryLevel, @ReclaimValue, @ReclaimType, @CanRecycle, @FloorPrice, @SuitId, @Description, @AddTime);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Int).Value = (object) this.m_iTemplateID;
        if (this.m_strName != null)
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) this.m_strName;
        else
          sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object) this.m_iCategoryID;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Luck", SqlDbType.Int).Value = (object) this.m_iLuck;
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@Quality", SqlDbType.Int).Value = (object) this.m_iQuality;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MaxCount", SqlDbType.Int).Value = (object) this.m_iMaxCount;
        sqlCommand.Parameters.Add("@NeedSex", SqlDbType.Int).Value = (object) this.m_iNeedSex;
        sqlCommand.Parameters.Add("@NeedLevel", SqlDbType.Int).Value = (object) this.m_iNeedLevel;
        sqlCommand.Parameters.Add("@CanStrengthen", SqlDbType.Bit).Value = (object) this.m_bCanStrengthen;
        sqlCommand.Parameters.Add("@CanCompose", SqlDbType.Bit).Value = (object) this.m_bCanCompose;
        sqlCommand.Parameters.Add("@CanDrop", SqlDbType.Bit).Value = (object) this.m_bCanDrop;
        sqlCommand.Parameters.Add("@CanEquip", SqlDbType.Bit).Value = (object) this.m_bCanEquip;
        sqlCommand.Parameters.Add("@CanUse", SqlDbType.Bit).Value = (object) this.m_bCanUse;
        sqlCommand.Parameters.Add("@CanDelete", SqlDbType.Bit).Value = (object) this.m_bCanDelete;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strData != null)
          sqlCommand.Parameters.Add("@Data", SqlDbType.NVarChar).Value = (object) this.m_strData;
        else
          sqlCommand.Parameters.Add("@Data", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strColors != null)
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) this.m_strColors;
        else
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Property1", SqlDbType.Int).Value = (object) this.m_iProperty1;
        sqlCommand.Parameters.Add("@Property2", SqlDbType.Int).Value = (object) this.m_iProperty2;
        sqlCommand.Parameters.Add("@Property3", SqlDbType.Int).Value = (object) this.m_iProperty3;
        sqlCommand.Parameters.Add("@Property4", SqlDbType.Int).Value = (object) this.m_iProperty4;
        sqlCommand.Parameters.Add("@Property5", SqlDbType.Int).Value = (object) this.m_iProperty5;
        sqlCommand.Parameters.Add("@Property6", SqlDbType.Int).Value = (object) this.m_iProperty6;
        sqlCommand.Parameters.Add("@Property7", SqlDbType.Int).Value = (object) this.m_iProperty7;
        sqlCommand.Parameters.Add("@Property8", SqlDbType.Int).Value = (object) this.m_iProperty8;
        sqlCommand.Parameters.Add("@Valid", SqlDbType.Int).Value = (object) this.m_iValid;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@BindType", SqlDbType.Int).Value = (object) this.m_iBindType;
        sqlCommand.Parameters.Add("@FusionType", SqlDbType.Int).Value = (object) this.m_iFusionType;
        sqlCommand.Parameters.Add("@FusionRate", SqlDbType.Int).Value = (object) this.m_iFusionRate;
        sqlCommand.Parameters.Add("@FusionNeedRate", SqlDbType.Int).Value = (object) this.m_iFusionNeedRate;
        if (this.m_strHole != null)
          sqlCommand.Parameters.Add("@Hole", SqlDbType.NVarChar).Value = (object) this.m_strHole;
        else
          sqlCommand.Parameters.Add("@Hole", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RefineryLevel", SqlDbType.Int).Value = (object) this.m_iRefineryLevel;
        sqlCommand.Parameters.Add("@ReclaimValue", SqlDbType.Int).Value = (object) this.m_iReclaimValue;
        sqlCommand.Parameters.Add("@ReclaimType", SqlDbType.Int).Value = (object) this.m_iReclaimType;
        sqlCommand.Parameters.Add("@CanRecycle", SqlDbType.Int).Value = (object) this.m_iCanRecycle;
        sqlCommand.Parameters.Add("@FloorPrice", SqlDbType.Int).Value = (object) this.m_iFloorPrice;
        sqlCommand.Parameters.Add("@SuitId", SqlDbType.Int).Value = (object) this.m_iSuitId;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteAddTime != new DateTime())
          sqlCommand.Parameters.Add("@AddTime", SqlDbType.DateTime).Value = (object) this.m_dteAddTime;
        else
          sqlCommand.Parameters.Add("@AddTime", SqlDbType.DateTime).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Shop_Goods] SET [TemplateID] = @TemplateID, [Name] = @Name, [Remark] = @Remark, [CategoryID] = @CategoryID, [Attack] = @Attack, [Defence] = @Defence, [Agility] = @Agility, [Luck] = @Luck, [Level] = @Level, [Quality] = @Quality, [Pic] = @Pic, [MaxCount] = @MaxCount, [NeedSex] = @NeedSex, [NeedLevel] = @NeedLevel, [CanStrengthen] = @CanStrengthen, [CanCompose] = @CanCompose, [CanDrop] = @CanDrop, [CanEquip] = @CanEquip, [CanUse] = @CanUse, [CanDelete] = @CanDelete, [Script] = @Script, [Data] = @Data, [Colors] = @Colors, [Property1] = @Property1, [Property2] = @Property2, [Property3] = @Property3, [Property4] = @Property4, [Property5] = @Property5, [Property6] = @Property6, [Property7] = @Property7, [Property8] = @Property8, [Valid] = @Valid, [Count] = @Count, [BindType] = @BindType, [FusionType] = @FusionType, [FusionRate] = @FusionRate, [FusionNeedRate] = @FusionNeedRate, [Hole] = @Hole, [RefineryLevel] = @RefineryLevel, [ReclaimValue] = @ReclaimValue, [ReclaimType] = @ReclaimType, [CanRecycle] = @CanRecycle, [FloorPrice] = @FloorPrice, [SuitId] = @SuitId, [Description] = @Description, [AddTime] = @AddTime WHERE TemplateID = @OldTemplateID";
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
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object) this.m_iCategoryID;
        sqlCommand.Parameters.Add("@Attack", SqlDbType.Int).Value = (object) this.m_iAttack;
        sqlCommand.Parameters.Add("@Defence", SqlDbType.Int).Value = (object) this.m_iDefence;
        sqlCommand.Parameters.Add("@Agility", SqlDbType.Int).Value = (object) this.m_iAgility;
        sqlCommand.Parameters.Add("@Luck", SqlDbType.Int).Value = (object) this.m_iLuck;
        sqlCommand.Parameters.Add("@Level", SqlDbType.Int).Value = (object) this.m_iLevel;
        sqlCommand.Parameters.Add("@Quality", SqlDbType.Int).Value = (object) this.m_iQuality;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@MaxCount", SqlDbType.Int).Value = (object) this.m_iMaxCount;
        sqlCommand.Parameters.Add("@NeedSex", SqlDbType.Int).Value = (object) this.m_iNeedSex;
        sqlCommand.Parameters.Add("@NeedLevel", SqlDbType.Int).Value = (object) this.m_iNeedLevel;
        sqlCommand.Parameters.Add("@CanStrengthen", SqlDbType.Bit).Value = (object) this.m_bCanStrengthen;
        sqlCommand.Parameters.Add("@CanCompose", SqlDbType.Bit).Value = (object) this.m_bCanCompose;
        sqlCommand.Parameters.Add("@CanDrop", SqlDbType.Bit).Value = (object) this.m_bCanDrop;
        sqlCommand.Parameters.Add("@CanEquip", SqlDbType.Bit).Value = (object) this.m_bCanEquip;
        sqlCommand.Parameters.Add("@CanUse", SqlDbType.Bit).Value = (object) this.m_bCanUse;
        sqlCommand.Parameters.Add("@CanDelete", SqlDbType.Bit).Value = (object) this.m_bCanDelete;
        if (this.m_strScript != null)
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) this.m_strScript;
        else
          sqlCommand.Parameters.Add("@Script", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strData != null)
          sqlCommand.Parameters.Add("@Data", SqlDbType.NVarChar).Value = (object) this.m_strData;
        else
          sqlCommand.Parameters.Add("@Data", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strColors != null)
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) this.m_strColors;
        else
          sqlCommand.Parameters.Add("@Colors", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Property1", SqlDbType.Int).Value = (object) this.m_iProperty1;
        sqlCommand.Parameters.Add("@Property2", SqlDbType.Int).Value = (object) this.m_iProperty2;
        sqlCommand.Parameters.Add("@Property3", SqlDbType.Int).Value = (object) this.m_iProperty3;
        sqlCommand.Parameters.Add("@Property4", SqlDbType.Int).Value = (object) this.m_iProperty4;
        sqlCommand.Parameters.Add("@Property5", SqlDbType.Int).Value = (object) this.m_iProperty5;
        sqlCommand.Parameters.Add("@Property6", SqlDbType.Int).Value = (object) this.m_iProperty6;
        sqlCommand.Parameters.Add("@Property7", SqlDbType.Int).Value = (object) this.m_iProperty7;
        sqlCommand.Parameters.Add("@Property8", SqlDbType.Int).Value = (object) this.m_iProperty8;
        sqlCommand.Parameters.Add("@Valid", SqlDbType.Int).Value = (object) this.m_iValid;
        sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = (object) this.m_iCount;
        sqlCommand.Parameters.Add("@BindType", SqlDbType.Int).Value = (object) this.m_iBindType;
        sqlCommand.Parameters.Add("@FusionType", SqlDbType.Int).Value = (object) this.m_iFusionType;
        sqlCommand.Parameters.Add("@FusionRate", SqlDbType.Int).Value = (object) this.m_iFusionRate;
        sqlCommand.Parameters.Add("@FusionNeedRate", SqlDbType.Int).Value = (object) this.m_iFusionNeedRate;
        if (this.m_strHole != null)
          sqlCommand.Parameters.Add("@Hole", SqlDbType.NVarChar).Value = (object) this.m_strHole;
        else
          sqlCommand.Parameters.Add("@Hole", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@RefineryLevel", SqlDbType.Int).Value = (object) this.m_iRefineryLevel;
        sqlCommand.Parameters.Add("@ReclaimValue", SqlDbType.Int).Value = (object) this.m_iReclaimValue;
        sqlCommand.Parameters.Add("@ReclaimType", SqlDbType.Int).Value = (object) this.m_iReclaimType;
        sqlCommand.Parameters.Add("@CanRecycle", SqlDbType.Int).Value = (object) this.m_iCanRecycle;
        sqlCommand.Parameters.Add("@FloorPrice", SqlDbType.Int).Value = (object) this.m_iFloorPrice;
        sqlCommand.Parameters.Add("@SuitId", SqlDbType.Int).Value = (object) this.m_iSuitId;
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_dteAddTime != new DateTime())
          sqlCommand.Parameters.Add("@AddTime", SqlDbType.DateTime).Value = (object) this.m_dteAddTime;
        else
          sqlCommand.Parameters.Add("@AddTime", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldTemplateID", SqlDbType.Int).Value = (object) this.m_iOldTemplateID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_33;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_33;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_33:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Shop_Goods] WHERE 1=1  AND [TemplateID] = @TemplateID";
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
        string[] strArray1 = new string[93];
        strArray1[0] = "INSERT INTO [Shop_Goods] ([TemplateID],[Name],[Remark],[CategoryID],[Attack],[Defence],[Agility],[Luck],[Level],[Quality],[Pic],[MaxCount],[NeedSex],[NeedLevel],[CanStrengthen],[CanCompose],[CanDrop],[CanEquip],[CanUse],[CanDelete],[Script],[Data],[Colors],[Property1],[Property2],[Property3],[Property4],[Property5],[Property6],[Property7],[Property8],[Valid],[Count],[BindType],[FusionType],[FusionRate],[FusionNeedRate],[Hole],[RefineryLevel],[ReclaimValue],[ReclaimType],[CanRecycle],[FloorPrice],[SuitId],[Description],[AddTime])  VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.Remark == null ? "NULL" : "N'" + this.Remark + "'";
        strArray1[6] = ", ";
        string[] strArray3 = strArray1;
        int categoryId = this.CategoryID;
        string str2 = "'" + (object) this.CategoryID + "'";
        strArray3[7] = str2;
        strArray1[8] = ", ";
        string[] strArray4 = strArray1;
        int attack = this.Attack;
        string str3 = "'" + (object) this.Attack + "'";
        strArray4[9] = str3;
        strArray1[10] = ", ";
        string[] strArray5 = strArray1;
        int defence = this.Defence;
        string str4 = "'" + (object) this.Defence + "'";
        strArray5[11] = str4;
        strArray1[12] = ", ";
        string[] strArray6 = strArray1;
        int agility = this.Agility;
        string str5 = "'" + (object) this.Agility + "'";
        strArray6[13] = str5;
        strArray1[14] = ", ";
        string[] strArray7 = strArray1;
        int luck = this.Luck;
        string str6 = "'" + (object) this.Luck + "'";
        strArray7[15] = str6;
        strArray1[16] = ", ";
        string[] strArray8 = strArray1;
        int level = this.Level;
        string str7 = "'" + (object) this.Level + "'";
        strArray8[17] = str7;
        strArray1[18] = ", ";
        string[] strArray9 = strArray1;
        int quality = this.Quality;
        string str8 = "'" + (object) this.Quality + "'";
        strArray9[19] = str8;
        strArray1[20] = ", ";
        strArray1[21] = this.Pic == null ? "NULL" : "N'" + this.Pic + "'";
        strArray1[22] = ", ";
        string[] strArray10 = strArray1;
        int maxCount = this.MaxCount;
        string str9 = "'" + (object) this.MaxCount + "'";
        strArray10[23] = str9;
        strArray1[24] = ", ";
        string[] strArray11 = strArray1;
        int needSex = this.NeedSex;
        string str10 = "'" + (object) this.NeedSex + "'";
        strArray11[25] = str10;
        strArray1[26] = ", ";
        string[] strArray12 = strArray1;
        int needLevel = this.NeedLevel;
        string str11 = "'" + (object) this.NeedLevel + "'";
        strArray12[27] = str11;
        strArray1[28] = ", ";
        string[] strArray13 = strArray1;
        int num1 = this.CanStrengthen ? 1 : 0;
        string str12 = "N'" + (object) (this.CanStrengthen ? 1 : 0) + "'";
        strArray13[29] = str12;
        strArray1[30] = ", ";
        string[] strArray14 = strArray1;
        int num2 = this.CanCompose ? 1 : 0;
        string str13 = "N'" + (object) (this.CanCompose ? 1 : 0) + "'";
        strArray14[31] = str13;
        strArray1[32] = ", ";
        string[] strArray15 = strArray1;
        int num3 = this.CanDrop ? 1 : 0;
        string str14 = "N'" + (object) (this.CanDrop ? 1 : 0) + "'";
        strArray15[33] = str14;
        strArray1[34] = ", ";
        string[] strArray16 = strArray1;
        int num4 = this.CanEquip ? 1 : 0;
        string str15 = "N'" + (object) (this.CanEquip ? 1 : 0) + "'";
        strArray16[35] = str15;
        strArray1[36] = ", ";
        string[] strArray17 = strArray1;
        int num5 = this.CanUse ? 1 : 0;
        string str16 = "N'" + (object) (this.CanUse ? 1 : 0) + "'";
        strArray17[37] = str16;
        strArray1[38] = ", ";
        string[] strArray18 = strArray1;
        int num6 = this.CanDelete ? 1 : 0;
        string str17 = "N'" + (object) (this.CanDelete ? 1 : 0) + "'";
        strArray18[39] = str17;
        strArray1[40] = ", ";
        strArray1[41] = this.Script == null ? "NULL" : "N'" + this.Script + "'";
        strArray1[42] = ", ";
        strArray1[43] = this.Data == null ? "NULL" : "N'" + this.Data + "'";
        strArray1[44] = ", ";
        strArray1[45] = this.Colors == null ? "NULL" : "N'" + this.Colors + "'";
        strArray1[46] = ", ";
        string[] strArray19 = strArray1;
        int property1 = this.Property1;
        string str18 = "'" + (object) this.Property1 + "'";
        strArray19[47] = str18;
        strArray1[48] = ", ";
        string[] strArray20 = strArray1;
        int property2 = this.Property2;
        string str19 = "'" + (object) this.Property2 + "'";
        strArray20[49] = str19;
        strArray1[50] = ", ";
        string[] strArray21 = strArray1;
        int property3 = this.Property3;
        string str20 = "'" + (object) this.Property3 + "'";
        strArray21[51] = str20;
        strArray1[52] = ", ";
        string[] strArray22 = strArray1;
        int property4 = this.Property4;
        string str21 = "'" + (object) this.Property4 + "'";
        strArray22[53] = str21;
        strArray1[54] = ", ";
        string[] strArray23 = strArray1;
        int property5 = this.Property5;
        string str22 = "'" + (object) this.Property5 + "'";
        strArray23[55] = str22;
        strArray1[56] = ", ";
        string[] strArray24 = strArray1;
        int property6 = this.Property6;
        string str23 = "'" + (object) this.Property6 + "'";
        strArray24[57] = str23;
        strArray1[58] = ", ";
        string[] strArray25 = strArray1;
        int property7 = this.Property7;
        string str24 = "'" + (object) this.Property7 + "'";
        strArray25[59] = str24;
        strArray1[60] = ", ";
        string[] strArray26 = strArray1;
        int property8 = this.Property8;
        string str25 = "'" + (object) this.Property8 + "'";
        strArray26[61] = str25;
        strArray1[62] = ", ";
        string[] strArray27 = strArray1;
        int valid = this.Valid;
        string str26 = "'" + (object) this.Valid + "'";
        strArray27[63] = str26;
        strArray1[64] = ", ";
        string[] strArray28 = strArray1;
        int count = this.Count;
        string str27 = "'" + (object) this.Count + "'";
        strArray28[65] = str27;
        strArray1[66] = ", ";
        string[] strArray29 = strArray1;
        int bindType = this.BindType;
        string str28 = "'" + (object) this.BindType + "'";
        strArray29[67] = str28;
        strArray1[68] = ", ";
        string[] strArray30 = strArray1;
        int fusionType = this.FusionType;
        string str29 = "'" + (object) this.FusionType + "'";
        strArray30[69] = str29;
        strArray1[70] = ", ";
        string[] strArray31 = strArray1;
        int fusionRate = this.FusionRate;
        string str30 = "'" + (object) this.FusionRate + "'";
        strArray31[71] = str30;
        strArray1[72] = ", ";
        string[] strArray32 = strArray1;
        int fusionNeedRate = this.FusionNeedRate;
        string str31 = "'" + (object) this.FusionNeedRate + "'";
        strArray32[73] = str31;
        strArray1[74] = ", ";
        strArray1[75] = this.Hole == null ? "NULL" : "N'" + this.Hole + "'";
        strArray1[76] = ", ";
        string[] strArray33 = strArray1;
        int refineryLevel = this.RefineryLevel;
        string str32 = "'" + (object) this.RefineryLevel + "'";
        strArray33[77] = str32;
        strArray1[78] = ", ";
        string[] strArray34 = strArray1;
        int reclaimValue = this.ReclaimValue;
        string str33 = "'" + (object) this.ReclaimValue + "'";
        strArray34[79] = str33;
        strArray1[80] = ", ";
        string[] strArray35 = strArray1;
        int reclaimType = this.ReclaimType;
        string str34 = "'" + (object) this.ReclaimType + "'";
        strArray35[81] = str34;
        strArray1[82] = ", ";
        string[] strArray36 = strArray1;
        int canRecycle = this.CanRecycle;
        string str35 = "'" + (object) this.CanRecycle + "'";
        strArray36[83] = str35;
        strArray1[84] = ", ";
        string[] strArray37 = strArray1;
        int floorPrice = this.FloorPrice;
        string str36 = "'" + (object) this.FloorPrice + "'";
        strArray37[85] = str36;
        strArray1[86] = ", ";
        string[] strArray38 = strArray1;
        int suitId = this.SuitId;
        string str37 = "'" + (object) this.SuitId + "'";
        strArray38[87] = str37;
        strArray1[88] = ", ";
        strArray1[89] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[90] = ", ";
        string[] strArray39 = strArray1;
        DateTime addTime = this.AddTime;
        string str38 = "'" + this.AddTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray39[91] = str38;
        strArray1[92] = ");";
        return string.Concat(strArray1);
      }
    }

    public string InsertQuery2
    {
      get
      {
        string[] strArray1 = new string[83];
        strArray1[0] = "INSERT INTO [Shop_Goods] ([TemplateID],[Name],[Remark],[CategoryID],[Description],[Attack],[Defence],[Agility],[Luck],[Level],[Quality],[Pic],[MaxCount],[NeedSex],[NeedLevel],[CanStrengthen],[CanCompose],[CanDrop],[CanEquip],[CanUse],[CanDelete],[Script],[Data],[Colors],[Property1],[Property2],[Property3],[Property4],[Property5],[Property6],[Property7],[Property8],[Valid],[Count],[AddTime],[BindType],[FusionType],[FusionRate],[FusionNeedRate],[Hole],[RefineryLevel])  VALUES (";
        string[] strArray2 = strArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.Remark == null ? "NULL" : "N'" + this.Remark + "'";
        strArray1[6] = ", ";
        string[] strArray3 = strArray1;
        int categoryId = this.CategoryID;
        string str2 = "'" + (object) this.CategoryID + "'";
        strArray3[7] = str2;
        strArray1[8] = ", ";
        strArray1[9] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[10] = ", ";
        string[] strArray4 = strArray1;
        int attack = this.Attack;
        string str3 = "'" + (object) this.Attack + "'";
        strArray4[11] = str3;
        strArray1[12] = ", ";
        string[] strArray5 = strArray1;
        int defence = this.Defence;
        string str4 = "'" + (object) this.Defence + "'";
        strArray5[13] = str4;
        strArray1[14] = ", ";
        string[] strArray6 = strArray1;
        int agility = this.Agility;
        string str5 = "'" + (object) this.Agility + "'";
        strArray6[15] = str5;
        strArray1[16] = ", ";
        string[] strArray7 = strArray1;
        int luck = this.Luck;
        string str6 = "'" + (object) this.Luck + "'";
        strArray7[17] = str6;
        strArray1[18] = ", ";
        string[] strArray8 = strArray1;
        int level = this.Level;
        string str7 = "'" + (object) this.Level + "'";
        strArray8[19] = str7;
        strArray1[20] = ", ";
        string[] strArray9 = strArray1;
        int quality = this.Quality;
        string str8 = "'" + (object) this.Quality + "'";
        strArray9[21] = str8;
        strArray1[22] = ", ";
        strArray1[23] = this.Pic == null ? "NULL" : "N'" + this.Pic + "'";
        strArray1[24] = ", ";
        string[] strArray10 = strArray1;
        int maxCount = this.MaxCount;
        string str9 = "'" + (object) this.MaxCount + "'";
        strArray10[25] = str9;
        strArray1[26] = ", ";
        string[] strArray11 = strArray1;
        int needSex = this.NeedSex;
        string str10 = "'" + (object) this.NeedSex + "'";
        strArray11[27] = str10;
        strArray1[28] = ", ";
        string[] strArray12 = strArray1;
        int needLevel = this.NeedLevel;
        string str11 = "'" + (object) this.NeedLevel + "'";
        strArray12[29] = str11;
        strArray1[30] = ", ";
        string[] strArray13 = strArray1;
        int num1 = this.CanStrengthen ? 1 : 0;
        string str12 = "N'" + (object) (this.CanStrengthen ? 1 : 0) + "'";
        strArray13[31] = str12;
        strArray1[32] = ", ";
        string[] strArray14 = strArray1;
        int num2 = this.CanCompose ? 1 : 0;
        string str13 = "N'" + (object) (this.CanCompose ? 1 : 0) + "'";
        strArray14[33] = str13;
        strArray1[34] = ", ";
        string[] strArray15 = strArray1;
        int num3 = this.CanDrop ? 1 : 0;
        string str14 = "N'" + (object) (this.CanDrop ? 1 : 0) + "'";
        strArray15[35] = str14;
        strArray1[36] = ", ";
        string[] strArray16 = strArray1;
        int num4 = this.CanEquip ? 1 : 0;
        string str15 = "N'" + (object) (this.CanEquip ? 1 : 0) + "'";
        strArray16[37] = str15;
        strArray1[38] = ", ";
        string[] strArray17 = strArray1;
        int num5 = this.CanUse ? 1 : 0;
        string str16 = "N'" + (object) (this.CanUse ? 1 : 0) + "'";
        strArray17[39] = str16;
        strArray1[40] = ", ";
        string[] strArray18 = strArray1;
        int num6 = this.CanDelete ? 1 : 0;
        string str17 = "N'" + (object) (this.CanDelete ? 1 : 0) + "'";
        strArray18[41] = str17;
        strArray1[42] = ", ";
        strArray1[43] = this.Script == null ? "NULL" : "N'" + this.Script + "'";
        strArray1[44] = ", ";
        strArray1[45] = this.Data == null ? "NULL" : "N'" + this.Data + "'";
        strArray1[46] = ", ";
        strArray1[47] = this.Colors == null ? "NULL" : "N'" + this.Colors + "'";
        strArray1[48] = ", ";
        string[] strArray19 = strArray1;
        int property1 = this.Property1;
        string str18 = "'" + (object) this.Property1 + "'";
        strArray19[49] = str18;
        strArray1[50] = ", ";
        string[] strArray20 = strArray1;
        int property2 = this.Property2;
        string str19 = "'" + (object) this.Property2 + "'";
        strArray20[51] = str19;
        strArray1[52] = ", ";
        string[] strArray21 = strArray1;
        int property3 = this.Property3;
        string str20 = "'" + (object) this.Property3 + "'";
        strArray21[53] = str20;
        strArray1[54] = ", ";
        string[] strArray22 = strArray1;
        int property4 = this.Property4;
        string str21 = "'" + (object) this.Property4 + "'";
        strArray22[55] = str21;
        strArray1[56] = ", ";
        string[] strArray23 = strArray1;
        int property5 = this.Property5;
        string str22 = "'" + (object) this.Property5 + "'";
        strArray23[57] = str22;
        strArray1[58] = ", ";
        string[] strArray24 = strArray1;
        int property6 = this.Property6;
        string str23 = "'" + (object) this.Property6 + "'";
        strArray24[59] = str23;
        strArray1[60] = ", ";
        string[] strArray25 = strArray1;
        int property7 = this.Property7;
        string str24 = "'" + (object) this.Property7 + "'";
        strArray25[61] = str24;
        strArray1[62] = ", ";
        string[] strArray26 = strArray1;
        int property8 = this.Property8;
        string str25 = "'" + (object) this.Property8 + "'";
        strArray26[63] = str25;
        strArray1[64] = ", ";
        string[] strArray27 = strArray1;
        int valid = this.Valid;
        string str26 = "'" + (object) this.Valid + "'";
        strArray27[65] = str26;
        strArray1[66] = ", ";
        string[] strArray28 = strArray1;
        int count = this.Count;
        string str27 = "'" + (object) this.Count + "'";
        strArray28[67] = str27;
        strArray1[68] = ", ";
        string[] strArray29 = strArray1;
        DateTime addTime = this.AddTime;
        string str28 = "'" + this.AddTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray29[69] = str28;
        strArray1[70] = ", ";
        string[] strArray30 = strArray1;
        int bindType = this.BindType;
        string str29 = "'" + (object) this.BindType + "'";
        strArray30[71] = str29;
        strArray1[72] = ", ";
        string[] strArray31 = strArray1;
        int fusionType = this.FusionType;
        string str30 = "'" + (object) this.FusionType + "'";
        strArray31[73] = str30;
        strArray1[74] = ", ";
        string[] strArray32 = strArray1;
        int fusionRate = this.FusionRate;
        string str31 = "'" + (object) this.FusionRate + "'";
        strArray32[75] = str31;
        strArray1[76] = ", ";
        string[] strArray33 = strArray1;
        int fusionNeedRate = this.FusionNeedRate;
        string str32 = "'" + (object) this.FusionNeedRate + "'";
        strArray33[77] = str32;
        strArray1[78] = ", ";
        strArray1[79] = this.Hole == null ? "NULL" : "N'" + this.Hole + "'";
        strArray1[80] = ", ";
        string[] strArray34 = strArray1;
        int refineryLevel = this.RefineryLevel;
        string str33 = "'" + (object) this.RefineryLevel + "'";
        strArray34[81] = str33;
        strArray1[82] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[95];
        objArray1[0] = (object) "UPDATE [Shop_Goods] SET [TemplateID] = ";
        object[] objArray2 = objArray1;
        int templateId = this.TemplateID;
        string str1 = "'" + (object) this.TemplateID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [Remark] = ";
        objArray1[5] = this.Remark == null ? (object) "NULL" : (object) ("N'" + this.Remark + "'");
        objArray1[6] = (object) ", [CategoryID] = ";
        object[] objArray3 = objArray1;
        int categoryId = this.CategoryID;
        string str2 = "'" + (object) this.CategoryID + "'";
        objArray3[7] = (object) str2;
        objArray1[8] = (object) ", [Attack] = ";
        object[] objArray4 = objArray1;
        int attack = this.Attack;
        string str3 = "'" + (object) this.Attack + "'";
        objArray4[9] = (object) str3;
        objArray1[10] = (object) ", [Defence] = ";
        object[] objArray5 = objArray1;
        int defence = this.Defence;
        string str4 = "'" + (object) this.Defence + "'";
        objArray5[11] = (object) str4;
        objArray1[12] = (object) ", [Agility] = ";
        object[] objArray6 = objArray1;
        int agility = this.Agility;
        string str5 = "'" + (object) this.Agility + "'";
        objArray6[13] = (object) str5;
        objArray1[14] = (object) ", [Luck] = ";
        object[] objArray7 = objArray1;
        int luck = this.Luck;
        string str6 = "'" + (object) this.Luck + "'";
        objArray7[15] = (object) str6;
        objArray1[16] = (object) ", [Level] = ";
        object[] objArray8 = objArray1;
        int level = this.Level;
        string str7 = "'" + (object) this.Level + "'";
        objArray8[17] = (object) str7;
        objArray1[18] = (object) ", [Quality] = ";
        object[] objArray9 = objArray1;
        int quality = this.Quality;
        string str8 = "'" + (object) this.Quality + "'";
        objArray9[19] = (object) str8;
        objArray1[20] = (object) ", [Pic] = ";
        objArray1[21] = this.Pic == null ? (object) "NULL" : (object) ("N'" + this.Pic + "'");
        objArray1[22] = (object) ", [MaxCount] = ";
        object[] objArray10 = objArray1;
        int maxCount = this.MaxCount;
        string str9 = "'" + (object) this.MaxCount + "'";
        objArray10[23] = (object) str9;
        objArray1[24] = (object) ", [NeedSex] = ";
        object[] objArray11 = objArray1;
        int needSex = this.NeedSex;
        string str10 = "'" + (object) this.NeedSex + "'";
        objArray11[25] = (object) str10;
        objArray1[26] = (object) ", [NeedLevel] = ";
        object[] objArray12 = objArray1;
        int needLevel = this.NeedLevel;
        string str11 = "'" + (object) this.NeedLevel + "'";
        objArray12[27] = (object) str11;
        objArray1[28] = (object) ", [CanStrengthen] = ";
        object[] objArray13 = objArray1;
        int num1 = this.CanStrengthen ? 1 : 0;
        string str12 = "N'" + (object) (this.CanStrengthen ? 1 : 0) + "'";
        objArray13[29] = (object) str12;
        objArray1[30] = (object) ", [CanCompose] = ";
        object[] objArray14 = objArray1;
        int num2 = this.CanCompose ? 1 : 0;
        string str13 = "N'" + (object) (this.CanCompose ? 1 : 0) + "'";
        objArray14[31] = (object) str13;
        objArray1[32] = (object) ", [CanDrop] = ";
        object[] objArray15 = objArray1;
        int num3 = this.CanDrop ? 1 : 0;
        string str14 = "N'" + (object) (this.CanDrop ? 1 : 0) + "'";
        objArray15[33] = (object) str14;
        objArray1[34] = (object) ", [CanEquip] = ";
        object[] objArray16 = objArray1;
        int num4 = this.CanEquip ? 1 : 0;
        string str15 = "N'" + (object) (this.CanEquip ? 1 : 0) + "'";
        objArray16[35] = (object) str15;
        objArray1[36] = (object) ", [CanUse] = ";
        object[] objArray17 = objArray1;
        int num5 = this.CanUse ? 1 : 0;
        string str16 = "N'" + (object) (this.CanUse ? 1 : 0) + "'";
        objArray17[37] = (object) str16;
        objArray1[38] = (object) ", [CanDelete] = ";
        object[] objArray18 = objArray1;
        int num6 = this.CanDelete ? 1 : 0;
        string str17 = "N'" + (object) (this.CanDelete ? 1 : 0) + "'";
        objArray18[39] = (object) str17;
        objArray1[40] = (object) ", [Script] = ";
        objArray1[41] = this.Script == null ? (object) "NULL" : (object) ("N'" + this.Script + "'");
        objArray1[42] = (object) ", [Data] = ";
        objArray1[43] = this.Data == null ? (object) "NULL" : (object) ("N'" + this.Data + "'");
        objArray1[44] = (object) ", [Colors] = ";
        objArray1[45] = this.Colors == null ? (object) "NULL" : (object) ("N'" + this.Colors + "'");
        objArray1[46] = (object) ", [Property1] = ";
        object[] objArray19 = objArray1;
        int property1 = this.Property1;
        string str18 = "'" + (object) this.Property1 + "'";
        objArray19[47] = (object) str18;
        objArray1[48] = (object) ", [Property2] = ";
        object[] objArray20 = objArray1;
        int property2 = this.Property2;
        string str19 = "'" + (object) this.Property2 + "'";
        objArray20[49] = (object) str19;
        objArray1[50] = (object) ", [Property3] = ";
        object[] objArray21 = objArray1;
        int property3 = this.Property3;
        string str20 = "'" + (object) this.Property3 + "'";
        objArray21[51] = (object) str20;
        objArray1[52] = (object) ", [Property4] = ";
        object[] objArray22 = objArray1;
        int property4 = this.Property4;
        string str21 = "'" + (object) this.Property4 + "'";
        objArray22[53] = (object) str21;
        objArray1[54] = (object) ", [Property5] = ";
        object[] objArray23 = objArray1;
        int property5 = this.Property5;
        string str22 = "'" + (object) this.Property5 + "'";
        objArray23[55] = (object) str22;
        objArray1[56] = (object) ", [Property6] = ";
        object[] objArray24 = objArray1;
        int property6 = this.Property6;
        string str23 = "'" + (object) this.Property6 + "'";
        objArray24[57] = (object) str23;
        objArray1[58] = (object) ", [Property7] = ";
        object[] objArray25 = objArray1;
        int property7 = this.Property7;
        string str24 = "'" + (object) this.Property7 + "'";
        objArray25[59] = (object) str24;
        objArray1[60] = (object) ", [Property8] = ";
        object[] objArray26 = objArray1;
        int property8 = this.Property8;
        string str25 = "'" + (object) this.Property8 + "'";
        objArray26[61] = (object) str25;
        objArray1[62] = (object) ", [Valid] = ";
        object[] objArray27 = objArray1;
        int valid = this.Valid;
        string str26 = "'" + (object) this.Valid + "'";
        objArray27[63] = (object) str26;
        objArray1[64] = (object) ", [Count] = ";
        object[] objArray28 = objArray1;
        int count = this.Count;
        string str27 = "'" + (object) this.Count + "'";
        objArray28[65] = (object) str27;
        objArray1[66] = (object) ", [BindType] = ";
        object[] objArray29 = objArray1;
        int bindType = this.BindType;
        string str28 = "'" + (object) this.BindType + "'";
        objArray29[67] = (object) str28;
        objArray1[68] = (object) ", [FusionType] = ";
        object[] objArray30 = objArray1;
        int fusionType = this.FusionType;
        string str29 = "'" + (object) this.FusionType + "'";
        objArray30[69] = (object) str29;
        objArray1[70] = (object) ", [FusionRate] = ";
        object[] objArray31 = objArray1;
        int fusionRate = this.FusionRate;
        string str30 = "'" + (object) this.FusionRate + "'";
        objArray31[71] = (object) str30;
        objArray1[72] = (object) ", [FusionNeedRate] = ";
        object[] objArray32 = objArray1;
        int fusionNeedRate = this.FusionNeedRate;
        string str31 = "'" + (object) this.FusionNeedRate + "'";
        objArray32[73] = (object) str31;
        objArray1[74] = (object) ", [Hole] = ";
        objArray1[75] = this.Hole == null ? (object) "NULL" : (object) ("N'" + this.Hole + "'");
        objArray1[76] = (object) ", [RefineryLevel] = ";
        object[] objArray33 = objArray1;
        int refineryLevel = this.RefineryLevel;
        string str32 = "'" + (object) this.RefineryLevel + "'";
        objArray33[77] = (object) str32;
        objArray1[78] = (object) ", [ReclaimValue] = ";
        object[] objArray34 = objArray1;
        int reclaimValue = this.ReclaimValue;
        string str33 = "'" + (object) this.ReclaimValue + "'";
        objArray34[79] = (object) str33;
        objArray1[80] = (object) ", [ReclaimType] = ";
        object[] objArray35 = objArray1;
        int reclaimType = this.ReclaimType;
        string str34 = "'" + (object) this.ReclaimType + "'";
        objArray35[81] = (object) str34;
        objArray1[82] = (object) ", [CanRecycle] = ";
        object[] objArray36 = objArray1;
        int canRecycle = this.CanRecycle;
        string str35 = "'" + (object) this.CanRecycle + "'";
        objArray36[83] = (object) str35;
        objArray1[84] = (object) ", [FloorPrice] = ";
        object[] objArray37 = objArray1;
        int floorPrice = this.FloorPrice;
        string str36 = "'" + (object) this.FloorPrice + "'";
        objArray37[85] = (object) str36;
        objArray1[86] = (object) ", [SuitId] = ";
        object[] objArray38 = objArray1;
        int suitId = this.SuitId;
        string str37 = "'" + (object) this.SuitId + "'";
        objArray38[87] = (object) str37;
        objArray1[88] = (object) ", [Description] = ";
        objArray1[89] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[90] = (object) ", [AddTime] = ";
        object[] objArray39 = objArray1;
        DateTime addTime = this.AddTime;
        string str38 = "'" + this.AddTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        objArray39[91] = (object) str38;
        objArray1[92] = (object) " WHERE TemplateID = '";
        objArray1[93] = (object) this.m_iOldTemplateID;
        objArray1[94] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int templateId = this.TemplateID;
        return "DELETE FROM [Shop_Goods] WHERE 1=1  AND [TemplateID] = " + ("'" + (object) this.TemplateID + "'");
      }
    }
  }
}
