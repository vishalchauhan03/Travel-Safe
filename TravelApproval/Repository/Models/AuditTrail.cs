namespace TravelApprovalSystem.Repository.Models
{
    public class AuditTrail
    {
        public int AuditID { get; set; }
        public int ActionID { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public int UserID { get; set; }
        public int? RequestID { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}