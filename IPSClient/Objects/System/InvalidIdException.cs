namespace IPSClient.Objects.System
{
    public class InvalidIdException : ApiException
    {
        public InvalidIdException(ExceptionResponse response) : base(response)
        {
        }
    }
}
