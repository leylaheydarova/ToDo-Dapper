using Dapper;
using Npgsql;
using ToDo.Web.Models;

namespace ToDo.Web.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        readonly string _connectionString;
        public TodoRepository(IConfiguration configuration)
        {
            _connectionString = configuration["ConnectionStrings:Default"];
        }
        public bool Add(Todo todo)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"
                            INSERT INTO todo (name, iscompleted)
                            VALUES (@name, @iscompleted)
                         ";
                int rows = connection.Execute(sql, new { todo.Name, todo.IsCompleted });
                return rows > 0;
            }
        }

        public List<Todo> GetAll()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var data = connection.Query<Todo>("SELECT * FROM todo");
                return data.ToList();
            }
        }

        public Todo GetById(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var sql = "SELECT * FROM todo WHERE id = @id";
                var data = connection.QuerySingleOrDefault<Todo>(sql, new { id });
                return data;
            }
        }

        public bool Remove(int id)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"
                            DELETE FROM todo 
                            WHERE id = @id
                         ";
                int rows = connection.Execute(sql, new { id });
                return rows > 0;
            }
        }

        public bool Update(int id, string newName, bool isCompleted)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var sql = @"UPDATE todo SET name = @name, iscompleted = @iscompleted WHERE id = @id";
                int rows = connection.Execute(sql, new { name = newName, isCompleted, id });
                return rows > 0;
            }
        }
    }
}
