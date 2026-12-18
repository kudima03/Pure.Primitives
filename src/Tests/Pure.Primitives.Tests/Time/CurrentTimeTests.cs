using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Time;

namespace Pure.Primitives.Tests.Time;

public sealed record CurrentTimeTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        ITime value = new CurrentTime();

        System.DateTime before;
        TimeOnly actual;
        System.DateTime after;

        do
        {
            before = System.DateTime.UtcNow;
            actual = new TimeOnly(
                value.Hour.NumberValue,
                value.Minute.NumberValue,
                value.Second.NumberValue,
                value.Millisecond.NumberValue
            );
            after = System.DateTime.UtcNow;
        } while (before.Millisecond != after.Millisecond);

        Assert.Equal(
            new TimeOnly(before.Hour, before.Minute, before.Second, before.Millisecond),
            actual
        );
    }

    [Fact]
    public void InitializeMicrosecondCorrectly()
    {
        ITime value = new CurrentTime();

        int before;
        int actual;
        int after;

        do
        {
            before = System.DateTime.UtcNow.Microsecond;
            actual = value.Microsecond.NumberValue;
            after = System.DateTime.UtcNow.Microsecond;
        } while (before != after);

        Assert.Equal(before, actual);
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
    public void CreateNewValueOnEveryAccess()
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
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTime().Equals(new CurrentTime())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTime().Equals(new object())
        );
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
}
