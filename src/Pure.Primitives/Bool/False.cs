using Pure.Primitives.Abstractions.Bool;

namespace Pure.Primitives.Bool;

public sealed record False : IBool
{
    public bool BoolValue => false;

    public bool Equals(False? other)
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
