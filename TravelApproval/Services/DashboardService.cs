using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Repository;

namespace TravelApprovalSystem.Services
{
    public class DashboardService
    {
        private readonly TravelApprovalDbContext _context;
        private readonly ExceptionLogService _exceptionLogService;

        public DashboardService(TravelApprovalDbContext context, ExceptionLogService exceptionLogService)
        {
            _context = context;
            _exceptionLogService = exceptionLogService;
        }


        // Get dashboard summary
        public DashboardDto GetSummary()
        {
            try
            {
                var activeRequests = _context.TravelRequests.Where(x => x.RowStatus == "A");

                return new DashboardDto
                {
                    TotalRequests = activeRequests.Count(),
                    Submitted = activeRequests.Count(x => x.Status == "Submitted"),
                    Approved = activeRequests.Count(x => x.Status == "Approved"),
                    Rejected = activeRequests.Count(x => x.Status == "Rejected")
                };
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex,nameof(GetSummary));

                throw;
            }
        }
    }
}