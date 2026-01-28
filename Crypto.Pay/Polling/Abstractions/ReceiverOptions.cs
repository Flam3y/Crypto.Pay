namespace Crypto.Pay.Polling.Abstractions;

public sealed class ReceiverOptions
{
    private int? _limit = 100;

    public DateTime? LastPaymentTime { get; set; }

    public TimeSpan? PollingDelay { get; set; } = TimeSpan.FromSeconds(5);

    public int? Count
    {
        get => _limit;
        set => _limit = value is not < 1 and not > 1000 ? value
            : throw new ArgumentOutOfRangeException(nameof(value), value, $"'{nameof(Count)}' can not be less than 1 or greater than 1000");
    }

    public bool DropPendingUpdates { get; set; }
}