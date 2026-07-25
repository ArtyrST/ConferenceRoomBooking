namespace ConferenceRoomBooking.Api.Domain.Entities;

public sealed class BookingService
{
    public Guid BookingId { get; set; }
    public Guid RoomServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Booking Booking { get; set; } = null!;
    public RoomService RoomService { get; set; } = null!;
}
