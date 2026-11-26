using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

/// <summary>Classifies expiry dates using a caller-supplied calendar date and alert window.</summary>
public static class ExpiryPolicy
{
    /// <summary>Gets the expiry status for a batch without reading the system clock.</summary>
    /// <param name="expiryDate">The optional calendar expiry date.</param>
    /// <param name="today">The calendar date to use as today.</param>
    /// <param name="alertWindowDays">The nonnegative inclusive alert-window length in days.</param>
    /// <returns>The status assigned to the expiry date.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The alert window is negative.</exception>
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
