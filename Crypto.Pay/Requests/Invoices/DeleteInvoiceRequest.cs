using Crypto.Pay.Requests;
using System.Text.Json.Serialization;

namespace Crypto.Pay.Requests.Invoices;

public class DeleteInvoiceRequest() : RequestBase<bool>("deleteInvoice")
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public required long InvoiceId { get; set; }
}
