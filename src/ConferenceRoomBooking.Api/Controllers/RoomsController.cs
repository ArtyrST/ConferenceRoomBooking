using ConferenceRoomBooking.Api.Contracts.Bookings;
using ConferenceRoomBooking.Api.Contracts.Rooms;
using ConferenceRoomBooking.Api.Data;
using ConferenceRoomBooking.Api.Domain.Entities;
using ConferenceRoomBooking.Api.Security;
using ConferenceRoomBooking.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(AppDbContext db, IBookingService bookingService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<RoomResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var rooms = await db.Rooms.AsNoTracking().Include(x => x.Services).OrderBy(x => x.Name).ToListAsync(cancellationToken);
        return Ok(rooms.Select(Map).ToArray());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.AsNoTracking().Include(x => x.Services).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return room is null ? NotFound() : Ok(Map(room));
    }

    [HttpPost]
    [ApiKey]
    public async Task<ActionResult<RoomResponse>> Create(CreateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = new Room
        {
            Id = Guid.NewGuid(), Name = request.Name.Trim(), Capacity = request.Capacity, HourlyRate = request.HourlyRate,
            Services = (request.Services ?? []).Select(x => new RoomService { Id = Guid.NewGuid(), Name = x.Name.Trim(), Price = x.Price }).ToList()
        };
        db.Rooms.Add(room);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = room.Id }, Map(room));
    }

    [HttpPut("{id:guid}")]
    [ApiKey]
    public async Task<ActionResult<RoomResponse>> Update(Guid id, UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.Include(x => x.Services).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (room is null) return NotFound();

        room.Name = request.Name.Trim(); room.Capacity = request.Capacity; room.HourlyRate = request.HourlyRate; room.IsActive = request.IsActive;
        db.RoomServices.RemoveRange(room.Services);
        room.Services = (request.Services ?? []).Select(x => new RoomService { Id = Guid.NewGuid(), RoomId = room.Id, Name = x.Name.Trim(), Price = x.Price }).ToList();
        await db.SaveChangesAsync(cancellationToken);
        return Ok(Map(room));
    }

    [HttpDelete("{id:guid}")]
    [ApiKey]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var room = await db.Rooms.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (room is null) return NotFound();
        if (await db.Bookings.AnyAsync(x => x.RoomId == id, cancellationToken))
        {
            room.IsActive = false;
        }
        else
        {
            db.Rooms.Remove(room);
        }
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("availability")]
    public async Task<ActionResult<IReadOnlyCollection<RoomResponse>>> Availability([FromQuery] DateTimeOffset startsAt, [FromQuery] DateTimeOffset endsAt, [FromQuery] int capacity, CancellationToken cancellationToken)
    {
        var rooms = await bookingService.FindAvailableRoomsAsync(new AvailabilityRequest(startsAt, endsAt, capacity), cancellationToken);
        return Ok(rooms.Select(Map).ToArray());
    }

    private static RoomResponse Map(Room room) => new(room.Id, room.Name, room.Capacity, room.HourlyRate, room.IsActive,
        room.Services.Select(x => new ServiceResponse(x.Id, x.Name, x.Price)).ToArray());
}
