namespace TravelApprovalSystem.Repository.Models
{
    public class ExceptionLog
    {
        public int Id { get; set; }
        public string? ErrorMessage { get; set; }
        public string? StackTrace { get; set; }
        public string? MethodName { get; set; }
        public string? UserName { get; set; }
        public DateTime LogDate { get; set; }
    }
}
