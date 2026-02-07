namespace IPSClient.Objects.System;

public class NoUsernameOrEmailException(ExceptionResponse response) : ApiException(response);
