// ddtank_helper.ham
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using bt;
using ddtank_helper;
using DDTank_Helper;
using ddtankconnect;
using Microsoft.Win32;
using zlib;

public class ham
{
    public WebClient client = new WebClient();

    public string haizz = DateTime.Now.Day.ToString() + DateTime.Now.Month + DateTime.Now.Year + DateTime.Now.Minute;

    public static string IP = "31.170.164.129";

    public static string hostcheck = "tieudao.esy.es";

    private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();

    private RegistryKey baseRegistryKey = Registry.LocalMachine;

    public string SubKey
    {
        get
        {
            return subKey;
        }
        set
        {
            subKey = value;
        }
    }

    public RegistryKey BaseRegistryKey
    {
        get
        {
            return baseRegistryKey;
        }
        set
        {
            baseRegistryKey = value;
        }
    }

    public string timfile()
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Title = "Chon file item xml de rip";
        openFileDialog.Filter = "xml ddtank file (*.xml)|*.xml";
        openFileDialog.CheckFileExists = true;
        openFileDialog.Multiselect = false;
        string result = "";
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            result = openFileDialog.FileName;
        }
        return result;
    }

    public string timfiletxt()
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Title = "Chon file txt chua noi dung thong bao";
        openFileDialog.Filter = "File thong bao (*.txt)|*.txt";
        openFileDialog.CheckFileExists = true;
        openFileDialog.Multiselect = false;
        string result = "";
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            result = openFileDialog.FileName;
        }
        return result;
    }

    public string luufile()
    {
        FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
        string result = "";
        if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
        {
            result = folderBrowserDialog.SelectedPath;
        }
        return result;
    }

    public void download(string duongdandown, string duongdanluu)
    {
        try
        {
            string tempFilePath = Path.GetTempFileName();

            client.DownloadFile(duongdandown, tempFilePath);

            byte[] fileData = File.ReadAllBytes(tempFilePath);

            if (NewCrypto.IsEncrypted(fileData))
            {
                byte[] decryptedData = NewCrypto.Decry(fileData);

                File.WriteAllBytes(duongdanluu, decryptedData);
            }
            else
            {
                if (File.Exists(duongdanluu))
                {
                    File.Delete(duongdanluu);
                }

                File.Move(tempFilePath, duongdanluu);
            }

            PathMgr.IsdownloadOK = true;
        }
        catch (Exception ex)
        {
            PathMgr.IsdownloadOK = false;
        }
    }

    public string docfile(string duongdan)
    {
        StreamReader streamReader = File.OpenText(duongdan);
        return streamReader.ReadToEnd();
    }

    public void hamchen(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertShop_Goods-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenQuestlist(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertQuest-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenQuestcondiction(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertQuestCondiction-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenQuestGoods(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertQuest_Goods-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenbomb(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertBallConfig-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenballlist(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertBallList-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenShopList(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertShop-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenChauBau(string sql)
    {
        FileStream fileStream = new FileStream("Query\\InsertRune-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void ShopGoodsShowList(string sql)
    {
        FileStream fileStream = new FileStream("Query\\ShopGoodsShowList-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenmap(string sql)
    {
        FileStream fileStream = new FileStream("Query\\GameMap-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenNPC(string sql)
    {
        FileStream fileStream = new FileStream("Query\\NPC_Info-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenPET(string sql)
    {
        FileStream fileStream = new FileStream("Query\\Pet_Template_Info-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenpetskill(string sql)
    {
        FileStream fileStream = new FileStream("Query\\Pet_Skill_Info-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenpetelement(string sql)
    {
        FileStream fileStream = new FileStream("Query\\Pet_Skill_Element_Info-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenpetskilltemplate(string sql)
    {
        FileStream fileStream = new FileStream("Query\\Pet_Skill_Template_Info-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void hamchenStrengthenGoods(string sql)
    {
        FileStream fileStream = new FileStream("Query\\ItemStrengThenGoods-" + haizz + ".sql", FileMode.Append, FileAccess.Write, FileShare.None);
        StreamWriter streamWriter = new StreamWriter(fileStream);
        streamWriter.WriteLine(sql);
        streamWriter.Flush();
        streamWriter.Close();
        fileStream.Close();
    }

    public void decompressFile(string inFile, string outFile)
    {
        FileStream fileStream = new FileStream(outFile, FileMode.Create);
        ZOutputStream zOutputStream = new ZOutputStream(fileStream);
        FileStream fileStream2 = new FileStream(inFile, FileMode.Open);
        try
        {
            Stream input = fileStream2;
            Stream output = zOutputStream;
            CopyStream(ref input, ref output);
            zOutputStream = (ZOutputStream)output;
            fileStream2 = (FileStream)input;
        }
        finally
        {
            zOutputStream.Close();
            fileStream.Close();
            fileStream2.Close();
        }
    }

    public static void CopyStream(ref Stream input, ref Stream output)
    {
        byte[] buffer = new byte[8136];
        for (int num = input.Read(buffer, 0, 8136); num > 0; num = input.Read(buffer, 0, 8136))
        {
            output.Write(buffer, 0, num);
        }
        output.Flush();
    }

    public void taothumuc(string duongdan)
    {
        Directory.CreateDirectory(duongdan.Replace("\r", "").Replace("\n", "").Replace("\r\n", ""));
    }

    public void xoathumuc(string duongdan)
    {
    }

    public void makebomb(string duongdanfilecrater, string thumucserver, string tenbomb)
    {
        string[] directories = Directory.GetDirectories(duongdanfilecrater);
        string[] array = directories;
        foreach (string text in array)
        {
            FileInfo fileInfo = new FileInfo(string.Format("{0}\\{1}", text, "crater.png"));
            if (File.Exists(fileInfo.FullName))
            {
                using (Bitmap bitmap = new Bitmap(fileInfo.FullName))
                {
                    Tile tile = new Tile(bitmap, digable: true);
                    FileInfo fileInfo2 = new FileInfo(thumucserver + "\\" + text.Replace("temp\\cr\\", "") + ".bomb");
                    FileStream fileStream = File.Create(fileInfo2.FullName);
                    BinaryWriter binaryWriter = new BinaryWriter(fileStream);
                    binaryWriter.Write(tile.Width);
                    binaryWriter.Write(tile.Height);
                    binaryWriter.Flush();
                    fileStream.Write(tile.Data, 0, tile.Data.Length);
                    fileStream.Close();
                    bitmap.Dispose();
                }
            }
        }
    }

    public void DeleteFolder(string path)
    {
        DirectoryInfo directoryInfo = new DirectoryInfo(path);
        DirectoryInfo[] directories = directoryInfo.GetDirectories();
        FileInfo[] files = directoryInfo.GetFiles();
        if (directories != null)
        {
            DirectoryInfo[] array = directories;
            foreach (DirectoryInfo directoryInfo2 in array)
            {
                DeleteFolder(directoryInfo2.FullName);
                Console.WriteLine("Da xoa folder:" + directoryInfo2.FullName);
            }
        }
        if (files != null)
        {
            FileInfo[] array2 = files;
            foreach (FileInfo fileInfo in array2)
            {
                File.Delete(fileInfo.FullName);
                Console.WriteLine("Xoa File: " + fileInfo.FullName);
            }
        }
        Directory.Delete(path);
    }

    public bool checkIP(string hosting)
    {
        IPAddress[] hostAddresses = Dns.GetHostAddresses(hosting);
        string a = hostAddresses[0].ToString();
        Ping ping = new Ping();
        PingReply pingReply = ping.Send(hosting);
        if (a == IP && pingReply.RoundtripTime > 20L)
        {
            return true;
        }
        return false;
    }

    public void makemap(string duongdanmap, string thumucserver)
    {
        string[] directories = Directory.GetDirectories(duongdanmap);
        if (directories.Length <= 0 || string.IsNullOrEmpty(thumucserver))
        {
            return;
        }
        if (!Directory.Exists(thumucserver))
        {
            Directory.CreateDirectory(thumucserver);
        }
        string[] array = directories;
        foreach (string arg in array)
        {
            FileInfo fileInfo = new FileInfo(string.Format("{0}\\{1}", arg, "fore.png"));
            if (File.Exists(fileInfo.FullName))
            {
                Bitmap bitmap = new Bitmap(fileInfo.FullName);
                Tile tile = new Tile(bitmap, digable: true);
                FileInfo fileInfo2 = new FileInfo(string.Format("{0}\\{1}\\{2}", thumucserver, fileInfo.Directory.Name, "fore.map"));
                if (!Directory.Exists(fileInfo2.DirectoryName))
                {
                    Directory.CreateDirectory(fileInfo2.DirectoryName);
                }
                FileStream fileStream = File.Create(fileInfo2.FullName);
                BinaryWriter binaryWriter = new BinaryWriter(fileStream);
                binaryWriter.Write(tile.Width);
                binaryWriter.Write(tile.Height);
                binaryWriter.Flush();
                fileStream.Write(tile.Data, 0, tile.Data.Length);
                fileStream.Close();
            }
            fileInfo = new FileInfo(string.Format("{0}\\{1}", arg, "dead.png"));
            if (File.Exists(fileInfo.FullName))
            {
                Bitmap bitmap2 = new Bitmap(fileInfo.FullName);
                Tile tile2 = new Tile(bitmap2, digable: true);
                FileInfo fileInfo3 = new FileInfo(string.Format("{0}\\{1}\\{2}", thumucserver, fileInfo.Directory.Name, "dead.map"));
                if (!Directory.Exists(fileInfo3.DirectoryName))
                {
                    Directory.CreateDirectory(fileInfo3.DirectoryName);
                }
                FileStream fileStream2 = File.Create(fileInfo3.FullName);
                BinaryWriter binaryWriter2 = new BinaryWriter(fileStream2);
                binaryWriter2.Write(tile2.Width);
                binaryWriter2.Write(tile2.Height);
                binaryWriter2.Flush();
                fileStream2.Write(tile2.Data, 0, tile2.Data.Length);
                fileStream2.Close();
            }
        }
    }

    public string EncryptString(string Message, string Passphrase)
    {
        UTF8Encoding uTF8Encoding = new UTF8Encoding();
        MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
        byte[] key = mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(Passphrase));
        TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
        tripleDESCryptoServiceProvider.Key = key;
        tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
        tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
        byte[] bytes = uTF8Encoding.GetBytes(Message);
        byte[] inArray;
        try
        {
            ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateEncryptor();
            inArray = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
        }
        finally
        {
            tripleDESCryptoServiceProvider.Clear();
            mD5CryptoServiceProvider.Clear();
        }
        return Convert.ToBase64String(inArray);
    }

    public bool Write(string KeyName, object Value)
    {
        try
        {
            RegistryKey registryKey = baseRegistryKey;
            RegistryKey registryKey2 = registryKey.CreateSubKey(subKey);
            registryKey2.SetValue(KeyName.ToUpper(), Value);
            Registry.LocalMachine.OpenSubKey("Software", writable: true);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public string Read(string KeyName)
    {
        RegistryKey registryKey = baseRegistryKey;
        RegistryKey registryKey2 = registryKey.OpenSubKey(subKey);
        if (registryKey2 == null)
        {
            return null;
        }
        try
        {
            return (string)registryKey2.GetValue(KeyName.ToUpper());
        }
        catch (Exception)
        {
            return null;
        }
    }

    private string de2(string str)
    {
        string text = "";
        for (int num = str.Length - 1; num >= 0; num--)
        {
            text += str[num];
        }
        return text;
    }

    public byte[] encryptData(string data)
    {
        MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
        UTF8Encoding uTF8Encoding = new UTF8Encoding();
        return mD5CryptoServiceProvider.ComputeHash(uTF8Encoding.GetBytes(data));
    }

    public string md5(string data)
    {
        return BitConverter.ToString(encryptData(data)).Replace("-", "").ToLower();
    }

    public bool Check()
    {
        string text = Read("HASHCODE");
        string text2 = "";
        ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("Select * From Win32_BaseBoard");
        foreach (ManagementObject item in managementObjectSearcher.Get())
        {
            text2 = item["SerialNumber"].ToString();
        }
        string passphrase = "we907970O*&^%$$%^%&^*&(*)(*_ujiqwhofiwe98f932823)(*&^%$#@#$%^&*()";
        string text3 = "abcdefghiklmnopqrstuvxyz01234567890ABCDEFGHIGKLMNOPQRTVOUWZ";
        string text4 = "";
        EncryptString(text2, passphrase);
        Random random = new Random();
        for (int i = 0; i <= 30; i++)
        {
            int index = random.Next(text3.Length - 1);
            text4 += text3[index];
        }
        WebClient webClient = new WebClient();
        string address = "http://" + hostcheck + "/check.php?Action=gettime&code=" + text4 + "&pubkey=" + text + "&mid=" + text2;
        string text5 = webClient.DownloadString(address).Replace("0", "a").Replace("1", "b")
            .Replace("2", "c")
            .Replace("3", "d")
            .Replace("4", "e")
            .Replace("-", "");
        if (text == null)
        {
            return false;
        }
        if (text5 == "0")
        {
            return false;
        }
        string text6 = de2(text + text5 + md5(text5) + md5(text + text5) + text4 + text2);
        string[] array = webClient.DownloadString("http://" + hostcheck + "/check.php?Action=check&key=" + text6 + "&code=" + text4 + "&pubkey=" + text + "&mid=" + text2).Split('\r');
        if (text6.Trim() == array[0].Trim())
        {
            return true;
        }
        return false;
    }

    public int SelectSQL(string Colum, string Table)
    {
        string connectionString = ConnectDataBase.ConnectionString;
        string cmdText = "Select max(" + Colum + ") from " + Table;
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable.Rows[0][0].ToInt();
        }
        catch
        {
            return 1;
        }
    }

    public DataTable SelectID(string sqlconnect, string value, bool chinhxac)
    {
        string cmdText = (!chinhxac) ? ("Select UserID from Sys_Users_Detail where UserName like '%" + value + "%'or NickName like N'%" + value + "%'") : ("Select UserID from Sys_Users_Detail where UserName =" + value + "or NickName = N'" + value + "'");
        SqlConnection sqlConnection = new SqlConnection(sqlconnect);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable;
        }
        catch
        {
            return null;
        }
    }

    public DataTable SelectUserInfo(string Name, string tankdb, string memberdb, bool chinhxac)
    {
        string connectionString = ConnectDataBase.ConnectionString;
        string cmdText = (!chinhxac) ? ("SELECT tab1.UserName, tab1.NickName, tab1.UserID, tab1.IsExist, tab3.Password, tab3.Email As UserEmail FROM [" + tankdb + "].[dbo].[Sys_Users_Detail] tab1 INNER JOIN [" + memberdb + "].[dbo].[Mem_Users] tab2   ON tab1.UserName = tab2.UserName COLLATE DATABASE_DEFAULT INNER JOIN [" + memberdb + "].[dbo].[Mem_UserInfo] tab3 ON tab3.UserId = tab2.UserId where  tab1.UserName like '%" + Name + "%' or tab1.NickName like N'%" + Name + "%'") : ("SELECT tab1.UserName, tab1.NickName, tab1.UserID, tab1.IsExist, tab3.Password, tab3.Email As UserEmail FROM [" + tankdb + "].[dbo].[Sys_Users_Detail] tab1 INNER JOIN [" + memberdb + "].[dbo].[Mem_Users] tab2   ON tab1.UserName = tab2.UserName COLLATE DATABASE_DEFAULT INNER JOIN [" + memberdb + "].[dbo].[Mem_UserInfo] tab3 ON tab3.UserId = tab2.UserId where  tab1.UserName = '" + Name + "' or tab1.NickName = '" + Name + "'");
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable;
        }
        catch
        {
            return null;
        }
    }

    public DataTable SelectUserInfo(string Name, string tankdb, bool chinhxac)
    {
        string connectionString = ConnectDataBase.ConnectionString;
        string cmdText = (!chinhxac) ? ("SELECT     dbo.Sys_User_Info.Email AS Expr1, dbo.Sys_User_Info.Password AS Expr2, dbo.Sys_User_Info.Password2, dbo.Sys_Users_Detail.*\r\n                        FROM         dbo.Sys_Users_Detail INNER JOIN\r\n                      dbo.Sys_User_Info ON dbo.Sys_Users_Detail.UserName = dbo.Sys_User_Info.UserName\r\n                     where dbo.Sys_Users_Detail.UserName like N'%" + Name + "%' or dbo.Sys_Users_Detail.NickName like N'%" + Name + "%'") : ("SELECT     dbo.Sys_User_Info.Email AS Expr1, dbo.Sys_User_Info.Password AS Expr2, dbo.Sys_User_Info.Password2, dbo.Sys_Users_Detail.*\r\n                            FROM         dbo.Sys_Users_Detail INNER JOIN\r\n                      dbo.Sys_User_Info ON dbo.Sys_Users_Detail.UserName = dbo.Sys_User_Info.UserName\r\n                        where dbo.Sys_Users_Detail.UserName = '" + Name + "' or dbo.Sys_Users_Detail.NickName = '" + Name + "'");
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable;
        }
        catch
        {
            return null;
        }
    }

    public string SelectEmail(int UserID)
    {
        string connectionString = ConnectDataBase.ConnectionString;
        string cmdText = "Select UserEmail from Sys_User_Info where UserID = " + UserID;
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable.Rows[0][0].ToString();
        }
        catch
        {
            return "";
        }
    }

    public int SelectUserID(string UserName)
    {
        string connectionString = ConfigurationSettings.AppSettings["member"];
        string cmdText = "Select UserID from Mem_Users where UserName = '" + UserName + "'";
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        sqlConnection.Open();
        try
        {
            SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
            sqlCommand.CommandType = CommandType.Text;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            sqlCommand.Dispose();
            return dataTable.Rows[0][0].ToInt();
        }
        catch
        {
            return 0;
        }
    }

    public string GetHDDSerialNumber(string drive)
    {
        if (drive == "" || drive == null)
        {
            drive = "C";
        }
        ManagementObject managementObject = new ManagementObject("Win32_LogicalDisk.DeviceID=\"" + drive + ":\"");
        managementObject.Get();
        return managementObject["VolumeSerialNumber"].ToString();
    }

    public string Encrypt(string toEncrypt, bool useHashing)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(toEncrypt);
        byte[] key;
        if (useHashing)
        {
            MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
            key = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("iloveit1208"));
        }
        else
        {
            key = Encoding.UTF8.GetBytes("iloveit1208");
        }
        TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
        tripleDESCryptoServiceProvider.Key = key;
        tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
        tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
        TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider2 = tripleDESCryptoServiceProvider;
        ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider2.CreateEncryptor();
        byte[] array = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
        return Convert.ToBase64String(array, 0, array.Length);
    }

    public static string Utf8ToUtf16(string utf8String)
    {
        List<byte> list = new List<byte>(utf8String.Length);
        for (int i = 0; i < utf8String.Length; i++)
        {
            byte b = (byte)utf8String[i];
            if (b > 0)
            {
                list.Add(b);
            }
        }
        return Encoding.UTF8.GetString(list.ToArray());
    }

    public string LocalIPAddress()
    {
        string result = "";
        IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
        IPAddress[] addressList = hostEntry.AddressList;
        foreach (IPAddress iPAddress in addressList)
        {
            if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
            {
                result = iPAddress.ToString();
                break;
            }
        }
        return result;
    }
}
