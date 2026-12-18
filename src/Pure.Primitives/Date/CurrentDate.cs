using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Date;

public sealed record CurrentDate : IDate
{
    public INumber<ushort> Day => new UShort((ushort)System.DateTime.UtcNow.Day);

    public INumber<ushort> Month => new UShort((ushort)System.DateTime.UtcNow.Month);

    public INumber<ushort> Year => new UShort((ushort)System.DateTime.UtcNow.Year);

    public bool Equals(CurrentDate? other)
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
