using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(EnumConverter<CurrencyType>))]
public enum CurrencyType
{
    Crypto,
    Fiat
}