using System.Net;

namespace Service.Commons
{
    public class CommonResponse
    {
        public bool Succeeded { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; }
        public string MessageCustom { get; set; }
    }
}