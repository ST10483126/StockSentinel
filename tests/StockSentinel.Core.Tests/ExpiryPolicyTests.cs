using StockSentinel.Core.Domain;
using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Tests;

public class ExpiryPolicyTests
{
    [Fact]
    public void GetStatus_TodayIsExpiringSoon()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.ExpiringSoon, ExpiryPolicy.GetStatus(today, today, 30));
    }

    [Fact]
    public void GetStatus_YesterdayIsExpired()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.Expired, ExpiryPolicy.GetStatus(today.AddDays(-1), today, 30));
    }

    [Fact]
    public void GetStatus_AlertWindowEndIsInclusive()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.ExpiringSoon, ExpiryPolicy.GetStatus(today.AddDays(30), today, 30));
    }

    [Fact]
    public void GetStatus_DateAfterAlertWindowIsOk()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.Ok, ExpiryPolicy.GetStatus(today.AddDays(31), today, 30));
    }

    [Fact]
    public void GetStatus_NullExpiryHasNoExpiry()
    {
        Assert.Equal(ExpiryStatus.NoExpiry, ExpiryPolicy.GetStatus(null, new DateOnly(2026, 6, 15), 30));
    }

    [Fact]
    public void GetStatus_UsesSevenDayWindow()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.ExpiringSoon, ExpiryPolicy.GetStatus(today.AddDays(7), today, 7));
        Assert.Equal(ExpiryStatus.Ok, ExpiryPolicy.GetStatus(today.AddDays(8), today, 7));
    }

    [Fact]
    public void GetStatus_ZeroDayWindowIncludesTodayOnly()
    {
        var today = new DateOnly(2026, 6, 15);

        Assert.Equal(ExpiryStatus.ExpiringSoon, ExpiryPolicy.GetStatus(today, today, 0));
        Assert.Equal(ExpiryStatus.Ok, ExpiryPolicy.GetStatus(today.AddDays(1), today, 0));
    }

    [Fact]
    public void GetStatus_NegativeWindowThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ExpiryPolicy.GetStatus(null, new DateOnly(2026, 6, 15), -1));
    }

    [Fact]
    public void GetStatus_MonthEndUsesCalendarDays()
    {
        var today = new DateOnly(2025, 1, 31);

        Assert.Equal(
            ExpiryStatus.ExpiringSoon,
            ExpiryPolicy.GetStatus(new DateOnly(2025, 3, 2), today, 30));
        Assert.Equal(
            ExpiryStatus.Ok,
            ExpiryPolicy.GetStatus(new DateOnly(2025, 3, 3), today, 30));
    }

    [Fact]
    public void GetStatus_YearEndUsesCalendarDays()
    {
        var today = new DateOnly(2024, 12, 31);

        Assert.Equal(
            ExpiryStatus.ExpiringSoon,
            ExpiryPolicy.GetStatus(new DateOnly(2025, 1, 30), today, 30));
        Assert.Equal(
            ExpiryStatus.Ok,
            ExpiryPolicy.GetStatus(new DateOnly(2025, 1, 31), today, 30));
    }

    [Fact]
    public void GetStatus_HandlesLeapDay()
    {
        Assert.Equal(
            ExpiryStatus.ExpiringSoon,
            ExpiryPolicy.GetStatus(new DateOnly(2028, 2, 29), new DateOnly(2028, 2, 1), 28));
    }
}
