using TravelApprovalSystem.DTOs;
using TravelApprovalSystem.Repository;

namespace TravelApprovalSystem.Services
{
    public class AuthService
    {
        private readonly TravelApprovalDbContext _context;
        private readonly ExceptionLogService _exceptionLogService;
        private readonly AuditTrailService _auditTrailService;


        public AuthService(TravelApprovalDbContext context, ExceptionLogService exceptionLogService, AuditTrailService auditTrailService)
        {
            _context = context;
            _exceptionLogService = exceptionLogService;
            _auditTrailService = auditTrailService;
        }

        // Validate user login
        public object? Login(LoginRequestDto model)
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(x =>
                    x.Email == model.Email &&
                    x.Password == model.Password);

                if (user == null)
                    return null;

                _auditTrailService.LogAction(
                    6,
                    "Login",
                    user.Id,
                    null,
                    user.Name
                );
                return new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Role
                };

            }
            catch(Exception ex)
            {
                _exceptionLogService.LogException(ex, nameof(Login));

                throw;
            }
        }

        // logout user
        public string Logout(int userId)
        {
            Console.WriteLine($"Logout called for UserId: {userId}");
            var user = _context.Users.FirstOrDefault(x => x.Id == userId);
            Console.WriteLine(userId);


            if (user != null)
            {
                _auditTrailService.LogAction(
                    7,
                    "Logout",
                    user.Id,
                    null,
                    user.Name
                );
            }
            return "Logged Out Successfully";
        }
    }
}