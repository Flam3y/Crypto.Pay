using Crypto.Pay.Requests;
using Crypto.Pay.Requests.Invoices;
using Crypto.Pay.Types;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Serialization;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
    NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
[JsonSerializable(typeof(GetMeRequest))]
[JsonSerializable(typeof(CreateInvoiceRequest))]
[JsonSerializable(typeof(DeleteInvoiceRequest))]
[JsonSerializable(typeof(WebhookUpdate))]
[JsonSerializable(typeof(ApiResponse))]
[JsonSerializable(typeof(ApiResponse<CryptoPayApplication>))]
[JsonSerializable(typeof(ApiResponse<Array<Invoice>>))]
[JsonSerializable(typeof(ApiResponse<bool>))]
[JsonSerializable(typeof(Error))]
public partial class JsonApiSerializationContext : JsonSerializerContext;