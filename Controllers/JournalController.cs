using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace personal_Journel.Controllers
{
    [ApiController]
    [Route("api/journal")]
    public class JournalController : ControllerBase
    {
        private readonly string _connection = "Data Source=journal.db";

        // GET all entries
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<JournalEntry>();

            using var con = new SqliteConnection(_connection);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM JournalEntries ORDER BY CreatedAt DESC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new JournalEntry
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Content = reader.GetString(2),
                    PrimaryMood = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                });
            }

            return Ok(list);
        }

        // CREATE or UPDATE (only one entry per day)
        [HttpPost]
        public IActionResult Create(JournalEntry entry)
        {
            using var con = new SqliteConnection(_connection);
            con.Open();

            var today = DateTime.Today.ToString("yyyy-MM-dd");

            // Check if entry exists for today
            var checkCmd = con.CreateCommand();
            checkCmd.CommandText = @"
                SELECT Id FROM JournalEntries 
                WHERE DATE(CreatedAt) = $today";
            checkCmd.Parameters.AddWithValue("$today", today);

            var existingId = checkCmd.ExecuteScalar();

            if (existingId != null)
            {
                // Update existing entry for today
                var updateCmd = con.CreateCommand();
                updateCmd.CommandText = @"
                    UPDATE JournalEntries
                    SET Title=$t, Content=$c, PrimaryMood=$m, UpdatedAt=CURRENT_TIMESTAMP
                    WHERE Id=$id";

                updateCmd.Parameters.AddWithValue("$id", existingId);
                updateCmd.Parameters.AddWithValue("$t", entry.Title);
                updateCmd.Parameters.AddWithValue("$c", entry.Content);
                updateCmd.Parameters.AddWithValue("$m", entry.PrimaryMood);

                updateCmd.ExecuteNonQuery();
                return Ok(new { message = "Today's entry updated", id = existingId });
            }
            else
            {
                // Create new entry for today
                var insertCmd = con.CreateCommand();
                insertCmd.CommandText = @"
                    INSERT INTO JournalEntries
                    (Title, Content, PrimaryMood, CreatedAt, UpdatedAt)
                    VALUES ($t, $c, $m, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";

                insertCmd.Parameters.AddWithValue("$t", entry.Title);
                insertCmd.Parameters.AddWithValue("$c", entry.Content);
                insertCmd.Parameters.AddWithValue("$m", entry.PrimaryMood);

                insertCmd.ExecuteNonQuery();
                return Ok(new { message = "New entry created" });
            }
        }

        // UPDATE (only same day)
        [HttpPut("{id}")]
        public IActionResult Update(int id, JournalEntry entry)
        {
            using var con = new SqliteConnection(_connection);
            con.Open();

            var today = DateTime.Today.ToString("yyyy-MM-dd");

            // Check if entry is from today
            var checkCmd = con.CreateCommand();
            checkCmd.CommandText = @"
                SELECT Id FROM JournalEntries 
                WHERE Id=$id AND DATE(CreatedAt) = $today";
            checkCmd.Parameters.AddWithValue("$id", id);
            checkCmd.Parameters.AddWithValue("$today", today);

            var result = checkCmd.ExecuteScalar();

            if (result == null)
            {
                return BadRequest(new { message = "Cannot edit past entries" });
            }

            var updateCmd = con.CreateCommand();
            updateCmd.CommandText = @"
                UPDATE JournalEntries
                SET Title=$t, Content=$c, PrimaryMood=$m, UpdatedAt=CURRENT_TIMESTAMP
                WHERE Id=$id";

            updateCmd.Parameters.AddWithValue("$id", id);
            updateCmd.Parameters.AddWithValue("$t", entry.Title);
            updateCmd.Parameters.AddWithValue("$c", entry.Content);
            updateCmd.Parameters.AddWithValue("$m", entry.PrimaryMood);

            updateCmd.ExecuteNonQuery();
            return Ok(new { message = "Entry updated" });
        }

        // DELETE (only same day)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using var con = new SqliteConnection(_connection);
            con.Open();

            var today = DateTime.Today.ToString("yyyy-MM-dd");

            // Check if entry is from today
            var checkCmd = con.CreateCommand();
            checkCmd.CommandText = @"
                SELECT Id FROM JournalEntries 
                WHERE Id=$id AND DATE(CreatedAt) = $today";
            checkCmd.Parameters.AddWithValue("$id", id);
            checkCmd.Parameters.AddWithValue("$today", today);

            var result = checkCmd.ExecuteScalar();

            if (result == null)
            {
                return BadRequest(new { message = "Cannot delete past entries" });
            }

            var deleteCmd = con.CreateCommand();
            deleteCmd.CommandText = "DELETE FROM JournalEntries WHERE Id=$id";
            deleteCmd.Parameters.AddWithValue("$id", id);

            deleteCmd.ExecuteNonQuery();
            return Ok(new { message = "Entry deleted" });
        }

        // GET entry for specific date
        [HttpGet("date/{date}")]
        public IActionResult GetByDate(string date)
        {
            using var con = new SqliteConnection(_connection);
            con.Open();

            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM JournalEntries 
                WHERE DATE(CreatedAt) = $date";
            cmd.Parameters.AddWithValue("$date", date);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var entry = new JournalEntry
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Content = reader.GetString(2),
                    PrimaryMood = reader.GetString(3),
                    CreatedAt = reader.GetDateTime(4)
                };
                return Ok(entry);
            }

            return NotFound(new { message = "No entry for this date" });
        }
    }

    public class JournalEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public string PrimaryMood { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}