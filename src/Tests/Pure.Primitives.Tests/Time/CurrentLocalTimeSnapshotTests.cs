using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Time;

namespace Pure.Primitives.Tests.Time;

public sealed record CurrentLocalTimeSnapshotTests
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
                before = TimeOnly.FromDateTime(System.DateTime.Now);
                value = new CurrentLocalTimeSnapshot();
                after = TimeOnly.FromDateTime(System.DateTime.Now);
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
        ITime value = new CurrentLocalTimeSnapshot();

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
            new CurrentLocalTimeSnapshot().Equals(new CurrentLocalTimeSnapshot())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalTimeSnapshot().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalTimeSnapshot().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalTimeSnapshot().ToString()
        );
    }
}
