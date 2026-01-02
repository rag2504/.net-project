using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class DepartmentController: Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult DeptTable()
        {
            return View();
        }
        public IActionResult MeetType()
        {
            return View();
        }
        public IActionResult MeetingVenue()
        {
            return View();
        }
        public IActionResult Staff()
        {
            return View();
        }
        public IActionResult Member()
        {
            return View();
        }
        public IActionResult Meetings()
        {
            return View();
        }
    }
}
