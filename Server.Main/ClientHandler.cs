using Common.Communication;
using Common.Domain;
using Server.ApplicationLogic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;

namespace Server.Main
{
    public class ClientHandler
    {
        private Socket clientSocket;
        private CommunicationHelper helper;
        private List<Zaposleni> zaposleni;
        public EventHandler OdjavljeniZaposleni;
        public Zaposleni Zaposleni { get; set; }
        private object lockObject = new object();



        public ClientHandler(Socket klijentSoket, List<Zaposleni> zaposleni)
        {
            this.clientSocket = klijentSoket;
            this.zaposleni = zaposleni;
            helper = new CommunicationHelper(klijentSoket);
        }

        private bool kraj = false;
        internal void ObradiZahteve()
        {
            try
            {
                while (!kraj)
                {
                    Request request = helper.Receive<Request>();
                    Response response = CreateResponse(request);
                    helper.Send(response);
                }
            }
            catch (IOException)
            {
                zaposleni.Remove(Zaposleni);
            }
            finally
            {
                CloseSocket();
            }
        }

        private Response CreateResponse(Request request)
        {
            Response response = new Response();
            switch (request.Operation)
            {
                case Operation.FindEmployee:
                    response.ResponseObject = Controller.Instance.LoginEmployee((Zaposleni)request.RequestObject);
                    Zaposleni zaposleni = (Zaposleni)response.ResponseObject;
                    if (response.ResponseObject == null)
                    {
                        response.Successful = false;
                        response.Message = "Sistem ne može da pronađe zaposlenog na osnovu unetih vrednosti!";
                    }
                    else
                    {
                        if (!this.zaposleni.Contains(zaposleni))
                        {
                            this.zaposleni.Add(zaposleni);
                            Zaposleni = zaposleni;
                        }
                        else
                        {
                            response.Successful = false;
                            response.Message = "Zaposleni je već ulogovan";
                        }
                    }
                    break;
                case Operation.AddClient:
                    Controller.Instance.AddClient((Klijent)request.RequestObject);
                    break;
                case Operation.FindClients:
                    response.ResponseObject = Controller.Instance.FindClients((Klijent)request.RequestObject);
                    break;
                case Operation.LoadClient:
                    response.ResponseObject = Controller.Instance.LoadClient((Klijent)request.RequestObject);
                    break;
                case Operation.EditClient:
                    Controller.Instance.EditClient((Klijent)request.RequestObject);
                    break;
                case Operation.AddComponent:
                    Controller.Instance.AddComponent((Komponenta)request.RequestObject);
                    break;
                case Operation.FindComponents:
                    response.ResponseObject = Controller.Instance.FindComponents((Komponenta)request.RequestObject);
                    break;
                case Operation.AddComputer:
                    Controller.Instance.AddComputer((Racunar)request.RequestObject);
                    break;
                case Operation.FindComputers:
                    response.ResponseObject = Controller.Instance.FindComputers((Racunar)request.RequestObject);
                    break;
                case Operation.LoadComputer:
                    response.ResponseObject = Controller.Instance.LoadComputer((Racunar)request.RequestObject);
                    break;
                case Operation.FindSpecifications:
                    response.ResponseObject = Controller.Instance.FindSpecifications((Specifikacija)request.RequestObject);
                    break;
                case Operation.EditComputer:
                    Controller.Instance.EditComputer((Racunar)request.RequestObject);
                    break;
                case Operation.DeleteComputer:
                    response.ResponseObject = Controller.Instance.DeleteComputer((Racunar)request.RequestObject);
                    break;
                case Operation.GetAllClients:
                    response.ResponseObject = Controller.Instance.GetAllClients();
                    break;
                case Operation.AddBill:
                    Controller.Instance.AddBill((Racun)request.RequestObject);
                    break;
                case Operation.End:
                    kraj = true;
                    break;
            }
            return response;
        }
        internal void CloseSocket()
        {
            lock (lockObject)
            {
                if (clientSocket != null)
                {
                    kraj = true;
                    clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                    clientSocket = null;
                    OdjavljeniZaposleni?.Invoke(this, EventArgs.Empty);
                }
            }
        }
    }
}