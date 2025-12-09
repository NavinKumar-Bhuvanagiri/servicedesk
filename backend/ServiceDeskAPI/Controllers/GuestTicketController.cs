
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers
{
    [ApiController]
    [Route("api/guest")]
    public class GuestTicketController : ControllerBase
    {
        private readonly string _connectionString;

        public GuestTicketController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MySqlConnection");
        }

        // ----------------------------
        // GET: /api/guest/tickets?username=John
        // ----------------------------
        [HttpGet("tickets")]
        public IActionResult GetTickets(string username)
        {
            var ticketList = new List<object>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = @"
                SELECT TicketId, Title, CreatedBy, AssignedTo, Area, Priority, Status, CreatedDate
                FROM tickets
                WHERE CreatedBy = @username
                ORDER BY CreatedDate DESC";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ticketList.Add(new
                {
                    ticketId = reader.GetInt32("TicketId"),
                    title = reader.GetString("Title"),
                    createdBy = reader.GetString("CreatedBy"),
                    assignedTo = reader["AssignedTo"] == DBNull.Value ? "" : reader.GetString("AssignedTo"),
                    area = reader.GetString("Area"),
                    priority = reader.GetString("Priority"),
                    status = reader.GetString("Status"),
                    createdDate = reader.GetDateTime("CreatedDate").ToString("yyyy-MM-dd HH:mm")
                });
            }

            return Ok(ticketList);
        }

        // ----------------------------
        // GET: /api/guest/ticket/{id}
        // ----------------------------
        [HttpGet("ticket/{id}")]
        public IActionResult GetTicketById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string query = "SELECT * FROM tickets WHERE TicketId=@id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return NotFound();

            var ticket = new
            {
                ticketId = reader.GetInt32("TicketId"),
                title = reader.GetString("Title"),
                description = reader["Description"]?.ToString(),
                internalComments = reader["InternalComments"]?.ToString(),
                createdBy = reader.GetString("CreatedBy"),
                assignedTo = reader["AssignedTo"]?.ToString(),
                area = reader["Area"]?.ToString(),
                priority = reader["Priority"]?.ToString(),
                status = reader["Status"]?.ToString(),
                createdDate = reader.GetDateTime("CreatedDate").ToString("yyyy-MM-dd HH:mm"),
                updatedDate = reader.GetDateTime("UpdatedDate").ToString("yyyy-MM-dd HH:mm")
            };

            return Ok(ticket);
        }

        // ----------------------------
        // POST: /api/guest/ticket/create
        // ----------------------------
        public class CreateTicketRequest
        {
            public string Title { get; set; }
            public string Priority { get; set; }
            public string Area { get; set; }
            public string Description { get; set; }
            public string CreatedBy { get; set; }
        }

        [HttpPost("ticket/create")]
        public IActionResult CreateTicket(CreateTicketRequest req)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string insert = @"
                INSERT INTO tickets (Title, Priority, Area, Description, CreatedBy, Status)
                VALUES (@title, @priority, @area, @description, @createdBy, 'Not Assigned')";

            using var cmd = new MySqlCommand(insert, conn);
            cmd.Parameters.AddWithValue("@title", req.Title);
            cmd.Parameters.AddWithValue("@priority", req.Priority);
            cmd.Parameters.AddWithValue("@area", req.Area);
            cmd.Parameters.AddWithValue("@description", req.Description);
            cmd.Parameters.AddWithValue("@createdBy", req.CreatedBy);

            cmd.ExecuteNonQuery();

            return Ok(new { message = "Ticket created successfully" });
        }

        // ----------------------------
        // GET: /api/guest/areas
        // ----------------------------
        [HttpGet("areas")]
        public IActionResult GetAreas()
        {
            var list = new List<object>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string q = "SELECT AreaId, AreaName FROM areas";
            using var cmd = new MySqlCommand(q, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    areaId = reader.GetInt32("AreaId"),
                    areaName = reader.GetString("AreaName")
                });
            }

            return Ok(list);
        }

        // ----------------------------
        // GET: /api/guest/priorities
        // ----------------------------
        [HttpGet("priorities")]
        public IActionResult GetPriorities()
        {
            var list = new List<object>();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string q = "SELECT PriorityId, PriorityName FROM priorities";
            using var cmd = new MySqlCommand(q, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    priorityId = reader.GetInt32("PriorityId"),
                    priorityName = reader.GetString("PriorityName")
                });
            }

            return Ok(list);
        }
    }
}
