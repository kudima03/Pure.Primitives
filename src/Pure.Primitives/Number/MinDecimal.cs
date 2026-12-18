using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MinDecimal : INumber<decimal>
{
    public decimal NumberValue => decimal.MinValue;

    public bool Equals(MinDecimal? other)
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
