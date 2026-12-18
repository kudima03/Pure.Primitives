using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Time;

public sealed record CurrentLocalTimeSnapshot : ITime
{
    private readonly ITime _time;

    public CurrentLocalTimeSnapshot()
        : this(new Time(TimeOnly.FromDateTime(System.DateTime.Now))) { }

    private CurrentLocalTimeSnapshot(ITime time)
    {
        _time = time;
    }

    public INumber<ushort> Hour => _time.Hour;

    public INumber<ushort> Minute => _time.Minute;

    public INumber<ushort> Second => _time.Second;

    public INumber<ushort> Millisecond => _time.Millisecond;

    public INumber<ushort> Microsecond => _time.Microsecond;

    public INumber<ushort> Nanosecond => _time.Nanosecond;

    public bool Equals(CurrentLocalTimeSnapshot? other)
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
