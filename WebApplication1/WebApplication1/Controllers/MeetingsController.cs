using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class MeetingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MeetingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var meetings = new List<Meeting>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(@"
                SELECT 
                    m.MeetingID, 
                    m.MeetingDate, 
                    m.MeetingVenueID, 
                    m.MeetingTypeID, 
                    m.DepartmentID, 
                    m.MeetingDescription, 
                    m.DocumentPath, 
                    m.Created, 
                    m.Modified, 
                    m.IsCancelled, 
                    m.CancellationDateTime, 
                    m.CancellationReason,
                    v.MeetingVenueName,
                    t.MeetingTypeName,
                    d.DepartmentName
                FROM MOM_Meetings m
                LEFT JOIN MOM_MeetingVenue v ON m.MeetingVenueID = v.MeetingVenueID
                LEFT JOIN MOM_MeetingType t ON m.MeetingTypeID = t.MeetingTypeID
                LEFT JOIN MOM_Department d ON m.DepartmentID = d.DepartmentID
                ORDER BY m.MeetingDate DESC",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                meetings.Add(new Meeting
                {
                    MeetingID = (int)reader["MeetingID"],
                    MeetingDate = (DateTime)reader["MeetingDate"],
                    MeetingVenueID = (int)reader["MeetingVenueID"],
                    MeetingTypeID = (int)reader["MeetingTypeID"],
                    DepartmentID = (int)reader["DepartmentID"],
                    MeetingDescription = reader["MeetingDescription"] == DBNull.Value ? null : reader["MeetingDescription"].ToString(),
                    DocumentPath = reader["DocumentPath"] == DBNull.Value ? null : reader["DocumentPath"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"],
                    IsCancelled = reader["IsCancelled"] == DBNull.Value ? null : (bool?)reader["IsCancelled"],
                    CancellationDateTime = reader["CancellationDateTime"] == DBNull.Value ? null : (DateTime?)reader["CancellationDateTime"],
                    CancellationReason = reader["CancellationReason"] == DBNull.Value ? null : reader["CancellationReason"].ToString(),
                    VenueName = reader["MeetingVenueName"]?.ToString(),
                    TypeName = reader["MeetingTypeName"]?.ToString(),
                    DepartmentName = reader["DepartmentName"]?.ToString()
                });
            }

            return View(meetings);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Meeting model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                // Validate foreign keys exist
                var checkVenue = new SqlCommand("SELECT COUNT(*) FROM MOM_MeetingVenue WHERE MeetingVenueID = @ID", (SqlConnection)connection);
                checkVenue.Parameters.AddWithValue("@ID", model.MeetingVenueID);
                if ((int)await checkVenue.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("MeetingVenueID", "Selected venue does not exist. Please select a valid venue.");
                    await LoadDropdowns();
                    return View(model);
                }

                var checkType = new SqlCommand("SELECT COUNT(*) FROM MOM_MeetingType WHERE MeetingTypeID = @ID", (SqlConnection)connection);
                checkType.Parameters.AddWithValue("@ID", model.MeetingTypeID);
                if ((int)await checkType.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("MeetingTypeID", "Selected meeting type does not exist. Please select a valid type.");
                    await LoadDropdowns();
                    return View(model);
                }

                var checkDept = new SqlCommand("SELECT COUNT(*) FROM MOM_Department WHERE DepartmentID = @ID", (SqlConnection)connection);
                checkDept.Parameters.AddWithValue("@ID", model.DepartmentID);
                if ((int)await checkDept.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("DepartmentID", "Selected department does not exist. Please select a valid department.");
                    await LoadDropdowns();
                    return View(model);
                }

                var command = new SqlCommand(
                    "INSERT INTO MOM_Meetings (MeetingDate, MeetingVenueID, MeetingTypeID, DepartmentID, MeetingDescription, DocumentPath, Created, Modified) VALUES (@MeetingDate, @MeetingVenueID, @MeetingTypeID, @DepartmentID, @MeetingDescription, @DocumentPath, @Created, @Modified)",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);
                command.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                command.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                command.Parameters.AddWithValue("@MeetingDescription", (object?)model.MeetingDescription ?? DBNull.Value);
                command.Parameters.AddWithValue("@DocumentPath", (object?)model.DocumentPath ?? DBNull.Value);
                command.Parameters.AddWithValue("@Created", DateTime.Now);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating meeting: {ex.Message}");
                await LoadDropdowns();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingID, MeetingDate, MeetingVenueID, MeetingTypeID, DepartmentID, MeetingDescription, DocumentPath, Created, Modified, IsCancelled, CancellationDateTime, CancellationReason FROM MOM_Meetings WHERE MeetingID = @MeetingID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var meeting = new Meeting
                {
                    MeetingID = (int)reader["MeetingID"],
                    MeetingDate = (DateTime)reader["MeetingDate"],
                    MeetingVenueID = (int)reader["MeetingVenueID"],
                    MeetingTypeID = (int)reader["MeetingTypeID"],
                    DepartmentID = (int)reader["DepartmentID"],
                    MeetingDescription = reader["MeetingDescription"] == DBNull.Value ? null : reader["MeetingDescription"].ToString(),
                    DocumentPath = reader["DocumentPath"] == DBNull.Value ? null : reader["DocumentPath"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"],
                    IsCancelled = reader["IsCancelled"] == DBNull.Value ? null : (bool?)reader["IsCancelled"],
                    CancellationDateTime = reader["CancellationDateTime"] == DBNull.Value ? null : (DateTime?)reader["CancellationDateTime"],
                    CancellationReason = reader["CancellationReason"] == DBNull.Value ? null : reader["CancellationReason"].ToString()
                };
                reader.Close();
                await LoadDropdowns();
                return View(meeting);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Meeting model, bool IsCancelled = false)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                // Validate foreign keys exist
                var checkVenue = new SqlCommand("SELECT COUNT(*) FROM MOM_MeetingVenue WHERE MeetingVenueID = @ID", (SqlConnection)connection);
                checkVenue.Parameters.AddWithValue("@ID", model.MeetingVenueID);
                if ((int)await checkVenue.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("MeetingVenueID", "Selected venue does not exist. Please select a valid venue.");
                    await LoadDropdowns();
                    return View(model);
                }

                var checkType = new SqlCommand("SELECT COUNT(*) FROM MOM_MeetingType WHERE MeetingTypeID = @ID", (SqlConnection)connection);
                checkType.Parameters.AddWithValue("@ID", model.MeetingTypeID);
                if ((int)await checkType.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("MeetingTypeID", "Selected meeting type does not exist. Please select a valid type.");
                    await LoadDropdowns();
                    return View(model);
                }

                var checkDept = new SqlCommand("SELECT COUNT(*) FROM MOM_Department WHERE DepartmentID = @ID", (SqlConnection)connection);
                checkDept.Parameters.AddWithValue("@ID", model.DepartmentID);
                if ((int)await checkDept.ExecuteScalarAsync() == 0)
                {
                    ModelState.AddModelError("DepartmentID", "Selected department does not exist. Please select a valid department.");
                    await LoadDropdowns();
                    return View(model);
                }

                // Set cancellation fields
                model.IsCancelled = IsCancelled;
                if (IsCancelled && model.CancellationDateTime == null)
                {
                    model.CancellationDateTime = DateTime.Now;
                }
                else if (!IsCancelled)
                {
                    model.CancellationDateTime = null;
                    model.CancellationReason = null;
                }

                var command = new SqlCommand(
                    "UPDATE MOM_Meetings SET MeetingDate = @MeetingDate, MeetingVenueID = @MeetingVenueID, MeetingTypeID = @MeetingTypeID, DepartmentID = @DepartmentID, MeetingDescription = @MeetingDescription, DocumentPath = @DocumentPath, Modified = @Modified, IsCancelled = @IsCancelled, CancellationDateTime = @CancellationDateTime, CancellationReason = @CancellationReason WHERE MeetingID = @MeetingID",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingID", id);
                command.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);
                command.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                command.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                command.Parameters.AddWithValue("@MeetingDescription", (object?)model.MeetingDescription ?? DBNull.Value);
                command.Parameters.AddWithValue("@DocumentPath", (object?)model.DocumentPath ?? DBNull.Value);
                command.Parameters.AddWithValue("@Modified", DateTime.Now);
                command.Parameters.AddWithValue("@IsCancelled", (object?)model.IsCancelled ?? DBNull.Value);
                command.Parameters.AddWithValue("@CancellationDateTime", (object?)model.CancellationDateTime ?? DBNull.Value);
                command.Parameters.AddWithValue("@CancellationReason", (object?)model.CancellationReason ?? DBNull.Value);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating meeting: {ex.Message}");
                await LoadDropdowns();
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();

                // Check if meeting has members
                var checkMembers = new SqlCommand("SELECT COUNT(*) FROM MOM_MeetingMember WHERE MeetingID = @MeetingID", (SqlConnection)connection);
                checkMembers.Parameters.AddWithValue("@MeetingID", id);
                var memberCount = (int)await checkMembers.ExecuteScalarAsync();

                if (memberCount > 0)
                {
                    TempData["ErrorMessage"] = $"Cannot delete this meeting. It has {memberCount} member(s) assigned. Please remove all members first.";
                    return RedirectToAction("Index");
                }

                var command = new SqlCommand(
                    "DELETE FROM MOM_Meetings WHERE MeetingID = @MeetingID",
                    (SqlConnection)connection);
                command.Parameters.AddWithValue("@MeetingID", id);

                await command.ExecuteNonQueryAsync();

                TempData["SuccessMessage"] = "Meeting deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting meeting: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        private async Task LoadDropdowns()
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var venues = new List<SelectListItem>();
            var venueCommand = new SqlCommand("SELECT MeetingVenueID, MeetingVenueName FROM MOM_MeetingVenue ORDER BY MeetingVenueName", (SqlConnection)connection);
            using (var reader = await venueCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    venues.Add(new SelectListItem
                    {
                        Value = reader["MeetingVenueID"].ToString(),
                        Text = reader["MeetingVenueName"].ToString()
                    });
                }
            }

            var types = new List<SelectListItem>();
            var typeCommand = new SqlCommand("SELECT MeetingTypeID, MeetingTypeName FROM MOM_MeetingType ORDER BY MeetingTypeName", (SqlConnection)connection);
            using (var reader = await typeCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    types.Add(new SelectListItem
                    {
                        Value = reader["MeetingTypeID"].ToString(),
                        Text = reader["MeetingTypeName"].ToString()
                    });
                }
            }

            var departments = new List<SelectListItem>();
            var deptCommand = new SqlCommand("SELECT DepartmentID, DepartmentName FROM MOM_Department ORDER BY DepartmentName", (SqlConnection)connection);
            using (var reader = await deptCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    departments.Add(new SelectListItem
                    {
                        Value = reader["DepartmentID"].ToString(),
                        Text = reader["DepartmentName"].ToString()
                    });
                }
            }

            ViewBag.Venues = venues;
            ViewBag.MeetingTypes = types;
            ViewBag.Departments = departments;
        }
    }
}
