using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Time;

namespace Pure.Primitives.Tests.Time;

public sealed record CurrentLocalTimeTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        ITime value = new CurrentLocalTime();

        System.DateTime before;
        TimeOnly actual;
        System.DateTime after;

        do
        {
            before = System.DateTime.Now;
            actual = new TimeOnly(
                value.Hour.NumberValue,
                value.Minute.NumberValue,
                value.Second.NumberValue,
                value.Millisecond.NumberValue
            );
            after = System.DateTime.Now;
        } while (before.Millisecond != after.Millisecond);

        Assert.Equal(
            new TimeOnly(before.Hour, before.Minute, before.Second, before.Millisecond),
            actual
        );
    }

    [Fact]
    public void InitializeMicrosecondCorrectly()
    {
        ITime value = new CurrentLocalTime();

        int before;
        int actual;
        int after;

        do
        {
            before = System.DateTime.Now.Microsecond;
            actual = value.Microsecond.NumberValue;
            after = System.DateTime.Now.Microsecond;
        } while (before != after);

        Assert.Equal(before, actual);
    }

    [Fact]
    public void AdvanceOnSameInstance()
    {
        ITime value = new CurrentLocalTime();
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
        ITime value = new CurrentLocalTime();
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
        ITime value = new CurrentLocalTime();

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
            new CurrentLocalTime().Equals(new CurrentLocalTime())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalTime().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentLocalTime().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentLocalTime().ToString());
    }
}
