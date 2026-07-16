using Dapper;
using DapperDemo.Data;

namespace DapperDemo.Repository
{
    public class UsersRepository
    {
        private readonly DapperContext _context;

        public UsersRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var query = "SELECT * FROM Products";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<User>(query);
            }
        }

        public async Task<User> GetByIdAsync(int id)
        {
            var query = "SELECT * FROM Products WHERE Id = @Id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<User>(query, new { Id = id });
            }
        }

        public async Task<int> CreateAsync(User product)
        {
            var query = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, product);
            }
        }
    }
}
