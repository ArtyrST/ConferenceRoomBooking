namespace ConferenceRoomBooking.Api.Domain.Entities;

public sealed class Room
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public int Capacity { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;
    public List<RoomService> Services { get; set; } = [];
    public List<Booking> Bookings { get; set; } = [];
}
