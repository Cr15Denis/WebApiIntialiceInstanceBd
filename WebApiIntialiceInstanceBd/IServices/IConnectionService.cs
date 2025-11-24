using Microsoft.Data.SqlClient;

namespace WebApiIntialiceInstanceBd.IServices
{
    public interface IConnectionService
    {
        Task<SqlConnection> Connection();
    }
}
