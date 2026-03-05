using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var departments = new List<Department>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT DepartmentID, DepartmentName, Created, Modified FROM MOM_Department ORDER BY DepartmentName",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                departments.Add(new Department
                {
                    DepartmentID = (int)reader["DepartmentID"],
                    DepartmentName = reader["DepartmentName"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "INSERT INTO MOM_Department (DepartmentName, Created, Modified) VALUES (@DepartmentName, @Created, @Modified)",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
            command.Parameters.AddWithValue("@Created", DateTime.Now);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Department created successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT DepartmentID, DepartmentName, Created, Modified FROM MOM_Department WHERE DepartmentID = @DepartmentID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@DepartmentID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var department = new Department
                {
                    DepartmentID = (int)reader["DepartmentID"],
                    DepartmentName = reader["DepartmentName"].ToString()!,
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                return View(department);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "UPDATE MOM_Department SET DepartmentName = @DepartmentName, Modified = @Modified WHERE DepartmentID = @DepartmentID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@DepartmentID", id);
            command.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Department updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "DELETE FROM MOM_Department WHERE DepartmentID = @DepartmentID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@DepartmentID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Department deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
