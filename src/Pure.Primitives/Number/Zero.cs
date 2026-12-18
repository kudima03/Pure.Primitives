using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number;

public sealed record Zero<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    public T NumberValue => T.Zero;

    public bool Equals(Zero<T>? other)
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
