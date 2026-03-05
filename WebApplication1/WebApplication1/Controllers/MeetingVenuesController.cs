using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class MeetingVenuesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MeetingVenuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var venues = new List<MeetingVenue>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingVenueID, MeetingVenueName, Created, Modified FROM MOM_MeetingVenue ORDER BY MeetingVenueName",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                venues.Add(new MeetingVenue
                {
                    MeetingVenueID = (int)reader["MeetingVenueID"],
                    MeetingVenueName = reader["MeetingVenueName"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(venues);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MeetingVenue model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                var command = new SqlCommand(
                    "INSERT INTO MOM_MeetingVenue (MeetingVenueName, Created, Modified) VALUES (@MeetingVenueName, @Created, @Modified)",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingVenueName", model.MeetingVenueName);
                command.Parameters.AddWithValue("@Created", DateTime.Now);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting Venue created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating venue: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingVenueID, MeetingVenueName, Created, Modified FROM MOM_MeetingVenue WHERE MeetingVenueID = @MeetingVenueID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingVenueID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var venue = new MeetingVenue
                {
                    MeetingVenueID = (int)reader["MeetingVenueID"],
                    MeetingVenueName = reader["MeetingVenueName"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                return View(venue);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeetingVenue model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                var command = new SqlCommand(
                    "UPDATE MOM_MeetingVenue SET MeetingVenueName = @MeetingVenueName, Modified = @Modified WHERE MeetingVenueID = @MeetingVenueID",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingVenueID", id);
                command.Parameters.AddWithValue("@MeetingVenueName", model.MeetingVenueName);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting Venue updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating venue: {ex.Message}");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "DELETE FROM MOM_MeetingVenue WHERE MeetingVenueID = @MeetingVenueID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingVenueID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Meeting Venue deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
