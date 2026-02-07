namespace IPSClient.Objects.System;

public class InvalidGroupException(ExceptionResponse response) : ApiException(response);
