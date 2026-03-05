using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Department Name must be between 2 and 100 characters")]
        public string DepartmentName { get; set; } = string.Empty;

        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
    }
}
