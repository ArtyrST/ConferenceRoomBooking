using ConferenceRoomBooking.Api.Contracts.Reports;
using ConferenceRoomBooking.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomBooking.Api.Services;

public interface IReportService
{
    Task<SummaryReport> BuildAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken);
}

public sealed class ReportService(AppDbContext db) : IReportService
{
    public async Task<SummaryReport> BuildAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken)
    {
        if (to <= from) throw new ArgumentException("Report end must be later than start.");

        var rooms = await db.Rooms.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);
        var bookings = await db.Bookings.AsNoTracking()
            .Where(x => x.StartsAt >= from && x.StartsAt < to)
            .ToListAsync(cancellationToken);

        var rows = rooms.Select(room =>
        {
            var roomBookings = bookings.Where(x => x.RoomId == room.Id).ToArray();
            return new RoomReportItem(
                room.Id,
                room.Name,
                roomBookings.Length,
                roomBookings.Sum(x => (decimal)(x.EndsAt - x.StartsAt).TotalMinutes / 60m),
                roomBookings.Sum(x => x.TotalCost));
        }).OrderByDescending(x => x.Revenue).ToArray();

        return new SummaryReport(from, to, rows.Sum(x => x.BookingCount), rows.Sum(x => x.BookedHours), rows.Sum(x => x.Revenue), rows);
    }
}
