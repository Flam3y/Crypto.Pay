using Crypto.Pay.Types.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Serialization;

internal class ButtonNameConverter : JsonConverter<ButtonName>
{
    private static readonly Dictionary<string, ButtonName> mapRead = [];
    private static readonly Dictionary<ButtonName, string> mapWrite = [];

    static ButtonNameConverter()
    {
        Type enumType = typeof(ButtonName);
        string[] names = Enum.GetNames(enumType);

        ButtonName[] values = Enum.GetValues<ButtonName>();

        for (int i = 0; i < names.Length; i++)
        {
            string camelName = JsonNamingPolicy.CamelCase.ConvertName(names[i]);

            mapRead[camelName] = values[i];
            mapWrite[values[i]] = camelName;
        }
    }

    public override ButtonName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? str = reader.GetString();
        if (str == null)
        {
            return default;
        }

        mapRead.TryGetValue(str, out ButtonName value);
        return value;
    }

    public override void Write(Utf8JsonWriter writer, ButtonName value, JsonSerializerOptions options)
    {
        if (!mapWrite.TryGetValue(value, out string? str))
        {
            throw new JsonException($"Can't serialize value {value} for enum {typeof(ButtonName).Name}");
        }

        writer.WriteStringValue(str);
    }
}
