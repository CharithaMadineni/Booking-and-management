using EventManagement.Data;

using EventManagement.Models;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

namespace EventManagement.Controllers

{

    [ApiController]

    [Route("api/admin/events")]

    [Authorize(Roles = "Admin")]  // Protects all endpoints

    public class AdminEventsController : ControllerBase

    {

        private readonly AppDbContext _db;

        private readonly IWebHostEnvironment _env;

        public AdminEventsController(AppDbContext db, IWebHostEnvironment env)

        {

            _db = db;

            _env = env;

        }

        // 🔹 POST: Create Event

        [HttpPost]

        [RequestSizeLimit(10_000_000)] // 10 MB

        public async Task<IActionResult> Create([FromForm] EventCreateDto dto)

        {

            if (dto.StartDate >= dto.EndDate)

                return BadRequest(new { error = "Start date must be before end date." });

            string? imageUrl = null;

            if (dto.Image != null && dto.Image.Length > 0)

            {

                var uploadsPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "events");

                if (!Directory.Exists(uploadsPath))

                    Directory.CreateDirectory(uploadsPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Image.FileName)}";

                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))

                {

                    await dto.Image.CopyToAsync(stream);

                }

                imageUrl = $"/uploads/events/{fileName}";

            }

            var ev = new Event

            {

                Title = dto.Title,

                Description = dto.Description,

                StartDate = dto.StartDate,

                EndDate = dto.EndDate,

                Price = dto.Price,

                Currency = "INR",

                Venue = dto.Venue,

                OrganizerName = dto.OrganizerName,

                Category = dto.Category,

                Capacity = dto.Capacity,

                ImageUrl = imageUrl,

                CreatedAt = DateTime.UtcNow.AddHours(5.5)

            };

            _db.Events.Add(ev);

            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = ev.Id }, new

            {

                message = "Event created successfully",

                ev.Id,

                ev.Title

            });

        }

        // 🔹 GET all (Admin view)

        [HttpGet]

        public async Task<IActionResult> GetAll()

        {

            var events = await _db.Events.OrderByDescending(e => e.StartDate).ToListAsync();

            return Ok(events);

        }

        // 🔹 GET single event

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)

        {

            var ev = await _db.Events.FindAsync(id);

            if (ev == null)

                return NotFound(new { error = "Event not found." });

            return Ok(ev);

        }

        // 🔹 PUT: Update event

        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, [FromForm] EventCreateDto dto)

        {

            var ev = await _db.Events.FindAsync(id);

            if (ev == null)

                return NotFound(new { error = "Event not found." });

            ev.Title = dto.Title ?? ev.Title;

            ev.Description = dto.Description ?? ev.Description;

            ev.StartDate = dto.StartDate;

            ev.EndDate = dto.EndDate;

            ev.Price = dto.Price;

            ev.Venue = dto.Venue;

            ev.OrganizerName = dto.OrganizerName;

            ev.Category = dto.Category;

            ev.Capacity = dto.Capacity;

            if (dto.Image != null && dto.Image.Length > 0)

            {

                var uploadsPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "events");

                if (!Directory.Exists(uploadsPath))

                    Directory.CreateDirectory(uploadsPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.Image.FileName)}";

                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))

                {

                    await dto.Image.CopyToAsync(stream);

                }

                ev.ImageUrl = $"/uploads/events/{fileName}";

            }

            await _db.SaveChangesAsync();

            return Ok(new { message = "Event updated successfully", ev.Id });

        }

        // 🔹 DELETE event

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)

        {

            var ev = await _db.Events.FindAsync(id);

            if (ev == null)

                return NotFound(new { error = "Event not found." });

            _db.Events.Remove(ev);

            await _db.SaveChangesAsync();

            return Ok(new { message = "Event deleted successfully" });

        }
    }

    // 🔹 DTO class for event creation

    public class EventCreateDto

    {

        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }

        public string Venue { get; set; }

        public string Category { get; set; }

        public string OrganizerName { get; set; }

        public int Capacity { get; set; }

        public IFormFile? Image { get; set; }

    }

}
