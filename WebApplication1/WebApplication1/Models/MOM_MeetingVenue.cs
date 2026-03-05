using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class MeetingVenue
    {
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Meeting Venue Name is required")]
        [StringLength(100, ErrorMessage = "Meeting Venue Name cannot exceed 100 characters")]
        public string MeetingVenueName { get; set; } = string.Empty;

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
