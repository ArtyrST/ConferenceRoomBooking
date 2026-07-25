using System.ComponentModel.DataAnnotations;

namespace ConferenceRoomBooking.Api.Contracts.Bookings;

public sealed record AvailabilityRequest(DateTimeOffset StartsAt, DateTimeOffset EndsAt, [property: Range(1, 10000)] int Capacity);

public sealed record CreateBookingRequest(
    Guid RoomId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    IReadOnlyCollection<Guid>? ServiceIds);

public sealed record PricingSegmentResponse(DateTimeOffset StartsAt, DateTimeOffset EndsAt, decimal Multiplier, decimal Cost);

public sealed record BookingResponse(
    Guid Id,
    Guid RoomId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    decimal RoomCost,
    decimal ServicesCost,
    decimal TotalCost,
    IReadOnlyCollection<PricingSegmentResponse> PricingSegments,
    IReadOnlyCollection<string> Services);
