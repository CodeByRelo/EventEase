using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Venue
    {
        [Key]
        public int VenueID { get; set; }

        [Required]
        public string VenueName { get; set; }

        public string Location { get; set; }

        public int Capacity { get; set; }

        // Store the image URL in Azure
        public string? ImageURL { get; set; }

        // This property will be used only for forms, not stored in DB
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        // Navigation
        public ICollection<Event>? Events { get; set; }
    }
}