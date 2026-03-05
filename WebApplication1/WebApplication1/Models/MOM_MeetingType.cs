using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class MOM_MeetingType
    {
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage = "Meeting Type Name is required")]
        [StringLength(100, ErrorMessage = "Meeting Type Name cannot exceed 100 characters")]
        public string MeetingTypeName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Remarks is required")]
        [StringLength(100, ErrorMessage = "Remarks cannot exceed 100 characters")]
        public string Remarks { get; set; } = string.Empty;

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}