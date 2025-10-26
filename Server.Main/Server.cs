using Common.Domain;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Server.Main
{
    public class Server
    {
        private Socket serverSoket;
        private List<ClientHandler> clients = new List<ClientHandler>();
        private List<Zaposleni> zaposleni = new List<Zaposleni>();
        internal void Start()
        {
            if (serverSoket == null)
            {
                serverSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSoket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9000));
                serverSoket.Listen(5);
            }
        }

        internal void ObradiKlijente()
        {
            try
            {
                while (true)
                {
                    Socket clientSocket = serverSoket.Accept();
                    ClientHandler handler = new ClientHandler(clientSocket, zaposleni);
                    clients.Add(handler);
                    handler.OdjavljeniZaposleni += Handler_OdjavljeniZaposleni;
                    Thread requestThread = new Thread(handler.ObradiZahteve);
                    requestThread.Start();
                }
            }
            catch (SocketException ex)
            {
                Debug.WriteLine(">>>>> " + ex.Message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(">>>>> " + ex.Message);
            }
        }

        private void Handler_OdjavljeniZaposleni(object sender, EventArgs e)
        {
            clients.Remove((ClientHandler)sender);
        }

        internal void Close()
        {
            serverSoket?.Close();
            serverSoket = null;
            foreach (var client in clients.ToList())
            {
                client.CloseSocket();
            }
        }
    }
}
