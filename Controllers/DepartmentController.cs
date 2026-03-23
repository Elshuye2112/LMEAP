using AspNetCoreGeneratedDocument;
using LMSEAPSYSTEM.Models.ApplicationContext;
using LMSEAPSYSTEM.Models.Departments_and_Branches;
using Microsoft.AspNetCore.Mvc;

namespace LMSEAPSYSTEM.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly LMSEAPDbContext _context;
        public DepartmentController( LMSEAPDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var departments= _context.Departments.ToList();
            return View(departments);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.DepartmentId == id);
            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            _context.Departments.Update(department);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.DepartmentId == id);
            return View(department);
        }
        [HttpPost]
        public IActionResult Delete(Department department)
        {
          _context.Departments.Remove(department);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Details(int id) { 
            var department=_context.Departments.FirstOrDefault(d=>d.DepartmentId == id);
            return View(department);
        }

    }
}
