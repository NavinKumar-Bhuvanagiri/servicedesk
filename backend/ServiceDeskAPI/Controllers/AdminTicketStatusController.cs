

using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/ticketstatus")]
    public class AdminTicketStatusController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminTicketStatusController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // GET: api/admin/ticketstatus
        [HttpGet]
        public IActionResult GetStatuses()
        {
            var statuses = new List<object>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT StatusId, StatusName FROM ticket_status", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        statuses.Add(new
                        {
                            StatusId = reader.GetInt32("StatusId"),
                            StatusName = reader.GetString("StatusName")
                        });
                    }
                }
                conn.Close();
            }

            return Ok(statuses);
        }

        // POST: api/admin/ticketstatus
        [HttpPost]
        public IActionResult AddStatus([FromBody] TicketStatusModel model)
        {
            if (string.IsNullOrWhiteSpace(model.StatusName))
                return BadRequest("Status name cannot be empty.");

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("INSERT INTO ticket_status (StatusName) VALUES (@StatusName)", conn))
                {
                    cmd.Parameters.AddWithValue("@StatusName", model.StatusName);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }

            return Ok(new { Message = "Status added successfully!" });
        }

        // PUT: api/admin/ticketstatus/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateStatus(int id, [FromBody] TicketStatusModel model)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("UPDATE ticket_status SET StatusName=@StatusName WHERE StatusId=@StatusId", conn))
                {
                    cmd.Parameters.AddWithValue("@StatusName", model.StatusName);
                    cmd.Parameters.AddWithValue("@StatusId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Status not found.");
                }
                conn.Close();
            }

            return Ok(new { Message = "Status updated successfully!" });
        }

        // DELETE: api/admin/ticketstatus/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteStatus(int id)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("DELETE FROM ticket_status WHERE StatusId=@StatusId", conn))
                {
                    cmd.Parameters.AddWithValue("@StatusId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Status not found.");
                }
                conn.Close();
            }

            return Ok(new { Message = "Status deleted successfully!" });
        }
    }

    public class TicketStatusModel
    {
        public string StatusName { get; set; }
    }
}
