using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CCTV_Project_Final // ★ 본인 프로젝트 이름과 같아야 합니다!
{
    // 데이터 가방 (이벤트용)
    public class CameraDataEventArgs : EventArgs
    {
        public int CamIndex { get; set; }
        public Image Img { get; set; }
        public bool IsMotionDetected { get; set; }
    }

    // 서버 로직 클래스
    public class CCTVServer
    {
        private TcpListener server;
        private bool isRunning = false;
        public event EventHandler<CameraDataEventArgs> OnDataReceived;
        private bool[] isCameraInUse = new bool[] { false, false };

        public void StartServer(int port)
        {
            server = new TcpListener(IPAddress.Any, port);
            server.Start();
            isRunning = true;
            Thread listenThread = new Thread(ListenLoop);
            listenThread.IsBackground = true;
            listenThread.Start();
        }

        private void ListenLoop()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    int idx = AssignSlot();

                    if (idx != -1)
                    {
                        Thread clientThread = new Thread(() => HandleClient(client, idx));
                        clientThread.IsBackground = true;
                        clientThread.Start();
                    }
                    else
                    {
                        client.Close();
                    }
                }
                catch { if (!isRunning) break; }
            }
        }

        private int AssignSlot()
        {
            lock (isCameraInUse)
            {
                for (int i = 0; i < isCameraInUse.Length; i++)
                {
                    if (!isCameraInUse[i]) { isCameraInUse[i] = true; return i; }
                }
            }
            return -1;
        }

        private void HandleClient(TcpClient client, int index)
        {
            using (NetworkStream ns = client.GetStream())
            using (BinaryReader br = new BinaryReader(ns))
            {
                try
                {
                    while (client.Connected && isRunning)
                    {
                        int len = br.ReadInt32();
                        byte motion = br.ReadByte();
                        byte[] data = br.ReadBytes(len);

                        using (MemoryStream ms = new MemoryStream(data))
                        {
                            Image img = Image.FromStream(ms);
                            OnDataReceived?.Invoke(this, new CameraDataEventArgs
                            {
                                CamIndex = index,
                                Img = (Image)img.Clone(),
                                IsMotionDetected = (motion == 1)
                            });
                        }
                    }
                }
                catch { }
                finally
                {
                    lock (isCameraInUse) isCameraInUse[index] = false;
                    client.Close();
                }
            }
        }

        public void StopServer()
        {
            isRunning = false;
            server?.Stop();
        }
    }
}