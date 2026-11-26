// Decompiled with JetBrains decompiler
// Type: Tank.Data.CombineBussiness
// Assembly: Tank.Data, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C525111E-CE2F-4258-B464-2526A58BE4AE
// Assembly location: D:\DDT36\decompiled\bin\Tank.Data.dll

using Helpers;
using SqlDataProvider.BaseClass;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;

namespace Tank.Data
{
    public class CombineBussiness : BaseBussiness
    {
        private static AreaConfigInfo _serverB;

        public CombineBussiness(AreaConfigInfo configA, AreaConfigInfo configB)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("Data Source=");
            stringBuilder.Append(configA.DataSource);
            stringBuilder.Append("; Initial Catalog=");
            stringBuilder.Append(configA.Catalog);
            stringBuilder.Append("; Persist Security Info=True;User ID=");
            stringBuilder.Append(configA.UserID);
            stringBuilder.Append("; Password=CHANGE_ME");
            stringBuilder.Append(configA.Password);
            stringBuilder.Append(";");
            this.db = new Sql_DbObject("AreaConfig", stringBuilder.ToString());
            CombineBussiness._serverB = configB;
        }

        public bool Combine(
          string tableName,
          CombineTableInfo info,
          Dictionary<string, int> tableIdentity)
        {
            bool flag = false;
            SqlDataReader sdr = (SqlDataReader)null;
            try
            {
                using (PlayerBussiness playerBussiness = new PlayerBussiness(CombineBussiness._serverB))
                {
                    playerBussiness.FillSqlReader(ref sdr, "SELECT * FROM [dbo].[" + tableName + "]");
                    bool onOff = !string.IsNullOrEmpty(info.IdEntityColumn);
                    //Logger.Info(String.Concat(tableIdentity[info.Name], tableName));
                    while (sdr.Read())
                    {
                        string Sqlcomm = this.BuildInsert(sdr, tableName, onOff);

                        SqlParameter[] SqlParameters = new SqlParameter[sdr.FieldCount];
                        for (int ordinal = 0; ordinal < sdr.FieldCount; ++ordinal)
                        {
                            string name = sdr.GetName(ordinal);
                            string str = string.IsNullOrEmpty(sdr[name].ToString()) ? "0" : sdr[name].ToString();
                            if (onOff && info.IdEntityColumn == name)
                            {
                                int num = int.Parse(str) + tableIdentity[info.Name];
                                SqlParameters[ordinal] = new SqlParameter("@" + name, (object)num);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(info.ConditionColumn1) && info.ConditionColumn1.Split('|')[0] == name)
                                {
                                    string key = info.ConditionColumn1.Split('|')[1];
                                    if (info.Name == "Active_Number")
                                    {
                                        SqlParameters[ordinal] = new SqlParameter("@" + name, CombineBussiness.PlusActiveNumber(str, tableIdentity[key]));
                                    }
                                    else
                                    {
                                        int newId = int.Parse(str) + tableIdentity[key];
                                        SqlParameters[ordinal] = newId != tableIdentity[key] ? new SqlParameter("@" + name, newId) : new SqlParameter("@" + name, sdr[name]);
                                    }
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(info.ConditionColumn2) && info.ConditionColumn2.Split('|')[0] == name)
                                    {
                                        string key = info.ConditionColumn2.Split('|')[1];
                                        int newId = int.Parse(str) + tableIdentity[key];
                                        SqlParameters[ordinal] = newId != tableIdentity[key] ? new SqlParameter("@" + name, newId) : new SqlParameter("@" + name, sdr[name]);
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(info.ConditionColumn3) && info.ConditionColumn3.Split('|')[0] == name)
                                        {
                                            string key = info.ConditionColumn3.Split('|')[1];
                                            int num6 = int.Parse(str) + tableIdentity[key];
                                            SqlParameters[ordinal] = num6 != tableIdentity[key] ? new SqlParameter("@" + name, num6) : new SqlParameter("@" + name, sdr[name]);
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(info.ConditionColumn4) && info.ConditionColumn4.Split('|')[0] == name)
                                            {
                                                string key = info.ConditionColumn4.Split('|')[1];
                                                int num8 = int.Parse(str) + tableIdentity[key];
                                                SqlParameters[ordinal] = num8 != tableIdentity[key] ? new SqlParameter("@" + name, (object)num8) : new SqlParameter("@" + name, sdr[name]);
                                            }
                                            else
                                            {
                                                if (!string.IsNullOrEmpty(info.ConditionColumn5) && info.ConditionColumn5.Split('|')[0] == name)
                                                {
                                                    string key = info.ConditionColumn5.Split('|')[1];
                                                    int num10 = int.Parse(str) + tableIdentity[key];
                                                    SqlParameters[ordinal] = num10 != tableIdentity[key] ? new SqlParameter("@" + name, (object)num10) : new SqlParameter("@" + name, sdr[name]);
                                                }
                                                else
                                                {
                                                    if (!string.IsNullOrEmpty(info.ConditionColumn6) && info.ConditionColumn6.Split('|')[0] == name)
                                                    {
                                                        string key = info.ConditionColumn6.Split('|')[1];
                                                        int num12 = int.Parse(str) + tableIdentity[key];
                                                        SqlParameters[ordinal] = num12 != tableIdentity[key] ? new SqlParameter("@" + name, (object)num12) : new SqlParameter("@" + name, sdr[name]);
                                                    }
                                                    else
                                                    {
                                                        if (!string.IsNullOrEmpty(info.ConditionColumn7) && info.ConditionColumn7.Split('|')[0] == name)
                                                        {
                                                            string key = info.ConditionColumn7.Split('|')[1];
                                                            int num14 = int.Parse(str) + tableIdentity[key];
                                                            SqlParameters[ordinal] = num14 != tableIdentity[key] ? new SqlParameter("@" + name, (object)num14) : new SqlParameter("@" + name, sdr[name]);
                                                        }
                                                        else
                                                        {
                                                            if (!string.IsNullOrEmpty(info.ConditionColumn8) && info.ConditionColumn8.Split('|')[0] == name)
                                                            {
                                                                string key = info.ConditionColumn8.Split('|')[1];
                                                                int num16 = int.Parse(str) + tableIdentity[key];
                                                                SqlParameters[ordinal] = num16 != tableIdentity[key] ? new SqlParameter("@" + name, (object)num16) : new SqlParameter("@" + name, sdr[name]);
                                                            }
                                                            else
                                                                SqlParameters[ordinal] = new SqlParameter("@" + name, sdr[name]);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        string sqlParams = "";
                        string declares = "";
                        foreach (var item in SqlParameters)
                        {
                            declares += String.Concat("declare ", item.ParameterName, ";\r\n");
                            sqlParams += String.Concat("set ", item.ParameterName, "=N'", item.Value, "';\r\n");
                        }

                        //Logger.Info("Sqlcomm : "  + declares  +"\r\n"+ Sqlcomm.ToString() + "SqlParameters: \r\n" + sqlParams);
                        //Logger.Info(String.Concat(tableIdentity[info.Name], tableName));
                        flag = this.db.Exesqlcomm(Sqlcomm, SqlParameters);

                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Combine error in line: " + ex.ToString());
                return false;
            }
            finally
            {
                if (sdr != null && !sdr.IsClosed)
                    sdr.Close();
            }
            return flag;
        }

        private string BuildInsert(SqlDataReader reader, string tbName, bool onOff)
        {
            StringBuilder stringBuilder = new StringBuilder();
            if (onOff)
                stringBuilder.Append("SET IDENTITY_INSERT [dbo].[" + tbName + "] ON ");
            stringBuilder.Append(" INSERT INTO ");
            stringBuilder.Append("[dbo].[");
            stringBuilder.Append(tbName);
            stringBuilder.Append("]");
            stringBuilder.Append("(");
            int num1 = 0;
            for (int ordinal = 0; ordinal < reader.FieldCount; ++ordinal)
            {
                string name = reader.GetName(ordinal);
                stringBuilder.Append("[");
                stringBuilder.Append(name);
                stringBuilder.Append("]");
                ++num1;
                if (num1 < reader.FieldCount)
                    stringBuilder.Append(",");
            }
            stringBuilder.Append(")");
            stringBuilder.Append(" VALUES ");
            int num2 = 0;
            stringBuilder.Append("(");
            for (int ordinal = 0; ordinal < reader.FieldCount; ++ordinal)
            {
                string name = reader.GetName(ordinal);
                stringBuilder.Append("@");
                stringBuilder.Append(name);
                ++num2;
                if (num2 < reader.FieldCount)
                    stringBuilder.Append(",");
            }
            stringBuilder.Append(")");
            if (onOff)
                stringBuilder.Append(" SET IDENTITY_INSERT [dbo].[" + tbName + "] OFF");
            return stringBuilder.ToString();
        }

        public static string PlusActiveNumber(string code, int max)
        {
            if (!CombineBussiness.IsActiveNumber(code))
                return code == null ? "" : code;
            string[] strArray = code.Split('-');
            int num = int.Parse(strArray[2]) + max;
            return strArray[0] + "-" + strArray[1] + "-" + (object)num;
        }

        public static bool IsActiveNumber(string code)
        {
            if (string.IsNullOrEmpty(code))
                return false;
            return code.Split('-').Length == 3;
        }
    }
}
