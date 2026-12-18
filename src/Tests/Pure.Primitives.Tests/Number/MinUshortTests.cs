using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Tests.Number;

public sealed record MinUshortTests
{
    [Fact]
    public void InitializeAsMinInt()
    {
        INumber<ushort> primitive = new MinUshort();
        Assert.Equal(ushort.MinValue, primitive.NumberValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MinUshort().Equals(new MinUshort())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new MinUshort().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new MinUshort().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new MinUshort().ToString());
    }
}
