using HospitalAPI.Models;

namespace HospitalAPI.Services.Interfaces
{
    public interface IAuthService
    {
        string Login(Login login);
    }
}
