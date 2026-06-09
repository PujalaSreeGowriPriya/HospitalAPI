using HospitalAPI.Models;

namespace HospitalAPI.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        User ValidateUser(string username, string password);
        
    }
}
