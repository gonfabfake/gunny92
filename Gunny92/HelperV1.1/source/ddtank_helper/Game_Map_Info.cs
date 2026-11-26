// Decompiled with JetBrains decompiler
// Type: ddtank_helper.Game_Map_Info
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using ddtankconnect;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ddtank_helper
{
  public class Game_Map_Info
  {
    private string m_strMessage;
    private bool m_bExistInDataBase = false;
    private int m_iID;
    private string m_strName;
    private string m_strDescription;
    private int m_iForegroundWidth;
    private int m_iForegroundHeight;
    private int m_iBackroundWidht;
    private int m_iBackroundHeight;
    private int m_iDeadWidth;
    private int m_iDeadHeight;
    private int m_iWeight;
    private int m_iDragIndex;
    private string m_strForePic;
    private string m_strBackPic;
    private string m_strDeadPic;
    private string m_strPic;
    private string m_strRemark;
    private string m_strBackMusic;
    private string m_strPosX;
    private int m_iType;
    private string m_strPosX1;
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

    public string Description
    {
      get => this.m_strDescription;
      set => this.m_strDescription = value;
    }

    public int ForegroundWidth
    {
      get => this.m_iForegroundWidth;
      set => this.m_iForegroundWidth = value;
    }

    public int ForegroundHeight
    {
      get => this.m_iForegroundHeight;
      set => this.m_iForegroundHeight = value;
    }

    public int BackroundWidht
    {
      get => this.m_iBackroundWidht;
      set => this.m_iBackroundWidht = value;
    }

    public int BackroundHeight
    {
      get => this.m_iBackroundHeight;
      set => this.m_iBackroundHeight = value;
    }

    public int DeadWidth
    {
      get => this.m_iDeadWidth;
      set => this.m_iDeadWidth = value;
    }

    public int DeadHeight
    {
      get => this.m_iDeadHeight;
      set => this.m_iDeadHeight = value;
    }

    public int Weight
    {
      get => this.m_iWeight;
      set => this.m_iWeight = value;
    }

    public int DragIndex
    {
      get => this.m_iDragIndex;
      set => this.m_iDragIndex = value;
    }

    public string ForePic
    {
      get => this.m_strForePic;
      set => this.m_strForePic = value;
    }

    public string BackPic
    {
      get => this.m_strBackPic;
      set => this.m_strBackPic = value;
    }

    public string DeadPic
    {
      get => this.m_strDeadPic;
      set => this.m_strDeadPic = value;
    }

    public string Pic
    {
      get => this.m_strPic;
      set => this.m_strPic = value;
    }

    public string Remark
    {
      get => this.m_strRemark;
      set => this.m_strRemark = value;
    }

    public string BackMusic
    {
      get => this.m_strBackMusic;
      set => this.m_strBackMusic = value;
    }

    public string PosX
    {
      get => this.m_strPosX;
      set => this.m_strPosX = value;
    }

    public int Type
    {
      get => this.m_iType;
      set => this.m_iType = value;
    }

    public string PosX1
    {
      get => this.m_strPosX1;
      set => this.m_strPosX1 = value;
    }

    public Game_Map_Info()
    {
    }

    public Game_Map_Info(int _ID)
    {
      string cmdText = "SELECT * FROM [Game_Map] WHERE 1=1 AND ID=@ID";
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
          if (sqlDataReader[nameof (Description)].GetType().Name != "DBNull")
            this.m_strDescription = sqlDataReader[nameof (Description)].ToString();
          if (sqlDataReader[nameof (ForegroundWidth)].GetType().Name != "DBNull")
            this.m_iForegroundWidth = Convert.ToInt32(sqlDataReader[nameof (ForegroundWidth)].ToString());
          if (sqlDataReader[nameof (ForegroundHeight)].GetType().Name != "DBNull")
            this.m_iForegroundHeight = Convert.ToInt32(sqlDataReader[nameof (ForegroundHeight)].ToString());
          if (sqlDataReader[nameof (BackroundWidht)].GetType().Name != "DBNull")
            this.m_iBackroundWidht = Convert.ToInt32(sqlDataReader[nameof (BackroundWidht)].ToString());
          if (sqlDataReader[nameof (BackroundHeight)].GetType().Name != "DBNull")
            this.m_iBackroundHeight = Convert.ToInt32(sqlDataReader[nameof (BackroundHeight)].ToString());
          if (sqlDataReader[nameof (DeadWidth)].GetType().Name != "DBNull")
            this.m_iDeadWidth = Convert.ToInt32(sqlDataReader[nameof (DeadWidth)].ToString());
          if (sqlDataReader[nameof (DeadHeight)].GetType().Name != "DBNull")
            this.m_iDeadHeight = Convert.ToInt32(sqlDataReader[nameof (DeadHeight)].ToString());
          if (sqlDataReader[nameof (Weight)].GetType().Name != "DBNull")
            this.m_iWeight = Convert.ToInt32(sqlDataReader[nameof (Weight)].ToString());
          if (sqlDataReader[nameof (DragIndex)].GetType().Name != "DBNull")
            this.m_iDragIndex = Convert.ToInt32(sqlDataReader[nameof (DragIndex)].ToString());
          if (sqlDataReader[nameof (ForePic)].GetType().Name != "DBNull")
            this.m_strForePic = sqlDataReader[nameof (ForePic)].ToString();
          if (sqlDataReader[nameof (BackPic)].GetType().Name != "DBNull")
            this.m_strBackPic = sqlDataReader[nameof (BackPic)].ToString();
          if (sqlDataReader[nameof (DeadPic)].GetType().Name != "DBNull")
            this.m_strDeadPic = sqlDataReader[nameof (DeadPic)].ToString();
          if (sqlDataReader[nameof (Pic)].GetType().Name != "DBNull")
            this.m_strPic = sqlDataReader[nameof (Pic)].ToString();
          if (sqlDataReader[nameof (Remark)].GetType().Name != "DBNull")
            this.m_strRemark = sqlDataReader[nameof (Remark)].ToString();
          if (sqlDataReader[nameof (BackMusic)].GetType().Name != "DBNull")
            this.m_strBackMusic = sqlDataReader[nameof (BackMusic)].ToString();
          if (sqlDataReader[nameof (PosX)].GetType().Name != "DBNull")
            this.m_strPosX = sqlDataReader[nameof (PosX)].ToString();
          if (sqlDataReader[nameof (Type)].GetType().Name != "DBNull")
            this.m_iType = Convert.ToInt32(sqlDataReader[nameof (Type)].ToString());
          if (sqlDataReader[nameof (PosX1)].GetType().Name != "DBNull")
            this.m_strPosX1 = sqlDataReader[nameof (PosX1)].ToString();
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
      string cmdText = "INSERT INTO [Game_Map] ([ID],[Name],[Description],[ForegroundWidth],[ForegroundHeight],[BackroundWidht],[BackroundHeight],[DeadWidth],[DeadHeight],[Weight],[DragIndex],[ForePic],[BackPic],[DeadPic],[Pic],[Remark],[BackMusic],[PosX],[Type],[PosX1])  VALUES (@ID, @Name, @Description, @ForegroundWidth, @ForegroundHeight, @BackroundWidht, @BackroundHeight, @DeadWidth, @DeadHeight, @Weight, @DragIndex, @ForePic, @BackPic, @DeadPic, @Pic, @Remark, @BackMusic, @PosX, @Type, @PosX1);";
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
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ForegroundWidth", SqlDbType.Int).Value = (object) this.m_iForegroundWidth;
        sqlCommand.Parameters.Add("@ForegroundHeight", SqlDbType.Int).Value = (object) this.m_iForegroundHeight;
        sqlCommand.Parameters.Add("@BackroundWidht", SqlDbType.Int).Value = (object) this.m_iBackroundWidht;
        sqlCommand.Parameters.Add("@BackroundHeight", SqlDbType.Int).Value = (object) this.m_iBackroundHeight;
        sqlCommand.Parameters.Add("@DeadWidth", SqlDbType.Int).Value = (object) this.m_iDeadWidth;
        sqlCommand.Parameters.Add("@DeadHeight", SqlDbType.Int).Value = (object) this.m_iDeadHeight;
        sqlCommand.Parameters.Add("@Weight", SqlDbType.Int).Value = (object) this.m_iWeight;
        sqlCommand.Parameters.Add("@DragIndex", SqlDbType.Int).Value = (object) this.m_iDragIndex;
        if (this.m_strForePic != null)
          sqlCommand.Parameters.Add("@ForePic", SqlDbType.NVarChar).Value = (object) this.m_strForePic;
        else
          sqlCommand.Parameters.Add("@ForePic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBackPic != null)
          sqlCommand.Parameters.Add("@BackPic", SqlDbType.NVarChar).Value = (object) this.m_strBackPic;
        else
          sqlCommand.Parameters.Add("@BackPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDeadPic != null)
          sqlCommand.Parameters.Add("@DeadPic", SqlDbType.NVarChar).Value = (object) this.m_strDeadPic;
        else
          sqlCommand.Parameters.Add("@DeadPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBackMusic != null)
          sqlCommand.Parameters.Add("@BackMusic", SqlDbType.NVarChar).Value = (object) this.m_strBackMusic;
        else
          sqlCommand.Parameters.Add("@BackMusic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPosX != null)
          sqlCommand.Parameters.Add("@PosX", SqlDbType.NVarChar).Value = (object) this.m_strPosX;
        else
          sqlCommand.Parameters.Add("@PosX", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strPosX1 != null)
          sqlCommand.Parameters.Add("@PosX1", SqlDbType.NVarChar).Value = (object) this.m_strPosX1;
        else
          sqlCommand.Parameters.Add("@PosX1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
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
      string cmdText = "UPDATE [Game_Map] SET [ID] = @ID, [Name] = @Name, [Description] = @Description, [ForegroundWidth] = @ForegroundWidth, [ForegroundHeight] = @ForegroundHeight, [BackroundWidht] = @BackroundWidht, [BackroundHeight] = @BackroundHeight, [DeadWidth] = @DeadWidth, [DeadHeight] = @DeadHeight, [Weight] = @Weight, [DragIndex] = @DragIndex, [ForePic] = @ForePic, [BackPic] = @BackPic, [DeadPic] = @DeadPic, [Pic] = @Pic, [Remark] = @Remark, [BackMusic] = @BackMusic, [PosX] = @PosX, [Type] = @Type, [PosX1] = @PosX1 WHERE ID = @OldID";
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
        if (this.m_strDescription != null)
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) this.m_strDescription;
        else
          sqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@ForegroundWidth", SqlDbType.Int).Value = (object) this.m_iForegroundWidth;
        sqlCommand.Parameters.Add("@ForegroundHeight", SqlDbType.Int).Value = (object) this.m_iForegroundHeight;
        sqlCommand.Parameters.Add("@BackroundWidht", SqlDbType.Int).Value = (object) this.m_iBackroundWidht;
        sqlCommand.Parameters.Add("@BackroundHeight", SqlDbType.Int).Value = (object) this.m_iBackroundHeight;
        sqlCommand.Parameters.Add("@DeadWidth", SqlDbType.Int).Value = (object) this.m_iDeadWidth;
        sqlCommand.Parameters.Add("@DeadHeight", SqlDbType.Int).Value = (object) this.m_iDeadHeight;
        sqlCommand.Parameters.Add("@Weight", SqlDbType.Int).Value = (object) this.m_iWeight;
        sqlCommand.Parameters.Add("@DragIndex", SqlDbType.Int).Value = (object) this.m_iDragIndex;
        if (this.m_strForePic != null)
          sqlCommand.Parameters.Add("@ForePic", SqlDbType.NVarChar).Value = (object) this.m_strForePic;
        else
          sqlCommand.Parameters.Add("@ForePic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBackPic != null)
          sqlCommand.Parameters.Add("@BackPic", SqlDbType.NVarChar).Value = (object) this.m_strBackPic;
        else
          sqlCommand.Parameters.Add("@BackPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strDeadPic != null)
          sqlCommand.Parameters.Add("@DeadPic", SqlDbType.NVarChar).Value = (object) this.m_strDeadPic;
        else
          sqlCommand.Parameters.Add("@DeadPic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPic != null)
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) this.m_strPic;
        else
          sqlCommand.Parameters.Add("@Pic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strRemark != null)
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) this.m_strRemark;
        else
          sqlCommand.Parameters.Add("@Remark", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strBackMusic != null)
          sqlCommand.Parameters.Add("@BackMusic", SqlDbType.NVarChar).Value = (object) this.m_strBackMusic;
        else
          sqlCommand.Parameters.Add("@BackMusic", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        if (this.m_strPosX != null)
          sqlCommand.Parameters.Add("@PosX", SqlDbType.NVarChar).Value = (object) this.m_strPosX;
        else
          sqlCommand.Parameters.Add("@PosX", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object) this.m_iType;
        if (this.m_strPosX1 != null)
          sqlCommand.Parameters.Add("@PosX1", SqlDbType.NVarChar).Value = (object) this.m_strPosX1;
        else
          sqlCommand.Parameters.Add("@PosX1", SqlDbType.NVarChar).Value = (object) DBNull.Value;
        sqlCommand.Parameters.Add("@OldID", SqlDbType.Int).Value = (object) this.m_iOldID;
        int num = sqlCommand.ExecuteNonQuery();
        sqlCommand.Dispose();
        if (num == 1)
        {
          flag = true;
          goto label_36;
        }
      }
      catch (Exception ex)
      {
        this.m_strMessage = ex.Message;
        flag = false;
        goto label_36;
      }
      finally
      {
        connection.Close();
      }
      flag = false;
label_36:
      return flag;
    }

    public bool Delete()
    {
      string cmdText = "DELETE FROM [Game_Map] WHERE 1=1  AND [ID] = @ID";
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
        string[] strArray1 = new string[41];
        strArray1[0] = "INSERT INTO [Game_Map] ([ID],[Name],[Description],[ForegroundWidth],[ForegroundHeight],[BackroundWidht],[BackroundHeight],[DeadWidth],[DeadHeight],[Weight],[DragIndex],[ForePic],[BackPic],[DeadPic],[Pic],[Remark],[BackMusic],[PosX],[Type],[PosX1])  VALUES (";
        string[] strArray2 = strArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        strArray2[1] = str1;
        strArray1[2] = ", ";
        strArray1[3] = this.Name == null ? "NULL" : "N'" + this.Name + "'";
        strArray1[4] = ", ";
        strArray1[5] = this.Description == null ? "NULL" : "N'" + this.Description + "'";
        strArray1[6] = ", ";
        string[] strArray3 = strArray1;
        int foregroundWidth = this.ForegroundWidth;
        string str2 = "'" + (object) this.ForegroundWidth + "'";
        strArray3[7] = str2;
        strArray1[8] = ", ";
        string[] strArray4 = strArray1;
        int foregroundHeight = this.ForegroundHeight;
        string str3 = "'" + (object) this.ForegroundHeight + "'";
        strArray4[9] = str3;
        strArray1[10] = ", ";
        string[] strArray5 = strArray1;
        int backroundWidht = this.BackroundWidht;
        string str4 = "'" + (object) this.BackroundWidht + "'";
        strArray5[11] = str4;
        strArray1[12] = ", ";
        string[] strArray6 = strArray1;
        int backroundHeight = this.BackroundHeight;
        string str5 = "'" + (object) this.BackroundHeight + "'";
        strArray6[13] = str5;
        strArray1[14] = ", ";
        string[] strArray7 = strArray1;
        int deadWidth = this.DeadWidth;
        string str6 = "'" + (object) this.DeadWidth + "'";
        strArray7[15] = str6;
        strArray1[16] = ", ";
        string[] strArray8 = strArray1;
        int deadHeight = this.DeadHeight;
        string str7 = "'" + (object) this.DeadHeight + "'";
        strArray8[17] = str7;
        strArray1[18] = ", ";
        string[] strArray9 = strArray1;
        int weight = this.Weight;
        string str8 = "'" + (object) this.Weight + "'";
        strArray9[19] = str8;
        strArray1[20] = ", ";
        string[] strArray10 = strArray1;
        int dragIndex = this.DragIndex;
        string str9 = "'" + (object) this.DragIndex + "'";
        strArray10[21] = str9;
        strArray1[22] = ", ";
        strArray1[23] = this.ForePic == null ? "NULL" : "N'" + this.ForePic + "'";
        strArray1[24] = ", ";
        strArray1[25] = this.BackPic == null ? "NULL" : "N'" + this.BackPic + "'";
        strArray1[26] = ", ";
        strArray1[27] = this.DeadPic == null ? "NULL" : "N'" + this.DeadPic + "'";
        strArray1[28] = ", ";
        strArray1[29] = this.Pic == null ? "NULL" : "N'" + this.Pic + "'";
        strArray1[30] = ", ";
        strArray1[31] = this.Remark == null ? "NULL" : "N'" + this.Remark + "'";
        strArray1[32] = ", ";
        strArray1[33] = this.BackMusic == null ? "NULL" : "N'" + this.BackMusic + "'";
        strArray1[34] = ", ";
        strArray1[35] = this.PosX == null ? "NULL" : "N'" + this.PosX + "'";
        strArray1[36] = ", ";
        string[] strArray11 = strArray1;
        int type = this.Type;
        string str10 = "'" + (object) this.Type + "'";
        strArray11[37] = str10;
        strArray1[38] = ", ";
        strArray1[39] = this.PosX1 == null ? "NULL" : "N'" + this.PosX1 + "'";
        strArray1[40] = ");";
        return string.Concat(strArray1);
      }
    }

    public string UpdateQuery
    {
      get
      {
        object[] objArray1 = new object[43];
        objArray1[0] = (object) "UPDATE [Game_Map] SET [ID] = ";
        object[] objArray2 = objArray1;
        int id = this.ID;
        string str1 = "'" + (object) this.ID + "'";
        objArray2[1] = (object) str1;
        objArray1[2] = (object) ", [Name] = ";
        objArray1[3] = this.Name == null ? (object) "NULL" : (object) ("N'" + this.Name + "'");
        objArray1[4] = (object) ", [Description] = ";
        objArray1[5] = this.Description == null ? (object) "NULL" : (object) ("N'" + this.Description + "'");
        objArray1[6] = (object) ", [ForegroundWidth] = ";
        object[] objArray3 = objArray1;
        int foregroundWidth = this.ForegroundWidth;
        string str2 = "'" + (object) this.ForegroundWidth + "'";
        objArray3[7] = (object) str2;
        objArray1[8] = (object) ", [ForegroundHeight] = ";
        object[] objArray4 = objArray1;
        int foregroundHeight = this.ForegroundHeight;
        string str3 = "'" + (object) this.ForegroundHeight + "'";
        objArray4[9] = (object) str3;
        objArray1[10] = (object) ", [BackroundWidht] = ";
        object[] objArray5 = objArray1;
        int backroundWidht = this.BackroundWidht;
        string str4 = "'" + (object) this.BackroundWidht + "'";
        objArray5[11] = (object) str4;
        objArray1[12] = (object) ", [BackroundHeight] = ";
        object[] objArray6 = objArray1;
        int backroundHeight = this.BackroundHeight;
        string str5 = "'" + (object) this.BackroundHeight + "'";
        objArray6[13] = (object) str5;
        objArray1[14] = (object) ", [DeadWidth] = ";
        object[] objArray7 = objArray1;
        int deadWidth = this.DeadWidth;
        string str6 = "'" + (object) this.DeadWidth + "'";
        objArray7[15] = (object) str6;
        objArray1[16] = (object) ", [DeadHeight] = ";
        object[] objArray8 = objArray1;
        int deadHeight = this.DeadHeight;
        string str7 = "'" + (object) this.DeadHeight + "'";
        objArray8[17] = (object) str7;
        objArray1[18] = (object) ", [Weight] = ";
        object[] objArray9 = objArray1;
        int weight = this.Weight;
        string str8 = "'" + (object) this.Weight + "'";
        objArray9[19] = (object) str8;
        objArray1[20] = (object) ", [DragIndex] = ";
        object[] objArray10 = objArray1;
        int dragIndex = this.DragIndex;
        string str9 = "'" + (object) this.DragIndex + "'";
        objArray10[21] = (object) str9;
        objArray1[22] = (object) ", [ForePic] = ";
        objArray1[23] = this.ForePic == null ? (object) "NULL" : (object) ("N'" + this.ForePic + "'");
        objArray1[24] = (object) ", [BackPic] = ";
        objArray1[25] = this.BackPic == null ? (object) "NULL" : (object) ("N'" + this.BackPic + "'");
        objArray1[26] = (object) ", [DeadPic] = ";
        objArray1[27] = this.DeadPic == null ? (object) "NULL" : (object) ("N'" + this.DeadPic + "'");
        objArray1[28] = (object) ", [Pic] = ";
        objArray1[29] = this.Pic == null ? (object) "NULL" : (object) ("N'" + this.Pic + "'");
        objArray1[30] = (object) ", [Remark] = ";
        objArray1[31] = this.Remark == null ? (object) "NULL" : (object) ("N'" + this.Remark + "'");
        objArray1[32] = (object) ", [BackMusic] = ";
        objArray1[33] = this.BackMusic == null ? (object) "NULL" : (object) ("N'" + this.BackMusic + "'");
        objArray1[34] = (object) ", [PosX] = ";
        objArray1[35] = this.PosX == null ? (object) "NULL" : (object) ("N'" + this.PosX + "'");
        objArray1[36] = (object) ", [Type] = ";
        object[] objArray11 = objArray1;
        int type = this.Type;
        string str10 = "'" + (object) this.Type + "'";
        objArray11[37] = (object) str10;
        objArray1[38] = (object) ", [PosX1] = ";
        objArray1[39] = this.PosX == null ? (object) "NULL" : (object) ("N'" + this.PosX + "'");
        objArray1[40] = (object) "1 WHERE ID = '";
        objArray1[41] = (object) this.m_iOldID;
        objArray1[42] = (object) "'";
        return string.Concat(objArray1);
      }
    }

    public string DeleteQuery
    {
      get
      {
        int id = this.ID;
        return "DELETE FROM [Game_Map] WHERE 1=1  AND [ID] = " + ("'" + (object) this.ID + "'");
      }
    }

    public bool updatePosX(string Pos)
    {
      string cmdText = "UPDATE [Game_Map] SET [PosX] = @PosX WHERE [ID] = @ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@PosX", SqlDbType.NVarChar).Value = (object) Pos;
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

    public bool updatePosX1(string Pos)
    {
      string cmdText = "UPDATE [Game_Map] SET [PosX1] = @PosX1 WHERE [ID] = @ID";
      SqlConnection connection = new SqlConnection(ConnectDataBase.ConnectionString);
      connection.Open();
      bool flag;
      try
      {
        SqlCommand sqlCommand = new SqlCommand(cmdText, connection);
        sqlCommand.CommandType = CommandType.Text;
        sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = (object) this.m_iID;
        sqlCommand.Parameters.Add("@PosX1", SqlDbType.NVarChar).Value = (object) Pos;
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
  }
}
