using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Staff
    {
        public int StaffID { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Staff Name is required")]
        [StringLength(50, ErrorMessage = "Staff Name cannot exceed 50 characters")]
        public string StaffName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [StringLength(20, ErrorMessage = "Mobile Number cannot exceed 20 characters")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string MobileNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required")]
        [StringLength(50, ErrorMessage = "Email Address cannot exceed 50 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string EmailAddress { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Remarks cannot exceed 250 characters")]
        public string? Remarks { get; set; }

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
