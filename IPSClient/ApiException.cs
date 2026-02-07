using IPSClient.Objects;

namespace IPSClient;

public class ApiException(ExceptionResponse response) : Exception
{
    public ExceptionResponse Response { get; set; } = response;
}
