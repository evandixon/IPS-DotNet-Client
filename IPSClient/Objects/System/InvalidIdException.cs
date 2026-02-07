namespace IPSClient.Objects.System;

public class InvalidIdException(ExceptionResponse response) : ApiException(response);
