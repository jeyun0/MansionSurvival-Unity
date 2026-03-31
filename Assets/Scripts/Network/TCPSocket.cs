using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System;
using System.Drawing;
using System.Threading;
using System.IO;

public class TCPSocket : MonoBehaviour
{
    public GameObject ph;
    public GameObject loginCanvas;
    public GameObject gameManager;

    PacketHandler handler;
    Socket sock;
    bool IsConnected = false;
    int screenTime = 0;
    public string ipAddress;
    public int port;

    void Awake()
    {
        DontDestroyOnLoad(this);
        Application.targetFrameRate = 60;
        sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    }

    void Update()
    {
        if (IsConnected)
        {
            try
            {
                if (((sock.Poll(1000, SelectMode.SelectRead) && (sock.Available == 0)) || !sock.Connected))
                {
                    IsConnected = false;
                    sock.Close();

                    PopUpSystem pop = gameManager.GetComponent<PopUpSystem>();
                    PopUpSystem.PopUpSocketError("서버가 종료되었습니다.");
                }
                else
                {
                    while (sock.Available > 0)
                    {
                        byte[] header = new byte[4];
                        sock.Receive(header, 4, SocketFlags.None);

                        Array.Reverse(header);
                        int dataCount = BitConverter.ToInt32(header, 0);

                        if (dataCount > 0)
                        {
                            byte[] data = new byte[dataCount];

                            sock.Receive(data, dataCount, SocketFlags.None);
                            object json = JsonConvert.DeserializeObject(Encoding.UTF8.GetString(data));

                            handler.MessageReceive(JObject.FromObject(json));
                        }
                    }
                }
            }
            catch (SocketException e)
            {
                Check(e);
            }
        }
    }

    public void Connect()
    {
        handler = ph.GetComponent<PacketHandler>();
        try
        {
            var ep = new IPEndPoint(IPAddress.Parse(ipAddress), port);
            sock.Connect(ep);

            IsConnected = true;

            loginCanvas.gameObject.SetActive(true);
        }
        catch (SocketException e)
        {
            Check(e);
        }
    }
    void Check(SocketException e)
    {
        PopUpSystem pop = gameManager.GetComponent<PopUpSystem>();
        switch (e.SocketErrorCode)
        {
            case SocketError.ConnectionAborted:
                PopUpSystem.PopUpSocketError("서버 접속에 실패하였습니다.");

                break;
            case SocketError.ConnectionReset:
                PopUpSystem.PopUpSocketError("서버가 종료되었습니다.");

                break;
            case SocketError.ConnectionRefused:
                PopUpSystem.PopUpSocketError("서버가 점검중입니다.");

                break;
            case SocketError.HostUnreachable:
                PopUpSystem.PopUpSocketError("WIFI 및 네트워크 상태를 확인해주세요.");

                break;
            default:
                PopUpSystem.PopUpSocketError("알수없는 오류");

                break;
        }
    }
    public void Send(JObject msg)
    {
        try
        {
            // JSON 을 문자열로 인코딩
            string tmp_msg = JsonConvert.SerializeObject(msg);

            // 4바이트 헤더를 포함한 데이터
            byte[] byteData = Encoding.UTF8.GetBytes(tmp_msg);
            byte[] sendData = new byte[4 + byteData.Length];

            sendData[0] = (byte)((Encoding.UTF8.GetByteCount(tmp_msg) >> 24) & 0xff);
            sendData[1] = (byte)((Encoding.UTF8.GetByteCount(tmp_msg) >> 16) & 0xff);
            sendData[2] = (byte)((Encoding.UTF8.GetByteCount(tmp_msg) >> 8) & 0xff);
            sendData[3] = (byte)(Encoding.UTF8.GetByteCount(tmp_msg) & 0xff);

            Array.Copy(byteData, 0, sendData, 4, byteData.Length);

            sock.Send(sendData,sendData.Length,SocketFlags.None);
        }
        catch(SocketException e)
        {
            Check(e);
        }
    }

    void OnApplicationQuit()
    {
        if (sock.Connected && IsConnected)
        {
            sock.Close();
        }
    }
}
