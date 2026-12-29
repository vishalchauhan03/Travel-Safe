using Azure.Core;
using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Repository;
using TravelApprovalSystem.Repository.Models;

namespace TravelApprovalSystem.Services
{
    public class ApprovalService
    {
        private readonly TravelApprovalDbContext _context;
        private readonly ExceptionLogService _exceptionLogService;
        private readonly AuditTrailService _auditTrailService;

        public ApprovalService(TravelApprovalDbContext context, ExceptionLogService exceptionLogService, AuditTrailService auditTrailService)
        {
            _context = context;
            _exceptionLogService = exceptionLogService;
            _auditTrailService = auditTrailService;
        }

        // Get all travel requests
        public object GetAllRequests()
        {
            try
            {
                return _context.TravelRequests
                .Where(x => x.RowStatus == "A")
                .OrderBy(x => x.Status == "Submitted" ? 0 : 1)
                .ThenByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = x.Employee.Name,
                    x.Country,
                    x.TravelStartDate,
                    x.TravelEndDate,
                    x.Purpose,
                    x.RiskLevel,
                    x.Status
                })
                .ToList();
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(GetAllRequests));

                throw;
            }
        }


        // Get submitted requests only
        public object GetPendingRequests()
        {
            try
            {
                var requests = _context.TravelRequests
                .Where(x => x.Status == "Submitted")
                .Select(x => new
                {
                    x.Id,
                    EmployeeName = x.Employee.Name,
                    x.Country,
                    x.TravelStartDate,
                    x.TravelEndDate,
                    x.Purpose,
                    x.RiskLevel,
                    x.Status
                })
                .ToList();

                return requests;
            }
            catch(Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(GetPendingRequests));

                throw;
            }
        }


        // Approve travel request
        public string Approve(int requestId, ApprovalDto dto)
        {
            try
            {
                var request = _context.TravelRequests.Find(requestId);

                if (request == null)
                    return "Request Not Found";

                request.Status = "Approved";

                _context.Approvals.Add(new Approval
                {
                    RequestId = requestId,
                    ActionBy = dto.ActionBy,
                    Status = "Approved",
                    Comments = dto.Comments,
                    ActionDate = DateTime.Now
                });

                _context.SaveChanges();

                // Audit log code
                var managerName = _context.Users
                    .Where(x => x.Id == dto.ActionBy).Select(x => x.Name).FirstOrDefault();

                _auditTrailService.LogAction(
                    4,
                    "Approve Travel Request",
                    dto.ActionBy,
                    requestId,
                    managerName ?? "Unknown User"
                );

                return "Request Approved Successfully";
            }
            catch(Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(Approve));

                throw;
            }
        }


        // Reject travel request
        public string Reject(int requestId, ApprovalDto dto)
        {
            try
            {
                var request = _context.TravelRequests.Find(requestId);

                if (request == null)
                    return "Request Not Found";

                request.Status = "Rejected";

                _context.Approvals.Add(new Approval
                {
                    RequestId = requestId,
                    ActionBy = dto.ActionBy,
                    Status = "Rejected",
                    Comments = dto.Comments,
                    ActionDate = DateTime.Now
                });

                _context.SaveChanges();

                // Audit log code
                var managerName = _context.Users
                    .Where(x => x.Id == dto.ActionBy).Select(x => x.Name).FirstOrDefault();

                _auditTrailService.LogAction(
                    5,
                    "Reject Travel Request",
                    dto.ActionBy,
                    requestId,
                    managerName ?? "Unknown User"
                );

                return "Request Rejected Successfully";
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(Reject));

                throw;
            }
        }

        // Comments of Approval/Rejected
        public CommentsDto? GetCommentsByRequestId(int requestId)
        {
            try
            {
                return _context.Approvals
                .Where(x => x.RequestId == requestId)
                .Select(x => new CommentsDto
                {
                    Status = x.Status,
                    Comments = x.Comments
                })
                .FirstOrDefault();
            }
            catch(Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(GetCommentsByRequestId));

                throw;
            }
        }
    }
}