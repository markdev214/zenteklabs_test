using AssessmentProductAPI.DatabaseContext;
using AssessmentProductAPI.Models;

namespace AssessmentProductAPI.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public AppUser? ValidateUser(string username, string password)
        {
            _logger.LogInformation("Validating user: {Username}", username);

            var user = _context.AppUsers
                .FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user == null)
            {
                _logger.LogWarning("Invalid login attempt for username: {Username}", username);
            }

            return user;
        }
    }
}
