

using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminUsersController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // GET: api/admin/users?page=1&pageSize=3
        [HttpGet]
        public IActionResult GetUsers(int page = 1, int pageSize = 3)
        {
            var users = new List<object>();
            int offset = (page - 1) * pageSize;

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "SELECT id, username, role FROM users ORDER BY id LIMIT @PageSize OFFSET @Offset", conn))
                {
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);
                    cmd.Parameters.AddWithValue("@Offset", offset);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new
                            {
                                id = reader.GetInt32("id"),
                                username = reader.GetString("username"),
                                role = reader.GetString("role")
                            });
                        }
                    }
                }

                int totalUsers = 0;
                using (var countCmd = new MySqlCommand("SELECT COUNT(*) FROM users", conn))
                {
                    totalUsers = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                conn.Close();

                return Ok(new { users, totalUsers });
            }
        }

        // PUT: api/admin/users/{id}/role
        [HttpPut("{id}/role")]
        public IActionResult UpdateUserRole(int id, [FromBody] UserRoleModel model)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                // Check if target user is Admin
                using (var checkCmd = new MySqlCommand("SELECT role FROM users WHERE id=@UserId", conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", id);
                    var roleObj = checkCmd.ExecuteScalar();
                    if (roleObj == null) return NotFound("User not found.");
                    string currentRole = roleObj.ToString();
                    if (currentRole == "Admin" && model.Role != "Admin")
                        return BadRequest("Cannot change Admin users role.");
                }

                using (var cmd = new MySqlCommand(
                    "UPDATE users SET role=@Role WHERE id=@UserId", conn))
                {
                    cmd.Parameters.AddWithValue("@Role", model.Role);
                    cmd.Parameters.AddWithValue("@UserId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("User not found.");
                }

                conn.Close();
            }

            return Ok(new { Message = "User role updated successfully!" });
        }
    }

    public class UserRoleModel
    {
        public string Role { get; set; }
    }
}
