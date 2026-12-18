using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Date;

namespace Pure.Primitives.Tests.Date;

public sealed record CurrentDateTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        IDate value = new CurrentDate();

        AssertMatchesClock(() => value.Day.NumberValue, now => now.Day);
        AssertMatchesClock(() => value.Month.NumberValue, now => now.Month);
        AssertMatchesClock(() => value.Year.NumberValue, now => now.Year);
    }

    [Fact]
    public void ReadClockOnEveryAccess()
    {
        IDate value = new CurrentDate();

        Assert.NotSame(value.Day, value.Day);
        Assert.NotSame(value.Month, value.Month);
        Assert.NotSame(value.Year, value.Year);
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentDate().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentDate().ToString());
    }

    private static void AssertMatchesClock(
        Func<ushort> component,
        Func<System.DateTime, int> expected
    )
    {
        int before;
        ushort actual;
        int after;

        do
        {
            before = expected(System.DateTime.Now);
            actual = component();
            after = expected(System.DateTime.Now);
        } while (before != after);

        Assert.Equal(before, actual);
    }
}
