using System.Runtime.CompilerServices;

namespace Pure.Primitives.Tests;

internal static class LocalTimeZone
{
    // CI runs in UTC, where a mix-up of UTC and local time goes unnoticed. These zones
    // have no daylight saving, and the chosen one is on another date than UTC.
    // On Windows, .NET ignores TZ and keeps the system time zone.
    [ModuleInitializer]
    internal static void DifferFromUtc()
    {
        string zone = System.DateTime.UtcNow.Hour < 11 ? "Etc/GMT+12" : "Etc/GMT-14";

        Environment.SetEnvironmentVariable("TZ", zone);
        TimeZoneInfo.ClearCachedData();
    }
}
