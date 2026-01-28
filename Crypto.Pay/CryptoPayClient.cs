using Crypto.Pay.Args;
using Crypto.Pay.Exceptions;
using Crypto.Pay.Requests;
using Crypto.Pay.Requests.Abstractions;
using Crypto.Pay.Serialization;
using Crypto.Pay.Types;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace Crypto.Pay;

public class CryptoPayClient : ICryptoPayClient
{
    private readonly CryptoPayClientOptions _options;

    private readonly HttpClient _httpClient;

    public string Token => _options.Token;

    public long AppId => _options.AppId;

    public TimeSpan Timeout
    {
        get => _httpClient.Timeout;
        set => _httpClient.Timeout = value;
    }

    public CancellationToken GlobalCancellationToken { get; }

    public IExceptionParser ExceptionsParser { get; set; } = new DefaultExceptionParser();

    public event AsyncEventHandler<ApiRequestEventArgs>? OnMakingApiRequest;
    public event AsyncEventHandler<ApiResponseEventArgs>? OnApiResponseReceived;

    public CryptoPayClient(CryptoPayClientOptions options, HttpClient? httpClient = default, CancellationToken cancellationToken = default)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));

        _httpClient = httpClient ?? new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(3) });
        _httpClient.DefaultRequestHeaders.Add("Crypto-Pay-API-Token", Token);

        GlobalCancellationToken = cancellationToken;
    }

    public CryptoPayClient(string token, HttpClient? httpClient = null, CancellationToken cancellationToken = default)
        : this(new CryptoPayClientOptions(token), httpClient, cancellationToken)
    { }

    public virtual async Task<TResponse> SendRequest<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(GlobalCancellationToken, cancellationToken);
        cancellationToken = cts.Token;

        string url = $"{_options.BaseRequestUrl}/{request.MethodName}";

        using var httpContent = request.ToHttpContent();

        for (int attempt = 1; ; attempt++)
        {
            HttpRequestMessage httpRequest = new(request.HttpMethod, url) { Content = httpContent };
            
            ApiRequestEventArgs? requestEventArgs = null;

            if (OnMakingApiRequest is not null)
            {
                requestEventArgs ??= new(request, httpRequest);
                await OnMakingApiRequest.Invoke(this, requestEventArgs, cancellationToken).ConfigureAwait(false);
            }

            if (httpContent != null && _options.RetryCount > 1 && httpContent.Headers.ContentLength == null)
                await httpContent.LoadIntoBufferAsync(cancellationToken).ConfigureAwait(false);

            HttpResponseMessage httpResponse;

            try
            {
                httpResponse = await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
            }
            catch (TaskCanceledException exception)
            {
                if (cancellationToken.IsCancellationRequested) 
                {
                    throw;
                }

                throw new RequestException("CryptoPay API Request timed out", exception);
            }
            catch (Exception exception)
            {
                throw new RequestException($"CryptoPay API Service Failure: {exception.GetType().Name}: {exception.Message}", exception);
            }

            using (httpResponse)
            {
                if (OnApiResponseReceived is not null)
                {
                    requestEventArgs ??= new(request, httpRequest);
                    ApiResponseEventArgs responseEventArgs = new(httpResponse, requestEventArgs);

                    await OnApiResponseReceived.Invoke(this, responseEventArgs, cancellationToken).ConfigureAwait(false);
                }

                if (httpResponse.StatusCode != HttpStatusCode.OK)
                {
                    ApiResponse failedApiResponse = await DeserializeContent<ApiResponse>(
                        httpResponse,
                        response => response.Error is not null && response.Error.Name is not null,
                        cancellationToken).ConfigureAwait(false);

                    if (attempt < _options.RetryCount)
                    {
                        await Task.Delay(_options.RetryDelay.Milliseconds, cancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    throw ExceptionsParser.Parse(failedApiResponse);
                }

                ApiResponse<TResponse> apiResponse = await DeserializeContent<ApiResponse<TResponse>>(
                    httpResponse,
                    response => response.Ok && response.Result is not null,
                    cancellationToken).ConfigureAwait(false);
                return apiResponse.Result!;
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static async Task<T> DeserializeContent<T>(HttpResponseMessage httpResponse, Func<T, bool> validate,
        CancellationToken cancellationToken = default) where T : class
    {
        if (httpResponse.Content is null)
        {
            throw new RequestException("Response doesn't contain any content", httpResponse.StatusCode);
        }

        T? deserializedObject;

        try
        {
            deserializedObject = await httpResponse.Content.ReadFromJsonAsync<T>(JsonApi.Options, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            throw new RequestException("There was an exception during deserialization of the response", httpResponse.StatusCode, exception);
        }

        if (deserializedObject is null || !validate(deserializedObject))
        {
            throw new RequestException("Required properties not found in response", httpResponse.StatusCode);
        }

        return deserializedObject;
    }

    public async Task<bool> TestApi(CancellationToken cancellationToken = default)
    {
        try
        {
            await SendRequest(new GetMeRequest(), cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (ApiRequestException)
        {
            return false;
        }
    }
}
