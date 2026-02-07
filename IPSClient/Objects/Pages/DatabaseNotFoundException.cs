namespace IPSClient.Objects.Pages;

public class DatabaseNotFoundException(ExceptionResponse response) : ApiException(response);
