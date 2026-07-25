namespace ConferenceRoomBooking.Api.Domain.Entities;

public sealed class Booking
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public decimal RoomCost { get; set; }
    public decimal ServicesCost { get; set; }
    public decimal TotalCost { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Room Room { get; set; } = null!;
    public List<BookingService> Services { get; set; } = [];
}
