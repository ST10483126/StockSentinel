namespace StockSentinel.Core.Domain;

/// <summary>Represents an inventory rule that prevents an operation from being accepted.</summary>
public sealed class DomainRuleException : InvalidOperationException
{
    /// <summary>Initializes the exception with a plain-English rule explanation.</summary>
    /// <param name="message">The rule explanation shown to the caller.</param>
    public DomainRuleException(string message) : base(message)
    {
    }
}
