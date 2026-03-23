using LMSEAPSYSTEM.Models.ApplicationContext;
using LMSEAPSYSTEM.Models.Employees_Roles_and_Permissions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace LMSEAPSYSTEM.Controllers
{
    public class PermissionController : Controller
    {
        private readonly LMSEAPDbContext _context;
        public PermissionController( LMSEAPDbContext context )=>_context = context;
        public IActionResult Index()
        {
            var permissions=_context.Permissions.ToList();
            return View(permissions);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Permission permission)
        {
            _context.Permissions.Add(permission);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var permission = _context.Permissions.FirstOrDefault(p => p.PermissionId == id);
            return View(permission);
        }
        [HttpPost]
        public IActionResult Edit(Permission permission)
        {
            _context.Permissions.Update(permission);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var permission = _context.Permissions.FirstOrDefault(p => p.PermissionId == id);
            return View(permission);
        }
        [HttpPost]
        public IActionResult Delete(Permission permission)
        {
            _context.Permissions.Remove(permission);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var permission = _context.Permissions.FirstOrDefault(p => p.PermissionId == id);
            return View(permission);
        }
    }
}
