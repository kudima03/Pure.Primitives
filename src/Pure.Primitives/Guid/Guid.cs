using Pure.Primitives.Abstractions.Guid;

namespace Pure.Primitives.Guid;

public sealed record Guid : IGuid
{
    public Guid()
        : this(System.Guid.NewGuid()) { }

    public Guid(System.Guid value)
    {
        GuidValue = value;
    }

    public System.Guid GuidValue { get; }

    public bool Equals(Guid? other)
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
