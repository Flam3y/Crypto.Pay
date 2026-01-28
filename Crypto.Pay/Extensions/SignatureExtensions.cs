using System.Security.Cryptography;
using System.Text;

namespace Crypto.Pay.Extensions;

public static class Signature
{
    public static bool Check(string signature, string token, byte[] body)
    {
        using HMACSHA256 hmac = new(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        byte[] hashBytes = hmac.ComputeHash(body);
        byte[] signatureBytes = Convert.FromHexString(signature);

        return CryptographicOperations.FixedTimeEquals(hashBytes, signatureBytes);
    }
}
