using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Date;

namespace Pure.Primitives.Tests.Date;

public sealed record CurrentLocalDateTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        IDate value = new CurrentLocalDate();

        DateOnly before;
        (ushort Year, ushort Month, ushort Day) actual;
        DateOnly after;

        do
        {
            before = DateOnly.FromDateTime(System.DateTime.Now);
            actual = (
                value.Year.NumberValue,
                value.Month.NumberValue,
                value.Day.NumberValue
            );
            after = DateOnly.FromDateTime(System.DateTime.Now);
        } while (before != after);

        Assert.Equal(
            ((ushort)before.Year, (ushort)before.Month, (ushort)before.Day),
            actual
        );
    }

    [Fact]
    public void CreateNewValueOnEveryAccess()
    {
        IDate value = new CurrentLocalDate();

        Assert.NotSame(value.Day, value.Day);
        Assert.NotSame(value.Month, value.Month);
        Assert.NotSame(value.Year, value.Year);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDate().Equals(new CurrentLocalDate())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentLocalDate().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentLocalDate().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentLocalDate().ToString());
    }
}
