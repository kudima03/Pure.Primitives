using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Guid;

namespace Pure.Primitives.Tests.Guid;

public sealed record EmptyGuidTests
{
    [Fact]
    public void InitializeFromEmptyConstructorWithEmptyGuid()
    {
        IGuid guidPrimitive = new EmptyGuid();
        Assert.Equal(System.Guid.Empty, guidPrimitive.GuidValue);
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EmptyGuid().Equals(new EmptyGuid())
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EmptyGuid().Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() => new EmptyGuid().GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() => new EmptyGuid().ToString());
    }
}
