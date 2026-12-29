using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TravelApprovalSystem.Repository;

namespace TravelApprovalSystem.Services
{
    public class AuditTrailService
    {
        private readonly TravelApprovalDbContext _context;
        public AuditTrailService(TravelApprovalDbContext context)
        {
            _context = context;
        }

        public void LogAction(
            int actionId,
            string actionName,
            int userId,
            int? requestId,
            string createdBy)
        {
            _context.Database.ExecuteSqlRaw(

                "EXEC sp_InsertAuditTrail " +
                "@ActionID," +
                "@ActionName," +
                "@UserID," +
                "@RequestID," +
                "@CreatedBy",

                new SqlParameter("@ActionID", actionId),
                new SqlParameter("@ActionName", actionName),
                new SqlParameter("@UserID", userId),
                new SqlParameter("@RequestID", requestId ?? (object)DBNull.Value),
                new SqlParameter("@CreatedBy", createdBy)
            );
        }
    }
}