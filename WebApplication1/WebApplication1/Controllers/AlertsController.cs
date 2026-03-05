using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class AlertsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlertsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var alerts = new List<Alert>();

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT AlertID, AlertTitle, AlertMessage, AlertType, IsRead, Created, Modified FROM MOM_Alerts ORDER BY Created DESC",
                (SqlConnection)connection);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                alerts.Add(new Alert
                {
                    AlertID = (int)reader["AlertID"],
                    AlertTitle = reader["AlertTitle"].ToString()!,
                    AlertMessage = reader["AlertMessage"].ToString()!,
                    AlertType = reader["AlertType"].ToString()!,
                    IsRead = (bool)reader["IsRead"],
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                });
            }

            return View(alerts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alert model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "INSERT INTO MOM_Alerts (AlertTitle, AlertMessage, AlertType, IsRead, Created, Modified) VALUES (@AlertTitle, @AlertMessage, @AlertType, @IsRead, @Created, @Modified)",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@AlertTitle", model.AlertTitle);
            command.Parameters.AddWithValue("@AlertMessage", model.AlertMessage);
            command.Parameters.AddWithValue("@AlertType", model.AlertType);
            command.Parameters.AddWithValue("@IsRead", false);
            command.Parameters.AddWithValue("@Created", DateTime.Now);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Alert created successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "SELECT AlertID, AlertTitle, AlertMessage, AlertType, IsRead, Created, Modified FROM MOM_Alerts WHERE AlertID = @AlertID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@AlertID", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var alert = new Alert
                {
                    AlertID = (int)reader["AlertID"],
                    AlertTitle = reader["AlertTitle"].ToString()!,
                    AlertMessage = reader["AlertMessage"].ToString()!,
                    AlertType = reader["AlertType"].ToString()!,
                    IsRead = (bool)reader["IsRead"],
                    Created = (DateTime)reader["Created"],
                    Modified = (DateTime)reader["Modified"]
                };
                return View(alert);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Alert model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "UPDATE MOM_Alerts SET AlertTitle = @AlertTitle, AlertMessage = @AlertMessage, AlertType = @AlertType, IsRead = @IsRead, Modified = @Modified WHERE AlertID = @AlertID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@AlertID", id);
            command.Parameters.AddWithValue("@AlertTitle", model.AlertTitle);
            command.Parameters.AddWithValue("@AlertMessage", model.AlertMessage);
            command.Parameters.AddWithValue("@AlertType", model.AlertType);
            command.Parameters.AddWithValue("@IsRead", model.IsRead);
            command.Parameters.AddWithValue("@Modified", DateTime.Now);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Alert updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            var command = new SqlCommand(
                "DELETE FROM MOM_Alerts WHERE AlertID = @AlertID",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@AlertID", id);

            await command.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Alert deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
