namespace Crypto.Pay.Requests.Abstractions;

public interface IRequest
{
    HttpMethod HttpMethod { get; }

    string MethodName { get; }

    bool IsWebhookResponse { get; set; }

    HttpContent? ToHttpContent();
}

public interface IRequest<TResponse> : IRequest;