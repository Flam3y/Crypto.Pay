using Crypto.Pay.Serialization;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types.Enums;

[JsonConverter(typeof(CurrencyConverter<Cryptocurrency>))]
public enum Cryptocurrency
{
    Usdt,
    Ton,
    Btc,
    Eth,
    Ltc,
    Bnb,
    Trx,
    Usdc,
    Jet
}
