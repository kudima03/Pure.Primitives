using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Date;

namespace Pure.Primitives.Tests.Date;

public sealed record CurrentDateTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        IDate date = new CurrentDate();

        DateOnly before = DateOnly.FromDateTime(System.DateTime.Now);
        DateOnly actual = new DateOnly(
            date.Year.NumberValue,
            date.Month.NumberValue,
            date.Day.NumberValue
        );
        DateOnly after = DateOnly.FromDateTime(System.DateTime.Now);

        Assert.InRange(actual, before, after);
    }

    [Fact]
    public void CreateNewValueOnEveryAccess()
    {
        IDate value = new CurrentDate();

        Assert.NotSame(value.Day, value.Day);
        Assert.NotSame(value.Month, value.Month);
        Assert.NotSame(value.Year, value.Year);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDate().Equals(new CurrentDate())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDate().Equals(new object())
        );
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
}
