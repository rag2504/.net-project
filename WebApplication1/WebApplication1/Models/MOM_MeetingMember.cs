using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class MeetingMember
    {
        public int MeetingMemberID { get; set; }

        [Required(ErrorMessage = "Meeting is required")]
        public int MeetingID { get; set; }

        [Required(ErrorMessage = "Staff is required")]
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Presence status is required")]
        public bool IsPresent { get; set; }

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
