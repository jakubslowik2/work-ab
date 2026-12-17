namespace Rezerwo.Api.Rooms;

// Booking week for room statistics: Monday 06:00 (inclusive) to the next Monday 06:00
// (exclusive), in the office's local time. Each boundary is converted to UTC on its own,
// because the zone's offset can change within the week (DST).
public static class BookingWeek
{
    private static readonly TimeSpan StartTime = TimeSpan.FromHours(6);

    public static (DateTime StartUtc, DateTime EndUtc) Current(DateTimeOffset now, TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.ConvertTime(now, zone).DateTime;
        var daysSinceMonday = (7 + (int)local.DayOfWeek - (int)DayOfWeek.Monday) % 7;
        var start = local.Date.AddDays(-daysSinceMonday).Add(StartTime);
        if (local < start)
            start = start.AddDays(-7);
        var end = start.AddDays(7);
        return (ToUtc(start, zone), ToUtc(end, zone));
    }

    private static DateTime ToUtc(DateTime localWallClock, TimeZoneInfo zone) =>
        TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(localWallClock, DateTimeKind.Unspecified),
            zone
        );
}
