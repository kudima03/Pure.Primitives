using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Time;

namespace Pure.Primitives.Tests.Time;

public sealed record CurrentTimeTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        ITime value = new CurrentTime();

        AssertMatchesClock(() => value.Hour.NumberValue, now => now.Hour);
        AssertMatchesClock(() => value.Minute.NumberValue, now => now.Minute);
        AssertMatchesClock(() => value.Second.NumberValue, now => now.Second);
        AssertMatchesClock(() => value.Millisecond.NumberValue, now => now.Millisecond);
        AssertMatchesClock(() => value.Microsecond.NumberValue, now => now.Microsecond);
    }

    [Fact]
    public void AdvanceOnSameInstance()
    {
        ITime value = new CurrentTime();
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
        ITime value = new CurrentTime();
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
        ITime value = new CurrentTime();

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
        _ = Assert.Throws<NotSupportedException>(() => new CurrentTime().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentTime().ToString());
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
