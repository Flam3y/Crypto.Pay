using System.Text.Json.Serialization;

namespace Crypto.Pay.Types;

public class CryptoPayApplication
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public long AppId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string Name { get; set; } = default!;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string PaymentProcessingBotUsername { get; set; } = default!;
}
