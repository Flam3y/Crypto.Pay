using System.Text.Json;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Serialization;

public class EnumerableConverter<T> : JsonConverter<IEnumerable<T>>
{
    public override IEnumerable<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return JsonSerializer.Deserialize<List<T>>(ref reader, options) ?? default!;
    }

    public override void Write(Utf8JsonWriter writer, IEnumerable<T> value, JsonSerializerOptions options)
    {
        string joinedString;

        if (typeof(T).IsAssignableFrom(typeof(string)))
        {
            joinedString = string.Join(',', value);
        }
        else
        {
            joinedString = string.Join(',', value.Select(x => JsonSerializer.Serialize(x, options).Trim('"')));
        }

        writer.WriteStringValue(joinedString);
    }
}
