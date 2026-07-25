using ConferenceRoomBooking.Api.Contracts.Bookings;
using ConferenceRoomBooking.Api.Data;
using ConferenceRoomBooking.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ConferenceRoomBooking.Api.Services;

public interface IBookingService
{
    Task<IReadOnlyCollection<Room>> FindAvailableRoomsAsync(AvailabilityRequest request, CancellationToken cancellationToken);
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken);
}

public sealed class BookingService(AppDbContext db, IPricingService pricingService) : IBookingService
{
    public async Task<IReadOnlyCollection<Room>> FindAvailableRoomsAsync(AvailabilityRequest request, CancellationToken cancellationToken)
    {
        ValidatePeriod(request.StartsAt, request.EndsAt);

        return await db.Rooms.AsNoTracking()
            .Include(x => x.Services)
            .Where(x => x.IsActive && x.Capacity >= request.Capacity)
            .Where(x => !x.Bookings.Any(b => b.StartsAt < request.EndsAt && b.EndsAt > request.StartsAt))
            .OrderBy(x => x.HourlyRate)
            .ToListAsync(cancellationToken);
    }

    public async Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        ValidatePeriod(request.StartsAt, request.EndsAt);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var room = await db.Rooms.Include(x => x.Services)
            .SingleOrDefaultAsync(x => x.Id == request.RoomId && x.IsActive, cancellationToken)
            ?? throw new KeyNotFoundException("Room was not found.");

        var overlaps = await db.Bookings.AnyAsync(
            x => x.RoomId == request.RoomId && x.StartsAt < request.EndsAt && x.EndsAt > request.StartsAt,
            cancellationToken);

        if (overlaps) throw new InvalidOperationException("The room is already booked for the selected period.");

        var selectedIds = (request.ServiceIds ?? []).Distinct().ToHashSet();
        var selectedServices = room.Services.Where(x => selectedIds.Contains(x.Id)).ToList();
        if (selectedServices.Count != selectedIds.Count)
            throw new ArgumentException("One or more selected services do not belong to the room.");

        var pricing = pricingService.Calculate(request.StartsAt, request.EndsAt, room.HourlyRate);
        var servicesCost = selectedServices.Sum(x => x.Price);
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            RoomId = room.Id,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            RoomCost = pricing.Total,
            ServicesCost = servicesCost,
            TotalCost = pricing.Total + servicesCost,
            CreatedAt = DateTimeOffset.UtcNow,
            Services = selectedServices.Select(x => new BookingService
            {
                RoomServiceId = x.Id,
                ServiceName = x.Name,
                Price = x.Price
            }).ToList()
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new BookingResponse(booking.Id, booking.RoomId, booking.StartsAt, booking.EndsAt,
            booking.RoomCost, booking.ServicesCost, booking.TotalCost, pricing.Segments,
            booking.Services.Select(x => x.ServiceName).ToArray());
    }

    private static void ValidatePeriod(DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        if (endsAt <= startsAt) throw new ArgumentException("The booking end must be later than the start.");
        if (startsAt.Date != endsAt.Date) throw new ArgumentException("A booking must start and end on the same day.");
    }
}
