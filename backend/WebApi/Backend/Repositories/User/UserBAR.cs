 namespace Backend.Repositories.User
{
    using Backend.Models.User;
    using Backend.Repositories.User.Interfaces;
    using Dapper;
    using Microsoft.Data.SqlClient;
    using Microsoft.Extensions.Configuration;
    using System.Data;
    using System.Threading.Tasks;

    public class UserBAR : IUserBAR
    {
        private readonly string _connectionString;

        public UserBAR(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        /// <inheritdoc />
        public async Task<User?> GetByUsernameAsync(string username)
        {
            using IDbConnection db = new SqlConnection(_connectionString);

            const string sql = @"
                SELECT  id AS Id,
                        username AS Username,
                        name AS Name,
                        email AS Email,
                        password_hash AS PasswordHash,
                        active AS Active,
                        created_at AS CreatedAt,
                        updated_at AS UpdatedAt
                FROM Users
                WHERE username = @Username
            ";

            return await db.QueryFirstOrDefaultAsync<User>(
                sql,
                new { Username = username }
            );
        }

        /// <inheritdoc />
        public async Task<int> CreateAsync(User user)
        {
            using IDbConnection db = new SqlConnection(_connectionString);

            const string sql = @"
                                INSERT INTO Users (
                                    username,
                                    name,
                                    email,
                                    password_hash,
                                    active,
                                    created_at
                                )
                                VALUES (
                                    @Username,
                                    @Name,
                                    @Email,
                                    @PasswordHash,
                                    @Active,
                                    GETDATE()
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);
                            ";

            return await db.ExecuteScalarAsync<int>(sql, user);
        }

    }
}