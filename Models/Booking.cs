using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EventManagement.Models
{
    public class Booking
    {
        public int Id { get; set; }
        [Required] public int EventId { get; set; }
        [ForeignKey(nameof(EventId))] public Event Event { get; set; }
        [Required] public string UserId { get; set; } // store user id (string if using Identity)
        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
        public int Seats { get; set; } = 1;
        public decimal TotalPrice { get; set; }
    }
}