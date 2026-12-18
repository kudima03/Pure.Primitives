using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Time;

public sealed record CurrentLocalTime : ITime
{
    public INumber<ushort> Hour => new UShort((ushort)System.DateTime.Now.Hour);

    public INumber<ushort> Minute => new UShort((ushort)System.DateTime.Now.Minute);

    public INumber<ushort> Second => new UShort((ushort)System.DateTime.Now.Second);

    public INumber<ushort> Millisecond =>
        new UShort((ushort)System.DateTime.Now.Millisecond);

    public INumber<ushort> Microsecond =>
        new UShort((ushort)System.DateTime.Now.Microsecond);

    public INumber<ushort> Nanosecond =>
        new UShort((ushort)System.DateTime.Now.Nanosecond);

    public bool Equals(CurrentLocalTime? other)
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
