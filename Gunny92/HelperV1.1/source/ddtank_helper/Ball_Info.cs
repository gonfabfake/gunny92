// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Ball_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Ball_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private double m_dbPower;
    private int m_iRadii;
    private string m_strFlyingPartical;
    private string m_strBombPartical;
    private string m_strCrater;
    private int m_iAttackResponse;
    private bool m_bIsSpin;
    private int m_iMass;
    private double m_dbSpinVA;
    private int m_iSpinV;
    private int m_iAmount;
    private int m_iWind;
    private int m_iDragIndex;
    private int m_iWeight;
    private bool m_bShake;
    private string m_strShootSound;
    private string m_strBombSound;
    private int m_iDelay;
    private int m_iActionType;
    private bool m_bHasTunnel;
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

    public double Power
    {
      get => this.m_dbPower;
      set => this.m_dbPower = value;
    }

    public int Radii
    {
      get => this.m_iRadii;
      set => this.m_iRadii = value;
    }

    public string FlyingPartical
    {
      get => this.m_strFlyingPartical;
      set => this.m_strFlyingPartical = value;
    }

    public string BombPartical
    {
      get => this.m_strBombPartical;
      set => this.m_strBombPartical = value;
    }

    public string Crater
    {
      get => this.m_strCrater;
      set => this.m_strCrater = value;
    }

    public int AttackResponse
    {
      get => this.m_iAttackResponse;
      set => this.m_iAttackResponse = value;
    }

    public bool IsSpin
    {
      get => this.m_bIsSpin;
      set => this.m_bIsSpin = value;
    }

    public int Mass
    {
      get => this.m_iMass;
      set => this.m_iMass = value;
    }

    public double SpinVA
    {
      get => this.m_dbSpinVA;
      set => this.m_dbSpinVA = value;
    }

    public int SpinV
    {
      get => this.m_iSpinV;
      set => this.m_iSpinV = value;
    }

    public int Amount
    {
      get => this.m_iAmount;
      set => this.m_iAmount = value;
    }

    public int Wind
    {
      get => this.m_iWind;
      set => this.m_iWind = value;
    }

    public int DragIndex
    {
      get => this.m_iDragIndex;
      set => this.m_iDragIndex = value;
    }

    public int Weight
    {
      get => this.m_iWeight;
      set => this.m_iWeight = value;
    }

    public bool Shake
    {
      get => this.m_bShake;
      set => this.m_bShake = value;
    }

    public string ShootSound
    {
      get => this.m_strShootSound;
      set => this.m_strShootSound = value;
    }

    public string BombSound
    {
      get => this.m_strBombSound;
      set => this.m_strBombSound = value;
    }

    public int Delay
    {
      get => this.m_iDelay;
      set => this.m_iDelay = value;
    }

    public int ActionType
    {
      get => this.m_iActionType;
      set => this.m_iActionType = value;
    }

    public bool HasTunnel
    {
      get => this.m_bHasTunnel;
      set => this.m_bHasTunnel = value;
    }

    public Ball_Info()
    {
    }

    public Ball_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Ball] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (Power)].GetType().Name != "DBNull")
            this.m_dbPower = (double) sqlDataReader[nameof (Power)];
          if (sqlDataReader[nameof (Radii)].GetType().Name != "DBNull")
            this.m_iRadii = Convert.ToInt32(sqlDataReader[nameof (Radii)].ToString());
          if (sqlDataReader[nameof (FlyingPartical)].GetType().Name != "DBNull")
            this.m_strFlyingPartical = sqlDataReader[nameof (FlyingPartical)].ToString();
          if (sqlDataReader[nameof (BombPartical)].GetType().Name != "DBNull")
            this.m_strBombPartical = sqlDataReader[nameof (BombPartical)].ToString();
          if (sqlDataReader[nameof (Crater)].GetType().Name != "DBNull")
            this.m_strCrater = sqlDataReader[nameof (Crater)].ToString();
          if (sqlDataReader[nameof (AttackResponse)].GetType().Name != "DBNull")
            this.m_iAttackResponse = Convert.ToInt32(sqlDataReader[nameof (AttackResponse)].ToString());
          if (sqlDataReader[nameof (IsSpin)].GetType().Name != "DBNull")
            this.m_bIsSpin = (bool) sqlDataReader[nameof (IsSpin)];
          if (sqlDataReader[nameof (Mass)].GetType().Name != "DBNull")
            this.m_iMass = Convert.ToInt32(sqlDataReader[nameof (Mass)].ToString());
          if (sqlDataReader[nameof (SpinVA)].GetType().Name != "DBNull")
            this.m_dbSpinVA = (double) sqlDataReader[nameof (SpinVA)];
          if (sqlDataReader[nameof (SpinV)].GetType().Name != "DBNull")
            this.m_iSpinV = Convert.ToInt32(sqlDataReader[nameof (SpinV)].ToString());
          if (sqlDataReader[nameof (Amount)].GetType().Name != "DBNull")
            this.m_iAmount = Convert.ToInt32(sqlDataReader[nameof (Amount)].ToString());
          if (sqlDataReader[nameof (Wind)].GetType().Name != "DBNull")
            this.m_iWind = Convert.ToInt32(sqlDataReader[nameof (Wind)].ToString());
          if (sqlDataReader[nameof (DragIndex)].GetType().Name != "DBNull")
            this.m_iDragIndex = Convert.ToInt32(sqlDataReader[nameof (DragIndex)].ToString());
          if (sqlDataReader[nameof (Weight)].GetType().Name != "DBNull")
            this.m_iWeight = Convert.ToInt32(sqlDataReader[nameof (Weight)].ToString());
          if (sqlDataReader[nameof (Shake)].GetType().Name != "DBNull")
            this.m_bShake = (bool) sqlDataReader[nameof (Shake)];
          if (sqlDataReader[nameof (ShootSound)].GetType().Name != "DBNull")
            this.m_strShootSound = sqlDataReader[nameof (ShootSound)].ToString();
          if (sqlDataReader[nameof (BombSound)].GetType().Name != "DBNull")
            this.m_strBombSound = sqlDataReader[nameof (BombSound)].ToString();
          if (sqlDataReader[nameof (Delay)].GetType().Name != "DBNull")
            this.m_iDelay = Convert.ToInt32(sqlDataReader[nameof (Delay)].ToString());
          if (sqlDataReader[nameof (ActionType)].GetType().Name != "DBNull")
            this.m_iActionType = Convert.ToInt32(sqlDataReader[nameof (ActionType)].ToString());
          if (sqlDataReader[nameof (HasTunnel)].GetType().Name != "DBNull")
            this.m_bHasTunnel = (bool) sqlDataReader[nameof (HasTunnel)];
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
      string cmdText = "INSERT INTO [Ball] ([ID],[Name],[Power],[Radii],[FlyingPartical],[BombPartical],[Crater],[AttackResponse],[IsSpin],[Mass],[SpinVA],[SpinV],[Amount],[Wind],[DragIndex],[Weight],[Shake],[ShootSound],[BombSound],[Delay],[ActionType],[HasTunnel])  VALUES (@ID, @Name, @Power, @Radii, @FlyingPartical, @BombPartical, @Crater, @AttackResponse, @IsSpin, @Mass, @SpinVA, @SpinV, @Amount, @Wind, @DragIndex, @Weight, @Shake, @ShootSound, @BombSound, @Delay, @ActionType, @HasTunnel);";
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
        sqlCommand.Parameters.Add("@Power", SqlDbType.Float).Value = (object) this.m_dbPower;
        sqlCommand.Parameters.Add("@Radii", SqlDbType.Int).Value = (object) this.m_iRadii;
        if (this.m_strFlyingPartical != null)
          sqlCommand.Parameters.Add("@FlyingPartical", SqlDbType.NVarChar).Value = (object) this.m_strFlyingPartical;
        else
          sqlCommand.Parameters.Add("@FlyingPartical", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBombPartical != null)
          sqlCommand.Parameters.Add("@BombPartical", SqlDbType.NVarChar).Value = (object) this.m_strBombPartical;
        else
          sqlCommand.Parameters.Add("@BombPartical", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strCrater != null)
          sqlCommand.Parameters.Add("@Crater", SqlDbType.NVarChar).Value = (object) this.m_strCrater;
        else
          sqlCommand.Parameters.Add("@Crater", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@AttackResponse", SqlDbType.Int).Value = (object) this.m_iAttackResponse;
        sqlCommand.Parameters.Add("@IsSpin", SqlDbType.Bit).Value = (object) this.m_bIsSpin;
        sqlCommand.Parameters.Add("@Mass", SqlDbType.Int).Value = (object) this.m_iMass;
        sqlCommand.Parameters.Add("@SpinVA", SqlDbType.Float).Value = (object) this.m_dbSpinVA;
        sqlCommand.Parameters.Add("@SpinV", SqlDbType.Int).Value = (object) this.m_iSpinV;
        sqlCommand.Parameters.Add("@Amount", SqlDbType.Int).Value = (object) this.m_iAmount;
        sqlCommand.Parameters.Add("@Wind", SqlDbType.Int).Value = (object) this.m_iWind;
        sqlCommand.Parameters.Add("@DragIndex", SqlDbType.Int).Value = (object) this.m_iDragIndex;
        sqlCommand.Parameters.Add("@Weight", SqlDbType.Int).Value = (object) this.m_iWeight;
        sqlCommand.Parameters.Add("@Shake", SqlDbType.Bit).Value = (object) this.m_bShake;
        if (this.m_strShootSound != null)
          sqlCommand.Parameters.Add("@ShootSound", SqlDbType.NVarChar).Value = (object) this.m_strShootSound;
        else
          sqlCommand.Parameters.Add("@ShootSound", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBombSound != null)
          sqlCommand.Parameters.Add("@BombSound", SqlDbType.NVarChar).Value = (object) this.m_strBombSound;
        else
          sqlCommand.Parameters.Add("@BombSound", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@ActionType", SqlDbType.Int).Value = (object) this.m_iActionType;
        sqlCommand.Parameters.Add("@HasTunnel", SqlDbType.Bit).Value = (object) this.m_bHasTunnel;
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
      string cmdText = "UPDATE [Ball] SET [ID] = @ID, [Name] = @Name, [Power] = @Power, [Radii] = @Radii, [FlyingPartical] = @FlyingPartical, [BombPartical] = @BombPartical, [Crater] = @Crater, [AttackResponse] = @AttackResponse, [IsSpin] = @IsSpin, [Mass] = @Mass, [SpinVA] = @SpinVA, [SpinV] = @SpinV, [Amount] = @Amount, [Wind] = @Wind, [DragIndex] = @DragIndex, [Weight] = @Weight, [Shake] = @Shake, [ShootSound] = @ShootSound, [BombSound] = @BombSound, [Delay] = @Delay, [ActionType] = @ActionType, [HasTunnel] = @HasTunnel WHERE ID = @OldID";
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
        sqlCommand.Parameters.Add("@Power", SqlDbType.Float).Value = (object) this.m_dbPower;
        sqlCommand.Parameters.Add("@Radii", SqlDbType.Int).Value = (object) this.m_iRadii;
        if (this.m_strFlyingPartical != null)
          sqlCommand.Parameters.Add("@FlyingPartical", SqlDbType.NVarChar).Value = (object) this.m_strFlyingPartical;
        else
          sqlCommand.Parameters.Add("@FlyingPartical", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBombPartical != null)
          sqlCommand.Parameters.Add("@BombPartical", SqlDbType.NVarChar).Value = (object) this.m_strBombPartical;
        else
          sqlCommand.Parameters.Add("@BombPartical", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strCrater != null)
          sqlCommand.Parameters.Add("@Crater", SqlDbType.NVarChar).Value = (object) this.m_strCrater;
        else
          sqlCommand.Parameters.Add("@Crater", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@AttackResponse", SqlDbType.Int).Value = (object) this.m_iAttackResponse;
        sqlCommand.Parameters.Add("@IsSpin", SqlDbType.Bit).Value = (object) this.m_bIsSpin;
        sqlCommand.Parameters.Add("@Mass", SqlDbType.Int).Value = (object) this.m_iMass;
        sqlCommand.Parameters.Add("@SpinVA", SqlDbType.Float).Value = (object) this.m_dbSpinVA;
        sqlCommand.Parameters.Add("@SpinV", SqlDbType.Int).Value = (object) this.m_iSpinV;
        sqlCommand.Parameters.Add("@Amount", SqlDbType.Int).Value = (object) this.m_iAmount;
        sqlCommand.Parameters.Add("@Wind", SqlDbType.Int).Value = (object) this.m_iWind;
        sqlCommand.Parameters.Add("@DragIndex", SqlDbType.Int).Value = (object) this.m_iDragIndex;
        sqlCommand.Parameters.Add("@Weight", SqlDbType.Int).Value = (object) this.m_iWeight;
        sqlCommand.Parameters.Add("@Shake", SqlDbType.Bit).Value = (object) this.m_bShake;
        if (this.m_strShootSound != null)
          sqlCommand.Parameters.Add("@ShootSound", SqlDbType.NVarChar).Value = (object) this.m_strShootSound;
        else
          sqlCommand.Parameters.Add("@ShootSound", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBombSound != null)
          sqlCommand.Parameters.Add("@BombSound", SqlDbType.NVarChar).Value = (object) this.m_strBombSound;
        else
          sqlCommand.Parameters.Add("@BombSound", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Delay", SqlDbType.Int).Value = (object) this.m_iDelay;
        sqlCommand.Parameters.Add("@ActionType", SqlDbType.Int).Value = (object) this.m_iActionType;
        sqlCommand.Parameters.Add("@HasTunnel", SqlDbType.Bit).Value = (object) this.m_bHasTunnel;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_24;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_24;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_24:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Ball] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[45];
        strArray1[0] = "INSERT INTO [Ball] ([ID],[Name],[Power],[Radii],[FlyingPartical],[BombPartical],[Crater],[AttackResponse],[IsSpin],[Mass],[SpinVA],[SpinV],[Amount],[Wind],[DragIndex],[Weight],[Shake],[ShootSound],[BombSound],[Delay],[ActionType],[HasTunnel])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        string[] strArray3 = strArray1;
        double power = this.Power;
        string str2 = "'" + (object) this.Power + "'";
        strArray3[5] = str2;
        strArray1[6] = ", ";
        string[] strArray4 = strArray1;
        int radii = this.Radii;
        string str3 = "'" + (object) this.Radii + "'";
        strArray4[7] = str3;
        strArray1[8] = ", ";
        strArray1[9] = this.FlyingPartical == null ? "NULL" : "N'" + this.FlyingPartical + "'";
        strArray1[10] = ", ";
        strArray1[11] = this.BombPartical == null ? "NULL" : "N'" + this.BombPartical + "'";
        strArray1[12] = ", ";
        strArray1[13] = this.Crater == null ? "NULL" : "N'" + this.Crater + "'";
        strArray1[14] = ", ";
        string[] strArray5 = strArray1;
        int attackResponse = this.AttackResponse;
        string str4 = "'" + (object) this.AttackResponse + "'";
        strArray5[15] = str4;
        strArray1[16] = ", ";
        string[] strArray6 = strArray1;
        int num1 = this.IsSpin ? 1 : 0;
        string str5 = "N'" + (object) (this.IsSpin ? 1 : 0) + "'";
        strArray6[17] = str5;
        strArray1[18] = ", ";
        string[] strArray7 = strArray1;
        int mass = this.Mass;
        string str6 = "'" + (object) this.Mass + "'";
        strArray7[19] = str6;
        strArray1[20] = ", ";
        string[] strArray8 = strArray1;
        double spinVa = this.SpinVA;
        string str7 = "'" + (object) this.SpinVA + "'";
        strArray8[21] = str7;
        strArray1[22] = ", ";
        string[] strArray9 = strArray1;
        int spinV = this.SpinV;
        string str8 = "'" + (object) this.SpinV + "'";
        strArray9[23] = str8;
        strArray1[24] = ", ";
        string[] strArray10 = strArray1;
        int amount = this.Amount;
        string str9 = "'" + (object) this.Amount + "'";
        strArray10[25] = str9;
        strArray1[26] = ", ";
        string[] strArray11 = strArray1;
        int wind = this.Wind;
        string str10 = "'" + (object) this.Wind + "'";
        strArray11[27] = str10;
        strArray1[28] = ", ";
        string[] strArray12 = strArray1;
        int dragIndex = this.DragIndex;
        string str11 = "'" + (object) this.DragIndex + "'";
        strArray12[29] = str11;
        strArray1[30] = ", ";
        string[] strArray13 = strArray1;
        int weight = this.Weight;
        string str12 = "'" + (object) this.Weight + "'";
        strArray13[31] = str12;
        strArray1[32] = ", ";
        string[] strArray14 = strArray1;
        int num2 = this.Shake ? 1 : 0;
        string str13 = "N'" + (object) (this.Shake ? 1 : 0) + "'";
        strArray14[33] = str13;
        strArray1[34] = ", ";
        strArray1[35] = this.ShootSound == null ? "NULL" : "N'" + this.ShootSound + "'";
        strArray1[36] = ", ";
        strArray1[37] = this.BombSound == null ? "NULL" : "N'" + this.BombSound + "'";
        strArray1[38] = ", ";
        string[] strArray15 = strArray1;
        int delay = this.Delay;
        string str14 = "'" + (object) this.Delay + "'";
        strArray15[39] = str14;
        strArray1[40] = ", ";
        string[] strArray16 = strArray1;
        int actionType = this.ActionType;
        string str15 = "'" + (object) this.ActionType + "'";
        strArray16[41] = str15;
        strArray1[42] = ", ";
        string[] strArray17 = strArray1;
        int num3 = this.HasTunnel ? 1 : 0;
        string str16 = "N'" + (object) (this.HasTunnel ? 1 : 0) + "'";
        strArray17[43] = str16;
        strArray1[44] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[47];
        objArray1[0] = (object) "UPDATE [Ball] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [Power] = ";
        object[] objArray3 = objArray1;
        double power = this.Power;
        string str2 = "'" + (object) this.Power + "'";
        objArray3[5] = (object) str2;
        objArray1[6] = (object) ", [Radii] = ";
        object[] objArray4 = objArray1;
        int radii = this.Radii;
        string str3 = "'" + (object) this.Radii + "'";
        objArray4[7] = (object) str3;
        objArray1[8] = (object) ", [FlyingPartical] = ";
        objArray1[9] = this.FlyingPartical == null ? (object) "NULL" : (object) ("N'" + this.FlyingPartical + "'");
        objArray1[10] = (object) ", [BombPartical] = ";
        objArray1[11] = this.BombPartical == null ? (object) "NULL" : (object) ("N'" + this.BombPartical + "'");
        objArray1[12] = (object) ", [Crater] = ";
        objArray1[13] = this.Crater == null ? (object) "NULL" : (object) ("N'" + this.Crater + "'");
        objArray1[14] = (object) ", [AttackResponse] = ";
        object[] objArray5 = objArray1;
        int attackResponse = this.AttackResponse;
        string str4 = "'" + (object) this.AttackResponse + "'";
        objArray5[15] = (object) str4;
        objArray1[16] = (object) ", [IsSpin] = ";
        object[] objArray6 = objArray1;
        int num1 = this.IsSpin ? 1 : 0;
        string str5 = "N'" + (object) (this.IsSpin ? 1 : 0) + "'";
        objArray6[17] = (object) str5;
        objArray1[18] = (object) ", [Mass] = ";
        object[] objArray7 = objArray1;
        int mass = this.Mass;
        string str6 = "'" + (object) this.Mass + "'";
        objArray7[19] = (object) str6;
        objArray1[20] = (object) ", [SpinVA] = ";
        object[] objArray8 = objArray1;
        double spinVa = this.SpinVA;
        string str7 = "'" + (object) this.SpinVA + "'";
        objArray8[21] = (object) str7;
        objArray1[22] = (object) ", [SpinV] = ";
        object[] objArray9 = objArray1;
        int spinV = this.SpinV;
        string str8 = "'" + (object) this.SpinV + "'";
        objArray9[23] = (object) str8;
        objArray1[24] = (object) ", [Amount] = ";
        object[] objArray10 = objArray1;
        int amount = this.Amount;
        string str9 = "'" + (object) this.Amount + "'";
        objArray10[25] = (object) str9;
        objArray1[26] = (object) ", [Wind] = ";
        object[] objArray11 = objArray1;
        int wind = this.Wind;
        string str10 = "'" + (object) this.Wind + "'";
        objArray11[27] = (object) str10;
        objArray1[28] = (object) ", [DragIndex] = ";
        object[] objArray12 = objArray1;
        int dragIndex = this.DragIndex;
        string str11 = "'" + (object) this.DragIndex + "'";
        objArray12[29] = (object) str11;
        objArray1[30] = (object) ", [Weight] = ";
        object[] objArray13 = objArray1;
        int weight = this.Weight;
        string str12 = "'" + (object) this.Weight + "'";
        objArray13[31] = (object) str12;
        objArray1[32] = (object) ", [Shake] = ";
        object[] objArray14 = objArray1;
        int num2 = this.Shake ? 1 : 0;
        string str13 = "N'" + (object) (this.Shake ? 1 : 0) + "'";
        objArray14[33] = (object) str13;
        objArray1[34] = (object) ", [ShootSound] = ";
        objArray1[35] = this.ShootSound == null ? (object) "NULL" : (object) ("N'" + this.ShootSound + "'");
        objArray1[36] = (object) ", [BombSound] = ";
        objArray1[37] = this.BombSound == null ? (object) "NULL" : (object) ("N'" + this.BombSound + "'");
        objArray1[38] = (object) ", [Delay] = ";
        object[] objArray15 = objArray1;
        int delay = this.Delay;
        string str14 = "'" + (object) this.Delay + "'";
        objArray15[39] = (object) str14;
        objArray1[40] = (object) ", [ActionType] = ";
        object[] objArray16 = objArray1;
        int actionType = this.ActionType;
        string str15 = "'" + (object) this.ActionType + "'";
        objArray16[41] = (object) str15;
        objArray1[42] = (object) ", [HasTunnel] = ";
        object[] objArray17 = objArray1;
        int num3 = this.HasTunnel ? 1 : 0;
        string str16 = "N'" + (object) (this.HasTunnel ? 1 : 0) + "'";
        objArray17[43] = (object) str16;
        objArray1[44] = (object) " WHERE ID = '";
        objArray1[45] = (object) this.m_iOldID;
        objArray1[46] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Ball] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }
  }
}
