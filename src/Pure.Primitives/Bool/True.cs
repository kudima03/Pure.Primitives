using Pure.Primitives.Abstractions.Bool;

namespace Pure.Primitives.Bool;

public sealed record True : IBool
{
    public bool BoolValue => true;

    public bool Equals(True? other)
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
