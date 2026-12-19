
using QuotesApi.Models;

namespace QuotesApi.Auth;

public static class RefreshTokenReuseDetector
{
    public static bool IsReuseDetected(RefreshToken token)
    {
        return token.IsRevoked &&
               token.ReplacedByToken is not null;
    }
}
