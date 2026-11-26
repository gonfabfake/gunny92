// Decompiled with JetBrains decompiler
// Type: Nhok.YMSG.SocketClient
// Assembly: ddtank helper, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: D3E56799-80AE-4BFA-AFD0-1710DFAE6AA0
// Assembly location: E:\crack tool ddtank helper 9.0\ddtank helper-cleaned.exe

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Nhok.YMSG
{
  public class SocketClient
  {
    private const int BUFFER_SIZE = 32767;
    private byte[] m_byteData = new byte[(int) short.MaxValue];
    private Socket m_sktClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    private string m_strIP;
    private int m_iPort;
    private bool m_bSent = false;

    public bool isConnected => this.m_sktClient.Connected;

    public int socketId => 0;

    public event SocketClient.onConnectEventHandler onConnect;

    public event SocketClient.onDataArrivalEventHandler onDataArrival;

    public SocketClient(int _iPort)
    {
      this.m_iPort = _iPort;
      this.m_sktClient.SendTimeout = 500;
      this.m_sktClient.ReceiveTimeout = 500;
    }

    public string IP
    {
      set => this.m_strIP = value;
    }

    public void Connect()
    {
      IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Parse(this.m_strIP), this.m_iPort);
      try
      {
        this.m_sktClient.BeginConnect((EndPoint) ipEndPoint, new AsyncCallback(this.SockConnected), (object) this.m_sktClient);
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
      }
    }

    public void disconnect() => this.m_sktClient.Disconnect(true);

    private void SockConnected(IAsyncResult ar)
    {
      this.m_sktClient = (Socket) ar.AsyncState;
      if (!this.isConnected)
        return;
      Console.WriteLine("Sock is now Connected");
      try
      {
        this.m_sktClient.BeginReceive(this.m_byteData, 0, (int) short.MaxValue, SocketFlags.None, new AsyncCallback(this.sockDataArrival), (object) this.m_sktClient);
      }
      catch (Exception ex)
      {
        Console.WriteLine("SockConnect:\n " + ex.ToString());
      }
      if (this.onConnect == null)
        return;
      this.onConnect();
    }

    private void sockDataArrival(IAsyncResult ar)
    {
      try
      {
        Socket asyncState = (Socket) ar.AsyncState;
        int count = asyncState.EndReceive(ar);
        if (count <= 0)
          return;
        byte[] numArray = new byte[count];
        Buffer.BlockCopy((Array) this.m_byteData, 0, (Array) numArray, 0, count);
        Array.Clear((Array) this.m_byteData, 0, this.m_byteData.Length);
        string Data = Encoding.GetEncoding(1252).GetString(numArray);
        asyncState.BeginReceive(this.m_byteData, 0, (int) short.MaxValue, SocketFlags.None, new AsyncCallback(this.sockDataArrival), (object) asyncState);
        if (this.onDataArrival == null)
          return;
        this.onDataArrival(Data, numArray.Length, numArray);
      }
      catch (Exception ex)
      {
        Console.WriteLine("sockDatArrival" + ex.ToString());
      }
    }

    public void Send(string data)
    {
      try
      {
        Encoding.Default.GetBytes(data);
        byte[] buffer = new byte[data.Length];
        for (int index = 0; index < data.Length; ++index)
          buffer[index] = (byte) data[index];
        this.m_sktClient.BeginSend(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(this.sockSendEnd), (object) this.m_sktClient);
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.ToString());
      }
    }

    private void sockSendEnd(IAsyncResult ar)
    {
      this.m_sktClient = (Socket) ar.AsyncState;
      try
      {
        this.m_sktClient.EndSend(ar);
      }
      catch (Exception ex)
      {
        Console.WriteLine("sndEnd " + ex.ToString());
      }
    }

    public delegate void onConnectEventHandler();

    public delegate void onDataArrivalEventHandler(string Data, int BytesTotal, byte[] data);
  }
}
