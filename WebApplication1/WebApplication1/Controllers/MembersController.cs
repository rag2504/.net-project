using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MembersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var members = new List<MeetingMember>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingMemberID, MeetingID, StaffID, IsPresent, Remarks, Created, Modified FROM MOM_MeetingMember ORDER BY Created DESC",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                members.Add(new MeetingMember
                {
                    MeetingMemberID = (int)reader["MeetingMemberID"],
                    MeetingID = (int)reader["MeetingID"],
                    StaffID = (int)reader["StaffID"],
                    IsPresent = (bool)reader["IsPresent"],
                    Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MeetingMember model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "INSERT INTO MOM_MeetingMember (MeetingID, StaffID, IsPresent, Remarks, Created, Modified) VALUES (@MeetingID, @StaffID, @IsPresent, @Remarks, @Created, @Modified)",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingID", model.MeetingID);
            command.Parameters.AddWithValue("@StaffID", model.StaffID);
            command.Parameters.AddWithValue("@IsPresent", model.IsPresent);
            command.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@Created", DateTime.Now);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Meeting Member created successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT MeetingMemberID, MeetingID, StaffID, IsPresent, Remarks, Created, Modified FROM MOM_MeetingMember WHERE MeetingMemberID = @MeetingMemberID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingMemberID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var member = new MeetingMember
                {
                    MeetingMemberID = (int)reader["MeetingMemberID"],
                    MeetingID = (int)reader["MeetingID"],
                    StaffID = (int)reader["StaffID"],
                    IsPresent = (bool)reader["IsPresent"],
                    Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                reader.Close();
                await LoadDropdowns();
                return View(member);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MeetingMember model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "UPDATE MOM_MeetingMember SET MeetingID = @MeetingID, StaffID = @StaffID, IsPresent = @IsPresent, Remarks = @Remarks, Modified = @Modified WHERE MeetingMemberID = @MeetingMemberID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingMemberID", id);
            command.Parameters.AddWithValue("@MeetingID", model.MeetingID);
            command.Parameters.AddWithValue("@StaffID", model.StaffID);
            command.Parameters.AddWithValue("@IsPresent", model.IsPresent);
            command.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Meeting Member updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "DELETE FROM MOM_MeetingMember WHERE MeetingMemberID = @MeetingMemberID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@MeetingMemberID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Meeting Member deleted successfully!";
            return RedirectToAction("Index");
        }

        private async Task LoadDropdowns()
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var meetings = new List<SelectListItem>();
            var meetingCommand = new SqlCommand("SELECT MeetingID, MeetingDate FROM MOM_Meetings ORDER BY MeetingDate DESC", (SqlConnection)connection);
            using (var reader = await meetingCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    meetings.Add(new SelectListItem
                    {
                        Value = reader["MeetingID"].ToString(),
                        Text = ((DateTime)reader["MeetingDate"]).ToString("yyyy-MM-dd HH:mm")
                    });
                }
            }

            var staffs = new List<SelectListItem>();
            var staffCommand = new SqlCommand("SELECT StaffID, StaffName FROM MOM_Staff ORDER BY StaffName", (SqlConnection)connection);
            using (var reader = await staffCommand.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    staffs.Add(new SelectListItem
                    {
                        Value = reader["StaffID"].ToString(),
                        Text = reader["StaffName"].ToString()
                    });
                }
            }

            ViewBag.Meetings = meetings;
            ViewBag.Staffs = staffs;
        }
    }
}
