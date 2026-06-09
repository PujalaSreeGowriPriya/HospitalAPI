using HospitalAPI.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;
using HospitalAPI.Models;   // ✅ correct namespace

namespace HospitalAPI.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly SqlConnection _connection;

        public AuthRepository(IConfiguration config)
        {
            _connection = new SqlConnection(config.GetConnectionString("DefaultConnection"));
        }

        public User ValidateUser(string username, string password)
        {
            SqlCommand cmd = new SqlCommand("sp_LoginUser", _connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            _connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                User user = new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Username = reader["Username"].ToString(),
                    UserType = reader["UserType"].ToString()
                };

                _connection.Close();
                return user;
            }

            _connection.Close();
            return null;  // ✅ IMPORTANT FIX
        }
    }
}