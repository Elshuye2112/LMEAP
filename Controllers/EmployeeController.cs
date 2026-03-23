using Microsoft.AspNetCore.Mvc;

namespace LMSEAPSYSTEM.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
