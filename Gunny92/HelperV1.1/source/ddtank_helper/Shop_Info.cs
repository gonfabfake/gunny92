// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Shop_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Shop_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private double m_dbID;
    private double m_dbShopID;
    private double m_dbGroupID;
    private double m_dbTemplateID;
    private double m_dbBuyType;
    private bool m_bIsContinue;
    private double m_dbIsBind;
    private double m_dbIsVouch;
    private double m_dbLabel;
    private double m_dbBeat;
    private double m_dbAUnit;
    private double m_dbAPrice1;
    private double m_dbAValue1;
    private double m_dbAPrice2;
    private double m_dbAValue2;
    private double m_dbAPrice3;
    private double m_dbAValue3;
    private double m_dbBUnit;
    private double m_dbBPrice1;
    private double m_dbBValue1;
    private double m_dbBPrice2;
    private double m_dbBValue2;
    private double m_dbBPrice3;
    private double m_dbBValue3;
    private double m_dbCUnit;
    private double m_dbCPrice1;
    private double m_dbCValue1;
    private double m_dbCPrice2;
    private double m_dbCValue2;
    private double m_dbCPrice3;
    private double m_dbSort;
    private double m_dbCValue3;
    private bool m_bIsCheap;
    private double m_dbLimitCount;
    private DateTime m_dteStartDate;
    private DateTime m_dteEndDate;
    private bool m_bCanBuy;
    private double m_dbOldID;

    public string Message => this.m_strMessage;

    public bool ExistInDatabase => this.m_bExistInDataBase;

    public double ID
    {
      get => this.m_dbID;
      set => this.m_dbID = value;
    }

    public double ShopID
    {
      get => this.m_dbShopID;
      set => this.m_dbShopID = value;
    }

    public double GroupID
    {
      get => this.m_dbGroupID;
      set => this.m_dbGroupID = value;
    }

    public double TemplateID
    {
      get => this.m_dbTemplateID;
      set => this.m_dbTemplateID = value;
    }

    public double BuyType
    {
      get => this.m_dbBuyType;
      set => this.m_dbBuyType = value;
    }

    public bool IsContinue
    {
      get => this.m_bIsContinue;
      set => this.m_bIsContinue = value;
    }

    public double IsBind
    {
      get => this.m_dbIsBind;
      set => this.m_dbIsBind = value;
    }

    public double IsVouch
    {
      get => this.m_dbIsVouch;
      set => this.m_dbIsVouch = value;
    }

    public double Label
    {
      get => this.m_dbLabel;
      set => this.m_dbLabel = value;
    }

    public double Beat
    {
      get => this.m_dbBeat;
      set => this.m_dbBeat = value;
    }

    public double AUnit
    {
      get => this.m_dbAUnit;
      set => this.m_dbAUnit = value;
    }

    public double APrice1
    {
      get => this.m_dbAPrice1;
      set => this.m_dbAPrice1 = value;
    }

    public double AValue1
    {
      get => this.m_dbAValue1;
      set => this.m_dbAValue1 = value;
    }

    public double APrice2
    {
      get => this.m_dbAPrice2;
      set => this.m_dbAPrice2 = value;
    }

    public double AValue2
    {
      get => this.m_dbAValue2;
      set => this.m_dbAValue2 = value;
    }

    public double APrice3
    {
      get => this.m_dbAPrice3;
      set => this.m_dbAPrice3 = value;
    }

    public double AValue3
    {
      get => this.m_dbAValue3;
      set => this.m_dbAValue3 = value;
    }

    public double BUnit
    {
      get => this.m_dbBUnit;
      set => this.m_dbBUnit = value;
    }

    public double BPrice1
    {
      get => this.m_dbBPrice1;
      set => this.m_dbBPrice1 = value;
    }

    public double BValue1
    {
      get => this.m_dbBValue1;
      set => this.m_dbBValue1 = value;
    }

    public double BPrice2
    {
      get => this.m_dbBPrice2;
      set => this.m_dbBPrice2 = value;
    }

    public double BValue2
    {
      get => this.m_dbBValue2;
      set => this.m_dbBValue2 = value;
    }

    public double BPrice3
    {
      get => this.m_dbBPrice3;
      set => this.m_dbBPrice3 = value;
    }

    public double BValue3
    {
      get => this.m_dbBValue3;
      set => this.m_dbBValue3 = value;
    }

    public double CUnit
    {
      get => this.m_dbCUnit;
      set => this.m_dbCUnit = value;
    }

    public double CPrice1
    {
      get => this.m_dbCPrice1;
      set => this.m_dbCPrice1 = value;
    }

    public double CValue1
    {
      get => this.m_dbCValue1;
      set => this.m_dbCValue1 = value;
    }

    public double CPrice2
    {
      get => this.m_dbCPrice2;
      set => this.m_dbCPrice2 = value;
    }

    public double CValue2
    {
      get => this.m_dbCValue2;
      set => this.m_dbCValue2 = value;
    }

    public double CPrice3
    {
      get => this.m_dbCPrice3;
      set => this.m_dbCPrice3 = value;
    }

    public double Sort
    {
      get => this.m_dbSort;
      set => this.m_dbSort = value;
    }

    public double CValue3
    {
      get => this.m_dbCValue3;
      set => this.m_dbCValue3 = value;
    }

    public bool IsCheap
    {
      get => this.m_bIsCheap;
      set => this.m_bIsCheap = value;
    }

    public double LimitCount
    {
      get => this.m_dbLimitCount;
      set => this.m_dbLimitCount = value;
    }

    public DateTime StartDate
    {
      get => this.m_dteStartDate;
      set => this.m_dteStartDate = value;
    }

    public DateTime EndDate
    {
      get => this.m_dteEndDate;
      set => this.m_dteEndDate = value;
    }

    public bool CanBuy
    {
      get => this.m_bCanBuy;
      set => this.m_bCanBuy = value;
    }

    public Shop_Info()
    {
    }

    public Shop_Info(double _ID)
    {
      string cmdText = "SELECT * FROM [Shop] WHERE 1=1 AND ID=@ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Float).Value = (object) _ID;
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.HasRows)
        {
          this.m_bExistInDataBase = true;
          sqlDataReader.Read();
          if (sqlDataReader[nameof (ID)].GetType().Name != "DBNull")
            this.m_dbID = (double) sqlDataReader[nameof (ID)];
          if (sqlDataReader[nameof (ShopID)].GetType().Name != "DBNull")
            this.m_dbShopID = (double) sqlDataReader[nameof (ShopID)];
          if (sqlDataReader[nameof (GroupID)].GetType().Name != "DBNull")
            this.m_dbGroupID = (double) sqlDataReader[nameof (GroupID)];
          if (sqlDataReader[nameof (TemplateID)].GetType().Name != "DBNull")
            this.m_dbTemplateID = (double) sqlDataReader[nameof (TemplateID)];
          if (sqlDataReader[nameof (BuyType)].GetType().Name != "DBNull")
            this.m_dbBuyType = (double) sqlDataReader[nameof (BuyType)];
          if (sqlDataReader[nameof (IsContinue)].GetType().Name != "DBNull")
            this.m_bIsContinue = (bool) sqlDataReader[nameof (IsContinue)];
          if (sqlDataReader[nameof (IsBind)].GetType().Name != "DBNull")
            this.m_dbIsBind = (double) sqlDataReader[nameof (IsBind)];
          if (sqlDataReader[nameof (IsVouch)].GetType().Name != "DBNull")
            this.m_dbIsVouch = (double) sqlDataReader[nameof (IsVouch)];
          if (sqlDataReader[nameof (Label)].GetType().Name != "DBNull")
            this.m_dbLabel = (double) sqlDataReader[nameof (Label)];
          if (sqlDataReader[nameof (Beat)].GetType().Name != "DBNull")
            this.m_dbBeat = (double) sqlDataReader[nameof (Beat)];
          if (sqlDataReader[nameof (AUnit)].GetType().Name != "DBNull")
            this.m_dbAUnit = (double) sqlDataReader[nameof (AUnit)];
          if (sqlDataReader[nameof (APrice1)].GetType().Name != "DBNull")
            this.m_dbAPrice1 = (double) sqlDataReader[nameof (APrice1)];
          if (sqlDataReader[nameof (AValue1)].GetType().Name != "DBNull")
            this.m_dbAValue1 = (double) sqlDataReader[nameof (AValue1)];
          if (sqlDataReader[nameof (APrice2)].GetType().Name != "DBNull")
            this.m_dbAPrice2 = (double) sqlDataReader[nameof (APrice2)];
          if (sqlDataReader[nameof (AValue2)].GetType().Name != "DBNull")
            this.m_dbAValue2 = (double) sqlDataReader[nameof (AValue2)];
          if (sqlDataReader[nameof (APrice3)].GetType().Name != "DBNull")
            this.m_dbAPrice3 = (double) sqlDataReader[nameof (APrice3)];
          if (sqlDataReader[nameof (AValue3)].GetType().Name != "DBNull")
            this.m_dbAValue3 = (double) sqlDataReader[nameof (AValue3)];
          if (sqlDataReader[nameof (BUnit)].GetType().Name != "DBNull")
            this.m_dbBUnit = (double) sqlDataReader[nameof (BUnit)];
          if (sqlDataReader[nameof (BPrice1)].GetType().Name != "DBNull")
            this.m_dbBPrice1 = (double) sqlDataReader[nameof (BPrice1)];
          if (sqlDataReader[nameof (BValue1)].GetType().Name != "DBNull")
            this.m_dbBValue1 = (double) sqlDataReader[nameof (BValue1)];
          if (sqlDataReader[nameof (BPrice2)].GetType().Name != "DBNull")
            this.m_dbBPrice2 = (double) sqlDataReader[nameof (BPrice2)];
          if (sqlDataReader[nameof (BValue2)].GetType().Name != "DBNull")
            this.m_dbBValue2 = (double) sqlDataReader[nameof (BValue2)];
          if (sqlDataReader[nameof (BPrice3)].GetType().Name != "DBNull")
            this.m_dbBPrice3 = (double) sqlDataReader[nameof (BPrice3)];
          if (sqlDataReader[nameof (BValue3)].GetType().Name != "DBNull")
            this.m_dbBValue3 = (double) sqlDataReader[nameof (BValue3)];
          if (sqlDataReader[nameof (CUnit)].GetType().Name != "DBNull")
            this.m_dbCUnit = (double) sqlDataReader[nameof (CUnit)];
          if (sqlDataReader[nameof (CPrice1)].GetType().Name != "DBNull")
            this.m_dbCPrice1 = (double) sqlDataReader[nameof (CPrice1)];
          if (sqlDataReader[nameof (CValue1)].GetType().Name != "DBNull")
            this.m_dbCValue1 = (double) sqlDataReader[nameof (CValue1)];
          if (sqlDataReader[nameof (CPrice2)].GetType().Name != "DBNull")
            this.m_dbCPrice2 = (double) sqlDataReader[nameof (CPrice2)];
          if (sqlDataReader[nameof (CValue2)].GetType().Name != "DBNull")
            this.m_dbCValue2 = (double) sqlDataReader[nameof (CValue2)];
          if (sqlDataReader[nameof (CPrice3)].GetType().Name != "DBNull")
            this.m_dbCPrice3 = (double) sqlDataReader[nameof (CPrice3)];
          if (sqlDataReader[nameof (Sort)].GetType().Name != "DBNull")
            this.m_dbSort = (double) sqlDataReader[nameof (Sort)];
          if (sqlDataReader[nameof (CValue3)].GetType().Name != "DBNull")
            this.m_dbCValue3 = (double) sqlDataReader[nameof (CValue3)];
          if (sqlDataReader[nameof (IsCheap)].GetType().Name != "DBNull")
            this.m_bIsCheap = (bool) sqlDataReader[nameof (IsCheap)];
          if (sqlDataReader[nameof (LimitCount)].GetType().Name != "DBNull")
            this.m_dbLimitCount = (double) sqlDataReader[nameof (LimitCount)];
          if (sqlDataReader[nameof (StartDate)].GetType().Name != "DBNull")
            this.m_dteStartDate = (DateTime) sqlDataReader[nameof (StartDate)];
          if (sqlDataReader[nameof (EndDate)].GetType().Name != "DBNull")
            this.m_dteEndDate = (DateTime) sqlDataReader[nameof (EndDate)];
          if (sqlDataReader[nameof (CanBuy)].GetType().Name != "DBNull")
            this.m_bCanBuy = (bool) sqlDataReader[nameof (CanBuy)];
          this.m_dbOldID = this.m_dbID;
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
      string cmdText = "INSERT INTO [Shop] ([ID],[ShopID],[GroupID],[TemplateID],[BuyType],[IsContinue],[IsBind],[IsVouch],[Label],[Beat],[AUnit],[APrice1],[AValue1],[APrice2],[AValue2],[APrice3],[AValue3],[BUnit],[BPrice1],[BValue1],[BPrice2],[BValue2],[BPrice3],[BValue3],[CUnit],[CPrice1],[CValue1],[CPrice2],[CValue2],[CPrice3],[Sort],[CValue3],[IsCheap],[LimitCount],[StartDate],[EndDate],[CanBuy])  VALUES (@ID, @ShopID, @GroupID, @TemplateID, @BuyType, @IsContinue, @IsBind, @IsVouch, @Label, @Beat, @AUnit, @APrice1, @AValue1, @APrice2, @AValue2, @APrice3, @AValue3, @BUnit, @BPrice1, @BValue1, @BPrice2, @BValue2, @BPrice3, @BValue3, @CUnit, @CPrice1, @CValue1, @CPrice2, @CValue2, @CPrice3, @Sort, @CValue3, @IsCheap, @LimitCount, @StartDate, @EndDate, @CanBuy);";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Float).Value = (object) this.m_dbID;
        sqlCommand.Parameters.Add("@ShopID", SqlDbType.Float).Value = (object) this.m_dbShopID;
        sqlCommand.Parameters.Add("@GroupID", SqlDbType.Float).Value = (object) this.m_dbGroupID;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Float).Value = (object) this.m_dbTemplateID;
        sqlCommand.Parameters.Add("@BuyType", SqlDbType.Float).Value = (object) this.m_dbBuyType;
        sqlCommand.Parameters.Add("@IsContinue", SqlDbType.Bit).Value = (object) this.m_bIsContinue;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Float).Value = (object) this.m_dbIsBind;
        sqlCommand.Parameters.Add("@IsVouch", SqlDbType.Float).Value = (object) this.m_dbIsVouch;
        sqlCommand.Parameters.Add("@Label", SqlDbType.Float).Value = (object) this.m_dbLabel;
        sqlCommand.Parameters.Add("@Beat", SqlDbType.Float).Value = (object) this.m_dbBeat;
        sqlCommand.Parameters.Add("@AUnit", SqlDbType.Float).Value = (object) this.m_dbAUnit;
        sqlCommand.Parameters.Add("@APrice1", SqlDbType.Float).Value = (object) this.m_dbAPrice1;
        sqlCommand.Parameters.Add("@AValue1", SqlDbType.Float).Value = (object) this.m_dbAValue1;
        sqlCommand.Parameters.Add("@APrice2", SqlDbType.Float).Value = (object) this.m_dbAPrice2;
        sqlCommand.Parameters.Add("@AValue2", SqlDbType.Float).Value = (object) this.m_dbAValue2;
        sqlCommand.Parameters.Add("@APrice3", SqlDbType.Float).Value = (object) this.m_dbAPrice3;
        sqlCommand.Parameters.Add("@AValue3", SqlDbType.Float).Value = (object) this.m_dbAValue3;
        sqlCommand.Parameters.Add("@BUnit", SqlDbType.Float).Value = (object) this.m_dbBUnit;
        sqlCommand.Parameters.Add("@BPrice1", SqlDbType.Float).Value = (object) this.m_dbBPrice1;
        sqlCommand.Parameters.Add("@BValue1", SqlDbType.Float).Value = (object) this.m_dbBValue1;
        sqlCommand.Parameters.Add("@BPrice2", SqlDbType.Float).Value = (object) this.m_dbBPrice2;
        sqlCommand.Parameters.Add("@BValue2", SqlDbType.Float).Value = (object) this.m_dbBValue2;
        sqlCommand.Parameters.Add("@BPrice3", SqlDbType.Float).Value = (object) this.m_dbBPrice3;
        sqlCommand.Parameters.Add("@BValue3", SqlDbType.Float).Value = (object) this.m_dbBValue3;
        sqlCommand.Parameters.Add("@CUnit", SqlDbType.Float).Value = (object) this.m_dbCUnit;
        sqlCommand.Parameters.Add("@CPrice1", SqlDbType.Float).Value = (object) this.m_dbCPrice1;
        sqlCommand.Parameters.Add("@CValue1", SqlDbType.Float).Value = (object) this.m_dbCValue1;
        sqlCommand.Parameters.Add("@CPrice2", SqlDbType.Float).Value = (object) this.m_dbCPrice2;
        sqlCommand.Parameters.Add("@CValue2", SqlDbType.Float).Value = (object) this.m_dbCValue2;
        sqlCommand.Parameters.Add("@CPrice3", SqlDbType.Float).Value = (object) this.m_dbCPrice3;
        sqlCommand.Parameters.Add("@Sort", SqlDbType.Float).Value = (object) this.m_dbSort;
        sqlCommand.Parameters.Add("@CValue3", SqlDbType.Float).Value = (object) this.m_dbCValue3;
        sqlCommand.Parameters.Add("@IsCheap", SqlDbType.Bit).Value = (object) this.m_bIsCheap;
        sqlCommand.Parameters.Add("@LimitCount", SqlDbType.Float).Value = (object) this.m_dbLimitCount;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@CanBuy", SqlDbType.Bit).Value = (object) this.m_bCanBuy;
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
      string cmdText = "UPDATE [Shop] SET [ID] = @ID, [ShopID] = @ShopID, [GroupID] = @GroupID, [TemplateID] = @TemplateID, [BuyType] = @BuyType, [IsContinue] = @IsContinue, [IsBind] = @IsBind, [IsVouch] = @IsVouch, [Label] = @Label, [Beat] = @Beat, [AUnit] = @AUnit, [APrice1] = @APrice1, [AValue1] = @AValue1, [APrice2] = @APrice2, [AValue2] = @AValue2, [APrice3] = @APrice3, [AValue3] = @AValue3, [BUnit] = @BUnit, [BPrice1] = @BPrice1, [BValue1] = @BValue1, [BPrice2] = @BPrice2, [BValue2] = @BValue2, [BPrice3] = @BPrice3, [BValue3] = @BValue3, [CUnit] = @CUnit, [CPrice1] = @CPrice1, [CValue1] = @CValue1, [CPrice2] = @CPrice2, [CValue2] = @CValue2, [CPrice3] = @CPrice3, [Sort] = @Sort, [CValue3] = @CValue3, [IsCheap] = @IsCheap, [LimitCount] = @LimitCount, [StartDate] = @StartDate, [EndDate] = @EndDate  WHERE ID = @OldID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Float).Value = (object) this.m_dbID;
        sqlCommand.Parameters.Add("@ShopID", SqlDbType.Float).Value = (object) this.m_dbShopID;
        sqlCommand.Parameters.Add("@GroupID", SqlDbType.Float).Value = (object) this.m_dbGroupID;
        sqlCommand.Parameters.Add("@TemplateID", SqlDbType.Float).Value = (object) this.m_dbTemplateID;
        sqlCommand.Parameters.Add("@BuyType", SqlDbType.Float).Value = (object) this.m_dbBuyType;
        sqlCommand.Parameters.Add("@IsContinue", SqlDbType.Bit).Value = (object) this.m_bIsContinue;
        sqlCommand.Parameters.Add("@IsBind", SqlDbType.Float).Value = (object) this.m_dbIsBind;
        sqlCommand.Parameters.Add("@IsVouch", SqlDbType.Float).Value = (object) this.m_dbIsVouch;
        sqlCommand.Parameters.Add("@Label", SqlDbType.Float).Value = (object) this.m_dbLabel;
        sqlCommand.Parameters.Add("@Beat", SqlDbType.Float).Value = (object) this.m_dbBeat;
        sqlCommand.Parameters.Add("@AUnit", SqlDbType.Float).Value = (object) this.m_dbAUnit;
        sqlCommand.Parameters.Add("@APrice1", SqlDbType.Float).Value = (object) this.m_dbAPrice1;
        sqlCommand.Parameters.Add("@AValue1", SqlDbType.Float).Value = (object) this.m_dbAValue1;
        sqlCommand.Parameters.Add("@APrice2", SqlDbType.Float).Value = (object) this.m_dbAPrice2;
        sqlCommand.Parameters.Add("@AValue2", SqlDbType.Float).Value = (object) this.m_dbAValue2;
        sqlCommand.Parameters.Add("@APrice3", SqlDbType.Float).Value = (object) this.m_dbAPrice3;
        sqlCommand.Parameters.Add("@AValue3", SqlDbType.Float).Value = (object) this.m_dbAValue3;
        sqlCommand.Parameters.Add("@BUnit", SqlDbType.Float).Value = (object) this.m_dbBUnit;
        sqlCommand.Parameters.Add("@BPrice1", SqlDbType.Float).Value = (object) this.m_dbBPrice1;
        sqlCommand.Parameters.Add("@BValue1", SqlDbType.Float).Value = (object) this.m_dbBValue1;
        sqlCommand.Parameters.Add("@BPrice2", SqlDbType.Float).Value = (object) this.m_dbBPrice2;
        sqlCommand.Parameters.Add("@BValue2", SqlDbType.Float).Value = (object) this.m_dbBValue2;
        sqlCommand.Parameters.Add("@BPrice3", SqlDbType.Float).Value = (object) this.m_dbBPrice3;
        sqlCommand.Parameters.Add("@BValue3", SqlDbType.Float).Value = (object) this.m_dbBValue3;
        sqlCommand.Parameters.Add("@CUnit", SqlDbType.Float).Value = (object) this.m_dbCUnit;
        sqlCommand.Parameters.Add("@CPrice1", SqlDbType.Float).Value = (object) this.m_dbCPrice1;
        sqlCommand.Parameters.Add("@CValue1", SqlDbType.Float).Value = (object) this.m_dbCValue1;
        sqlCommand.Parameters.Add("@CPrice2", SqlDbType.Float).Value = (object) this.m_dbCPrice2;
        sqlCommand.Parameters.Add("@CValue2", SqlDbType.Float).Value = (object) this.m_dbCValue2;
        sqlCommand.Parameters.Add("@CPrice3", SqlDbType.Float).Value = (object) this.m_dbCPrice3;
        sqlCommand.Parameters.Add("@Sort", SqlDbType.Float).Value = (object) this.m_dbSort;
        sqlCommand.Parameters.Add("@CValue3", SqlDbType.Float).Value = (object) this.m_dbCValue3;
        sqlCommand.Parameters.Add("@IsCheap", SqlDbType.Bit).Value = (object) this.m_bIsCheap;
        sqlCommand.Parameters.Add("@LimitCount", SqlDbType.Float).Value = (object) this.m_dbLimitCount;
        if (this.m_dteStartDate != new DateTime())
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) this.m_dteStartDate;
        else
          sqlCommand.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        if (this.m_dteEndDate != new DateTime())
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) this.m_dteEndDate;
        else
          sqlCommand.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Float).Value = (object) this.m_dbOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_12;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_12;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_12:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Shop] WHERE 1=1  AND [ID] = @ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Float).Value = (object) this.m_dbID;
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
        string[] strArray1 = new string[75];
        strArray1[0] = "INSERT INTO [Shop] ([ID],[ShopID],[GroupID],[TemplateID],[BuyType],[IsContinue],[IsBind],[IsVouch],[Label],[Beat],[AUnit],[APrice1],[AValue1],[APrice2],[AValue2],[APrice3],[AValue3],[BUnit],[BPrice1],[BValue1],[BPrice2],[BValue2],[BPrice3],[BValue3],[CUnit],[CPrice1],[CValue1],[CPrice2],[CValue2],[CPrice3],[Sort],[CValue3],[IsCheap],[LimitCount],[StartDate],[EndDate],[CanBuy])  VALUES (";
        string[] strArray2 = strArray1;
        double id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        string[] strArray3 = strArray1;
        double shopId = this.ShopID;
        string str2 = "'" + (object) this.ShopID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", ";
        string[] strArray4 = strArray1;
        double groupId = this.GroupID;
        string str3 = "'" + (object) this.GroupID + "'";
        strArray4[5] = str3;
        strArray1[6] = ", ";
        string[] strArray5 = strArray1;
        double templateId = this.TemplateID;
        string str4 = "'" + (object) this.TemplateID + "'";
        strArray5[7] = str4;
        strArray1[8] = ", ";
        string[] strArray6 = strArray1;
        double buyType = this.BuyType;
        string str5 = "'" + (object) this.BuyType + "'";
        strArray6[9] = str5;
        strArray1[10] = ", ";
        string[] strArray7 = strArray1;
        int num1 = this.IsContinue ? 1 : 0;
        string str6 = "N'" + (object) (this.IsContinue ? 1 : 0) + "'";
        strArray7[11] = str6;
        strArray1[12] = ", ";
        string[] strArray8 = strArray1;
        double isBind = this.IsBind;
        string str7 = "'" + (object) this.IsBind + "'";
        strArray8[13] = str7;
        strArray1[14] = ", ";
        string[] strArray9 = strArray1;
        double isVouch = this.IsVouch;
        string str8 = "'" + (object) this.IsVouch + "'";
        strArray9[15] = str8;
        strArray1[16] = ", ";
        string[] strArray10 = strArray1;
        double label = this.Label;
        string str9 = "'" + (object) this.Label + "'";
        strArray10[17] = str9;
        strArray1[18] = ", ";
        string[] strArray11 = strArray1;
        double beat = this.Beat;
        string str10 = "'" + (object) this.Beat + "'";
        strArray11[19] = str10;
        strArray1[20] = ", ";
        string[] strArray12 = strArray1;
        double aunit = this.AUnit;
        string str11 = "'" + (object) this.AUnit + "'";
        strArray12[21] = str11;
        strArray1[22] = ", ";
        string[] strArray13 = strArray1;
        double aprice1 = this.APrice1;
        string str12 = "'" + (object) this.APrice1 + "'";
        strArray13[23] = str12;
        strArray1[24] = ", ";
        string[] strArray14 = strArray1;
        double avalue1 = this.AValue1;
        string str13 = "'" + (object) this.AValue1 + "'";
        strArray14[25] = str13;
        strArray1[26] = ", ";
        string[] strArray15 = strArray1;
        double aprice2 = this.APrice2;
        string str14 = "'" + (object) this.APrice2 + "'";
        strArray15[27] = str14;
        strArray1[28] = ", ";
        string[] strArray16 = strArray1;
        double avalue2 = this.AValue2;
        string str15 = "'" + (object) this.AValue2 + "'";
        strArray16[29] = str15;
        strArray1[30] = ", ";
        string[] strArray17 = strArray1;
        double aprice3 = this.APrice3;
        string str16 = "'" + (object) this.APrice3 + "'";
        strArray17[31] = str16;
        strArray1[32] = ", ";
        string[] strArray18 = strArray1;
        double avalue3 = this.AValue3;
        string str17 = "'" + (object) this.AValue3 + "'";
        strArray18[33] = str17;
        strArray1[34] = ", ";
        string[] strArray19 = strArray1;
        double bunit = this.BUnit;
        string str18 = "'" + (object) this.BUnit + "'";
        strArray19[35] = str18;
        strArray1[36] = ", ";
        string[] strArray20 = strArray1;
        double bprice1 = this.BPrice1;
        string str19 = "'" + (object) this.BPrice1 + "'";
        strArray20[37] = str19;
        strArray1[38] = ", ";
        string[] strArray21 = strArray1;
        double bvalue1 = this.BValue1;
        string str20 = "'" + (object) this.BValue1 + "'";
        strArray21[39] = str20;
        strArray1[40] = ", ";
        string[] strArray22 = strArray1;
        double bprice2 = this.BPrice2;
        string str21 = "'" + (object) this.BPrice2 + "'";
        strArray22[41] = str21;
        strArray1[42] = ", ";
        string[] strArray23 = strArray1;
        double bvalue2 = this.BValue2;
        string str22 = "'" + (object) this.BValue2 + "'";
        strArray23[43] = str22;
        strArray1[44] = ", ";
        string[] strArray24 = strArray1;
        double bprice3 = this.BPrice3;
        string str23 = "'" + (object) this.BPrice3 + "'";
        strArray24[45] = str23;
        strArray1[46] = ", ";
        string[] strArray25 = strArray1;
        double bvalue3 = this.BValue3;
        string str24 = "'" + (object) this.BValue3 + "'";
        strArray25[47] = str24;
        strArray1[48] = ", ";
        string[] strArray26 = strArray1;
        double cunit = this.CUnit;
        string str25 = "'" + (object) this.CUnit + "'";
        strArray26[49] = str25;
        strArray1[50] = ", ";
        string[] strArray27 = strArray1;
        double cprice1 = this.CPrice1;
        string str26 = "'" + (object) this.CPrice1 + "'";
        strArray27[51] = str26;
        strArray1[52] = ", ";
        string[] strArray28 = strArray1;
        double cvalue1 = this.CValue1;
        string str27 = "'" + (object) this.CValue1 + "'";
        strArray28[53] = str27;
        strArray1[54] = ", ";
        string[] strArray29 = strArray1;
        double cprice2 = this.CPrice2;
        string str28 = "'" + (object) this.CPrice2 + "'";
        strArray29[55] = str28;
        strArray1[56] = ", ";
        string[] strArray30 = strArray1;
        double cvalue2 = this.CValue2;
        string str29 = "'" + (object) this.CValue2 + "'";
        strArray30[57] = str29;
        strArray1[58] = ", ";
        string[] strArray31 = strArray1;
        double cprice3 = this.CPrice3;
        string str30 = "'" + (object) this.CPrice3 + "'";
        strArray31[59] = str30;
        strArray1[60] = ", ";
        string[] strArray32 = strArray1;
        double sort = this.Sort;
        string str31 = "'" + (object) this.Sort + "'";
        strArray32[61] = str31;
        strArray1[62] = ", ";
        string[] strArray33 = strArray1;
        double cvalue3 = this.CValue3;
        string str32 = "'" + (object) this.CValue3 + "'";
        strArray33[63] = str32;
        strArray1[64] = ", ";
        string[] strArray34 = strArray1;
        int num2 = this.IsCheap ? 1 : 0;
        string str33 = "N'" + (object) (this.IsCheap ? 1 : 0) + "'";
        strArray34[65] = str33;
        strArray1[66] = ", ";
        string[] strArray35 = strArray1;
        double limitCount = this.LimitCount;
        string str34 = "'" + (object) this.LimitCount + "'";
        strArray35[67] = str34;
        strArray1[68] = ", ";
        string[] strArray36 = strArray1;
        DateTime startDate = this.StartDate;
        string str35 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray36[69] = str35;
        strArray1[70] = ", ";
        string[] strArray37 = strArray1;
        DateTime endDate = this.EndDate;
        string str36 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray37[71] = str36;
        strArray1[72] = ", ";
        string[] strArray38 = strArray1;
        int num3 = this.CanBuy ? 1 : 0;
        string str37 = "N'" + (object) (this.CanBuy ? 1 : 0) + "'";
        strArray38[73] = str37;
        strArray1[74] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        string[] strArray1 = new string[76];
        strArray1[0] = "UPDATE [Shop] SET [ID] = ";
        string[] strArray2 = strArray1;
        double id1 = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", [ShopID] = ";
        string[] strArray3 = strArray1;
        double shopId = this.ShopID;
        string str2 = "'" + (object) this.ShopID + "'";
        strArray3[3] = str2;
        strArray1[4] = ", [GroupID] = ";
        string[] strArray4 = strArray1;
        double groupId = this.GroupID;
        string str3 = "'" + (object) this.GroupID + "'";
        strArray4[5] = str3;
        strArray1[6] = ", [TemplateID] = ";
        string[] strArray5 = strArray1;
        double templateId = this.TemplateID;
        string str4 = "'" + (object) this.TemplateID + "'";
        strArray5[7] = str4;
        strArray1[8] = ", [BuyType] = ";
        string[] strArray6 = strArray1;
        double buyType = this.BuyType;
        string str5 = "'" + (object) this.BuyType + "'";
        strArray6[9] = str5;
        strArray1[10] = ", [IsContinue] = ";
        string[] strArray7 = strArray1;
        int num1 = this.IsContinue ? 1 : 0;
        string str6 = "N'" + (object) (this.IsContinue ? 1 : 0) + "'";
        strArray7[11] = str6;
        strArray1[12] = ", [IsBind] = ";
        string[] strArray8 = strArray1;
        double isBind = this.IsBind;
        string str7 = "'" + (object) this.IsBind + "'";
        strArray8[13] = str7;
        strArray1[14] = ", [IsVouch] = ";
        string[] strArray9 = strArray1;
        double isVouch = this.IsVouch;
        string str8 = "'" + (object) this.IsVouch + "'";
        strArray9[15] = str8;
        strArray1[16] = ", [Label] = ";
        string[] strArray10 = strArray1;
        double label = this.Label;
        string str9 = "'" + (object) this.Label + "'";
        strArray10[17] = str9;
        strArray1[18] = ", [Beat] = ";
        string[] strArray11 = strArray1;
        double beat = this.Beat;
        string str10 = "'" + (object) this.Beat + "'";
        strArray11[19] = str10;
        strArray1[20] = ", [AUnit] = ";
        string[] strArray12 = strArray1;
        double aunit = this.AUnit;
        string str11 = "'" + (object) this.AUnit + "'";
        strArray12[21] = str11;
        strArray1[22] = ", [APrice1] = ";
        string[] strArray13 = strArray1;
        double aprice1 = this.APrice1;
        string str12 = "'" + (object) this.APrice1 + "'";
        strArray13[23] = str12;
        strArray1[24] = ", [AValue1] = ";
        string[] strArray14 = strArray1;
        double avalue1 = this.AValue1;
        string str13 = "'" + (object) this.AValue1 + "'";
        strArray14[25] = str13;
        strArray1[26] = ", [APrice2] = ";
        string[] strArray15 = strArray1;
        double aprice2 = this.APrice2;
        string str14 = "'" + (object) this.APrice2 + "'";
        strArray15[27] = str14;
        strArray1[28] = ", [AValue2] = ";
        string[] strArray16 = strArray1;
        double avalue2 = this.AValue2;
        string str15 = "'" + (object) this.AValue2 + "'";
        strArray16[29] = str15;
        strArray1[30] = ", [APrice3] = ";
        string[] strArray17 = strArray1;
        double aprice3 = this.APrice3;
        string str16 = "'" + (object) this.APrice3 + "'";
        strArray17[31] = str16;
        strArray1[32] = ", [AValue3] = ";
        string[] strArray18 = strArray1;
        double avalue3 = this.AValue3;
        string str17 = "'" + (object) this.AValue3 + "'";
        strArray18[33] = str17;
        strArray1[34] = ", [BUnit] = ";
        string[] strArray19 = strArray1;
        double bunit = this.BUnit;
        string str18 = "'" + (object) this.BUnit + "'";
        strArray19[35] = str18;
        strArray1[36] = ", [BPrice1] = ";
        string[] strArray20 = strArray1;
        double bprice1 = this.BPrice1;
        string str19 = "'" + (object) this.BPrice1 + "'";
        strArray20[37] = str19;
        strArray1[38] = ", [BValue1] = ";
        string[] strArray21 = strArray1;
        double bvalue1 = this.BValue1;
        string str20 = "'" + (object) this.BValue1 + "'";
        strArray21[39] = str20;
        strArray1[40] = ", [BPrice2] = ";
        string[] strArray22 = strArray1;
        double bprice2 = this.BPrice2;
        string str21 = "'" + (object) this.BPrice2 + "'";
        strArray22[41] = str21;
        strArray1[42] = ", [BValue2] = ";
        string[] strArray23 = strArray1;
        double bvalue2 = this.BValue2;
        string str22 = "'" + (object) this.BValue2 + "'";
        strArray23[43] = str22;
        strArray1[44] = ", [BPrice3] = ";
        string[] strArray24 = strArray1;
        double bprice3 = this.BPrice3;
        string str23 = "'" + (object) this.BPrice3 + "'";
        strArray24[45] = str23;
        strArray1[46] = ", [BValue3] = ";
        string[] strArray25 = strArray1;
        double bvalue3 = this.BValue3;
        string str24 = "'" + (object) this.BValue3 + "'";
        strArray25[47] = str24;
        strArray1[48] = ", [CUnit] = ";
        string[] strArray26 = strArray1;
        double cunit = this.CUnit;
        string str25 = "'" + (object) this.CUnit + "'";
        strArray26[49] = str25;
        strArray1[50] = ", [CPrice1] = ";
        string[] strArray27 = strArray1;
        double cprice1 = this.CPrice1;
        string str26 = "'" + (object) this.CPrice1 + "'";
        strArray27[51] = str26;
        strArray1[52] = ", [CValue1] = ";
        string[] strArray28 = strArray1;
        double cvalue1 = this.CValue1;
        string str27 = "'" + (object) this.CValue1 + "'";
        strArray28[53] = str27;
        strArray1[54] = ", [CPrice2] = ";
        string[] strArray29 = strArray1;
        double cprice2 = this.CPrice2;
        string str28 = "'" + (object) this.CPrice2 + "'";
        strArray29[55] = str28;
        strArray1[56] = ", [CValue2] = ";
        string[] strArray30 = strArray1;
        double cvalue2 = this.CValue2;
        string str29 = "'" + (object) this.CValue2 + "'";
        strArray30[57] = str29;
        strArray1[58] = ", [CPrice3] = ";
        string[] strArray31 = strArray1;
        double cprice3 = this.CPrice3;
        string str30 = "'" + (object) this.CPrice3 + "'";
        strArray31[59] = str30;
        strArray1[60] = ", [Sort] = ";
        string[] strArray32 = strArray1;
        double sort = this.Sort;
        string str31 = "'" + (object) this.Sort + "'";
        strArray32[61] = str31;
        strArray1[62] = ", [CValue3] = ";
        string[] strArray33 = strArray1;
        double cvalue3 = this.CValue3;
        string str32 = "'" + (object) this.CValue3 + "'";
        strArray33[63] = str32;
        strArray1[64] = ", [IsCheap] = ";
        string[] strArray34 = strArray1;
        int num2 = this.IsCheap ? 1 : 0;
        string str33 = "N'" + (object) (this.IsCheap ? 1 : 0) + "'";
        strArray34[65] = str33;
        strArray1[66] = ", [LimitCount] = ";
        string[] strArray35 = strArray1;
        double limitCount = this.LimitCount;
        string str34 = "'" + (object) this.LimitCount + "'";
        strArray35[67] = str34;
        strArray1[68] = ", [StartDate] = ";
        string[] strArray36 = strArray1;
        DateTime startDate = this.StartDate;
        string str35 = "'" + this.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray36[69] = str35;
        strArray1[70] = ", [EndDate] = ";
        string[] strArray37 = strArray1;
        DateTime endDate = this.EndDate;
        string str36 = "'" + this.EndDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
        strArray37[71] = str36;
        strArray1[72] = ", [CanBuy] = ";
        string[] strArray38 = strArray1;
        int num3 = this.CanBuy ? 1 : 0;
        string str37 = "N'" + (object) (this.CanBuy ? 1 : 0) + "'";
        strArray38[73] = str37;
        strArray1[74] = " WHERE ID = ";
        string[] strArray39 = strArray1;
        double id2 = this.ID;
        string str38 = "'" + (object) this.ID + "'";
        strArray39[75] = str38;
        return string.Concat(strArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        double id = this.ID;
        return "DELETE FROM [Shop] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
