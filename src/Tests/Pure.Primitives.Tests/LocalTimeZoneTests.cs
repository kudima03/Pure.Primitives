namespace Pure.Primitives.Tests;

public sealed record LocalTimeZoneTests
{
    [Fact]
    public void DifferFromUtc()
    {
        Assert.NotEqual(TimeSpan.Zero, TimeZoneInfo.Local.BaseUtcOffset);
    }
}
