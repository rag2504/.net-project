using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class MeetingTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MeetingTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var meetingTypes = new List<MOM_MeetingType>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingTypeID, MeetingTypeName, Remarks, Created, Modified FROM MOM_MeetingType ORDER BY MeetingTypeName",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                meetingTypes.Add(new MOM_MeetingType
                {
                    MeetingTypeID = (int)reader["MeetingTypeID"],
                    MeetingTypeName = reader["MeetingTypeName"].ToString()!,
                    Remarks = reader["Remarks"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(meetingTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MOM_MeetingType model)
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
                    "INSERT INTO MOM_MeetingType (MeetingTypeName, Remarks, Created, Modified) VALUES (@MeetingTypeName, @Remarks, @Created, @Modified)",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);
                command.Parameters.AddWithValue("@Remarks", model.Remarks);
                command.Parameters.AddWithValue("@Created", DateTime.Now);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting Type created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating meeting type: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingTypeID, MeetingTypeName, Remarks, Created, Modified FROM MOM_MeetingType WHERE MeetingTypeID = @MeetingTypeID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingTypeID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var meetingType = new MOM_MeetingType
                {
                    MeetingTypeID = (int)reader["MeetingTypeID"],
                    MeetingTypeName = reader["MeetingTypeName"].ToString()!,
                    Remarks = reader["Remarks"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                return View(meetingType);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MOM_MeetingType model)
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
                    "UPDATE MOM_MeetingType SET MeetingTypeName = @MeetingTypeName, Remarks = @Remarks, Modified = @Modified WHERE MeetingTypeID = @MeetingTypeID",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingTypeID", id);
                command.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);
                command.Parameters.AddWithValue("@Remarks", model.Remarks);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting Type updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating meeting type: {ex.Message}");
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
                "DELETE FROM MOM_MeetingType WHERE MeetingTypeID = @MeetingTypeID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingTypeID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Meeting Type deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
