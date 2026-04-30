using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        public string EventName { get; set; }

        public DateTime EventDate { get; set; }

        public string Description { get; set; }

        //Navigation
        public int? VenueID { get; set; }
        
        public Venue? Venue { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}