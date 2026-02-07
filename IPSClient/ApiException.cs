using IPSClient.Objects;

namespace IPSClient
{
    public class ApiException : Exception
    {
        public ApiException(ExceptionResponse response)
        {
            Response = response;
        }

        public ExceptionResponse Response { get; set; }
    }
}
