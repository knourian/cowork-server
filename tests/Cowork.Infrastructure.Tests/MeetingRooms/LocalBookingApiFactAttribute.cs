namespace CoWork.Infrastructure.Tests.MeetingRooms;

internal sealed class LocalBookingApiFactAttribute : FactAttribute
{
    public LocalBookingApiFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("COWORK_RUN_BOOKING_TEST") != "1")
        {
            Skip = "Start the local API and disposable database described in README.md, then set COWORK_RUN_BOOKING_TEST=1.";
        }
    }
}
