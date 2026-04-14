using AssessmentProductAPI.Models;

namespace AssessmentProductAPI.Services
{
    public interface IUserService
    {
        public AppUser? ValidateUser(string username, string password);
    }
}
