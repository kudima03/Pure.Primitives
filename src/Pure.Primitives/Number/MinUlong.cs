using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MinUlong : INumber<ulong>
{
    public ulong NumberValue => ulong.MinValue;

    public bool Equals(MinUlong? other)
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
