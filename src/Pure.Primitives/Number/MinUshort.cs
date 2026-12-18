using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MinUshort : INumber<ushort>
{
    public ushort NumberValue => ushort.MinValue;

    public bool Equals(MinUshort? other)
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
