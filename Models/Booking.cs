using System;
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public int EventID { get; set; }
        public Event? Event { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}