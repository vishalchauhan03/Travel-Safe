using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Repository;
using TravelApprovalSystem.Repository.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace TravelApprovalSystem.Services
{
    public class TravelRequestService
    {
        private readonly TravelApprovalDbContext _context;
        private readonly ExceptionLogService _exceptionLogService;
        private readonly AuditTrailService _auditTrailService;

        public TravelRequestService(TravelApprovalDbContext context, ExceptionLogService exceptionLogService, AuditTrailService auditTrailService)
        {
            _context = context;
            _exceptionLogService = exceptionLogService;
            _auditTrailService = auditTrailService;
        }

        // Get all travel requests
        //public List<TravelRequest> GetAll()
        //{
        //    return _context.TravelRequests.ToList();
        //}

        public List<TravelRequest> GetAll()
        {
            try
            {
                return _context.TravelRequests.FromSqlRaw("EXEC sp_GetAllTravelRequests").ToList();
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex,nameof(GetAll));

                throw;
            }
        }


        // Get travel request by ID
        //public TravelRequest? GetById(int id)
        //{
        //    return _context.TravelRequests.FirstOrDefault(x => x.Id == id);
        //}

        public TravelRequest? GetById(int id)
        {
            try
            {
                return _context.TravelRequests
                    .FromSqlRaw(
                        "EXEC sp_GetTravelRequestById @Id",
                        new SqlParameter("@Id", id))
                    .AsEnumerable().FirstOrDefault();
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex,nameof(GetById));

                throw;
            }
        }


        // Create new travel request
        //public string Create(TravelRequestDto dto)
        //{
        //    var request = new TravelRequest
        //    {
        //        EmployeeId = dto.EmployeeId,
        //        Country = dto.Country,
        //        TravelStartDate = dto.TravelStartDate,
        //        TravelEndDate = dto.TravelEndDate,
        //        Purpose = dto.Purpose,
        //        RiskLevel = dto.RiskLevel,
        //        Status = "Submitted",
        //        CreatedDate = DateTime.Now
        //    };

        //    _context.TravelRequests.Add(request);
        //    _context.SaveChanges();

        //    return "Travel Request Created Successfully";
        //}

        public string Create(TravelRequestDto dto)
        {
            try
            {
                _context.Database.ExecuteSqlRaw(
                    "EXEC sp_CreateTravelRequest " +
                    "@EmployeeId," +
                    "@Country," +
                    "@TravelStartDate," +
                    "@TravelEndDate," +
                    "@Purpose," +
                    "@RiskLevel",

                    new SqlParameter("@EmployeeId", dto.EmployeeId),
                    new SqlParameter("@Country", dto.Country),
                    new SqlParameter("@TravelStartDate", dto.TravelStartDate),
                    new SqlParameter("@TravelEndDate", dto.TravelEndDate),
                    new SqlParameter("@Purpose", dto.Purpose),
                    new SqlParameter("@RiskLevel", dto.RiskLevel)
                );

                // Audit Log Code
                var requestId = _context.TravelRequests
                    .OrderByDescending(x => x.Id).Select(x => x.Id).FirstOrDefault();

                var employeeName = _context.Users
                    .Where(x => x.Id == dto.EmployeeId).Select(x => x.Name).FirstOrDefault();

                _auditTrailService.LogAction( 
                    1,
                    "Create Travel Request",
                    dto.EmployeeId,
                    requestId,
                    employeeName ?? "Unknown User"
                );

                return "Travel Request Created Successfully";
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex,nameof(Create),dto.EmployeeId.ToString());

                throw;
            }
        }


        // Update travel request
        //public string Update(int id, TravelRequestDto dto)
        //{
        //    var request = _context.TravelRequests.Find(id);

        //    if (request == null)
        //        return "Request Not Found";

        //    if (request.Status != "Submitted")
        //        return "Approved/Rejected request cannot be updated";

        //    request.Country = dto.Country;
        //    request.TravelStartDate = dto.TravelStartDate;
        //    request.TravelEndDate = dto.TravelEndDate;
        //    request.Purpose = dto.Purpose;
        //    request.RiskLevel = dto.RiskLevel;

        //    _context.SaveChanges();

        //    return "Updated Successfully";
        //}

        public string Update(int id, TravelRequestDto dto)
        {
            try
            {
                var request = GetById(id);

                if (request == null)
                    return "Request Not Found";

                if (request.Status != "Submitted")
                    return "Approved/Rejected request cannot be updated";

                _context.Database.ExecuteSqlRaw(
                    "EXEC sp_UpdateTravelRequest " + "@Id, " + "@Country, " + "@TravelStartDate, " + "@TravelEndDate, " + "@Purpose, " + "@RiskLevel, " + "@UpdatedBy",

                    new SqlParameter("@Id", id),
                    new SqlParameter("@Country", dto.Country),
                    new SqlParameter("@TravelStartDate", dto.TravelStartDate),
                    new SqlParameter("@TravelEndDate", dto.TravelEndDate),
                    new SqlParameter("@Purpose", dto.Purpose),
                    new SqlParameter("@RiskLevel", dto.RiskLevel),
                    new SqlParameter("@UpdatedBy", dto.EmployeeId)
                );

                // Audit Log Code
                var employeeName = _context.Users
                    .Where(x => x.Id == dto.EmployeeId).Select(x => x.Name).FirstOrDefault();

                _auditTrailService.LogAction(
                    2,
                    "Update Travel Request",
                    dto.EmployeeId,
                    id,
                    employeeName ?? "Unknown User"
                );

                return "Updated Successfully";
            }
            catch(Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(Update));

                throw;
            }
        }


        // Delete travel request
        //public string Delete(int id)
        //{
        //    var request = _context.TravelRequests.Find(id);

        //    if (request == null)
        //        return "Request Not Found";

        //    if (request.Status != "Submitted")
        //        return "Approved/Rejected request cannot be deleted";

        //    _context.TravelRequests.Remove(request);
        //    _context.SaveChanges();

        //    return "Deleted Successfully";
        //}

        public string Delete(int id)
        {
            try
            {
                //throw new Exception("Delete Method Test Exception");

                var request = GetById(id);

                if (request == null)
                    return "Request Not Found";

                if (request.Status != "Submitted")
                    return "Approved/Rejected request cannot be deleted";

                _context.Database.ExecuteSqlRaw(
                    "EXEC sp_DeleteTravelRequest @Id, @UpdatedBy",

                    new SqlParameter("@Id", id),
                    new SqlParameter("@UpdatedBy", request.EmployeeId)
                );

                // Audit Log Code
                var employeeName = _context.Users
                    .Where(x => x.Id == request.EmployeeId).Select(x => x.Name).FirstOrDefault();

                _auditTrailService.LogAction(
                    3,
                    "Delete Travel Request",
                    request.EmployeeId,
                    id,
                    employeeName ?? "Unknown User"
                );
               
                return "Deleted Successfully";
            }
            catch (Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(Delete) );

                throw;
            }
        }
    }
}