using Crypto.Pay.Requests;
using Crypto.Pay.Requests.Invoices;
using Crypto.Pay.Types;
using Crypto.Pay.Types.Enums;

namespace Crypto.Pay;

public static partial class CryptoPayClientExtensions
{
    public static async Task<CryptoPayApplication> GetMe(
        this ICryptoPayClient apiClient,
        CancellationToken cancellationToken = default) 
    {
        return await apiClient.SendRequest(new GetMeRequest(), cancellationToken).ConfigureAwait(false);
    }

    public static async Task<Invoice> CreateInvoice(
        this ICryptoPayClient apiClient,
        double amount,
        CurrencyType? currencyType = default,
        Cryptocurrency? asset = default,
        Currency? fiat = default,
        IEnumerable<Cryptocurrency>? acceptedAssets = default,
        Cryptocurrency? swapTo = default,
        string? description = default,
        string? hiddenMessage = default,
        ButtonName? paidBtnName = default,
        string? paidBtnUrl = default,
        string? payload = default,
        bool? allowComments = default,
        bool? allowAnonymous = default,
        int? expiresIn = default,
        CancellationToken cancellationToken = default)
    {
        return await apiClient.SendRequest(
            new CreateInvoiceRequest() 
            {
                Amount = amount,
                CurrencyType = currencyType,
                Asset = asset,
                Fiat = fiat,
                AcceptedAssets = acceptedAssets,
                SwapTo = swapTo,
                Description = description,
                HiddenMessage = hiddenMessage,
                PaidBtnName = paidBtnName,
                PaidBtnUrl = paidBtnUrl,
                Payload = payload,
                AllowComments = allowComments,
                AllowAnonymous = allowAnonymous,
                ExpiresIn = expiresIn,
            }, 
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task<Array<Invoice>> GetInvoices(
        this ICryptoPayClient apiClient,
        Cryptocurrency? asset = default,
        Currency? fiat = default,
        IEnumerable<long>? invoiceIds = default,
        InvoiceStatus? status = default,
        long? offset = default,
        int? count = default,
        CancellationToken cancellationToken = default)
    {
        return await apiClient.SendRequest(
            new GetInvoicesRequest()
            {
                Asset = asset,
                Fiat = fiat,
                InvoiceIds = invoiceIds,
                Status = status,
                Offset = offset,
                Count = count
            },
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task<bool> DeleteInvoice(
        this ICryptoPayClient apiClient,
        long invoiceId,
        CancellationToken cancellationToken = default)
    {
        return await apiClient.SendRequest(
            new DeleteInvoiceRequest()
            {
                InvoiceId = invoiceId
            },
            cancellationToken).ConfigureAwait(false);
    }
}
