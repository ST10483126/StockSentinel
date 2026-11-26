using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

public static class ExpiryPolicy
{
    public static ExpiryStatus GetStatus(DateOnly? expiryDate, DateOnly today, int alertWindowDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(alertWindowDays);

        if (expiryDate is null)
        {
            return ExpiryStatus.NoExpiry;
        }

        if (expiryDate < today)
        {
            return ExpiryStatus.Expired;
        }

        return expiryDate <= today.AddDays(alertWindowDays)
            ? ExpiryStatus.ExpiringSoon
            : ExpiryStatus.Ok;
    }
}
