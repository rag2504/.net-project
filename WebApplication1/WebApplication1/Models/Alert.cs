using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Alert
    {
        public int AlertID { get; set; }

        [Required(ErrorMessage = "Alert Title is required")]
        [StringLength(100, ErrorMessage = "Alert Title cannot exceed 100 characters")]
        public string AlertTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alert Message is required")]
        [StringLength(500, ErrorMessage = "Alert Message cannot exceed 500 characters")]
        public string AlertMessage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alert Type is required")]
        public string AlertType { get; set; } = "Info"; // Info, Warning, Error, Success

        public bool IsRead { get; set; } = false;

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
