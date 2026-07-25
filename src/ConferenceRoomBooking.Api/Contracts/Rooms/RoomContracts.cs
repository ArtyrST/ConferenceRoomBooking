using System.ComponentModel.DataAnnotations;

namespace ConferenceRoomBooking.Api.Contracts.Rooms;

public sealed record ServiceInput(
    [property: Required, StringLength(120)] string Name,
    [property: Range(typeof(decimal), "0", "1000000")] decimal Price);

public sealed record CreateRoomRequest(
    [property: Required, StringLength(120)] string Name,
    [property: Range(1, 10000)] int Capacity,
    [property: Range(typeof(decimal), "0.01", "10000000")] decimal HourlyRate,
    IReadOnlyCollection<ServiceInput>? Services);

public sealed record UpdateRoomRequest(
    [property: Required, StringLength(120)] string Name,
    [property: Range(1, 10000)] int Capacity,
    [property: Range(typeof(decimal), "0.01", "10000000")] decimal HourlyRate,
    IReadOnlyCollection<ServiceInput>? Services,
    bool IsActive = true);

public sealed record ServiceResponse(Guid Id, string Name, decimal Price);
public sealed record RoomResponse(Guid Id, string Name, int Capacity, decimal HourlyRate, bool IsActive, IReadOnlyCollection<ServiceResponse> Services);
