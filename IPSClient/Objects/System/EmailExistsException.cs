namespace IPSClient.Objects.System;

public class EmailExistsException(ExceptionResponse response) : ApiException(response);
