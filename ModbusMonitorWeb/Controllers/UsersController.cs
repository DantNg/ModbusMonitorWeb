using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ModbusMonitorWeb.Controllers
{
    public class UsersController : Controller
    {
        private readonly string _connectionString;
        public UsersController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index()
        {
            var users = new List<(int Id, string Username, string FullName, string Role)>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var cmd = new MySqlCommand("SELECT Id, Username, FullName, Role FROM Users", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = !reader.IsDBNull(reader.GetOrdinal("Id")) ? reader.GetInt32("Id") : 0;
                string username = !reader.IsDBNull(reader.GetOrdinal("Username")) ? reader.GetString("Username") : string.Empty;
                string fullName = !reader.IsDBNull(reader.GetOrdinal("FullName")) ? reader.GetString("FullName") : string.Empty;
                string role = !reader.IsDBNull(reader.GetOrdinal("Role")) ? reader.GetString("Role") : string.Empty;

                users.Add((id, username, fullName, role));
            }

            return View(users);
        }
    }
}

