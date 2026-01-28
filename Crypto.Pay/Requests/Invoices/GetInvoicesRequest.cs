using Crypto.Pay.Requests;
using Crypto.Pay.Serialization;
using Crypto.Pay.Types;
using Crypto.Pay.Types.Enums;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Requests.Invoices;

public class GetInvoicesRequest() : RequestBase<Array<Invoice>>("getInvoices")
{
    public Cryptocurrency? Asset { get; set; }

    public Currency? Fiat { get; set; }

    [JsonConverter(typeof(EnumerableConverter<long>))]
    public IEnumerable<long>? InvoiceIds { get; set; }

    public InvoiceStatus? Status { get; set; }

    public long? Offset { get; set; }

    public int? Count { get; set; }
}
