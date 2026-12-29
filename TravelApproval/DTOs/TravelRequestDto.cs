using System.ComponentModel.DataAnnotations;

namespace TravelApprovalSystem.DTOs
{
    public class TravelRequestDto
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public string Country { get; set; } = string.Empty;
        [Required]
        public DateOnly TravelStartDate { get; set; }
        [Required]
        public DateOnly TravelEndDate { get; set; }
        [Required]  
        public string Purpose { get; set; } = string.Empty;
        
        [Required]
        [RegularExpression("Low|Medium|High")]
        public string RiskLevel { get; set; } = string.Empty;
    }
}