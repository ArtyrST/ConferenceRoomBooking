namespace ConferenceRoomBooking.Api.Domain.Entities;

public sealed class RoomService
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public Room Room { get; set; } = null!;
}
