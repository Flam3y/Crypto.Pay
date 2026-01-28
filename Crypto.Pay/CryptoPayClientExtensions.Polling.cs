using Crypto.Pay.Polling;
using Crypto.Pay.Polling.Abstractions;
using Crypto.Pay.Requests.Invoices;
using Crypto.Pay.Types;
using Crypto.Pay.Types.Enums;

namespace Crypto.Pay;

public static partial class CryptoPayClientExtensions
{
    public static void StartReceiving<TUpdateHandler>(
        this ICryptoPayClient appClient,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default) where TUpdateHandler : IUpdateHandler, new()
    {
        StartReceiving(appClient, new TUpdateHandler(), receiverOptions, cancellationToken);
    }

    public static void StartReceiving(this ICryptoPayClient appClient,
        Func<ICryptoPayClient, Invoice, CancellationToken, Task> updateHandler,
        Func<ICryptoPayClient, Exception, HandleErrorSource, CancellationToken, Task> errorHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        StartReceiving(appClient, new DefaultUpdateHandler(updateHandler, errorHandler), receiverOptions, cancellationToken);
    }

    public static void StartReceiving(
        this ICryptoPayClient appClient,
        Func<ICryptoPayClient, Invoice, CancellationToken, Task> updateHandler,
        Func<ICryptoPayClient, Exception, CancellationToken, Task> errorHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        StartReceiving(appClient, new DefaultUpdateHandler(updateHandler, errorHandler), receiverOptions, cancellationToken);
    }

    public static void StartReceiving(
        this ICryptoPayClient appClient,
        Action<ICryptoPayClient, Invoice, CancellationToken> updateHandler,
        Action<ICryptoPayClient, Exception, CancellationToken> errorHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        StartReceiving(
            appClient,
            new DefaultUpdateHandler(
                (app, update, token) => { updateHandler(app, update, token); return Task.CompletedTask; },
                (app, exception, source, token) => { errorHandler(app, exception, token); return Task.CompletedTask; }
            ),
            receiverOptions,
            cancellationToken);
    }

    public static void StartReceiving(
        this ICryptoPayClient appClient,
        IUpdateHandler updateHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appClient);
        ArgumentNullException.ThrowIfNull(updateHandler);

        _ = Task.Run(async () =>
        {
            try
            {
                await ReceiveAsync(appClient, updateHandler, receiverOptions, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Ignore
            }
            catch (Exception ex)
            {
                try
                {
                    await updateHandler.HandleErrorAsync(appClient, ex, HandleErrorSource.FatalError, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    // Ignore
                }
            }
        }, cancellationToken);
    }

    public static async Task ReceiveAsync<TUpdateHandler>(
        this ICryptoPayClient appClient,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default) where TUpdateHandler : IUpdateHandler, new()
    {
        await ReceiveAsync(
            appClient,
            new TUpdateHandler(),
            receiverOptions,
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task ReceiveAsync(
        this ICryptoPayClient appClient,
        Func<ICryptoPayClient, Invoice, CancellationToken, Task> updateHandler,
        Func<ICryptoPayClient, Exception, CancellationToken, Task> errorHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        await ReceiveAsync(
            appClient,
            new DefaultUpdateHandler(updateHandler, errorHandler),
            receiverOptions,
            cancellationToken).ConfigureAwait(false);
    }

    public static async Task ReceiveAsync(
        this ICryptoPayClient appClient,
        Action<ICryptoPayClient, Invoice, CancellationToken> updateHandler,
        Action<ICryptoPayClient, Exception, CancellationToken> errorHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        await ReceiveAsync(
            appClient,
            new DefaultUpdateHandler(
                (app, invoice, token) => { updateHandler(app, invoice, token); return Task.CompletedTask; },
                (app, exception, source, token) => { errorHandler(app, exception, token); return Task.CompletedTask; }
            ),
            receiverOptions,
            cancellationToken).ConfigureAwait(false);
    }


    public static async Task ReceiveAsync(
        this ICryptoPayClient appClient,
        IUpdateHandler updateHandler,
        ReceiverOptions? receiverOptions = default,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updateHandler);

        int count = receiverOptions?.Count ?? 100;
        DateTime lastPaymentTime = receiverOptions?.LastPaymentTime ?? DateTime.MinValue;
        IEnumerable<Invoice> emptyInvoices = [];

        if (receiverOptions?.DropPendingUpdates is true)
        {
            try
            {
                Array<Invoice> updates = await appClient.GetInvoices(
                    status: InvoiceStatus.Paid,
                    cancellationToken: cancellationToken).ConfigureAwait(false);

                if (updates.Items.Any())
                {
                    lastPaymentTime = updates.Items.First().PaidAt!.Value;
                }
            }
            catch (OperationCanceledException)
            {
                // Ignore
            }
        }

        GetInvoicesRequest request = new()
        {
            Count = count,
            Status = InvoiceStatus.Paid,
        };

        while (!cancellationToken.IsCancellationRequested)
        {
            IEnumerable<Invoice> invoices = emptyInvoices;
            try
            {
                invoices = (await appClient.SendRequest(request, cancellationToken).ConfigureAwait(false)).Items;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception)
            {
                try
                {
                    await updateHandler.HandleErrorAsync(appClient, exception, HandleErrorSource.PollingError, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }

            foreach (Invoice invoice in invoices)
            {
                if (invoice.PaidAt <= lastPaymentTime)
                {
                    break;
                }

                try
                {
                    await updateHandler.HandlePaidInvoiceAsync(appClient, invoice, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception ex)
                {
                    try
                    {
                        await updateHandler.HandleErrorAsync(appClient, ex, HandleErrorSource.HandleUpdateError, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        // Ignore
                    }
                }
            }
            if (invoices.Any())
            {
                lastPaymentTime = invoices.First().PaidAt!.Value;
            }

            try
            {
                await Task.Delay(receiverOptions?.PollingDelay?.Seconds ?? 10, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // Ignore
            }
        }
    }
}
