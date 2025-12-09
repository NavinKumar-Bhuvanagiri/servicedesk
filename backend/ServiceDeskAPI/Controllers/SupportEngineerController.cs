
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ServiceDeskAPI.Controllers 
{
    [ApiController]
    [Route("api/support")]
    public class SupportEngineerController : ControllerBase
    {
        private readonly string _connectionString;

        public SupportEngineerController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MySqlConnection");
        }

        // GET tickets assigned to support engineer
        [HttpGet("tickets")]
        public IActionResult GetTickets(string username, int page = 1, int pageSize = 2)
        {
            var tickets = new List<object>();
            int offset = (page - 1) * pageSize;
            int totalCount = 0;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string countQuery = "SELECT COUNT(*) FROM tickets WHERE AssignedTo=@username";
            using (var countCmd = new MySqlCommand(countQuery, conn))
            {
                countCmd.Parameters.AddWithValue("@username", username);
                totalCount = Convert.ToInt32(countCmd.ExecuteScalar());
            }

            string query = @"
                SELECT TicketId, Title, CreatedBy, AssignedTo, Status, Priority, Area, CreatedDate, UpdatedDate
                FROM tickets
                WHERE AssignedTo=@username
                ORDER BY CreatedDate DESC
                LIMIT @limit OFFSET @offset";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@limit", pageSize);
            cmd.Parameters.AddWithValue("@offset", offset);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tickets.Add(new
                {
                    ticketId = reader.GetInt32("TicketId"),
                    title = reader.GetString("Title"),
                    createdBy = reader.GetString("CreatedBy"),
                    assignedTo = reader["AssignedTo"]?.ToString(),
                    status = reader["Status"]?.ToString(),
                    priority = reader["Priority"]?.ToString(),
                    area = reader["Area"]?.ToString(),
                    createdDate = reader.GetDateTime("CreatedDate").ToString("yyyy-MM-dd HH:mm"),
                    updatedDate = reader.GetDateTime("UpdatedDate").ToString("yyyy-MM-dd HH:mm")
                });
            }

            return Ok(new { tickets, totalCount });
        }

        // GET ticket by id
        [HttpGet("ticket/{id}")]
        public IActionResult GetTicketById(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string q = "SELECT * FROM tickets WHERE TicketId=@id";
            using var cmd = new MySqlCommand(q, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return NotFound(new { message = "Ticket not found" });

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

        // PUT ticket update (support engineer cannot edit CreatedBy or AssignedTo)
        public class UpdateTicketRequest
        {
            public int TicketId { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string InternalComments { get; set; }
            public string Priority { get; set; }
            public string Area { get; set; }
            public string Status { get; set; }
        }

        [HttpPut("ticket/update")]
        public IActionResult UpdateTicket(UpdateTicketRequest req)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string update = @"
                UPDATE tickets
                SET Title=@title,
                    Description=@description,
                    InternalComments=@internalComments,
                    Priority=@priority,
                    Area=@area,
                    Status=@status
                WHERE TicketId=@id";

            using var cmd = new MySqlCommand(update, conn);
            cmd.Parameters.AddWithValue("@id", req.TicketId);
            cmd.Parameters.AddWithValue("@title", req.Title);
            cmd.Parameters.AddWithValue("@description", req.Description);
            cmd.Parameters.AddWithValue("@internalComments", req.InternalComments);
            cmd.Parameters.AddWithValue("@priority", req.Priority);
            cmd.Parameters.AddWithValue("@area", req.Area);
            cmd.Parameters.AddWithValue("@status", req.Status);

            int rows = cmd.ExecuteNonQuery();
            if (rows == 0) return NotFound(new { message = "Ticket not found" });

            return Ok(new { message = "Ticket updated successfully" });
        }

        // POST create ticket
        public class CreateTicketRequest
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string InternalComments { get; set; }
            public string Priority { get; set; }
            public string Area { get; set; }
        }

        [HttpPost("ticket/create")]
        public IActionResult CreateTicket(CreateTicketRequest req, [FromQuery] string username)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string insert = @"
                INSERT INTO tickets (Title, Description, InternalComments, Priority, Area, Status, CreatedBy, AssignedTo)
                VALUES (@title,@desc,@comments,@priority,@area,'Not Assigned',@createdBy,@assignedTo)";

            using var cmd = new MySqlCommand(insert, conn);
            cmd.Parameters.AddWithValue("@title", req.Title ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@desc", req.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@comments", req.InternalComments ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@priority", req.Priority ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@area", req.Area ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@createdBy", username);
            cmd.Parameters.AddWithValue("@assignedTo", username);

            cmd.ExecuteNonQuery();
            return Ok(new { message = "Ticket created successfully" });
        }

        // GET Areas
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
                list.Add(new { id = reader.GetInt32("AreaId"), name = reader.GetString("AreaName") });
            }
            return Ok(list);
        }

        // GET Priorities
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
                list.Add(new { id = reader.GetInt32("PriorityId"), name = reader.GetString("PriorityName") });
            }
            return Ok(list);
        }
    }
}
