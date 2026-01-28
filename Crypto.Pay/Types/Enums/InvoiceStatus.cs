using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(EnumConverter<InvoiceStatus>))]
public enum InvoiceStatus
{
    Active,
    Paid,
    Expired
}
