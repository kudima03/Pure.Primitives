using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MaxUshort : INumber<ushort>
{
    public ushort NumberValue => ushort.MaxValue;

    public bool Equals(MaxUshort? other)
    {
        throw new NotSupportedException();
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
