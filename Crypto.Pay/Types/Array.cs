using System.Text.Json.Serialization;

namespace Crypto.Pay.Types;

public class Array<T>
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
}
