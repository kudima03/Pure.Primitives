using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Date;

public sealed record CurrentDateSnapshot : IDate
{
    private readonly IDate _date;

    public CurrentDateSnapshot()
        : this(DateOnly.FromDateTime(System.DateTime.Now)) { }

    private CurrentDateSnapshot(DateOnly date)
    {
        _date = new Date(date);
    }

    public INumber<ushort> Day => _date.Day;

    public INumber<ushort> Month => _date.Month;

    public INumber<ushort> Year => _date.Year;

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
