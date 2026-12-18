using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Date;

namespace Pure.Primitives.Tests.Date;

public sealed record CurrentDateSnapshotTests
{
    [Fact]
    public void DescribeSingleMoment()
    {
        foreach (int _ in Enumerable.Range(0, 10000))
        {
            DateOnly before = DateOnly.FromDateTime(System.DateTime.UtcNow);
            IDate value = new CurrentDateSnapshot();
            DateOnly after = DateOnly.FromDateTime(System.DateTime.UtcNow);

            DateOnly actual = new DateOnly(
                value.Year.NumberValue,
                value.Month.NumberValue,
                value.Day.NumberValue
            );

            Assert.InRange(actual, before, after);
        }
    }

    [Fact]
    public void KeepValueOnSameInstance()
    {
        IDate value = new CurrentDateSnapshot();

        Assert.Same(value.Day, value.Day);
        Assert.Same(value.Month, value.Month);
        Assert.Same(value.Year, value.Year);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateSnapshot().Equals(new CurrentDateSnapshot())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateSnapshot().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateSnapshot().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateSnapshot().ToString()
        );
    }
}
