namespace StockSentinel.Core.Entities;

/// <summary>Describes a batch's expiry state relative to a supplied date and alert window.</summary>
public enum ExpiryStatus
{
    /// <summary>The expiry date is before today.</summary>
    Expired,

    /// <summary>The expiry date is within the inclusive alert window.</summary>
    ExpiringSoon,

    /// <summary>The expiry date is after the alert window.</summary>
    Ok,

    /// <summary>The batch has no expiry date.</summary>
    NoExpiry
}
