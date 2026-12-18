using Pure.Primitives.Abstractions.Guid;

namespace Pure.Primitives.Guid;

public sealed record EmptyGuid : IGuid
{
    public System.Guid GuidValue => System.Guid.Empty;

    public bool Equals(EmptyGuid? other)
    {
        return other is null ? false : throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
