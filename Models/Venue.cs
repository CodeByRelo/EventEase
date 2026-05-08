using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required(ErrorMessage = "Venue name is required")]
        public string VenueName { get; set; }

        [Required(ErrorMessage = "Location is required")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        public int Capacity { get; set; }

        public bool Availability { get; set; } = true;

        // Azure Blob Storage URL
        public string? ImageURL { get; set; }

        // Used for upload only (NOT DB)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        // Navigation
        public ICollection<Event>? Events { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}