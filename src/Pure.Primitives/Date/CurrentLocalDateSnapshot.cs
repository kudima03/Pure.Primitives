using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Date;

public sealed record CurrentLocalDateSnapshot : IDate
{
    private readonly IDate _date;

    public CurrentLocalDateSnapshot()
        : this(new Date(DateOnly.FromDateTime(System.DateTime.Now))) { }

    private CurrentLocalDateSnapshot(IDate date)
    {
        _date = date;
    }

    public INumber<ushort> Day => _date.Day;

    public INumber<ushort> Month => _date.Month;

    public INumber<ushort> Year => _date.Year;

    public bool Equals(CurrentLocalDateSnapshot? other)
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
