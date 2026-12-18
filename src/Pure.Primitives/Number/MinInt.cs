using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MinInt : INumber<int>
{
    public int NumberValue => int.MinValue;

    public bool Equals(MinInt? other)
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
