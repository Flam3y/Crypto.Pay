using Crypto.Pay.Requests.Abstractions;
using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Requests;

public abstract class RequestBase<TResponse>(string methodName) : IRequest<TResponse>
{
    [JsonIgnore]
    public HttpMethod HttpMethod { get; set; } = HttpMethod.Post;

    [JsonIgnore]
    public string MethodName { get; } = methodName;

    [JsonIgnore]
    public bool IsWebhookResponse { get; set; }

    [JsonInclude]
    internal string? Method => IsWebhookResponse ? MethodName : default;

    public virtual HttpContent? ToHttpContent() =>
        System.Net.Http.Json.JsonContent.Create(this, GetType(), options: JsonApi.Options);
}

public abstract class ParameterlessRequest<TResult>(string methodName) : RequestBase<TResult>(methodName)
{
    /// <inheritdoc/>
    public override HttpContent? ToHttpContent() => IsWebhookResponse ? base.ToHttpContent() : default;
}
