using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Web.Models.LeaveTypes
{
    public class LeaveTypeReadOnlyVM : BaseLeaveTypeVM
    {
        public required string Name { get; set; } = string.Empty;

        [Display(Name = "Default Number of Days")]
        public int NumberOfDays { get; set; }
    }
    
}
