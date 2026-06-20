using Dapper;
using DPSAlumniMVC.Models;
using System.Data;
using System.Data.SqlClient;

namespace DPSAlumniMVC.Data_Access
{
    public class RegistrationRepo : IRegistrationRepo
    {
        private readonly IConfiguration configuration;
        private readonly string DbConnection;
        private readonly ILogger<RegistrationRepo> logger;

        public RegistrationRepo(IConfiguration _configuration, ILogger<RegistrationRepo> _logger)
        {
            configuration = _configuration;
            logger = _logger; 
            DbConnection = configuration.GetConnectionString("DbConnect") ?? "";
            logger.LogInformation($"DbConnection initialized: {DbConnection}");
            if (string.IsNullOrEmpty(DbConnection))
            {
                throw new InvalidOperationException("Database connection string is not configured.");
            }
        }

        [Obsolete]
        public int CreateUser(User user)
        {
            var result = 0;
            using (var con = new SqlConnection(DbConnection))
            {
                con.Open();
                var parameters = new
                {
                    UserName = user.UserName,
                    Name = user.Name,
                    Phone = user.Phone,
                    Email = user.Email,
                    Password = user.Password,
                    Active = user.Active,
                    Blocked = user.Blocked,
                    UserType =Convert.ToInt32(user.UserType),
                };

                // Call the stored procedure
                result = con.Execute("sp_AddCommunityMember", parameters, commandType: CommandType.StoredProcedure);
            }
            return result;
        }

        [Obsolete]
        public bool isEmailAvailabe(string username)
        {
            var result = false;

            using (var con = new SqlConnection(DbConnection))
            {
                result = con.ExecuteScalar<bool>("select count(*) from CommunityMember where UserName=@username;", new { username });
            }
            return !result;
        }

        [Obsolete]
        public bool AuthenticateUser(string userName, string password, out User? user)
        {
            var result = false;
            using(var con=new SqlConnection(DbConnection))
            {
                result = con.ExecuteScalar<bool>("select count(1) from CommunityMember where UserName=@username and Password=@password;",new { userName, password});
                if (result)
                {
                    user = con.QueryFirst<User>("select * from CommunityMember where UserName=@username;", new { userName });
                }
                else
                {
                    user = null;
                }
            }

            return result;
        }
    }
}
