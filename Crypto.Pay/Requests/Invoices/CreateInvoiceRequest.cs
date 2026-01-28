using Crypto.Pay.Requests;
using Crypto.Pay.Serialization;
using Crypto.Pay.Types;
using Crypto.Pay.Types.Enums;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Requests.Invoices;

public class CreateInvoiceRequest() : RequestBase<Invoice>("createInvoice")
{
    public CurrencyType? CurrencyType { get; set; }

    public Cryptocurrency? Asset { get; set; }

    public Currency? Fiat { get; set; }

    [JsonConverter(typeof(EnumerableConverter<Cryptocurrency>))]
    public IEnumerable<Cryptocurrency>? AcceptedAssets { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required double Amount { get; set; }

    public Cryptocurrency? SwapTo { get; set; }

    public string? Description { get; set; }

    public string? HiddenMessage { get; set; }

    public ButtonName? PaidBtnName { get; set; }

    public string? PaidBtnUrl { get; set; }

    public string? Payload { get; set; }

    public bool? AllowComments { get; set; }

    public bool? AllowAnonymous { get; set; }

    public int? ExpiresIn { get; set; }
}
