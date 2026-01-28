using System.Text.Json;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Serialization;

public static class JsonApi
{
    public static JsonSerializerOptions Options { get; } = new();

    static JsonApi()
    {
        Configure(Options);
    }

    public static void Configure(JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault;
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString;

        if (!JsonSerializer.IsReflectionEnabledByDefault) options.TypeInfoResolverChain.Add(JsonApiSerializationContext.Default);
    }
}