
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/priorities")]
    public class AdminPriorityController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminPriorityController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // GET: api/admin/priorities
        [HttpGet]
        public IActionResult GetPriorities()
        {
            var priorities = new List<object>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("SELECT PriorityId, PriorityName FROM priorities", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        priorities.Add(new
                        {
                            priorityId = reader.GetInt32("PriorityId"),
                            priorityName = reader.GetString("PriorityName")
                        });
                    }
                }

                conn.Close();
            }

            return Ok(priorities);
        }

        // POST: api/admin/priorities
        [HttpPost]
        public IActionResult AddPriority([FromBody] PriorityModel model)
        {
            if (string.IsNullOrWhiteSpace(model.PriorityName))
                return BadRequest("Priority name cannot be empty.");

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("INSERT INTO priorities (PriorityName) VALUES (@PriorityName)", conn))
                {
                    cmd.Parameters.AddWithValue("@PriorityName", model.PriorityName);
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }

            return Ok(new { Message = "Priority added successfully!" });
        }

        // PUT: api/admin/priorities/{id}
        [HttpPut("{id}")]
        public IActionResult UpdatePriority(int id, [FromBody] PriorityModel model)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "UPDATE priorities SET PriorityName=@PriorityName WHERE PriorityId=@PriorityId", conn))
                {
                    cmd.Parameters.AddWithValue("@PriorityName", model.PriorityName);
                    cmd.Parameters.AddWithValue("@PriorityId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Priority not found.");
                }

                conn.Close();
            }

            return Ok(new { Message = "Priority updated successfully!" });
        }

        // DELETE: api/admin/priorities/{id}
        [HttpDelete("{id}")]
        public IActionResult DeletePriority(int id)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("DELETE FROM priorities WHERE PriorityId=@PriorityId", conn))
                {
                    cmd.Parameters.AddWithValue("@PriorityId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Priority not found.");
                }

                conn.Close();
            }

            return Ok(new { Message = "Priority deleted successfully!" });
        }
    }

    public class PriorityModel
    {
        public string PriorityName { get; set; }
    }
}
