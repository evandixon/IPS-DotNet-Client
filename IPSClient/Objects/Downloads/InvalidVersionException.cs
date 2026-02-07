namespace IPSClient.Objects.Downloads;

public class InvalidVersionException(ExceptionResponse response) : ApiException(response);
