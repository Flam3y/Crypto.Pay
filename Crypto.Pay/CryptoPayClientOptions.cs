using System.Globalization;

namespace Crypto.Pay;

public class CryptoPayClientOptions
{
    private const string MainCryptoPayUrl = "https://pay.crypt.bot";
    private const string TestCryptoPayUrl = "https://testnet-pay.crypt.bot/";

    public string Token { get; }

    public bool UseTestEnvironment { get; }

    public long AppId { get; }

    public string BaseRequestUrl { get; }

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(5);

    public int RetryCount { get; set; } = 3;

    public CryptoPayClientOptions(string token, bool useTestEnvironment = false)
    {
        Token = token ?? throw new ArgumentNullException(nameof(token));
        UseTestEnvironment = useTestEnvironment;

        int index = token.IndexOf(':');
        if (index is < 1 or > 16 || !long.TryParse(token[..index], NumberStyles.Integer, CultureInfo.InvariantCulture, out long appId))
            throw new ArgumentException("App token invalid", nameof(token));
        AppId = appId;

        BaseRequestUrl = UseTestEnvironment ? $"{TestCryptoPayUrl}/api" : $"{MainCryptoPayUrl}/api";
        UseTestEnvironment = useTestEnvironment;
    }
}
