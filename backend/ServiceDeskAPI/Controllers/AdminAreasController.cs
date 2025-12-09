

using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/areas")]
    public class AdminAreasController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminAreasController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // DTO for consistent JSON
        public class AreaDTO
        {
            public int AreaId { get; set; }
            public string AreaName { get; set; }
        }

        // GET: api/admin/areas
        [HttpGet]
        public IActionResult GetAreas()
        {
            var areas = new List<AreaDTO>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("SELECT AreaId, AreaName FROM areas", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        areas.Add(new AreaDTO
                        {
                            AreaId = reader.GetInt32("AreaId"),
                            AreaName = reader.GetString("AreaName")
                        });
                    }
                }

                conn.Close();
            }

            return Ok(areas);
        }

        // POST: api/admin/areas
        [HttpPost]
        public IActionResult AddArea([FromBody] AreaModel model)
        {
            if (string.IsNullOrWhiteSpace(model.AreaName))
                return BadRequest("Area name cannot be empty.");

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("INSERT INTO areas (AreaName) VALUES (@AreaName)", conn))
                {
                    cmd.Parameters.AddWithValue("@AreaName", model.AreaName);
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
            }

            return Ok(new { Message = "Area added successfully!" });
        }

        // PUT: api/admin/areas/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateArea(int id, [FromBody] AreaModel model)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    "UPDATE areas SET AreaName=@AreaName WHERE AreaId=@AreaId", conn))
                {
                    cmd.Parameters.AddWithValue("@AreaName", model.AreaName);
                    cmd.Parameters.AddWithValue("@AreaId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Area not found.");
                }

                conn.Close();
            }

            return Ok(new { Message = "Area updated successfully!" });
        }

        // DELETE: api/admin/areas/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteArea(int id)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd =
                    new MySqlCommand("DELETE FROM areas WHERE AreaId=@AreaId", conn))
                {
                    cmd.Parameters.AddWithValue("@AreaId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound("Area not found.");
                }

                conn.Close();
            }

            return Ok(new { Message = "Area deleted successfully!" });
        }
    }

    // Model for POST/PUT
    public class AreaModel
    {
        public string AreaName { get; set; }
    }
}
