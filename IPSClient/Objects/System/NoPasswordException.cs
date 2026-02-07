namespace IPSClient.Objects.System;

public class NoPasswordException(ExceptionResponse response) : ApiException(response);
