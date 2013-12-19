using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Windows.Forms;
using JC2_MP_Remote_Administrator.Resource.String;

namespace JC2_MP_Remote_Administrator.Controller
{
    public class Network
    {
        public TcpClient client = new TcpClient();

        private View.frmLogin fLogin;
        private View.frmMain fMain;

        public Network(View.frmLogin f)
        {
            fLogin = f;
        }

        public void Connect(string ip, int port)
        {
            if(!client.Connected)
                client.BeginConnect(ip, port, new AsyncCallback(OnConnectResult), null);
        }

        private void OnConnectResult(IAsyncResult r)
        {
            fLogin.OnConnectResult();
        }

        public void Write(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            Write(bytes);
        }

        public void Write(byte[] bytes)
        {
            NetworkStream networkStream = client.GetStream();
            
            networkStream.BeginWrite(bytes, 0, bytes.Length, WriteCallback, null);
        }

        private void WriteCallback(IAsyncResult result)
        {
            NetworkStream networkStream = client.GetStream();
            networkStream.EndWrite(result);
        }

        public void BeginRead()
        {
            byte[] buffer = new byte[256];

            client.GetStream().BeginRead(buffer, 0, buffer.Length, ReadCallback, buffer);
        }

        private void ReadCallback(IAsyncResult result)
        {
            int read;
            NetworkStream networkStream;

            try
            {
                networkStream = client.GetStream();
                read = networkStream.EndRead(result);
            }
            catch
            {
                return;
            }

            if (read == 0)
            {
                return;
            }

            byte[] buffer = result.AsyncState as byte[];
            string data = Encoding.UTF8.GetString(buffer, 0, read);

            // This is where data should be handled

            networkStream.BeginRead(buffer, 0, buffer.Length, ReadCallback, buffer);
        }
    }
}