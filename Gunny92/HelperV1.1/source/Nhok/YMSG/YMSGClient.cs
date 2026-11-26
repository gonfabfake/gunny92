// Decompiled with JetBrains decompiler
// Type: Nhok.YMSG.YMSGClient
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace Nhok.YMSG
{
  public class YMSGClient
  {
    private List<string> ListMess = new List<string>();
    private string m_strUser;
    private string m_strPassWord;
    private YMSGClass m_ymsgClass;
    private SocketClient m_sktClient;
    private DataTable m_dtMess;
    private bool m_bLogined;
    private string m_strTargetUser;
    private string m_strResult;
    private DataSet m_dtsSaveMess;

    public event YMSGClient.OnSenddingEventHandler onSendding;

    public event YMSGClient.OnSentEventHandler onSent;

    public event YMSGClient.OnReceiveMessegerEventHandler onReceiveMesseger;

    public YMSGClient(string _strUser, string _strPassWord)
    {
      this.m_strUser = _strUser;
      this.m_strPassWord = _strPassWord;
    }

    public YMSGClient()
    {
      this.m_ymsgClass = new YMSGClass();
      this.m_sktClient = new SocketClient(5050);
      this.m_sktClient.onConnect += new SocketClient.onConnectEventHandler(this.OnConnected);
      this.m_sktClient.onDataArrival += new SocketClient.onDataArrivalEventHandler(this.OnReceived);
      this.m_dtMess = new DataTable();
      this.m_dtMess.Columns.Add("FromUser");
      this.m_dtMess.Columns.Add("Mess");
      this.m_bLogined = false;
      this.m_dtsSaveMess = new DataSet();
    }

    public void Login()
    {
      this.m_sktClient.IP = this.m_ymsgClass.GetBestIP();
      this.m_sktClient.Connect();
    }

    public void Login(string _strUser, string _strPassWord)
    {
      this.m_strUser = _strUser;
      this.m_strPassWord = _strPassWord;
      this.Login();
    }

    public void Logout() => this.m_sktClient.disconnect();

    public bool Logined => this.m_bLogined;

    public DataTable Messeger => this.m_dtMess;

    public string[] LastMessger
    {
      get
      {
        string[] strArray1;
        if (this.m_dtMess.Rows.Count > 0)
        {
          string[] strArray2 = new string[2]
          {
            this.m_dtMess.Rows[0][0].ToString(),
            this.m_dtMess.Rows[0][1].ToString()
          };
          this.m_dtMess.Rows.RemoveAt(0);
          strArray1 = strArray2;
        }
        else
          strArray1 = (string[]) null;
        return strArray1;
      }
    }

    public void Send(string _strTargetUser, string _strMess)
    {
      _strMess = _strMess.Replace("\n", "");
      _strMess = _strMess.Replace("\r", "");
      if (this.onSendding != null)
        this.onSendding(_strMess, _strTargetUser);
      if ((!(_strMess != "") || _strMess.Length <= 0 ? 1 : (!(_strMess != "<b>\n") ? 1 : 0)) != 0)
        return;
      this.m_sktClient.Send(this.m_ymsgClass.GetSendMessPacket(this.m_strUser, _strTargetUser, _strMess));
      if (this.onSent == null)
        return;
      this.onSent(_strMess, _strTargetUser);
    }

    private void OnConnected() => this.m_sktClient.Send(this.m_ymsgClass.GetPacketLogin(this.m_strUser));

    private void OnReceived(string _strDataReceive, int _iBytesTotal, byte[] data)
    {
      switch (_strDataReceive[11])
      {
        case '\x0006':
          this.InWardMess(_strDataReceive, data);
          break;
        case 'U':
          this.m_bLogined = true;
          break;
        case 'W':
          this.Login(_strDataReceive);
          break;
      }
    }

    private void Login(string _strDataReceive)
    {
      string challenge = this.m_ymsgClass.GetChallenge(_strDataReceive);
      string[] ytCrumb = this.m_ymsgClass.GetYTCrumb(this.m_ymsgClass.GetTocken(challenge, this.m_strUser, this.m_strPassWord));
      string Y = ytCrumb[0];
      string T = ytCrumb[1];
      string Crumb = ytCrumb[2];
      this.m_sktClient.Send(this.m_ymsgClass.GetLoginPacket(this.m_strUser, challenge, Y, T, Crumb, false));
    }

    private void InWardMess(string _strDataReceive, byte[] data)
    {
      string[] strArray = Regex.Split(_strDataReceive, "À€");
      string _strFromUser = strArray[1];
      string str = "";
      for (int index = 2; index < strArray.Length; ++index)
      {
        if (strArray[index] == "455")
        {
          str = strArray[index + 1];
          break;
        }
      }
      while (this.ListMess.Count > 100)
        this.ListMess.RemoveAt(0);
      if (this.ListMess.Contains(str))
        return;
      this.ListMess.Add(str);
      int index1 = 0;
      int num = 0;
      bool flag = false;
      for (int index2 = 0; index2 < data.Length; ++index2)
      {
        if (!flag)
        {
          if ((data[index2] != (byte) 192 || data[index2 + 1] != (byte) 128 || data[index2 + 2] != (byte) 49 ? 1 : (data[index2 + 3] != (byte) 52 ? 1 : 0)) == 0)
          {
            index1 = index2 + 6;
            index2 += 5;
            flag = true;
          }
        }
        else if ((data[index2 + 1] != (byte) 192 ? 1 : (data[index2 + 2] != (byte) 128 ? 1 : 0)) == 0)
        {
          num = index2 + 1;
          break;
        }
      }
      string _strMessger = Encoding.UTF8.GetString(data, index1, num - index1);
      this.m_strTargetUser = _strFromUser;
      this.m_strResult = _strMessger;
      this.m_dtMess.Rows.Add((object) _strFromUser, (object) _strMessger);
      if (this.onReceiveMesseger == null)
        return;
      this.onReceiveMesseger(_strFromUser, _strMessger);
    }

    public void Ping() => this.m_sktClient.Send(this.m_ymsgClass.GetKeepAlivePacket(this.m_strUser));

    public void ChangeStatus(string strStatus) => this.m_sktClient.Send(this.m_ymsgClass.GetUpdateStatusPacket(strStatus));

    public delegate void OnSenddingEventHandler(string _strMesseger, string _strTargetUser);

    public delegate void OnSentEventHandler(string _strMesseger, string _strTargetUser);

    public delegate void OnReceiveMessegerEventHandler(string _strFromUser, string _strMessger);
  }
}
