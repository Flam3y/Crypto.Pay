using Crypto.Pay.Serialization;
using Crypto.Pay.Types.Enums;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Types;

public class Invoice
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public long InvoiceId { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string Hash { get; set; } = default!;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public CurrencyType CurrencyType { get; set; }

    public Cryptocurrency? Asset { get; set; }

    public Currency? Fiat { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public double Amount { get; set; } = default!;

    public Currency? PaidAsset { get; set; }

    public double? PaidAmount { get; set; }

    public double? PaidFiatRate { get; set; }

    [JsonConverter(typeof(EnumerableConverter<Cryptocurrency>))]
    public IEnumerable<Cryptocurrency>? AcceptedAssets { get; set; }

    public Cryptocurrency? FeeAsset { get; set; }

    public double? FeeAmount { get; set; }

    [Obsolete("The field Fee in the Webhook update payload is now deprecated, use the new field FeeAmount instead")]
    public double? Fee { get; set; }

    [Obsolete("The field PayUrl is now deprecated, use the new field BotInvoiceUrl instead")]
    public string PayUrl { get; set; } = default!;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string BotInvoiceUrl { get; set; } = default!;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string MiniAppInvoiceUrl { get; set; } = default!;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string WebAppInvoiceUrl { get; set; } = default!;

    public string? Description { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public InvoiceStatus Status { get; set; }

    public Cryptocurrency? SwapTo { get; set; }

    public bool? IsSwapped { get; set; }

    public string? SwappedUid { get; set; }
    
    public Cryptocurrency? SwappedTo { get; set; }

    public double? SwappedRate { get; set; }

    public double? SwappedOutput { get; set; }

    public double? SwappedUsdAmount { get; set; }

    public double? SwappedUsdRate { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public DateTime CreatedAt { get; set; }

    public string? PaidUsdRate { get; set; }

    [Obsolete("The field UsdRate in the Webhook update payload is now deprecated, use the new field PaidUsdRate instead")]
    public string? UsdRate { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool AllowComments { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool AllowAnonymous { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public DateTime? PaidAt { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool PaidAnonymously { get; set; }

    public string? Comment { get; set; }

    public string? HiddenMessage { get; set; }

    public string? Payload { get; set; }

    public ButtonName? PaidBtnName { get; set; }

    public string? PaidBtnUrl { get; set; }
}
