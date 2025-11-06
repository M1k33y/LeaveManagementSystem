using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Web.Models.LeaveTypes
{
    public class LeaveTypeEditVM :BaseLeaveTypeVM
    {
        [Required]
        [Length(4, 150, ErrorMessage = "Input too Long")]
        public required string Name { get; set; } = string.Empty;
        [Required]
        [Range(1, 90)]
        [Display(Name = "Default Number of Days")]
        public int NumberOfDays { get; set; }
    }

} 
