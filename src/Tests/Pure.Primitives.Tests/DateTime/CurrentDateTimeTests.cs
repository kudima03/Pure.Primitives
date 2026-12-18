using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.DateTime;

namespace Pure.Primitives.Tests.DateTime;

public sealed record CurrentDateTimeTests
{
    [Fact]
    public void InitializeCorrectly()
    {
        IDateTime value = new CurrentDateTime();

        System.DateTime before;
        System.DateTime actual;
        System.DateTime after;

        do
        {
            before = System.DateTime.UtcNow;
            actual = new System.DateTime(
                value.Year.NumberValue,
                value.Month.NumberValue,
                value.Day.NumberValue,
                value.Hour.NumberValue,
                value.Minute.NumberValue,
                value.Second.NumberValue,
                value.Millisecond.NumberValue
            );
            after = System.DateTime.UtcNow;
        } while (before.Millisecond != after.Millisecond);

        Assert.Equal(
            new System.DateTime(
                before.Year,
                before.Month,
                before.Day,
                before.Hour,
                before.Minute,
                before.Second,
                before.Millisecond
            ),
            actual
        );
    }

    [Fact]
    public void InitializeMicrosecondCorrectly()
    {
        IDateTime value = new CurrentDateTime();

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
        IDateTime value = new CurrentDateTime();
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
        IDateTime value = new CurrentDateTime();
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
        IDateTime value = new CurrentDateTime();

        Assert.NotSame(value.Day, value.Day);
        Assert.NotSame(value.Month, value.Month);
        Assert.NotSame(value.Year, value.Year);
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
            new CurrentDateTime().Equals(new CurrentDateTime())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTime().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new CurrentDateTime().GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new CurrentDateTime().ToString());
    }
}
