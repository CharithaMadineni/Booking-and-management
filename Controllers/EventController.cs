using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using EventManagement.Data;

using EventManagement.Models;

namespace EventManagement.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    public class EventsController : ControllerBase

    {

        private readonly AppDbContext _db;

        public EventsController(AppDbContext db)

        {

            _db = db;

        }

        // 🔹 GET all events (with filters)

        [HttpGet]

        public async Task<IActionResult> Get(

            [FromQuery] DateTime? from,

            [FromQuery] DateTime? to,

            [FromQuery] decimal? minPrice,

            [FromQuery] decimal? maxPrice,

            [FromQuery] string? category,

            [FromQuery] bool? freeOnly)

        {

            var q = _db.Events.AsQueryable();

            if (from.HasValue) q = q.Where(e => e.StartDate >= from.Value);

            if (to.HasValue) q = q.Where(e => e.StartDate <= to.Value);

            if (minPrice.HasValue) q = q.Where(e => e.Price >= minPrice.Value);

            if (maxPrice.HasValue) q = q.Where(e => e.Price <= maxPrice.Value);

            if (!string.IsNullOrEmpty(category)) q = q.Where(e => e.Category == category);

            if (freeOnly == true) q = q.Where(e => e.Price == 0);

            var list = await q.OrderBy(e => e.StartDate)

                              .Select(e => new

                              {

                                  e.Id,

                                  e.Title,

                                  e.StartDate,

                                  e.EndDate,

                                  e.Price,

                                  e.Venue,

                                  e.ImageUrl,

                                  e.Category,

                                  e.Capacity,

                                  e.SeatsBooked

                              })

                              .ToListAsync();

            return Ok(list);

        }

        // 🔹 GET single event by ID

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)

        {

            var ev = await _db.Events.FindAsync(id);

            if (ev == null)

                return NotFound(new { error = "Event not found." });

            return Ok(ev);

        }

        // 🔹 GET events for calendar

        [HttpGet("calendar")]

        public async Task<IActionResult> Calendar([FromQuery] DateTime? from, [FromQuery] DateTime? to)

        {

            var q = _db.Events.AsQueryable();

            if (from.HasValue) q = q.Where(e => e.StartDate >= from.Value);

            if (to.HasValue) q = q.Where(e => e.StartDate <= to.Value);

            var data = await q.Select(e => new

            {

                id = e.Id,

                title = e.Title,

                start = e.StartDate,

                end = e.EndDate

            }).ToListAsync();

            return Ok(data);

        }

        // 🔹 POST (Admin only) → Create new event

        [HttpPost]

        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> CreateEvent([FromBody] Event model)

        {

            if (model == null)

                return BadRequest(new { error = "Invalid event data." });

            if (string.IsNullOrWhiteSpace(model.Title))

                return BadRequest(new { error = "Title is required." });

            _db.Events.Add(model);

            await _db.SaveChangesAsync();

            return Ok(new { message = "Event created successfully", eventId = model.Id });

        }

        // 🔹 PUT (Admin only) → Update existing event

        [HttpPut("{id}")]

        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> UpdateEvent(int id, [FromBody] Event updated)

        {

            var existing = await _db.Events.FindAsync(id);

            if (existing == null)

                return NotFound(new { error = "Event not found." });

            existing.Title = updated.Title;

            existing.Venue = updated.Venue;

            existing.Category = updated.Category;

            existing.StartDate = updated.StartDate;

            existing.EndDate = updated.EndDate;

            existing.Price = updated.Price;

            existing.Capacity = updated.Capacity;

            existing.ImageUrl = updated.ImageUrl;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Event updated successfully" });

        }

        // 🔹 DELETE (Admin only) → Delete event

        [HttpDelete("{id}")]

        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> DeleteEvent(int id)

        {

            var ev = await _db.Events.FindAsync(id);

            if (ev == null)

                return NotFound(new { error = "Event not found." });

            _db.Events.Remove(ev);

            await _db.SaveChangesAsync();

            return Ok(new { message = "Event deleted successfully" });

        }

    }

}
