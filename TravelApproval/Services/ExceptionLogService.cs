using TravelApprovalSystem.Repository;
using TravelApprovalSystem.Repository.Models;

namespace TravelApprovalSystem.Services
{
    public class ExceptionLogService
    {
        private readonly TravelApprovalDbContext _context;

        public ExceptionLogService(TravelApprovalDbContext context)
        {
            _context = context;
        }

        public void LogException(Exception ex, string methodName, string userName = "System")
        {
            try
            {
                var exceptionLog = new ExceptionLog
                {
                    ErrorMessage = ex.Message,
                    StackTrace = ex.StackTrace,
                    MethodName = methodName,
                    UserName = userName,
                    LogDate = DateTime.Now
                };

                _context.ExceptionLogs.Add(exceptionLog);
                _context.SaveChanges();
            }
            catch
            {
                // Ignore logging failures
            }
        }
    }
}