using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using static System.FormattableString;

namespace CoWork.Infrastructure.Tests.MeetingRooms;

public class MeetingRoomBookingTests
{
    [LocalBookingApiFact]
    public async Task CompetingBookingsForTheSameSlot_SaveExactlyOneReservation()
    {
        var password = Environment.GetEnvironmentVariable("COWORK_BOOKING_TEST_PASSWORD");
        Assert.False(string.IsNullOrEmpty(password), "Set COWORK_BOOKING_TEST_PASSWORD to the local demo admin password.");

        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
        {
            BaseAddress = new Uri("http://127.0.0.1:8051/api/v1/"),
            Timeout = TimeSpan.FromSeconds(30)
        };

        var login = await ReadOkAsync(client.PostAsJsonAsync("identity/account/login", new { userName = "cowork-demo@example.test", password }));
        Assert.True(login.GetProperty("isSuccess").GetBoolean(), login.GetProperty("message").GetString());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.GetProperty("data").GetProperty("accessToken").GetString());

        var rooms = await ReadOkAsync(client.GetAsync("meeting-room"));
        Assert.True(rooms.GetProperty("isSuccess").GetBoolean(), rooms.GetProperty("message").GetString());
        var roomId = rooms.GetProperty("data").EnumerateArray().First(room => room.GetProperty("isActive").GetBoolean()).GetProperty("id").GetInt32();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var date = today.AddDays(1);
        var slot = new { roomId, date, startTime = "09:00:00", endTime = "10:00:00" };
        var bookingsPath = Invariant($"meeting-room/{roomId}?startDate={today:yyyy-MM-dd}&endDate={date.AddDays(1):yyyy-MM-dd}");

        async Task<JsonElement[]> ReadSlotAsync()
        {
            var bookings = await ReadOkAsync(client.GetAsync(bookingsPath));
            Assert.True(bookings.GetProperty("isSuccess").GetBoolean(), bookings.GetProperty("message").GetString());
            return bookings.GetProperty("data").EnumerateArray().Where(booking =>
                booking.GetProperty("bookingDate").GetDateTime().Date == date.ToDateTime(TimeOnly.MinValue) &&
                booking.GetProperty("startTime").GetString() == "09:00" &&
                booking.GetProperty("endTime").GetString() == "10:00").ToArray();
        }

        Assert.Empty(await ReadSlotAsync());

        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<JsonElement> BookAsync()
        {
            await start.Task;
            return await ReadOkAsync(client.PostAsJsonAsync("meeting-room/book", slot));
        }

        var first = BookAsync();
        var second = BookAsync();
        start.SetResult();
        var replies = await Task.WhenAll(first, second);

        Assert.Single(replies, reply => reply.GetProperty("isSuccess").GetBoolean());
        var rejected = Assert.Single(replies, reply => !reply.GetProperty("isSuccess").GetBoolean());
        Assert.Equal("The room is already booked for the specified time.", rejected.GetProperty("message").GetString());
        Assert.Single(await ReadSlotAsync());
    }

    private static async Task<JsonElement> ReadOkAsync(Task<HttpResponseMessage> request)
    {
        using var response = await request;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
