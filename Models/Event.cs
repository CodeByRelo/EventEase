using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required(ErrorMessage = "Event name is required")]
        public string EventName { get; set; }

        [Required(ErrorMessage = "Event date is required")]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        // FK → Venue
        [Required]
        public int VenueID { get; set; }

        public Venue? Venue { get; set; }

        // FK → EventType
        public int? EventTypeID { get; set; }

        public EventType? EventType { get; set; }

        // Navigation
        public ICollection<Booking>? Bookings { get; set; }
    }
}