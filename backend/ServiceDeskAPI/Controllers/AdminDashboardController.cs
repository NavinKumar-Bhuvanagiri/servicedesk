
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminDashboardController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        [HttpGet]
        public IActionResult GetDashboardCounts()
        {
            int total = 0, notAssigned = 0, inProgress = 0, onHold = 0, closed = 0;

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM tickets", conn))
                    total = Convert.ToInt32(cmd.ExecuteScalar());

                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM tickets WHERE Status='Not Assigned'", conn))
                    notAssigned = Convert.ToInt32(cmd.ExecuteScalar());

                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM tickets WHERE Status='In Progress'", conn))
                    inProgress = Convert.ToInt32(cmd.ExecuteScalar());

                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM tickets WHERE Status='On Hold'", conn))
                    onHold = Convert.ToInt32(cmd.ExecuteScalar());

                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM tickets WHERE Status='Closed'", conn))
                    closed = Convert.ToInt32(cmd.ExecuteScalar());

                conn.Close();
            }

            return Ok(new
            {
                TotalTickets = total,
                NotAssigned = notAssigned,
                InProgress = inProgress,
                OnHold = onHold,
                Closed = closed
            });
        }
    }
}
