using LMSEAPSYSTEM.Models.ApplicationContext;
using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;
using Microsoft.AspNetCore.Mvc;

namespace LMSEAPSYSTEM.Controllers
{
    public class UserRoleController : Controller
    {
        private readonly LMSEAPDbContext _context;
        public UserRoleController( LMSEAPDbContext context )=>_context = context;
        public IActionResult Index()
        {
            var userRoles=_context.UserRoles.ToList();
            return View(userRoles);
        }
        [HttpGet]
        public IActionResult Create() { 
                return View();
        }
        [HttpPost]
        public IActionResult Create(UserRole userRole)
        {
            _context.UserRoles.Add(userRole);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userRole = _context.UserRoles.Find(id);
            return View(userRole);
        }
        [HttpPost]
        public IActionResult Edit(UserRole userRole)
        {
            _context.UserRoles.Update(userRole);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var userRole = _context.UserRoles.Find(id);
            return View(userRole);
        }
        [HttpPost]
        public IActionResult Delete(UserRole userRole)
        {
            _context.UserRoles.Remove(userRole);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var userRole = _context.UserRoles.Find(id);
            return View(userRole);
        }
    }
}
