namespace IPSClient.Objects.System
{
    public class NoPasswordException : ApiException
    {
        public NoPasswordException(ExceptionResponse response) : base(response)
        {
        }
    }
}
