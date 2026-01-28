using System.Text.Json.Serialization;

namespace Crypto.Pay.Types;

public class Error
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int Code { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string Name { get; init; } = default!;
}
