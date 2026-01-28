using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(ButtonNameConverter))]
public enum ButtonName
{
    ViewItem,
    OpenChannel,
    OpenBot,
    Callback
}
