namespace IPSClient.Objects.Downloads
{
    public class InvalidVersionException : ApiException
    {
        public InvalidVersionException(ExceptionResponse response) : base(response)
        {
        }
    }
}
