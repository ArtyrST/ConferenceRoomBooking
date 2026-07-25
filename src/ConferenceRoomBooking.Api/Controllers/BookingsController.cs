using ConferenceRoomBooking.Api.Contracts.Bookings;
using ConferenceRoomBooking.Api.Data;
using ConferenceRoomBooking.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(IBookingService bookingService, AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookingService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var booking = await db.Bookings.AsNoTracking().Include(x => x.Services).SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (booking is null) return NotFound();
        return Ok(new
        {
            booking.Id, booking.RoomId, booking.StartsAt, booking.EndsAt,
            booking.RoomCost, booking.ServicesCost, booking.TotalCost,
            Services = booking.Services.Select(x => new { x.ServiceName, x.Price })
        });
    }
}
