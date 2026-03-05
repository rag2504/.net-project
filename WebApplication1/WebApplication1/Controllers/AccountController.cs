using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.Data.SqlClient;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            var hashedPassword = HashPassword(model.Password);
            var command = new SqlCommand(
                "SELECT UserID, Username, Email FROM MOM_Users WHERE Username = @Username AND Password = @Password",
                (SqlConnection)connection);
            command.Parameters.AddWithValue("@Username", model.Username);
            command.Parameters.AddWithValue("@Password", hashedPassword);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, reader["UserID"].ToString()!),
                    new Claim(ClaimTypes.Name, reader["Username"].ToString()!),
                    new Claim(ClaimTypes.Email, reader["Email"].ToString()!)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid username or password");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using var connection = _context.CreateConnection();
            connection.Open();

            // Check if username exists
            var checkCommand = new SqlCommand(
                "SELECT COUNT(*) FROM MOM_Users WHERE Username = @Username",
                (SqlConnection)connection);
            checkCommand.Parameters.AddWithValue("@Username", model.Username);
            var count = (int)await checkCommand.ExecuteScalarAsync();

            if (count > 0)
            {
                ModelState.AddModelError("Username", "Username already exists");
                return View(model);
            }

            // Insert new user
            var hashedPassword = HashPassword(model.Password);
            var insertCommand = new SqlCommand(
                "INSERT INTO MOM_Users (Username, Password, Email, Created) VALUES (@Username, @Password, @Email, @Created)",
                (SqlConnection)connection);
            insertCommand.Parameters.AddWithValue("@Username", model.Username);
            insertCommand.Parameters.AddWithValue("@Password", hashedPassword);
            insertCommand.Parameters.AddWithValue("@Email", model.Email);
            insertCommand.Parameters.AddWithValue("@Created", DateTime.Now);

            await insertCommand.ExecuteNonQueryAsync();

            TempData["SuccessMessage"] = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
