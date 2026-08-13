using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        [Authorize(Roles = "ADMIN")]
        public IActionResult AdminIndex()
        {
            return View();
        }
    }
}
