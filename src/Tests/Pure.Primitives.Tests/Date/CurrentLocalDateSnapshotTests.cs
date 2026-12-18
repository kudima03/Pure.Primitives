using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Date;

namespace Pure.Primitives.Tests.Date;

public sealed record CurrentLocalDateSnapshotTests
{
    [Fact]
    public void DescribeSingleMoment()
    {
        foreach (int _ in Enumerable.Range(0, 10000))
        {
            DateOnly before = DateOnly.FromDateTime(System.DateTime.Now);
            IDate value = new CurrentLocalDateSnapshot();
            DateOnly after = DateOnly.FromDateTime(System.DateTime.Now);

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
        IDate value = new CurrentLocalDateSnapshot();

        Assert.Same(value.Day, value.Day);
        Assert.Same(value.Month, value.Month);
        Assert.Same(value.Year, value.Year);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDateSnapshot().Equals(new CurrentLocalDateSnapshot())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDateSnapshot().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDateSnapshot().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDateSnapshot().ToString()
        );
    }
}
