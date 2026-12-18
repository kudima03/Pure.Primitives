using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.DateTime;

namespace Pure.Primitives.Tests.DateTime;

public sealed record CurrentDateTimeTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        IDateTime value = new CurrentDateTime();

        AssertMatchesClock(() => value.Day.NumberValue, now => now.Day);
        AssertMatchesClock(() => value.Month.NumberValue, now => now.Month);
        AssertMatchesClock(() => value.Year.NumberValue, now => now.Year);
        AssertMatchesClock(() => value.Hour.NumberValue, now => now.Hour);
        AssertMatchesClock(() => value.Minute.NumberValue, now => now.Minute);
        AssertMatchesClock(() => value.Second.NumberValue, now => now.Second);
        AssertMatchesClock(() => value.Millisecond.NumberValue, now => now.Millisecond);
        AssertMatchesClock(() => value.Microsecond.NumberValue, now => now.Microsecond);
    }

    [Fact]
    public void AdvanceOnSameInstance()
    {
        IDateTime value = new CurrentDateTime();
        ushort initial = value.Millisecond.NumberValue;

        Assert.True(
            SpinWait.SpinUntil(
                () => value.Millisecond.NumberValue != initial,
                TimeSpan.FromSeconds(5)
            )
        );
    }

    [Fact]
    public void AdvanceNanosecondOnSameInstance()
    {
        IDateTime value = new CurrentDateTime();
        ushort initial = value.Nanosecond.NumberValue;

        Assert.True(
            SpinWait.SpinUntil(
                () => value.Nanosecond.NumberValue != initial,
                TimeSpan.FromSeconds(5)
            )
        );
    }

    [Fact]
    public void ReadClockOnEveryAccess()
    {
        IDateTime value = new CurrentDateTime();

        Assert.NotSame(value.Day, value.Day);
        Assert.NotSame(value.Month, value.Month);
        Assert.NotSame(value.Year, value.Year);
        Assert.NotSame(value.Hour, value.Hour);
        Assert.NotSame(value.Minute, value.Minute);
        Assert.NotSame(value.Second, value.Second);
        Assert.NotSame(value.Millisecond, value.Millisecond);
        Assert.NotSame(value.Microsecond, value.Microsecond);
        Assert.NotSame(value.Nanosecond, value.Nanosecond);
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTime().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentDateTime().ToString());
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
