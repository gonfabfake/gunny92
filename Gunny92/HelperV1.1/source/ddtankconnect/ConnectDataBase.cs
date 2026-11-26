using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ddtankconnect
{
    public class ConnectDataBase
    {
        private SqlConnection SQLConnect;
        private static string mConnectionString = ConfigurationSettings.AppSettings["conString"];
        private string mMessage = "";

        public static string Prefix => "";

        public static string ConnectionString
        {
            set => ConnectDataBase.mConnectionString = value;
            get => ConnectDataBase.mConnectionString;
        }

        public string Message => this.mMessage;

        public ConnectDataBase() => this.SQLConnect = new SqlConnection(ConnectDataBase.ConnectionString);

        public ConnectDataBase(string StrConnect)
        {
            try
            {
                this.SQLConnect = new SqlConnection();
                this.SQLConnect.ConnectionString = StrConnect;
                this.SQLConnect.Open();
                ConnectDataBase.mConnectionString = StrConnect;
            }
            catch (Exception ex)
            {
                this.mMessage = ex.ToString();
            }
            finally
            {
                this.SQLConnect.Close();
            }
        }

        public void CloseConnect() => this.SQLConnect.Close();

        public bool StillConnect => (this.SQLConnect == null ? 0 : (this.SQLConnect.State != ConnectionState.Closed ? 1 : 0)) != 0;

        public DataTable Query(string strQuery)
        {
            DataTable dataTable = new DataTable();
            try
            {
                this.SQLConnect.Open();
                if (this.StillConnect)
                {
                    try
                    {
                        new SqlDataAdapter(strQuery, this.SQLConnect).Fill(dataTable);
                    }
                    catch (Exception ex)
                    {
                        this.mMessage = ex.Message;
                    }
                }
                this.SQLConnect.Close();
            }
            catch
            {
            }
            return dataTable;
        }

        public int ExcuteGetRowAffected(string strCommand)
        {
            int num;
            if (this.StillConnect)
            {
                try
                {
                    num = new SqlCommand(strCommand, this.SQLConnect).ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    this.mMessage = ex.Message;
                    num = 0;
                }
            }
            else
                num = 0;
            return num;
        }

        public int ExcuteGetRowAffected(SqlCommand cm)
        {
            int num;
            if (this.StillConnect)
            {
                try
                {
                    num = cm.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    this.mMessage = ex.Message;
                    num = 0;
                }
            }
            else
                num = 0;
            return num;
        }

        public bool Excute(string strCommand)
        {
            this.SQLConnect.Open();
            bool flag;
            if (this.StillConnect)
            {
                try
                {
                    new SqlCommand(strCommand, this.SQLConnect).ExecuteNonQuery();
                    this.SQLConnect.Close();
                    flag = true;
                }
                catch (Exception ex)
                {
                    this.mMessage = ex.Message;
                    this.SQLConnect.Close();
                    flag = false;
                }
            }
            else
            {
                this.SQLConnect.Close();
                flag = false;
            }
            return flag;
        }

        public SqlDataReader ExcuteReaderOneRecord(string strCommand)
        {
            SqlDataReader sqlDataReader;
            if (this.StillConnect)
            {
                try
                {
                    sqlDataReader = new SqlCommand(strCommand, this.SQLConnect).ExecuteReader();
                }
                catch (Exception ex)
                {
                    this.mMessage = ex.Message;
                    sqlDataReader = (SqlDataReader)null;
                }
            }
            else
                sqlDataReader = (SqlDataReader)null;
            return sqlDataReader;
        }
    }
}
