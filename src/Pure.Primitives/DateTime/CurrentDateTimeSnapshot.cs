using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.DateTime;

public sealed record CurrentDateTimeSnapshot : IDateTime
{
    private readonly IDateTime _dateTime;

    public CurrentDateTimeSnapshot()
        : this(System.DateTime.Now) { }

    private CurrentDateTimeSnapshot(System.DateTime dateTime)
        : this(
            new DateTime(
                new Date.Date(DateOnly.FromDateTime(dateTime)),
                new Time.Time(TimeOnly.FromDateTime(dateTime))
            )
        )
    { }

    private CurrentDateTimeSnapshot(IDateTime dateTime)
    {
        _dateTime = dateTime;
    }

    public INumber<ushort> Day => _dateTime.Day;

    public INumber<ushort> Month => _dateTime.Month;

    public INumber<ushort> Year => _dateTime.Year;

    public INumber<ushort> Hour => _dateTime.Hour;

    public INumber<ushort> Minute => _dateTime.Minute;

    public INumber<ushort> Second => _dateTime.Second;

    public INumber<ushort> Millisecond => _dateTime.Millisecond;

    public INumber<ushort> Microsecond => _dateTime.Microsecond;

    public INumber<ushort> Nanosecond => _dateTime.Nanosecond;

    public bool Equals(CurrentDateTimeSnapshot? other)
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
