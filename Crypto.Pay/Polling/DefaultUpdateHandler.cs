using Crypto.Pay;
using Crypto.Pay.Polling.Abstractions;
using Crypto.Pay.Types;

namespace Crypto.Pay.Polling;

public class DefaultUpdateHandler(
    Func<ICryptoPayClient, Invoice, CancellationToken, Task> updateHandler,
    Func<ICryptoPayClient, Exception, HandleErrorSource, CancellationToken, Task> errorHandler) : IUpdateHandler
{
    public DefaultUpdateHandler(
        Func<ICryptoPayClient, Invoice, CancellationToken, Task> updateHandler,
        Func<ICryptoPayClient, Exception, CancellationToken, Task> errorHandler)
        : this(updateHandler, (app, ex, s, ct) => errorHandler(app, ex, ct))
    { 
    
    }

    public async Task HandlePaidInvoiceAsync(ICryptoPayClient appClient, Invoice invoice, CancellationToken cancellationToken)
    {
        await updateHandler(appClient, invoice, cancellationToken).ConfigureAwait(false);
    } 

    public async Task HandleErrorAsync(ICryptoPayClient appClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
    {
        await errorHandler(appClient, exception, source, cancellationToken).ConfigureAwait(false);
    }
}
