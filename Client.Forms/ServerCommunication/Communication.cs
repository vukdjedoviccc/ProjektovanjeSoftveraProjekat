using Client.Forms.Exceptions;
using Common.Communication;
using System.IO;
using System.Net.Sockets;

namespace Client.Forms.ServerCommunication
{
    public class Communication
    {
        private static Communication instance;
        private Socket socket;
        private CommunicationHelper helper;

        private Communication()
        {

        }

        public static Communication Instance
        {
            get
            {
                if (instance == null) instance = new Communication();
                return instance;
            }
        }

        internal void Connect()
        {
            if (socket == null || !socket.Connected)
            {
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Connect("127.0.0.1", 9000);
                helper = new CommunicationHelper(socket);
            }
        }

        public Output SendRequestGetResult<Output>(Operation operation, object domainObject = null) where Output : class
        {
            SendRequest(operation, domainObject);
            return GetResult<Output>();
        }

        public void SendRequestNoResult(Operation operation, object domainObject = null)
        {
            SendRequest(operation, domainObject);
            GetResult();
        }


        private void SendRequest(Operation operation, object domainObject)
        {
            try
            {
                Request request = new Request
                {
                    Operation = operation,
                    RequestObject = domainObject
                };
                helper.Send(request);

            }
            catch (IOException ex)
            {
                throw new ServerCommunicationException(ex.Message);
            }
        }
        private T GetResult<T>() where T : class
        {
            Response response = helper.Receive<Response>();
            if (response.Successful)
            {
                return (T)response.ResponseObject;
            }
            else
            {
                throw new SystemOperationException(response.Message);
            }
        }

        internal void Close()
        {
            if (socket == null) return;
            Request request = new Request
            {
                Operation = Operation.End
            };
            helper.Send(request);
            socket.Shutdown(SocketShutdown.Both);
            socket.Close();
            socket = null;
        }

        private void GetResult()
        {
            Response response = helper.Receive<Response>();
            if (!response.Successful)
            {
                throw new SystemOperationException(response.Message);
            }
        }
    }

}
