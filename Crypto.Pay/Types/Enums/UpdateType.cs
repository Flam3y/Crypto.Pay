using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(EnumConverter<UpdateType>))]
public enum UpdateType
{
    InvoicePaid
}
