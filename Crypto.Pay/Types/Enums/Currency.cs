using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(CurrencyConverter<Currency>))]
public enum Currency
{
    Usd,
    Eur,
    Rub,
    Byn,
    Uah,
    Gbp,
    Cny,
    Kzt,
    Uzs,
    Gel,
    Try,
    Amd,
    Thb,
    Inr,
    Brl,
    Idr,
    Azn,
    Aed,
    Pln,
    Ils
}
