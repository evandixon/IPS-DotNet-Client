namespace IPSClient.Objects.System
{
    public class UsernameExistsException : ApiException
    {
        public UsernameExistsException(ExceptionResponse response) : base(response)
        {
        }
    }
}
