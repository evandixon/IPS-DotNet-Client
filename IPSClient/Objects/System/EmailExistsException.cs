namespace IPSClient.Objects.System
{
    public class EmailExistsException : ApiException
    {
        public EmailExistsException(ExceptionResponse response) : base(response)
        {
        }
    }
}
