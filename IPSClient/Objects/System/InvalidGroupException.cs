namespace IPSClient.Objects.System
{
    public class InvalidGroupException : ApiException
    {
        public InvalidGroupException(ExceptionResponse response) : base(response)
        {
        }
    }
}
