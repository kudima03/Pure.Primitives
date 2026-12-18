using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Time;

namespace Pure.Primitives.Tests.Time;

public sealed record CurrentTimeSnapshotTests
{
    [Fact]
    public void DescribeSingleMoment()
    {
        foreach (int _ in Enumerable.Range(0, 10000))
        {
            TimeOnly before;
            ITime value;
            TimeOnly after;

            do
            {
                before = TimeOnly.FromDateTime(System.DateTime.UtcNow);
                value = new CurrentTimeSnapshot();
                after = TimeOnly.FromDateTime(System.DateTime.UtcNow);
            } while (after < before);

            TimeOnly actual = new TimeOnly(
                value.Hour.NumberValue,
                value.Minute.NumberValue,
                value.Second.NumberValue,
                value.Millisecond.NumberValue,
                value.Microsecond.NumberValue
            ).Add(TimeSpan.FromTicks(value.Nanosecond.NumberValue / 100));

            Assert.InRange(actual, before, after);
        }
    }

    [Fact]
    public void KeepValueOnSameInstance()
    {
        ITime value = new CurrentTimeSnapshot();

        Assert.Same(value.Hour, value.Hour);
        Assert.Same(value.Minute, value.Minute);
        Assert.Same(value.Second, value.Second);
        Assert.Same(value.Millisecond, value.Millisecond);
        Assert.Same(value.Microsecond, value.Microsecond);
        Assert.Same(value.Nanosecond, value.Nanosecond);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTimeSnapshot().Equals(new CurrentTimeSnapshot())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTimeSnapshot().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTimeSnapshot().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentTimeSnapshot().ToString()
        );
    }
}
