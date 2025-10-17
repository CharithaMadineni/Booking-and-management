using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using System.Security.Claims;

[Authorize]

[ApiController]

[Route("api/[controller]")]

public class BookingsController : ControllerBase

{

    private readonly AppDbContext _db;

    public BookingsController(AppDbContext db) => _db = db;

    [HttpPost]

    public async Task<IActionResult> Create([FromBody] BookingCreateDto dto)

    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? User.FindFirstValue("id");

        if (userId == null) return Unauthorized();

        var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == dto.EventId);

        if (ev == null) return NotFound("Event not found");

        if (ev.Capacity - ev.SeatsBooked < dto.Seats)

            return BadRequest("Not enough seats");

        var booking = new Booking
        {

            EventId = dto.EventId,

            UserId = userId,

            Seats = dto.Seats,

            TotalPrice = dto.Seats * ev.Price

        };

        ev.SeatsBooked += dto.Seats;

        _db.Bookings.Add(booking);

        await _db.SaveChangesAsync();

        return Ok(new { booking.Id });

    }

    [HttpGet("me")]

    public async Task<IActionResult> MyBookings()

    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

        var bookings = await _db.Bookings

            .Include(b => b.Event)

            .Where(b => b.UserId == userId)

            .OrderByDescending(b => b.BookedAt)

            .Select(b => new {

                b.Id,
                b.EventId,
                b.Seats,
                b.TotalPrice,
                b.BookedAt,
                EventTitle = b.Event.Title,
                b.Event.Venue,
                b.Event.StartDate

            }).ToListAsync();

        return Ok(bookings);

    }

}

public class BookingCreateDto

{

    public int EventId { get; set; }

    public int Seats { get; set; } = 1;

}
