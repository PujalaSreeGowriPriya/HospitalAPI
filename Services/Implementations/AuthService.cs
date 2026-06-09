using HospitalAPI.Models;
using HospitalAPI.Repositories.Implementations;
using HospitalAPI.Services.Implementations;
using HospitalAPI.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

   public class AuthService : IAuthService
    {
        private readonly AuthRepository _repo;
        private readonly JwtService _jwt;

        public AuthService(AuthRepository repo, JwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public string Login(Login login)
        {
            var user = _repo.ValidateUser(login.Username, login.Password);

            if (user == null)
                return null;

            return _jwt.GenerateToken(user);
        }
    }
