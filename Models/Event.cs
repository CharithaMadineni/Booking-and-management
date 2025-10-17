using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models

{

    public class Event
    {
   
    public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]

        public DateTime StartDate { get; set; }

        [Required]

        public DateTime EndDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]

        public decimal Price { get; set; }

        public string Currency { get; set; } = "INR";

        public string Venue { get; set; }

        public string Category { get; set; } // conference/workshop/webinar/custom

        public string OrganizerName { get; set; }

        public int Capacity { get; set; }

        public int SeatsBooked { get; set; } = 0;

        public string ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow.AddHours(5.5); // IST default

    }

}
