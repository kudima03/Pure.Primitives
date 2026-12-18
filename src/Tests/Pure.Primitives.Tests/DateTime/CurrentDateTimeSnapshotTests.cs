using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.DateTime;

namespace Pure.Primitives.Tests.DateTime;

public sealed record CurrentDateTimeSnapshotTests
{
    [Fact]
    public void DescribeSingleMoment()
    {
        foreach (int _ in Enumerable.Range(0, 10000))
        {
            System.DateTime before = System.DateTime.UtcNow;
            IDateTime value = new CurrentDateTimeSnapshot();
            System.DateTime after = System.DateTime.UtcNow;

            System.DateTime actual = new System.DateTime(
                value.Year.NumberValue,
                value.Month.NumberValue,
                value.Day.NumberValue,
                value.Hour.NumberValue,
                value.Minute.NumberValue,
                value.Second.NumberValue,
                value.Millisecond.NumberValue,
                value.Microsecond.NumberValue
            ).AddTicks(value.Nanosecond.NumberValue / 100);

            Assert.InRange(actual, before, after);
        }
    }

    [Fact]
    public void KeepValueOnSameInstance()
    {
        IDateTime value = new CurrentDateTimeSnapshot();

        Assert.Same(value.Day, value.Day);
        Assert.Same(value.Month, value.Month);
        Assert.Same(value.Year, value.Year);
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
            new CurrentDateTimeSnapshot().Equals(new CurrentDateTimeSnapshot())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTimeSnapshot().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTimeSnapshot().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTimeSnapshot().ToString()
        );
    }
}
