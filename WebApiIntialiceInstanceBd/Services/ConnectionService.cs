using Microsoft.Data.SqlClient;
using WebApiIntialiceInstanceBd.IServices;

namespace WebApiIntialiceInstanceBd.Services
{
    public class ConnectionService : IConnectionService
    {
        private readonly IConfiguration _config;
        public ConnectionService(IConfiguration config)
        {
            _config = config;
        }
        public async Task<SqlConnection> Connection()
        {
            var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            return connection;
        }
    }
}
