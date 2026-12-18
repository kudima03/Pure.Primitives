using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record MinFloat : INumber<float>
{
    public float NumberValue => float.MinValue;

    public bool Equals(MinFloat? other)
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
