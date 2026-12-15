using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Rezerwo.Api.Infrastructure;

namespace Rezerwo.Api.Tests;

/// <summary>
/// REZ-101. A finance week runs from Monday 06:00 to the next Monday 06:00, office local time.
/// Expected boundaries are UTC instants worked out by hand: Warsaw is UTC+1 (summer UTC+2),
/// Lisbon is UTC+0 (summer UTC+1). In 2026 the clocks change on 29 March and 25 October.
/// </summary>
[TestFixture]
public sealed class WeeklyRoomCountTests
{
    private const string Field = "bookings_in_week";
    private const string Admin = "9";
    private const string WarsawManager = "7";
    private const string LisbonManager = "8";
    private const string Employee = "1";

    // Wednesday. Warsaw week: 16 Nov 05:00Z - 23 Nov 05:00Z, Lisbon week: 16 Nov 06:00Z - 23 Nov 06:00Z.
    private const string Midweek = "2026-11-18T12:00:00Z";

    private static readonly int[] WarsawRooms = [1, 2, 3, 4, 5];
    private static readonly int[] LisbonRooms = [7, 8, 9];
    private static readonly int[] ActiveRooms = [.. WarsawRooms, .. LisbonRooms];
    private static readonly string[] ExistingFields =
    [
        "id", "office_id", "name", "capacity", "hourly_rate_minor", "equipment", "is_active",
    ];

    // Arguments: now, Warsaw start, Warsaw end, Lisbon start, Lisbon end.
    [TestCase(
        Midweek,
        "2026-11-16T05:00:00Z", "2026-11-23T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_winter_midweek")]
    [TestCase(
        "2026-07-08T12:00:00Z",
        "2026-07-06T04:00:00Z", "2026-07-13T04:00:00Z",
        "2026-07-06T05:00:00Z", "2026-07-13T05:00:00Z",
        TestName = "Week_bounds_summer_midweek")]
    [TestCase(
        "2026-11-22T23:30:00Z",
        "2026-11-16T05:00:00Z", "2026-11-23T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_after_Warsaw_midnight_are_still_previous_week")]
    [TestCase(
        "2026-11-23T04:59:59Z",
        "2026-11-16T05:00:00Z", "2026-11-23T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_Monday_05_59_59_in_Warsaw_is_previous_week")]
    [TestCase(
        "2026-11-23T05:00:00Z",
        "2026-11-23T05:00:00Z", "2026-11-30T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_Monday_06_00_in_Warsaw_starts_only_Warsaw_week")]
    [TestCase(
        "2026-11-23T05:30:00Z",
        "2026-11-23T05:00:00Z", "2026-11-30T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_between_the_office_boundaries")]
    [TestCase(
        "2026-11-23T05:59:59Z",
        "2026-11-23T05:00:00Z", "2026-11-30T05:00:00Z",
        "2026-11-16T06:00:00Z", "2026-11-23T06:00:00Z",
        TestName = "Week_bounds_Monday_05_59_59_in_Lisbon_is_previous_week")]
    [TestCase(
        "2026-11-23T06:00:00Z",
        "2026-11-23T05:00:00Z", "2026-11-30T05:00:00Z",
        "2026-11-23T06:00:00Z", "2026-11-30T06:00:00Z",
        TestName = "Week_bounds_Monday_06_00_in_Lisbon_starts_Lisbon_week")]
    [TestCase(
        "2026-03-25T12:00:00Z",
        "2026-03-23T05:00:00Z", "2026-03-30T04:00:00Z",
        "2026-03-23T06:00:00Z", "2026-03-30T05:00:00Z",
        TestName = "Week_bounds_spring_clock_change_seen_before_the_change")]
    [TestCase(
        "2026-03-30T03:59:59Z",
        "2026-03-23T05:00:00Z", "2026-03-30T04:00:00Z",
        "2026-03-23T06:00:00Z", "2026-03-30T05:00:00Z",
        TestName = "Week_bounds_spring_clock_change_seen_on_Monday_before_06_00")]
    [TestCase(
        "2026-03-30T04:30:00Z",
        "2026-03-30T04:00:00Z", "2026-04-06T04:00:00Z",
        "2026-03-23T06:00:00Z", "2026-03-30T05:00:00Z",
        TestName = "Week_bounds_between_the_office_boundaries_after_spring_clock_change")]
    [TestCase(
        "2026-10-21T12:00:00Z",
        "2026-10-19T04:00:00Z", "2026-10-26T05:00:00Z",
        "2026-10-19T05:00:00Z", "2026-10-26T06:00:00Z",
        TestName = "Week_bounds_autumn_clock_change_seen_before_the_change")]
    [TestCase(
        "2026-10-26T04:59:59Z",
        "2026-10-19T04:00:00Z", "2026-10-26T05:00:00Z",
        "2026-10-19T05:00:00Z", "2026-10-26T06:00:00Z",
        TestName = "Week_bounds_autumn_clock_change_seen_on_Monday_before_06_00")]
    public async Task Week_includes_its_start_and_excludes_its_end(
        string now, string warsawStart, string warsawEnd, string lisbonStart, string lisbonEnd
    )
    {
        using var app = new ApiFactory();
        using var client = await Start(app, now, Admin);
        await InsertAroundBounds(app, 1, Utc(warsawStart), Utc(warsawEnd));
        await InsertAroundBounds(app, 7, Utc(lisbonStart), Utc(lisbonEnd));

        // 2 at the start + 4 just before the end. See InsertAroundBounds for reading a failure.
        await AssertCounts(client, Expected(ActiveRooms, (1, 6), (7, 6)));
    }

    [Test]
    public async Task Same_booking_times_count_in_different_weeks_between_the_office_boundaries()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, "2026-11-23T05:30:00Z", Admin);
        // Previous week in both offices: counted only in Lisbon, where it is still current.
        await Insert(app, 1, "2026-11-18T10:00:00Z");
        await Insert(app, 7, "2026-11-18T10:00:00Z");
        // New week in Warsaw, last hour of the previous week in Lisbon: counted in both.
        await Insert(app, 2, "2026-11-23T05:15:00Z");
        await Insert(app, 8, "2026-11-23T05:15:00Z");
        // New week in both offices: counted only in Warsaw.
        await Insert(app, 3, "2026-11-25T10:00:00Z");
        await Insert(app, 9, "2026-11-25T10:00:00Z");

        await AssertCounts(client, Expected(ActiveRooms, (2, 1), (3, 1), (7, 1), (8, 1)));
    }

    [Test]
    public async Task Booking_belongs_to_the_week_in_which_it_starts()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, Admin);
        // Started before the week and reaches into it.
        await Insert(app, 1, "2026-11-16T04:30:00Z", "2026-11-16T07:00:00Z");
        await Insert(app, 7, "2026-11-16T05:30:00Z", "2026-11-16T08:00:00Z");
        // Started before the week and covers all of it.
        await Insert(app, 2, "2026-11-15T12:00:00Z", "2026-11-24T12:00:00Z");
        await Insert(app, 8, "2026-11-15T12:00:00Z", "2026-11-24T12:00:00Z");
        // Starts in the week and ends after it.
        await Insert(app, 3, "2026-11-23T04:30:00Z", "2026-11-23T07:00:00Z");
        await Insert(app, 9, "2026-11-23T05:30:00Z", "2026-11-23T08:00:00Z");

        await AssertCounts(client, Expected(ActiveRooms, (3, 1), (9, 1)));
    }

    [Test]
    public async Task Cancelled_bookings_are_not_counted_and_their_room_stays_listed()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, Admin);
        await Insert(app, 1, "2026-11-18T09:00:00Z");
        await Insert(app, 1, "2026-11-19T09:00:00Z");
        await Insert(app, 1, "2026-11-20T09:00:00Z", status: "cancelled");
        await Insert(app, 2, "2026-11-18T09:00:00Z", status: "cancelled");
        await Insert(app, 7, "2026-11-18T09:00:00Z", status: "cancelled");

        await AssertCounts(client, Expected(ActiveRooms, (1, 2)));
    }

    [Test]
    public async Task Rooms_without_bookings_have_zero_and_inactive_room_is_not_listed()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, Admin);
        await Insert(app, 6, "2026-11-18T09:00:00Z");

        await AssertCounts(client, Expected(ActiveRooms));
    }

    [TestCase("?officeId=1", new[] { 1, 2, 3, 4, 5 })]
    [TestCase("?officeId=2", new[] { 7, 8, 9 })]
    [TestCase("?equipment=tablica", new[] { 1, 2, 3, 8 })]
    [TestCase("?equipment=TaBLiCa", new[] { 1, 2, 3, 8 })]
    [TestCase("?officeId=1&equipment=WIDEOKONFERENCJA", new[] { 1, 2, 4 })]
    [TestCase("?officeId=2&equipment=PROJEKTOR", new[] { 7 })]
    [TestCase("?equipment=sauna", new int[0])]
    [TestCase("?officeId=99", new int[0])]
    public async Task Filters_keep_matching_rooms_with_their_counts(string query, int[] rooms)
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, Admin);
        await InsertOneToEight(app);

        var expected = rooms.ToDictionary(id => id, id => (int?)OneToEight(id));
        await AssertCounts(client, expected, query);
    }

    [TestCase(Admin, new[] { 1, 2, 3, 4, 5, 7, 8, 9 })]
    [TestCase(WarsawManager, new[] { 1, 2, 3, 4, 5 })]
    [TestCase(LisbonManager, new[] { 7, 8, 9 })]
    [TestCase(Employee, new int[0])]
    [TestCase(null, new int[0])]
    public async Task Count_is_present_only_for_rooms_the_caller_may_see(string? user, int[] visible)
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, user);
        await InsertOneToEight(app);

        var expected = ActiveRooms.ToDictionary(
            id => id,
            id => visible.Contains(id) ? (int?)OneToEight(id) : null
        );
        await AssertCounts(client, expected);
    }

    [Test]
    public async Task Office_filter_does_not_give_a_manager_counts_of_the_other_office()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, WarsawManager);
        await InsertOneToEight(app);

        var expected = LisbonRooms.ToDictionary(id => id, _ => (int?)null);
        await AssertCounts(client, expected, "?officeId=2");
    }

    [TestCase(Admin, true, true)]
    [TestCase(WarsawManager, true, false)]
    [TestCase(LisbonManager, false, true)]
    [TestCase(Employee, false, false)]
    [TestCase(null, false, false)]
    public async Task Existing_fields_are_unchanged_including_null_equipment(
        string? user, bool warsawCount, bool lisbonCount
    )
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, user);

        var rooms = await Rooms(client);

        Assert.That(rooms.Select(Id), Is.EquivalentTo(ActiveRooms));
        foreach (var room in rooms)
        {
            var hasCount = room.GetProperty("office_id").GetInt32() == 1 ? warsawCount : lisbonCount;
            Assert.That(
                room.EnumerateObject().Select(property => property.Name),
                Is.EquivalentTo(hasCount ? [.. ExistingFields, Field] : ExistingFields),
                $"room {Id(room)}"
            );
        }
        Assert.That(
            rooms.Single(room => Id(room) == 5).GetProperty("equipment").ValueKind,
            Is.EqualTo(JsonValueKind.Null)
        );
        var wisla = rooms.Single(room => Id(room) == 1);
        Assert.That(wisla.GetProperty("name").GetString(), Is.EqualTo("Wisła"));
        Assert.That(wisla.GetProperty("capacity").GetInt32(), Is.EqualTo(12));
        Assert.That(wisla.GetProperty("hourly_rate_minor").GetInt32(), Is.EqualTo(12000));
        Assert.That(wisla.GetProperty("is_active").GetBoolean(), Is.True);
        Assert.That(
            wisla.GetProperty("equipment").EnumerateArray().Select(item => item.GetString()),
            Is.EqualTo(new[] { "projektor", "wideokonferencja", "tablica" })
        );
    }

    [Test]
    public async Task Other_routes_do_not_return_the_count()
    {
        using var app = new ApiFactory();
        using var client = await Start(app, Midweek, Admin);
        await Insert(app, 1, "2026-11-18T09:00:00Z");

        var slots = await client.GetFromJsonAsync<JsonElement[]>(
            "/rooms/1/availability?date=2026-11-18"
        );
        Assert.That(slots, Has.Length.EqualTo(1));
        Assert.That(
            slots![0].EnumerateObject().Select(property => property.Name),
            Is.EquivalentTo(new[] { "startsAtUtc", "endsAtUtc" })
        );

        var room = new
        {
            officeId = 1,
            name = "Nowa",
            capacity = 4,
            hourlyRateMinor = 4000,
            equipment = new[] { "tablica" },
        };
        using var create = await client.PostAsJsonAsync("/admin/rooms", room);
        Assert.That(create.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var created = await create.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(
            created.EnumerateObject().Select(property => property.Name),
            Is.EqualTo(new[] { "id" })
        );

        using var update = await client.PutAsJsonAsync($"/admin/rooms/{Id(created)}", room);
        Assert.That(update.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        Assert.That(await update.Content.ReadAsStringAsync(), Is.Empty);

        foreach (var path in new[] { "/offices", "/bookings" })
            Assert.That(await client.GetStringAsync(path), Does.Not.Contain(Field), path);
    }

    /// <summary>Starts the API, sets the clock and removes the seeded bookings.</summary>
    private static async Task<HttpClient> Start(ApiFactory app, string now, string? user)
    {
        var client = app.CreateClient();
        if (user is not null)
            client.DefaultRequestHeaders.Add("X-User-Id", user);
        app.Clock.AdjustTime(new DateTimeOffset(Utc(now)));
        await using var connection = app.Services.GetRequiredService<Db>().Open();
        await connection.ExecuteAsync("DELETE FROM bookings");
        return client;
    }

    /// <summary>
    /// Each position has its own weight, so a wrong count shows which position was misjudged:
    /// 1 just before the start, 2 at the start, 4 just before the end, 8 at the end.
    /// </summary>
    private static async Task InsertAroundBounds(
        ApiFactory app, int roomId, DateTime start, DateTime end
    )
    {
        var second = TimeSpan.FromSeconds(1);
        await Insert(app, roomId, start - second, count: 1);
        await Insert(app, roomId, start, count: 2);
        await Insert(app, roomId, end - second, count: 4);
        await Insert(app, roomId, end, count: 8);
    }

    /// <summary>Gives every active room a different, non-zero number of bookings.</summary>
    private static async Task InsertOneToEight(ApiFactory app)
    {
        foreach (var id in ActiveRooms)
            await Insert(app, id, Utc("2026-11-18T09:00:00Z"), count: OneToEight(id));
    }

    private static int OneToEight(int roomId) => Array.IndexOf(ActiveRooms, roomId) + 1;

    private static Task Insert(
        ApiFactory app, int roomId, string start, string? end = null, string status = "confirmed"
    ) => Insert(app, roomId, Utc(start), end is null ? null : Utc(end), status);

    private static async Task Insert(
        ApiFactory app,
        int roomId,
        DateTime start,
        DateTime? end = null,
        string status = "confirmed",
        int count = 1
    )
    {
        await using var connection = app.Services.GetRequiredService<Db>().Open();
        for (var i = 0; i < count; i++)
            await connection.ExecuteAsync(
                "INSERT INTO bookings(room_id,organizer_id,cost_center_id,title,attendees_count,"
                    + "starts_at_utc,ends_at_utc,status,cost_minor,created_at_utc,cancelled_at_utc) "
                    + "VALUES(@roomId,1,1,'Test',1,@start,@end,@status,0,@created,@cancelled)",
                new
                {
                    roomId,
                    start,
                    end = end ?? start.AddHours(1),
                    status,
                    created = start.AddDays(-2),
                    cancelled = status == "cancelled" ? start.AddHours(-1) : (DateTime?)null,
                }
            );
    }

    private static async Task<JsonElement[]> Rooms(HttpClient client, string query = "")
    {
        using var response = await client.GetAsync("/rooms" + query);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        return (await response.Content.ReadFromJsonAsync<JsonElement[]>())!;
    }

    /// <summary>Room id to count; null means the field is absent. A JSON null fails the test.</summary>
    private static async Task<Dictionary<int, int?>> Counts(HttpClient client, string query = "")
    {
        var counts = new Dictionary<int, int?>();
        foreach (var room in await Rooms(client, query))
        {
            int? count = null;
            if (room.TryGetProperty(Field, out var value))
            {
                Assert.That(value.ValueKind, Is.EqualTo(JsonValueKind.Number), $"room {Id(room)}");
                count = value.GetInt32();
            }
            counts.Add(Id(room), count);
        }
        return counts;
    }

    private static async Task AssertCounts(
        HttpClient client, Dictionary<int, int?> expected, string query = ""
    ) => Assert.That(Describe(await Counts(client, query)), Is.EqualTo(Describe(expected)));

    /// <summary>Text form, because NUnit does not print the differing entries of a dictionary.</summary>
    private static string Describe(Dictionary<int, int?> counts) =>
        string.Join(
            ", ",
            counts.OrderBy(room => room.Key)
                .Select(room => $"{room.Key}:{room.Value?.ToString() ?? "absent"}")
        );

    private static Dictionary<int, int?> Expected(int[] rooms, params (int Room, int Count)[] nonZero)
    {
        var expected = rooms.ToDictionary(id => id, _ => (int?)0);
        foreach (var (room, count) in nonZero)
            expected[room] = count;
        return expected;
    }

    private static int Id(JsonElement element) => element.GetProperty("id").GetInt32();

    private static DateTime Utc(string value) =>
        DateTimeOffset.Parse(value, CultureInfo.InvariantCulture).UtcDateTime;
}
