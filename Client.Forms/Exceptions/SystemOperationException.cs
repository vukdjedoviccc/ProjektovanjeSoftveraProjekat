using System;

namespace Client.Forms.Exceptions
{
    public class SystemOperationException : Exception
    {
        public SystemOperationException()
        {
        }

        public SystemOperationException(string message) : base(message)
        {
        }
    }
}
