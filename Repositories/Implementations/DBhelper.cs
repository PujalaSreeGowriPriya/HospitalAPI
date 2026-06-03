namespace HospitalAPI.Repositories
{
      public class DBhelper
        {
            private readonly IConfiguration _configuration;
            public DBhelper(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public string GetConnection()
            {
                return _configuration.GetConnectionString("DefaultConnection");
            }

        }
    }
