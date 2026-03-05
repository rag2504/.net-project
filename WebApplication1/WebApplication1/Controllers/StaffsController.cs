using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class StaffsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var staffs = new List<Staff>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT StaffID, DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, Created, Modified FROM MOM_Staff ORDER BY StaffName",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                staffs.Add(new Staff
                {
                    StaffID = (int)reader["StaffID"],
                    DepartmentID = (int)reader["DepartmentID"],
                    StaffName = reader["StaffName"].ToString()!,
                    MobileNo = reader["MobileNo"].ToString()!,
                    EmailAddress = reader["EmailAddress"].ToString()!,
                    Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(staffs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartments();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Staff model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartments();
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "INSERT INTO MOM_Staff (DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, Created, Modified) VALUES (@DepartmentID, @StaffName, @MobileNo, @EmailAddress, @Remarks, @Created, @Modified)",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
            command.Parameters.AddWithValue("@StaffName", model.StaffName);
            command.Parameters.AddWithValue("@MobileNo", model.MobileNo);
            command.Parameters.AddWithValue("@EmailAddress", model.EmailAddress);
            command.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@Created", DateTime.Now);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Staff created successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT StaffID, DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, Created, Modified FROM MOM_Staff WHERE StaffID = @StaffID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@StaffID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var staff = new Staff
                {
                    StaffID = (int)reader["StaffID"],
                    DepartmentID = (int)reader["DepartmentID"],
                    StaffName = reader["StaffName"].ToString()!,
                    MobileNo = reader["MobileNo"].ToString()!,
                    EmailAddress = reader["EmailAddress"].ToString()!,
                    Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                reader.Close();
                await LoadDepartments();
                return View(staff);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Staff model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartments();
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "UPDATE MOM_Staff SET DepartmentID = @DepartmentID, StaffName = @StaffName, MobileNo = @MobileNo, EmailAddress = @EmailAddress, Remarks = @Remarks, Modified = @Modified WHERE StaffID = @StaffID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@StaffID", id);
            command.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
            command.Parameters.AddWithValue("@StaffName", model.StaffName);
            command.Parameters.AddWithValue("@MobileNo", model.MobileNo);
            command.Parameters.AddWithValue("@EmailAddress", model.EmailAddress);
            command.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Staff updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            // Check if staff is referenced in meeting members
            var checkCommand = new SqlCommand(
                "SELECT COUNT(*) FROM MOM_MeetingMember WHERE StaffID = @StaffID",
                (SqlConnection)connection);
            checkCommand.Parameters.AddWithValue("@StaffID", id);

            var count = (int)await checkCommand.ExecuteScalarAsync();

            if (count > 0)
            {
                TempData["ErrorMessage"] = $"Cannot delete this staff member. They are assigned to {count} meeting(s). Please remove them from all meetings first.";
                return RedirectToAction("Index");
            }

            // Safe to delete
            var command = new SqlCommand(
                "DELETE FROM MOM_Staff WHERE StaffID = @StaffID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@StaffID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Staff deleted successfully!";
            return RedirectToAction("Index");
        }

        private async Task LoadDepartments()
        {
            var departments = new List<SelectListItem>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT DepartmentID, DepartmentName FROM MOM_Department ORDER BY DepartmentName",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                departments.Add(new SelectListItem
                {
                    Value = reader["DepartmentID"].ToString(),
                    Text = reader["DepartmentName"].ToString()
                });
            }

            ViewBag.Departments = departments;
        }
    }
}
