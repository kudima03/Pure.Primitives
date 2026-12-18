using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Date;

public sealed record CurrentLocalDate : IDate
{
    public INumber<ushort> Day => new UShort((ushort)System.DateTime.Now.Day);

    public INumber<ushort> Month => new UShort((ushort)System.DateTime.Now.Month);

    public INumber<ushort> Year => new UShort((ushort)System.DateTime.Now.Year);

    public bool Equals(CurrentLocalDate? other)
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
