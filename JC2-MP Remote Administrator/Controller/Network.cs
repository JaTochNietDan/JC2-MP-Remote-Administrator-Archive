using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Windows.Forms;
using JC2_MP_Remote_Administrator.Resource.String;
using System.Net;

namespace JC2_MP_Remote_Administrator.Controller
{
    public class Network
    {
        public UdpClient client = new UdpClient();

        private View.frmLogin fLogin;
        private View.frmMain fMain;

        private IPEndPoint IP;

        public bool Authed {get; private set;}

        public Network(View.frmLogin f)
        {
            fLogin = f;
        }

        public void Connect(string ip, int port, string username, string password)
        {
            IP = new IPEndPoint(IPAddress.Parse(ip), port);

            client = new UdpClient(ip, 9890);

            Write("Hey"); 
        }

        private void OnSendResult(IAsyncResult r)
        {
            BeginRead();
        }

        public void Write(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            Write(bytes);
        }

        public void Write(byte[] bytes)
        {
            client.BeginSend(bytes, bytes.Length, new AsyncCallback(OnSendResult), null);
        }

        public void BeginRead()
        {
            client.BeginReceive(new AsyncCallback(ReadCallback), null);
        }

        private void ReadCallback(IAsyncResult result)
        {
            string data = Encoding.UTF8.GetString(client.EndReceive(result, ref IP));

            fLogin.OnConnectResult();
        }
    }
}