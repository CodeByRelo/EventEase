using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class EventType
    {
        public int EventTypeID { get; set; }

        [Required]
        public string EventTypeName { get; set; }

        public ICollection<Event>? Events { get; set; }
    }
}