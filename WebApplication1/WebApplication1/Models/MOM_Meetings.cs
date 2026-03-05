using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Meeting
    {
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Meeting Date is required")]
        public DateTime MeetingDate { get; set; }

        [Required(ErrorMessage = "Meeting Venue is required")]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage = "Meeting Type is required")]
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentID { get; set; }

        [StringLength(250, ErrorMessage = "Meeting Description cannot exceed 250 characters")]
        public string? MeetingDescription { get; set; }

        [StringLength(250, ErrorMessage = "Document Path cannot exceed 250 characters")]
        public string? DocumentPath { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }

        public bool? IsCancelled { get; set; }
        public DateTime? CancellationDateTime { get; set; }

        [StringLength(250, ErrorMessage = "Cancellation Reason cannot exceed 250 characters")]
        public string? CancellationReason { get; set; }

        // Navigation properties for display
        public string? VenueName { get; set; }
        public string? TypeName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
