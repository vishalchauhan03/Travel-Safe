namespace TravelApprovalSystem.DTOs
{
    public class DashboardDto
    {
        public int TotalRequests { get; set; }
        public int Submitted { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
    }
}