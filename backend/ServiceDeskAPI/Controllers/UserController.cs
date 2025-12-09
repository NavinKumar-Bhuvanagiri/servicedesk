
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly string _connectionString;

        public UserController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MySqlConnection");
        }

        // ============================
        // REGISTER USER (Default Role = Guest)
        // ============================

        [HttpPost("register")]
        public IActionResult Register([FromBody] UserDto request)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();

                // Check if username already exists
                string checkQuery = "SELECT COUNT(*) FROM users WHERE username=@username";
                using var checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@username", request.Username);
                long count = (long)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    return BadRequest(new { message = "Username already exists." });
                }

                // Insert new user with Guest role
                string insertQuery = "INSERT INTO users (username, password, role) VALUES (@username, @password, 'Guest')";
                using var cmd = new MySqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@username", request.Username);
                cmd.Parameters.AddWithValue("@password", request.Password);

                cmd.ExecuteNonQuery();

                return Ok(new { message = "Registration Successful!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        // ============================
        // LOGIN (Validate and return role)
        // ============================

        [HttpPost("login")]
        public IActionResult Login([FromBody] UserDto request)
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();

                string query = "SELECT role FROM users WHERE username=@username AND password=@password LIMIT 1";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", request.Username);
                cmd.Parameters.AddWithValue("@password", request.Password);

                var role = cmd.ExecuteScalar();

                if (role == null)
                {
                    return Unauthorized(new { message = "Invalid username or password." });
                }

                return Ok(new
                {
                    message = "Login Successful!",
                    username = request.Username,
                    role = role.ToString()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    // DTO (Simple user model)
    public class UserDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
