namespace IPSClient.Objects.System;

public class UsernameExistsException(ExceptionResponse response) : ApiException(response);
