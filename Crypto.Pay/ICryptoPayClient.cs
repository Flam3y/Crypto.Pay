using Crypto.Pay.Args;
using Crypto.Pay.Exceptions;
using Crypto.Pay.Requests.Abstractions;

namespace Crypto.Pay;

public delegate ValueTask AsyncEventHandler<in TArgs>(ICryptoPayClient apiClient, TArgs args, CancellationToken cancellationToken = default);

public interface ICryptoPayClient
{
    long AppId { get; }

    TimeSpan Timeout { get; set; }

    IExceptionParser ExceptionsParser { get; set; }

    event AsyncEventHandler<ApiRequestEventArgs>? OnMakingApiRequest;

    event AsyncEventHandler<ApiResponseEventArgs>? OnApiResponseReceived;

    Task<TResponse> SendRequest<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);

    Task<bool> TestApi(CancellationToken cancellationToken = default);
}
