using Dapper;
using System.Data;
using System.Globalization;
using System.Reflection.PortableExecutable;
using System.Security.Claims;
using WebApiIntialiceInstanceBd.IServices;
using WebApiIntialiceInstanceBd.Models;

namespace WebApiIntialiceInstanceBd.Services
{
    public class ProductService : IProductService
    {
        private readonly IConnectionService _connectionService;
        public ProductService(IConnectionService connectionService)
        {
            _connectionService = connectionService;
        }

        public async Task<List<Product>> ReadProductsAsync()
        {
            using var conn = await _connectionService.Connection();

            var reader = await conn.QueryAsync<Product>("sp_GetProducts", null, commandType: CommandType.StoredProcedure);

            return reader.AsList();
        }
    }
}
