using Backend.Repositories.Custumer.Interfaces;

namespace Backend.Repositories.Custumer
{
    using Backend.Models.Custumer;
    using Dapper;
    using Microsoft.Data.SqlClient;
    using System.Data;

    public class CustumerBAR : ICustumerBAR
    {
        private readonly string _connectionString;
        public CustumerBAR(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public Task<Custumer> Create(Custumer custumer)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Custumer>> GetAll(int pageNumber = 1, int pageSize = 10, int? id = null)
        {
            using IDbConnection db = new SqlConnection(_connectionString);

            const string sql = @"
                SELECT
                    id          AS Id,
                    name        AS Name,
                    phone       AS Phone,
                    account_id  AS AccountId,
                    active      AS Active,
                    created_at  AS CreatedAt,
                    updated_at  AS UpdatedAt
                FROM dbo.fn_Customers_GetPaged(@PageNumber, @PageSize, @Id);
            ";

            var customers = await db.QueryAsync<Custumer>(sql, new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Id = id
            });

            return customers.AsList();
        }

        public Task<Custumer> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Custumer> Update(int id, Custumer custumer)
        {
            throw new NotImplementedException();
        }
    }
}
