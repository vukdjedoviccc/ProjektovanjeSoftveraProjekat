using System;

namespace Common.Communication
{
    [Serializable]
    public class Response
    {
        public string Message { get; set; }
        public object ResponseObject { get; set; }
        public bool Successful { get; set; } = true;
    }
}
