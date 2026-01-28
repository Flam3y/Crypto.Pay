using Crypto.Pay.Types.Enums;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types;

public class WebhookUpdate
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public long UpdateId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public UpdateType UpdateType { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public DateTime RequestDate { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public Invoice Payload { get; set; } = default!;
}
