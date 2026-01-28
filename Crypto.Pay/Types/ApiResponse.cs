namespace Crypto.Pay.Types;

public class ApiResponse
{
    public bool Ok { get; init; }

    public Error? Error { get; init; }
}

public class ApiResponse<TResult> : ApiResponse
{
    public TResult? Result { get; init; }
}
