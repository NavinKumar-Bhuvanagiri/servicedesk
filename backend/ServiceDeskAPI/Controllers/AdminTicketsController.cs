
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/admin/tickets")]
    public class AdminTicketsController : ControllerBase
    {
        private readonly string _connectionString;

        public AdminTicketsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // GET: api/admin/tickets
        // Returns { tickets: [...], totalTickets: n }
        [HttpGet]
        public IActionResult GetTickets()
        {
            var tickets = new List<object>();

            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand("SELECT * FROM tickets ORDER BY CreatedDate DESC", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(new
                        {
                            ticketId = reader.GetInt32("TicketId"),
                            title = reader["Title"] == DBNull.Value ? "" : reader.GetString("Title"),
                            description = reader["Description"] == DBNull.Value ? "" : reader.GetString("Description"),
                            internalComments = reader["InternalComments"] == DBNull.Value ? "" : reader.GetString("InternalComments"),
                            createdBy = reader["CreatedBy"] == DBNull.Value ? "" : reader.GetString("CreatedBy"),
                            assignedTo = reader["AssignedTo"] == DBNull.Value ? "" : reader.GetString("AssignedTo"),
                            area = reader["Area"] == DBNull.Value ? "" : reader.GetString("Area"),
                            priority = reader["Priority"] == DBNull.Value ? "" : reader.GetString("Priority"),
                            status = reader["Status"] == DBNull.Value ? "Not Assigned" : reader.GetString("Status"),
                            createdDate = reader["CreatedDate"] == DBNull.Value ? "" : reader.GetDateTime("CreatedDate").ToString("yyyy-MM-dd HH:mm:ss"),
                            updatedDate = reader["UpdatedDate"] == DBNull.Value ? "" : reader.GetDateTime("UpdatedDate").ToString("yyyy-MM-dd HH:mm:ss")
                        });
                    }
                }

                conn.Close();
            }

            return Ok(new { tickets = tickets, totalTickets = tickets.Count });
        }

        // PUT: api/admin/tickets/{id}
        // Update ticket fields (admin editable)
        [HttpPut("{id}")]
        public IActionResult UpdateTicket(int id, [FromBody] TicketUpdateModel model)
        {
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(
                    @"UPDATE tickets SET 
                        Title=@Title,
                        Description=@Description,
                        InternalComments=@InternalComments,
                        Area=@Area,
                        Priority=@Priority,
                        Status=@Status,
                        AssignedTo=@AssignedTo
                      WHERE TicketId=@TicketId", conn))
                {
                    cmd.Parameters.AddWithValue("@Title", model.Title ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@InternalComments", model.InternalComments ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Area", model.Area ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Priority", model.Priority ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", model.Status ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@AssignedTo", model.AssignedTo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TicketId", id);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        return NotFound(new { message = "Ticket not found." });
                }

                conn.Close();
            }

            return Ok(new { message = "Ticket updated successfully!" });
        }

        // GET: api/admin/tickets/priorities
        [HttpGet("priorities")]
        public IActionResult GetPriorities()
        {
            var list = new List<object>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT PriorityId, PriorityName FROM priorities ORDER BY PriorityName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            priorityId = reader.GetInt32("PriorityId"),
                            priorityName = reader.GetString("PriorityName")
                        });
                    }
                }
                conn.Close();
            }
            return Ok(list);
        }

        // GET: api/admin/tickets/areas
        [HttpGet("areas")]
        public IActionResult GetAreas()
        {
            var list = new List<object>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT AreaId, AreaName FROM areas ORDER BY AreaName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            areaId = reader.GetInt32("AreaId"),
                            areaName = reader.GetString("AreaName")
                        });
                    }
                }
                conn.Close();
            }
            return Ok(list);
        }

        // GET: api/admin/tickets/statuses
        [HttpGet("statuses")]
        public IActionResult GetStatuses()
        {
            var list = new List<object>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT StatusId, StatusName FROM ticket_status ORDER BY StatusName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            statusId = reader.GetInt32("StatusId"),
                            statusName = reader.GetString("StatusName")
                        });
                    }
                }
                conn.Close();
            }
            return Ok(list);
        }

        // GET: api/admin/tickets/supportengineers
        [HttpGet("supportengineers")]
        public IActionResult GetSupportEngineers()
        {
            var list = new List<object>();
            using (var conn = new MySqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT id, username, role FROM users WHERE role = 'SupportEngineer' ORDER BY username", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            id = reader.GetInt32("id"),
                            username = reader.GetString("username"),
                            role = reader.GetString("role")
                        });
                    }
                }
                conn.Close();
            }
            return Ok(list);
        }
    }

    public class TicketUpdateModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string InternalComments { get; set; }
        public string Area { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string AssignedTo { get; set; }
    }
}
