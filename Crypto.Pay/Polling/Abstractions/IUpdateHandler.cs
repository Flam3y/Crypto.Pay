using Crypto.Pay;
using Crypto.Pay.Types;

namespace Crypto.Pay.Polling.Abstractions;

public interface IUpdateHandler
{
    Task HandlePaidInvoiceAsync(ICryptoPayClient appClient, Invoice invoice, CancellationToken cancellationToken);
    Task HandleErrorAsync(ICryptoPayClient appClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken);
}

public enum HandleErrorSource
{
    PollingError,
    FatalError,
    HandleUpdateError,
}